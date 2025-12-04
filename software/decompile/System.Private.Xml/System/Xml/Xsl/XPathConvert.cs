using System;

namespace System.Xml.Xsl
{
	// Token: 0x020003FA RID: 1018
	internal static class XPathConvert
	{
		// Token: 0x06002A0E RID: 10766 RVA: 0x00143F73 File Offset: 0x00142B73
		public static uint DblHi(double dbl)
		{
			return (uint)(BitConverter.DoubleToInt64Bits(dbl) >> 32);
		}

		// Token: 0x06002A0F RID: 10767 RVA: 0x00143F7F File Offset: 0x00142B7F
		public static uint DblLo(double dbl)
		{
			return (uint)BitConverter.DoubleToInt64Bits(dbl);
		}

		// Token: 0x06002A10 RID: 10768 RVA: 0x00143F88 File Offset: 0x00142B88
		public static bool IsSpecial(double dbl)
		{
			return (~XPathConvert.DblHi(dbl) & 2146435072U) == 0U;
		}

		// Token: 0x06002A11 RID: 10769 RVA: 0x00143F9A File Offset: 0x00142B9A
		public static uint NotZero(uint u)
		{
			if (u == 0U)
			{
				return 0U;
			}
			return 1U;
		}

		// Token: 0x06002A12 RID: 10770 RVA: 0x00143FA2 File Offset: 0x00142BA2
		public static uint AddU(ref uint u1, uint u2)
		{
			u1 += u2;
			if (u1 >= u2)
			{
				return 0U;
			}
			return 1U;
		}

		// Token: 0x06002A13 RID: 10771 RVA: 0x00143FB4 File Offset: 0x00142BB4
		public static uint MulU(uint u1, uint u2, out uint uHi)
		{
			ulong num = (ulong)u1 * (ulong)u2;
			uHi = (uint)(num >> 32);
			return (uint)num;
		}

		// Token: 0x06002A14 RID: 10772 RVA: 0x00143FD0 File Offset: 0x00142BD0
		public static int CbitZeroLeft(uint u)
		{
			int num = 0;
			if ((u & 4294901760U) == 0U)
			{
				num += 16;
				u <<= 16;
			}
			if ((u & 4278190080U) == 0U)
			{
				num += 8;
				u <<= 8;
			}
			if ((u & 4026531840U) == 0U)
			{
				num += 4;
				u <<= 4;
			}
			if ((u & 3221225472U) == 0U)
			{
				num += 2;
				u <<= 2;
			}
			if ((u & 2147483648U) == 0U)
			{
				num++;
				u <<= 1;
			}
			return num;
		}

		// Token: 0x06002A15 RID: 10773 RVA: 0x0014403C File Offset: 0x00142C3C
		public static bool IsInteger(double dbl, out int value)
		{
			if (!XPathConvert.IsSpecial(dbl))
			{
				int num = (int)dbl;
				double num2 = (double)num;
				if (dbl == num2)
				{
					value = num;
					return true;
				}
			}
			value = 0;
			return false;
		}

		// Token: 0x06002A16 RID: 10774 RVA: 0x00144064 File Offset: 0x00142C64
		private unsafe static string IntToString(int val)
		{
			char* ptr = stackalloc char[(UIntPtr)24];
			char* ptr2;
			ptr = (ptr2 = ptr + 12);
			uint num;
			uint num2;
			for (num = (uint)((val < 0) ? (-(uint)val) : val); num >= 10U; num = num2)
			{
				num2 = (uint)(1717986919UL * (ulong)num >> 32) >> 2;
				*(--ptr2) = (char)(num - num2 * 10U + 48U);
			}
			*(--ptr2) = (char)(num + 48U);
			if (val < 0)
			{
				*(--ptr2) = '-';
			}
			return new string(ptr2, 0, (int)((long)(ptr - ptr2)));
		}

		// Token: 0x06002A17 RID: 10775 RVA: 0x001440DC File Offset: 0x00142CDC
		public unsafe static string DoubleToString(double dbl)
		{
			int val;
			if (XPathConvert.IsInteger(dbl, out val))
			{
				return XPathConvert.IntToString(val);
			}
			if (!XPathConvert.IsSpecial(dbl))
			{
				XPathConvert.FloatingDecimal floatingDecimal = new XPathConvert.FloatingDecimal(dbl);
				int i = floatingDecimal.MantissaSize - floatingDecimal.Exponent;
				int num;
				if (i > 0)
				{
					num = ((floatingDecimal.Exponent > 0) ? floatingDecimal.Exponent : 0);
				}
				else
				{
					num = floatingDecimal.Exponent;
					i = 0;
				}
				int num2 = num + i + 4;
				char* ptr = stackalloc char[checked(unchecked((UIntPtr)num2) * 2)];
				char* ptr2 = ptr;
				if (floatingDecimal.Sign < 0)
				{
					*(ptr2++) = '-';
				}
				int num3 = floatingDecimal.MantissaSize;
				int num4 = 0;
				if (num != 0)
				{
					do
					{
						if (num3 != 0)
						{
							*(ptr2++) = (char)(floatingDecimal[num4++] | 48);
							num3--;
						}
						else
						{
							*(ptr2++) = '0';
						}
					}
					while (--num != 0);
				}
				else
				{
					*(ptr2++) = '0';
				}
				if (i != 0)
				{
					*(ptr2++) = '.';
					while (i > num3)
					{
						*(ptr2++) = '0';
						i--;
					}
					while (num3 != 0)
					{
						*(ptr2++) = (char)(floatingDecimal[num4++] | 48);
						num3--;
					}
				}
				return new string(ptr, 0, (int)((long)(ptr2 - ptr)));
			}
			if (double.IsNaN(dbl))
			{
				return "NaN";
			}
			if (dbl >= 0.0)
			{
				return "Infinity";
			}
			return "-Infinity";
		}

		// Token: 0x06002A18 RID: 10776 RVA: 0x0014422F File Offset: 0x00142E2F
		private static bool IsAsciiDigit(char ch)
		{
			return ch - '0' <= '\t';
		}

		// Token: 0x06002A19 RID: 10777 RVA: 0x0014423C File Offset: 0x00142E3C
		private static bool IsWhitespace(char ch)
		{
			return ch == ' ' || ch == '\t' || ch == '\n' || ch == '\r';
		}

		// Token: 0x06002A1A RID: 10778 RVA: 0x00144254 File Offset: 0x00142E54
		private unsafe static char* SkipWhitespace(char* pch)
		{
			while (XPathConvert.IsWhitespace(*pch))
			{
				pch++;
			}
			return pch;
		}

		// Token: 0x06002A1B RID: 10779 RVA: 0x00144268 File Offset: 0x00142E68
		public unsafe static double StringToDouble(string s)
		{
			char* ptr;
			if (s == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* pinnableReference = s.GetPinnableReference())
				{
					ptr = pinnableReference;
				}
			}
			char* ptr2 = ptr;
			int num = 0;
			char* ptr3 = ptr2;
			char* ptr4 = null;
			int num2 = 1;
			int num3 = 0;
			char c;
			for (;;)
			{
				c = *(ptr3++);
				if (XPathConvert.IsAsciiDigit(c))
				{
					goto IL_74;
				}
				if (c != '-')
				{
					if (c == '.')
					{
						break;
					}
					if (!XPathConvert.IsWhitespace(c) || num2 <= 0)
					{
						goto IL_6A;
					}
					ptr3 = XPathConvert.SkipWhitespace(ptr3);
				}
				else
				{
					if (num2 < 0)
					{
						goto IL_6A;
					}
					num2 = -1;
				}
			}
			if (XPathConvert.IsAsciiDigit(*ptr3))
			{
				goto IL_B8;
			}
			IL_6A:
			return double.NaN;
			IL_74:
			if (c == '0')
			{
				do
				{
					c = *(ptr3++);
				}
				while (c == '0');
				if (!XPathConvert.IsAsciiDigit(c))
				{
					goto IL_B2;
				}
			}
			ptr4 = ptr3 - 1;
			do
			{
				c = *(ptr3++);
			}
			while (XPathConvert.IsAsciiDigit(c));
			num = (int)((long)(ptr3 - ptr4)) - 1;
			IL_B2:
			if (c != '.')
			{
				goto IL_FE;
			}
			IL_B8:
			c = *(ptr3++);
			if (ptr4 == null)
			{
				while (c == '0')
				{
					num3--;
					c = *(ptr3++);
				}
				ptr4 = ptr3 - 1;
			}
			while (XPathConvert.IsAsciiDigit(c))
			{
				num3--;
				num++;
				c = *(ptr3++);
			}
			IL_FE:
			ptr3--;
			char* ptr5 = ptr2 + s.Length;
			if (ptr3 < ptr5 && XPathConvert.SkipWhitespace(ptr3) < ptr5)
			{
				return double.NaN;
			}
			if (num == 0)
			{
				return 0.0;
			}
			if (num3 == 0 && num <= 9)
			{
				int num4 = (int)(*ptr4 & '\u000f');
				while (--num != 0)
				{
					ptr4++;
					num4 = num4 * 10 + (int)(*ptr4 & '\u000f');
				}
				return (double)((num2 < 0) ? (-(double)num4) : num4);
			}
			if (num > 50)
			{
				ptr3 -= num - 50;
				num3 += num - 50;
				num = 50;
			}
			for (;;)
			{
				if (*(--ptr3) == '0')
				{
					num--;
					num3++;
				}
				else if (*ptr3 != '.')
				{
					break;
				}
			}
			ptr3++;
			XPathConvert.FloatingDecimal floatingDecimal = new XPathConvert.FloatingDecimal();
			floatingDecimal.Exponent = num3 + num;
			floatingDecimal.Sign = num2;
			floatingDecimal.MantissaSize = num;
			fixed (byte* ptr6 = &floatingDecimal.Mantissa[0])
			{
				byte* ptr7 = ptr6;
				byte* ptr8 = ptr7;
				while (ptr4 < ptr3)
				{
					if (*ptr4 != '.')
					{
						*ptr8 = (byte)(*ptr4 & '\u000f');
						ptr8++;
					}
					ptr4++;
				}
			}
			return (double)floatingDecimal;
		}

		// Token: 0x0400171F RID: 5919
		public static readonly double[] C10toN = new double[]
		{
			1.0,
			10.0,
			100.0,
			1000.0,
			10000.0,
			100000.0,
			1000000.0,
			10000000.0,
			100000000.0,
			1000000000.0,
			10000000000.0,
			100000000000.0,
			1000000000000.0,
			10000000000000.0,
			100000000000000.0,
			1000000000000000.0,
			10000000000000000.0,
			1E+17,
			1E+18,
			1E+19,
			1E+20,
			1E+21,
			1E+22
		};

		// Token: 0x020003FB RID: 1019
		private struct BigNumber
		{
			// Token: 0x17000C4F RID: 3151
			// (get) Token: 0x06002A1D RID: 10781 RVA: 0x001444A5 File Offset: 0x001430A5
			public uint Error
			{
				get
				{
					return this._error;
				}
			}

			// Token: 0x06002A1E RID: 10782 RVA: 0x001444AD File Offset: 0x001430AD
			public BigNumber(uint u0, uint u1, uint u2, int exp, uint error)
			{
				this._u0 = u0;
				this._u1 = u1;
				this._u2 = u2;
				this._exp = exp;
				this._error = error;
			}

			// Token: 0x06002A1F RID: 10783 RVA: 0x001444D4 File Offset: 0x001430D4
			public BigNumber(XPathConvert.FloatingDecimal dec)
			{
				int num = 0;
				int num2 = dec.Exponent;
				int mantissaSize = dec.MantissaSize;
				this._u2 = (uint)((uint)dec[num] << 28);
				this._u1 = 0U;
				this._u0 = 0U;
				this._exp = 4;
				this._error = 0U;
				num2--;
				this.Normalize();
				while (++num < mantissaSize)
				{
					uint num3 = this.MulTenAdd((uint)dec[num]);
					num2--;
					if (num3 != 0U)
					{
						this.Round(num3);
						if (num < mantissaSize - 1)
						{
							this._error += 1U;
							break;
						}
						break;
					}
				}
				if (num2 == 0)
				{
					return;
				}
				XPathConvert.BigNumber[] array;
				if (num2 < 0)
				{
					array = XPathConvert.BigNumber.s_tenPowersNeg;
					num2 = -num2;
				}
				else
				{
					array = XPathConvert.BigNumber.s_tenPowersPos;
				}
				int num4 = num2 & 31;
				if (num4 > 0)
				{
					this.Mul(ref array[num4 - 1]);
				}
				num4 = (num2 >> 5 & 15);
				if (num4 > 0)
				{
					this.Mul(ref array[num4 + 30]);
				}
			}

			// Token: 0x06002A20 RID: 10784 RVA: 0x001445B8 File Offset: 0x001431B8
			private unsafe uint MulTenAdd(uint digit)
			{
				this._exp += 3;
				uint* ptr = stackalloc uint[(UIntPtr)20];
				for (int i = 0; i < 5; i++)
				{
					ptr[i] = 0U;
				}
				if (digit != 0U)
				{
					int num = 3 - (this._exp >> 5);
					if (num < 0)
					{
						*ptr = 1U;
					}
					else
					{
						int num2 = this._exp & 31;
						if (num2 < 4)
						{
							ptr[num + 1] = digit >> num2;
							if (num2 > 0)
							{
								ptr[num] = digit << 32 - num2;
							}
						}
						else
						{
							ptr[num] = digit << 32 - num2;
						}
					}
				}
				ptr[1] += XPathConvert.AddU(ref *ptr, this._u0 << 30);
				ptr[2] += XPathConvert.AddU(ref this._u0, (this._u0 >> 2) + (this._u1 << 30));
				if (ptr[1] != 0U)
				{
					ptr[2] += XPathConvert.AddU(ref this._u0, ptr[1]);
				}
				ptr[3] += XPathConvert.AddU(ref this._u1, (this._u1 >> 2) + (this._u2 << 30));
				if (ptr[2] != 0U)
				{
					ptr[3] += XPathConvert.AddU(ref this._u1, ptr[2]);
				}
				ptr[4] = XPathConvert.AddU(ref this._u2, (this._u2 >> 2) + ptr[3]);
				if (ptr[4] != 0U)
				{
					*ptr = (*ptr >> 1 | (*ptr & 1U) | this._u0 << 31);
					this._u0 = (this._u0 >> 1 | this._u1 << 31);
					this._u1 = (this._u1 >> 1 | this._u2 << 31);
					this._u2 = (this._u2 >> 1 | 2147483648U);
					this._exp++;
				}
				return *ptr;
			}

			// Token: 0x06002A21 RID: 10785 RVA: 0x00144784 File Offset: 0x00143384
			private void Round(uint uExtra)
			{
				if ((uExtra & 2147483648U) == 0U || ((uExtra & 2147483647U) == 0U && (this._u0 & 1U) == 0U))
				{
					if (uExtra != 0U)
					{
						this._error += 1U;
					}
					return;
				}
				this._error += 1U;
				if (XPathConvert.AddU(ref this._u0, 1U) != 0U && XPathConvert.AddU(ref this._u1, 1U) != 0U && XPathConvert.AddU(ref this._u2, 1U) != 0U)
				{
					this._u2 = 2147483648U;
					this._exp++;
				}
			}

			// Token: 0x17000C50 RID: 3152
			// (get) Token: 0x06002A22 RID: 10786 RVA: 0x00144810 File Offset: 0x00143410
			private bool IsZero
			{
				get
				{
					return this._u2 == 0U && this._u1 == 0U && this._u0 == 0U;
				}
			}

			// Token: 0x06002A23 RID: 10787 RVA: 0x00144830 File Offset: 0x00143430
			private void Normalize()
			{
				if (this._u2 == 0U)
				{
					if (this._u1 == 0U)
					{
						if (this._u0 == 0U)
						{
							this._exp = 0;
							return;
						}
						this._u2 = this._u0;
						this._u0 = 0U;
						this._exp -= 64;
					}
					else
					{
						this._u2 = this._u1;
						this._u1 = this._u0;
						this._u0 = 0U;
						this._exp -= 32;
					}
				}
				int num;
				if ((num = XPathConvert.CbitZeroLeft(this._u2)) != 0)
				{
					int num2 = 32 - num;
					this._u2 = (this._u2 << num | this._u1 >> num2);
					this._u1 = (this._u1 << num | this._u0 >> num2);
					this._u0 <<= num;
					this._exp -= num;
				}
			}

			// Token: 0x06002A24 RID: 10788 RVA: 0x0014491C File Offset: 0x0014351C
			private void Mul(ref XPathConvert.BigNumber numOp)
			{
				uint num = 0U;
				uint num2 = 0U;
				uint num3 = 0U;
				uint num4 = 0U;
				uint num5 = 0U;
				uint num6 = 0U;
				uint u;
				uint num8;
				uint num7;
				uint num9;
				if ((u = this._u0) != 0U)
				{
					num7 = XPathConvert.MulU(u, numOp._u0, out num8);
					num = num7;
					num2 = num8;
					num7 = XPathConvert.MulU(u, numOp._u1, out num8);
					num9 = XPathConvert.AddU(ref num2, num7);
					XPathConvert.AddU(ref num3, num8 + num9);
					num7 = XPathConvert.MulU(u, numOp._u2, out num8);
					num9 = XPathConvert.AddU(ref num3, num7);
					XPathConvert.AddU(ref num4, num8 + num9);
				}
				if ((u = this._u1) != 0U)
				{
					num7 = XPathConvert.MulU(u, numOp._u0, out num8);
					num9 = XPathConvert.AddU(ref num2, num7);
					num9 = XPathConvert.AddU(ref num3, num8 + num9);
					if (num9 != 0U && XPathConvert.AddU(ref num4, 1U) != 0U)
					{
						XPathConvert.AddU(ref num5, 1U);
					}
					num7 = XPathConvert.MulU(u, numOp._u1, out num8);
					num9 = XPathConvert.AddU(ref num3, num7);
					num9 = XPathConvert.AddU(ref num4, num8 + num9);
					if (num9 != 0U)
					{
						XPathConvert.AddU(ref num5, 1U);
					}
					num7 = XPathConvert.MulU(u, numOp._u2, out num8);
					num9 = XPathConvert.AddU(ref num4, num7);
					XPathConvert.AddU(ref num5, num8 + num9);
				}
				u = this._u2;
				num7 = XPathConvert.MulU(u, numOp._u0, out num8);
				num9 = XPathConvert.AddU(ref num3, num7);
				num9 = XPathConvert.AddU(ref num4, num8 + num9);
				if (num9 != 0U && XPathConvert.AddU(ref num5, 1U) != 0U)
				{
					XPathConvert.AddU(ref num6, 1U);
				}
				num7 = XPathConvert.MulU(u, numOp._u1, out num8);
				num9 = XPathConvert.AddU(ref num4, num7);
				num9 = XPathConvert.AddU(ref num5, num8 + num9);
				if (num9 != 0U)
				{
					XPathConvert.AddU(ref num6, 1U);
				}
				num7 = XPathConvert.MulU(u, numOp._u2, out num8);
				num9 = XPathConvert.AddU(ref num5, num7);
				XPathConvert.AddU(ref num6, num8 + num9);
				this._exp += numOp._exp;
				this._error += numOp._error;
				if ((num6 & 2147483648U) == 0U)
				{
					if ((num3 & 1073741824U) != 0U && ((num3 & 3221225471U) != 0U || num2 != 0U || num != 0U) && XPathConvert.AddU(ref num3, 1073741824U) != 0U && XPathConvert.AddU(ref num4, 1U) != 0U && XPathConvert.AddU(ref num5, 1U) != 0U)
					{
						XPathConvert.AddU(ref num6, 1U);
						if ((num6 & 2147483648U) != 0U)
						{
							goto IL_314;
						}
					}
					this._u2 = (num6 << 1 | num5 >> 31);
					this._u1 = (num5 << 1 | num4 >> 31);
					this._u0 = (num4 << 1 | num3 >> 31);
					this._exp--;
					this._error <<= 1;
					if ((num3 & 2147483647U) != 0U || num2 != 0U || num != 0U)
					{
						this._error += 1U;
					}
					return;
				}
				if ((num3 & 2147483648U) != 0U && ((num4 & 1U) != 0U || (num3 & 2147483647U) != 0U || num2 != 0U || num != 0U) && XPathConvert.AddU(ref num4, 1U) != 0U && XPathConvert.AddU(ref num5, 1U) != 0U && XPathConvert.AddU(ref num6, 1U) != 0U)
				{
					num6 = 2147483648U;
					this._exp++;
				}
				IL_314:
				this._u2 = num6;
				this._u1 = num5;
				this._u0 = num4;
				if (num3 != 0U || num2 != 0U || num != 0U)
				{
					this._error += 1U;
				}
			}

			// Token: 0x06002A25 RID: 10789 RVA: 0x00144C6C File Offset: 0x0014386C
			public static explicit operator double(XPathConvert.BigNumber bn)
			{
				int num = bn._exp + 1022;
				if (num >= 2047)
				{
					return double.PositiveInfinity;
				}
				uint num2;
				uint num3;
				uint num4;
				if (num > 0)
				{
					num2 = (uint)(num << 20 | (int)((bn._u2 & 2147483647U) >> 11));
					num3 = (bn._u2 << 21 | bn._u1 >> 11);
					num4 = (bn._u1 << 21 | XPathConvert.NotZero(bn._u0));
				}
				else if (num > -20)
				{
					int num5 = 12 - num;
					num2 = bn._u2 >> num5;
					num3 = (bn._u2 << 32 - num5 | bn._u1 >> num5);
					num4 = (bn._u1 << 32 - num5 | XPathConvert.NotZero(bn._u0));
				}
				else if (num == -20)
				{
					num2 = 0U;
					num3 = bn._u2;
					num4 = (bn._u1 | ((bn._u0 != 0U) ? 1U : 0U));
				}
				else if (num > -52)
				{
					int num6 = -num - 20;
					num2 = 0U;
					num3 = bn._u2 >> num6;
					num4 = (bn._u2 << 32 - num6 | XPathConvert.NotZero(bn._u1) | XPathConvert.NotZero(bn._u0));
				}
				else
				{
					if (num != -52)
					{
						return 0.0;
					}
					num2 = 0U;
					num3 = 0U;
					num4 = (bn._u2 | XPathConvert.NotZero(bn._u1) | XPathConvert.NotZero(bn._u0));
				}
				if ((num4 & 2147483648U) != 0U && ((num4 & 2147483647U) != 0U || (num3 & 1U) != 0U) && XPathConvert.AddU(ref num3, 1U) != 0U)
				{
					XPathConvert.AddU(ref num2, 1U);
				}
				return BitConverter.Int64BitsToDouble((long)((ulong)num2 << 32 | (ulong)num3));
			}

			// Token: 0x06002A26 RID: 10790 RVA: 0x00144E0C File Offset: 0x00143A0C
			private uint UMod1()
			{
				if (this._exp <= 0)
				{
					return 0U;
				}
				uint result = this._u2 >> 32 - this._exp;
				this._u2 &= 2147483647U >> this._exp - 1;
				this.Normalize();
				return result;
			}

			// Token: 0x06002A27 RID: 10791 RVA: 0x00144E60 File Offset: 0x00143A60
			public void MakeUpperBound()
			{
				uint num = this._error + 1U >> 1;
				if (num != 0U && XPathConvert.AddU(ref this._u0, num) != 0U && XPathConvert.AddU(ref this._u1, 1U) != 0U && XPathConvert.AddU(ref this._u2, 1U) != 0U)
				{
					this._u2 = 2147483648U;
					this._u0 = (this._u0 >> 1) + (this._u0 & 1U);
					this._exp++;
				}
				this._error = 0U;
			}

			// Token: 0x06002A28 RID: 10792 RVA: 0x00144EDC File Offset: 0x00143ADC
			public void MakeLowerBound()
			{
				uint num = this._error + 1U >> 1;
				if (num != 0U && XPathConvert.AddU(ref this._u0, -num) == 0U && XPathConvert.AddU(ref this._u1, 4294967295U) == 0U)
				{
					XPathConvert.AddU(ref this._u2, uint.MaxValue);
					if ((2147483648U & this._u2) == 0U)
					{
						this.Normalize();
					}
				}
				this._error = 0U;
			}

			// Token: 0x06002A29 RID: 10793 RVA: 0x00144F3C File Offset: 0x00143B3C
			public static bool DblToRgbFast(double dbl, byte[] mantissa, out int exponent, out int mantissaSize)
			{
				int num = 0;
				uint num2 = XPathConvert.DblHi(dbl);
				uint num3 = XPathConvert.DblLo(dbl);
				int num4 = (int)(num2 >> 20 & 2047U);
				int num7;
				XPathConvert.BigNumber bigNumber2;
				XPathConvert.BigNumber bigNumber3;
				if (num4 > 0)
				{
					if (num4 >= 1023 && num4 <= 1075 && dbl == Math.Floor(dbl))
					{
						double num5 = dbl;
						int num6 = 0;
						if (num5 >= XPathConvert.C10toN[num6 + 8])
						{
							num6 += 8;
						}
						if (num5 >= XPathConvert.C10toN[num6 + 4])
						{
							num6 += 4;
						}
						if (num5 >= XPathConvert.C10toN[num6 + 2])
						{
							num6 += 2;
						}
						if (num5 >= XPathConvert.C10toN[num6 + 1])
						{
							num6++;
						}
						exponent = num6 + 1;
						num7 = 0;
						while (0.0 != num5)
						{
							byte b = (byte)(num5 / XPathConvert.C10toN[num6]);
							num5 -= (double)b * XPathConvert.C10toN[num6];
							mantissa[num7++] = b;
							num6--;
						}
						mantissaSize = num7;
						return true;
					}
					XPathConvert.BigNumber bigNumber;
					bigNumber._u2 = (2147483648U | (num2 & 16777215U) << 11 | num3 >> 21);
					bigNumber._u1 = num3 << 11;
					bigNumber._u0 = 0U;
					bigNumber._exp = num4 - 1022;
					bigNumber._error = 0U;
					bigNumber2 = bigNumber;
					bigNumber2._u1 |= 1024U;
					bigNumber3 = bigNumber;
					uint u;
					if (2147483648U == bigNumber3._u2 && bigNumber3._u1 == 0U)
					{
						u = 4294966784U;
					}
					else
					{
						u = 4294966272U;
					}
					if (XPathConvert.AddU(ref bigNumber3._u1, u) == 0U)
					{
						XPathConvert.AddU(ref bigNumber3._u2, uint.MaxValue);
						if ((2147483648U & bigNumber3._u2) == 0U)
						{
							bigNumber3.Normalize();
						}
					}
				}
				else
				{
					XPathConvert.BigNumber bigNumber;
					bigNumber._u2 = (num2 & 1048575U);
					bigNumber._u1 = num3;
					bigNumber._u0 = 0U;
					bigNumber._exp = -1010;
					bigNumber._error = 0U;
					bigNumber2 = bigNumber;
					bigNumber2._u0 = 2147483648U;
					bigNumber3 = bigNumber2;
					if (XPathConvert.AddU(ref bigNumber3._u1, 4294967295U) == 0U)
					{
						XPathConvert.AddU(ref bigNumber3._u2, uint.MaxValue);
					}
					bigNumber.Normalize();
					bigNumber2.Normalize();
					bigNumber3.Normalize();
				}
				if (bigNumber2._exp >= 32)
				{
					int num6 = (bigNumber2._exp - 25) * 15 / -XPathConvert.BigNumber.s_tenPowersNeg[45]._exp;
					if (num6 > 0)
					{
						XPathConvert.BigNumber bigNumber4 = XPathConvert.BigNumber.s_tenPowersNeg[30 + num6];
						bigNumber2.Mul(ref bigNumber4);
						bigNumber3.Mul(ref bigNumber4);
						num += num6 * 32;
					}
					if (bigNumber2._exp >= 32)
					{
						num6 = (bigNumber2._exp - 25) * 32 / -XPathConvert.BigNumber.s_tenPowersNeg[31]._exp;
						XPathConvert.BigNumber bigNumber4 = XPathConvert.BigNumber.s_tenPowersNeg[num6 - 1];
						bigNumber2.Mul(ref bigNumber4);
						bigNumber3.Mul(ref bigNumber4);
						num += num6;
					}
				}
				else if (bigNumber2._exp < 1)
				{
					int num6 = (25 - bigNumber2._exp) * 15 / XPathConvert.BigNumber.s_tenPowersPos[45]._exp;
					if (num6 > 0)
					{
						XPathConvert.BigNumber bigNumber4 = XPathConvert.BigNumber.s_tenPowersPos[30 + num6];
						bigNumber2.Mul(ref bigNumber4);
						bigNumber3.Mul(ref bigNumber4);
						num -= num6 * 32;
					}
					if (bigNumber2._exp < 1)
					{
						num6 = (25 - bigNumber2._exp) * 32 / XPathConvert.BigNumber.s_tenPowersPos[31]._exp;
						XPathConvert.BigNumber bigNumber4 = XPathConvert.BigNumber.s_tenPowersPos[num6 - 1];
						bigNumber2.Mul(ref bigNumber4);
						bigNumber3.Mul(ref bigNumber4);
						num -= num6;
					}
				}
				XPathConvert.BigNumber bigNumber5 = bigNumber2;
				bigNumber2.MakeUpperBound();
				bigNumber5.MakeLowerBound();
				uint num8 = bigNumber2.UMod1();
				uint num9 = bigNumber5.UMod1();
				XPathConvert.BigNumber bigNumber6 = bigNumber3;
				bigNumber6.MakeUpperBound();
				bigNumber3.MakeLowerBound();
				uint num10 = bigNumber6.UMod1();
				uint num11 = bigNumber3.UMod1();
				uint num12 = 1U;
				if (num8 >= 100000000U)
				{
					num12 = 100000000U;
					num += 8;
				}
				else
				{
					if (num8 >= 10000U)
					{
						num12 = 10000U;
						num += 4;
					}
					if (num8 >= 100U * num12)
					{
						num12 *= 100U;
						num += 2;
					}
				}
				if (num8 >= 10U * num12)
				{
					num12 *= 10U;
					num++;
				}
				num++;
				num7 = 0;
				for (;;)
				{
					byte b = (byte)(num8 / num12);
					num8 %= num12;
					byte b2 = (byte)(num11 / num12);
					num11 %= num12;
					if (b != b2)
					{
						break;
					}
					mantissa[num7++] = b;
					if (1U == num12)
					{
						num12 = 10000000U;
						bigNumber2.Mul(ref XPathConvert.BigNumber.s_tenPowersPos[7]);
						bigNumber2.MakeUpperBound();
						num8 = bigNumber2.UMod1();
						if (num8 >= 100000000U)
						{
							goto IL_5AB;
						}
						bigNumber5.Mul(ref XPathConvert.BigNumber.s_tenPowersPos[7]);
						bigNumber5.MakeLowerBound();
						num9 = bigNumber5.UMod1();
						bigNumber6.Mul(ref XPathConvert.BigNumber.s_tenPowersPos[7]);
						bigNumber6.MakeUpperBound();
						num10 = bigNumber6.UMod1();
						bigNumber3.Mul(ref XPathConvert.BigNumber.s_tenPowersPos[7]);
						bigNumber3.MakeLowerBound();
						num11 = bigNumber3.UMod1();
					}
					else
					{
						num12 /= 10U;
					}
				}
				byte b3 = (byte)(num10 / num12 % 10U);
				num10 %= num12;
				byte b4 = (byte)(num9 / num12 % 10U);
				num9 %= num12;
				if (b3 < b4)
				{
					if (b3 != 0 || num10 != 0U || !bigNumber6.IsZero || (num3 & 1U) != 0U)
					{
						if (b4 - b3 > 1)
						{
							mantissa[num7++] = (b4 + b3 + 1) / 2;
						}
						else
						{
							if (num9 == 0U && bigNumber5.IsZero && (num3 & 1U) != 0U)
							{
								goto IL_5AB;
							}
							mantissa[num7++] = b4;
						}
					}
					exponent = num;
					mantissaSize = num7;
					return true;
				}
				IL_5AB:
				exponent = (mantissaSize = 0);
				return false;
			}

			// Token: 0x06002A2A RID: 10794 RVA: 0x00145500 File Offset: 0x00144100
			public static void DblToRgbPrecise(double dbl, byte[] mantissa, out int exponent, out int mantissaSize)
			{
				XPathConvert.BigInteger bigInteger = new XPathConvert.BigInteger();
				XPathConvert.BigInteger bigInteger2 = new XPathConvert.BigInteger();
				XPathConvert.BigInteger bigInteger3 = new XPathConvert.BigInteger();
				XPathConvert.BigInteger bigInteger4 = new XPathConvert.BigInteger();
				XPathConvert.BigInteger bigInteger5 = new XPathConvert.BigInteger();
				uint num = XPathConvert.DblHi(dbl);
				uint num2 = XPathConvert.DblLo(dbl);
				bigInteger2.InitFromDigits(1U, 0U, 1);
				bigInteger3.InitFromDigits(1U, 0U, 1);
				int num3 = (int)(((num & 2146435072U) >> 20) - 1075U);
				uint num4 = num & 1048575U;
				uint num5 = num2;
				int num6 = 2;
				bool flag = false;
				double num7;
				int num8;
				if (num3 == -1075)
				{
					if (num4 == 0U)
					{
						num6 = 1;
					}
					num7 = BitConverter.Int64BitsToDouble(5760103923406864384L);
					num7 *= dbl;
					num8 = (int)(((XPathConvert.DblHi(num7) & 2146435072U) >> 20) - 1279U);
					num = XPathConvert.DblHi(num7);
					num &= 1048575U;
					num |= 1072693248U;
					num7 = BitConverter.Int64BitsToDouble((long)((ulong)num << 32 | (ulong)XPathConvert.DblLo(num7)));
					num3++;
				}
				else
				{
					num &= 1048575U;
					num |= 1072693248U;
					num7 = BitConverter.Int64BitsToDouble((long)((ulong)num << 32 | (ulong)num2));
					num8 = num3 + 52;
					if (num5 == 0U && num4 == 0U && num3 > -1074)
					{
						num4 = 2097152U;
						num3--;
						flag = true;
					}
					else
					{
						num4 |= 1048576U;
					}
				}
				num7 = (num7 - 1.5) * 0.289529654602168 + 0.1760912590558 + (double)num8 * 0.301029995663981;
				int num9 = (int)num7;
				if (num7 < 0.0 && num7 != (double)num9)
				{
					num9--;
				}
				int num10;
				int num11;
				if (num3 >= 0)
				{
					num10 = num3;
					num11 = 0;
				}
				else
				{
					num10 = 0;
					num11 = -num3;
				}
				int num12;
				int num13;
				if (num9 >= 0)
				{
					num12 = 0;
					num13 = num9;
					num11 += num9;
				}
				else
				{
					num10 -= num9;
					num12 = -num9;
					num13 = 0;
				}
				if (num10 > 0 && num11 > 0)
				{
					num8 = ((num10 < num11) ? num10 : num11);
					num10 -= num8;
					num11 -= num8;
				}
				num10++;
				num11++;
				if (num12 > 0)
				{
					bigInteger3.MulPow5(num12);
					bigInteger.InitFromBigint(bigInteger3);
					if (1 == num6)
					{
						bigInteger.MulAdd(num5, 0U);
					}
					else
					{
						bigInteger.MulAdd(num4, 0U);
						bigInteger.ShiftLeft(32);
						if (num5 != 0U)
						{
							bigInteger5.InitFromBigint(bigInteger3);
							bigInteger5.MulAdd(num5, 0U);
							bigInteger.Add(bigInteger5);
						}
					}
				}
				else
				{
					bigInteger.InitFromDigits(num5, num4, num6);
					if (num13 > 0)
					{
						bigInteger2.MulPow5(num13);
					}
				}
				num8 = XPathConvert.CbitZeroLeft(bigInteger2[bigInteger2.Length - 1]);
				num8 = (num8 + 28 - num11 & 31);
				num10 += num8;
				num11 += num8;
				bigInteger.ShiftLeft(num10);
				if (num10 > 1)
				{
					bigInteger3.ShiftLeft(num10 - 1);
				}
				bigInteger2.ShiftLeft(num11);
				XPathConvert.BigInteger bigInteger6;
				if (flag)
				{
					bigInteger6 = bigInteger4;
					bigInteger6.InitFromBigint(bigInteger3);
					bigInteger3.ShiftLeft(1);
				}
				else
				{
					bigInteger6 = bigInteger3;
				}
				int i = 0;
				byte b;
				int num14;
				for (;;)
				{
					b = (byte)bigInteger.DivRem(bigInteger2);
					if (i == 0 && b == 0)
					{
						num9--;
					}
					else
					{
						num8 = bigInteger.CompareTo(bigInteger6);
						if (bigInteger2.CompareTo(bigInteger3) < 0)
						{
							num14 = 1;
						}
						else
						{
							bigInteger5.InitFromBigint(bigInteger2);
							bigInteger5.Subtract(bigInteger3);
							num14 = bigInteger.CompareTo(bigInteger5);
						}
						if (num14 == 0 && (num2 & 1U) == 0U)
						{
							goto Block_23;
						}
						if (num8 < 0 || (num8 == 0 && (num2 & 1U) == 0U))
						{
							goto IL_35E;
						}
						if (num14 > 0)
						{
							goto Block_31;
						}
						mantissa[i++] = b;
					}
					bigInteger.MulAdd(10U, 0U);
					bigInteger3.MulAdd(10U, 0U);
					if (bigInteger6 != bigInteger3)
					{
						bigInteger6.MulAdd(10U, 0U);
					}
				}
				IL_412:
				while (i > 0)
				{
					if (mantissa[--i] != 9)
					{
						int num15 = i++;
						mantissa[num15] += 1;
						goto IL_427;
					}
				}
				num9++;
				mantissa[i++] = 1;
				goto IL_427;
				Block_23:
				if (b != 9)
				{
					if (num8 > 0)
					{
						b += 1;
					}
					mantissa[i++] = b;
					goto IL_427;
				}
				goto IL_412;
				IL_35E:
				if (num14 > 0)
				{
					bigInteger.ShiftLeft(1);
					num14 = bigInteger.CompareTo(bigInteger2);
					if (num14 > 0 || (num14 == 0 && (b & 1) != 0))
					{
						byte b2 = b;
						b = b2 + 1;
						if (b2 == 9)
						{
							goto IL_412;
						}
					}
				}
				mantissa[i++] = b;
				goto IL_427;
				Block_31:
				if (b == 9)
				{
					goto IL_412;
				}
				mantissa[i++] = b + 1;
				IL_427:
				exponent = num9 + 1;
				mantissaSize = i;
			}

			// Token: 0x04001720 RID: 5920
			private uint _u0;

			// Token: 0x04001721 RID: 5921
			private uint _u1;

			// Token: 0x04001722 RID: 5922
			private uint _u2;

			// Token: 0x04001723 RID: 5923
			private int _exp;

			// Token: 0x04001724 RID: 5924
			private uint _error;

			// Token: 0x04001725 RID: 5925
			private static readonly XPathConvert.BigNumber[] s_tenPowersPos = new XPathConvert.BigNumber[]
			{
				new XPathConvert.BigNumber(0U, 0U, 2684354560U, 4, 0U),
				new XPathConvert.BigNumber(0U, 0U, 3355443200U, 7, 0U),
				new XPathConvert.BigNumber(0U, 0U, 4194304000U, 10, 0U),
				new XPathConvert.BigNumber(0U, 0U, 2621440000U, 14, 0U),
				new XPathConvert.BigNumber(0U, 0U, 3276800000U, 17, 0U),
				new XPathConvert.BigNumber(0U, 0U, 4096000000U, 20, 0U),
				new XPathConvert.BigNumber(0U, 0U, 2560000000U, 24, 0U),
				new XPathConvert.BigNumber(0U, 0U, 3200000000U, 27, 0U),
				new XPathConvert.BigNumber(0U, 0U, 4000000000U, 30, 0U),
				new XPathConvert.BigNumber(0U, 0U, 2500000000U, 34, 0U),
				new XPathConvert.BigNumber(0U, 0U, 3125000000U, 37, 0U),
				new XPathConvert.BigNumber(0U, 0U, 3906250000U, 40, 0U),
				new XPathConvert.BigNumber(0U, 0U, 2441406250U, 44, 0U),
				new XPathConvert.BigNumber(0U, 2147483648U, 3051757812U, 47, 0U),
				new XPathConvert.BigNumber(0U, 2684354560U, 3814697265U, 50, 0U),
				new XPathConvert.BigNumber(0U, 67108864U, 2384185791U, 54, 0U),
				new XPathConvert.BigNumber(0U, 3305111552U, 2980232238U, 57, 0U),
				new XPathConvert.BigNumber(0U, 1983905792U, 3725290298U, 60, 0U),
				new XPathConvert.BigNumber(0U, 2313682944U, 2328306436U, 64, 0U),
				new XPathConvert.BigNumber(0U, 2892103680U, 2910383045U, 67, 0U),
				new XPathConvert.BigNumber(0U, 393904128U, 3637978807U, 70, 0U),
				new XPathConvert.BigNumber(0U, 1856802816U, 2273736754U, 74, 0U),
				new XPathConvert.BigNumber(0U, 173519872U, 2842170943U, 77, 0U),
				new XPathConvert.BigNumber(0U, 3438125312U, 3552713678U, 80, 0U),
				new XPathConvert.BigNumber(0U, 1075086496U, 2220446049U, 84, 0U),
				new XPathConvert.BigNumber(0U, 2417599944U, 2775557561U, 87, 0U),
				new XPathConvert.BigNumber(0U, 4095741754U, 3469446951U, 90, 0U),
				new XPathConvert.BigNumber(1073741824U, 4170451332U, 2168404344U, 94, 0U),
				new XPathConvert.BigNumber(1342177280U, 918096869U, 2710505431U, 97, 0U),
				new XPathConvert.BigNumber(2751463424U, 73879262U, 3388131789U, 100, 0U),
				new XPathConvert.BigNumber(1291845632U, 1166090902U, 4235164736U, 103, 0U),
				new XPathConvert.BigNumber(4028628992U, 728806813U, 2646977960U, 107, 0U),
				new XPathConvert.BigNumber(1019177842U, 4291798741U, 3262652233U, 213, 1U),
				new XPathConvert.BigNumber(3318737231U, 3315274914U, 4021529366U, 319, 1U),
				new XPathConvert.BigNumber(3329176428U, 2162789599U, 2478458825U, 426, 1U),
				new XPathConvert.BigNumber(1467717739U, 2145785770U, 3054936363U, 532, 1U),
				new XPathConvert.BigNumber(2243682900U, 958879082U, 3765499789U, 638, 1U),
				new XPathConvert.BigNumber(2193451889U, 3812411695U, 2320668415U, 745, 1U),
				new XPathConvert.BigNumber(3720056860U, 2650398349U, 2860444667U, 851, 1U),
				new XPathConvert.BigNumber(1937977068U, 1550462860U, 3525770265U, 957, 1U),
				new XPathConvert.BigNumber(3869316483U, 4073513845U, 2172923689U, 1064, 1U),
				new XPathConvert.BigNumber(1589582007U, 3683650258U, 2678335232U, 1170, 1U),
				new XPathConvert.BigNumber(271056885U, 2935532055U, 3301303056U, 1276, 1U),
				new XPathConvert.BigNumber(3051704177U, 3920665688U, 4069170183U, 1382, 1U),
				new XPathConvert.BigNumber(2817170568U, 3958895571U, 2507819745U, 1489, 1U),
				new XPathConvert.BigNumber(2113145460U, 127246946U, 3091126492U, 1595, 1U)
			};

			// Token: 0x04001726 RID: 5926
			private static readonly XPathConvert.BigNumber[] s_tenPowersNeg = new XPathConvert.BigNumber[]
			{
				new XPathConvert.BigNumber(3435973837U, 3435973836U, 3435973836U, -3, 1U),
				new XPathConvert.BigNumber(1030792151U, 1889785610U, 2748779069U, -6, 1U),
				new XPathConvert.BigNumber(1683627180U, 2370821947U, 2199023255U, -9, 1U),
				new XPathConvert.BigNumber(3552796947U, 3793315115U, 3518437208U, -13, 1U),
				new XPathConvert.BigNumber(265257180U, 457671715U, 2814749767U, -16, 1U),
				new XPathConvert.BigNumber(2789186122U, 2943117749U, 2251799813U, -19, 1U),
				new XPathConvert.BigNumber(1026723958U, 3849994940U, 3602879701U, -23, 1U),
				new XPathConvert.BigNumber(4257353003U, 2221002492U, 2882303761U, -26, 1U),
				new XPathConvert.BigNumber(828902025U, 917808535U, 2305843009U, -29, 1U),
				new XPathConvert.BigNumber(3044230158U, 3186480574U, 3689348814U, -33, 1U),
				new XPathConvert.BigNumber(4153371045U, 3408177918U, 2951479051U, -36, 1U),
				new XPathConvert.BigNumber(4181690295U, 1867548875U, 2361183241U, -39, 1U),
				new XPathConvert.BigNumber(677750258U, 1270091283U, 3777893186U, -43, 1U),
				new XPathConvert.BigNumber(1401193666U, 157079567U, 3022314549U, -46, 1U),
				new XPathConvert.BigNumber(261961473U, 984657113U, 2417851639U, -49, 1U),
				new XPathConvert.BigNumber(1278131816U, 3293438299U, 3868562622U, -53, 1U),
				new XPathConvert.BigNumber(163511994U, 916763721U, 3094850098U, -56, 1U),
				new XPathConvert.BigNumber(989803054U, 2451397895U, 2475880078U, -59, 1U),
				new XPathConvert.BigNumber(724691428U, 3063243173U, 3961408125U, -63, 1U),
				new XPathConvert.BigNumber(2297740061U, 2450594538U, 3169126500U, -66, 1U),
				new XPathConvert.BigNumber(3556178967U, 1960475630U, 2535301200U, -69, 1U),
				new XPathConvert.BigNumber(1394919051U, 3136761009U, 4056481920U, -73, 1U),
				new XPathConvert.BigNumber(1974928700U, 2509408807U, 3245185536U, -76, 1U),
				new XPathConvert.BigNumber(3297929878U, 1148533586U, 2596148429U, -79, 1U),
				new XPathConvert.BigNumber(981720510U, 3555640657U, 4153837486U, -83, 1U),
				new XPathConvert.BigNumber(2503363326U, 1985519066U, 3323069989U, -86, 1U),
				new XPathConvert.BigNumber(2002690661U, 2447408712U, 2658455991U, -89, 1U),
				new XPathConvert.BigNumber(2345311598U, 2197867021U, 4253529586U, -93, 1U),
				new XPathConvert.BigNumber(158262360U, 899300158U, 3402823669U, -96, 1U),
				new XPathConvert.BigNumber(2703590266U, 1578433585U, 2722258935U, -99, 1U),
				new XPathConvert.BigNumber(2162872213U, 1262746868U, 2177807148U, -102, 1U),
				new XPathConvert.BigNumber(1742608622U, 1161401530U, 3484491437U, -106, 1U),
				new XPathConvert.BigNumber(1059297495U, 2772036005U, 2826955303U, -212, 1U),
				new XPathConvert.BigNumber(299617026U, 4252324763U, 2293498615U, -318, 1U),
				new XPathConvert.BigNumber(2893853687U, 1690100896U, 3721414268U, -425, 1U),
				new XPathConvert.BigNumber(1508712807U, 3681788051U, 3019169939U, -531, 1U),
				new XPathConvert.BigNumber(2070087331U, 1411632134U, 2449441655U, -637, 1U),
				new XPathConvert.BigNumber(2767765334U, 1244745405U, 3974446316U, -744, 1U),
				new XPathConvert.BigNumber(4203811158U, 1668946233U, 3224453925U, -850, 1U),
				new XPathConvert.BigNumber(1323526137U, 2204812663U, 2615987810U, -956, 1U),
				new XPathConvert.BigNumber(2300620953U, 1199716560U, 4244682903U, -1063, 1U),
				new XPathConvert.BigNumber(9598332U, 1190350717U, 3443695891U, -1169, 1U),
				new XPathConvert.BigNumber(2296094720U, 2971338839U, 2793858024U, -1275, 1U),
				new XPathConvert.BigNumber(441364487U, 1073506470U, 2266646913U, -1381, 1U),
				new XPathConvert.BigNumber(2227594191U, 3053929028U, 3677844889U, -1488, 1U),
				new XPathConvert.BigNumber(1642812130U, 2030073654U, 2983822260U, -1594, 1U)
			};
		}

		// Token: 0x020003FC RID: 1020
		private class BigInteger : IComparable
		{
			// Token: 0x06002A2C RID: 10796 RVA: 0x00146429 File Offset: 0x00145029
			public BigInteger()
			{
				this._capacity = 30;
				this._length = 0;
				this._digits = new uint[30];
			}

			// Token: 0x17000C51 RID: 3153
			// (get) Token: 0x06002A2D RID: 10797 RVA: 0x0014644D File Offset: 0x0014504D
			public int Length
			{
				get
				{
					return this._length;
				}
			}

			// Token: 0x17000C52 RID: 3154
			public uint this[int idx]
			{
				get
				{
					return this._digits[idx];
				}
			}

			// Token: 0x06002A2F RID: 10799 RVA: 0x00146460 File Offset: 0x00145060
			private void Ensure(int cu)
			{
				if (cu <= this._capacity)
				{
					return;
				}
				cu += cu;
				uint[] array = new uint[cu];
				this._digits.CopyTo(array, 0);
				this._digits = array;
				this._capacity = cu;
			}

			// Token: 0x06002A30 RID: 10800 RVA: 0x001464A0 File Offset: 0x001450A0
			public void InitFromRgu(uint[] rgu, int cu)
			{
				this.Ensure(cu);
				this._length = cu;
				for (int i = 0; i < cu; i++)
				{
					this._digits[i] = rgu[i];
				}
			}

			// Token: 0x06002A31 RID: 10801 RVA: 0x001464D2 File Offset: 0x001450D2
			public void InitFromDigits(uint u0, uint u1, int cu)
			{
				this._length = cu;
				this._digits[0] = u0;
				this._digits[1] = u1;
			}

			// Token: 0x06002A32 RID: 10802 RVA: 0x001464ED File Offset: 0x001450ED
			public void InitFromBigint(XPathConvert.BigInteger biSrc)
			{
				this.InitFromRgu(biSrc._digits, biSrc._length);
			}

			// Token: 0x06002A33 RID: 10803 RVA: 0x00146504 File Offset: 0x00145104
			public void InitFromFloatingDecimal(XPathConvert.FloatingDecimal dec)
			{
				int cu = (dec.MantissaSize + 8) / 9;
				int mantissaSize = dec.MantissaSize;
				this.Ensure(cu);
				this._length = 0;
				uint num = 0U;
				uint num2 = 1U;
				for (int i = 0; i < mantissaSize; i++)
				{
					if (1000000000U == num2)
					{
						this.MulAdd(num2, num);
						num2 = 1U;
						num = 0U;
					}
					num2 *= 10U;
					num = num * 10U + (uint)dec[i];
				}
				this.MulAdd(num2, num);
			}

			// Token: 0x06002A34 RID: 10804 RVA: 0x00146578 File Offset: 0x00145178
			public void MulAdd(uint uMul, uint uAdd)
			{
				for (int i = 0; i < this._length; i++)
				{
					uint num2;
					uint num = XPathConvert.MulU(this._digits[i], uMul, out num2);
					if (uAdd != 0U)
					{
						num2 += XPathConvert.AddU(ref num, uAdd);
					}
					this._digits[i] = num;
					uAdd = num2;
				}
				if (uAdd != 0U)
				{
					this.Ensure(this._length + 1);
					uint[] digits = this._digits;
					int length = this._length;
					this._length = length + 1;
					digits[length] = uAdd;
				}
			}

			// Token: 0x06002A35 RID: 10805 RVA: 0x001465EC File Offset: 0x001451EC
			public void MulPow5(int c5)
			{
				int num = (c5 + 12) / 13;
				if (this._length == 0 || c5 == 0)
				{
					return;
				}
				this.Ensure(this._length + num);
				while (c5 >= 13)
				{
					this.MulAdd(1220703125U, 0U);
					c5 -= 13;
				}
				if (c5 > 0)
				{
					uint num2 = 5U;
					while (--c5 > 0)
					{
						num2 *= 5U;
					}
					this.MulAdd(num2, 0U);
				}
			}

			// Token: 0x06002A36 RID: 10806 RVA: 0x00146654 File Offset: 0x00145254
			public void ShiftLeft(int cbit)
			{
				if (cbit == 0 || this._length == 0)
				{
					return;
				}
				int num = cbit >> 5;
				cbit &= 31;
				uint num3;
				if (cbit > 0)
				{
					int num2 = this._length - 1;
					num3 = this._digits[num2] >> 32 - cbit;
					for (;;)
					{
						this._digits[num2] <<= cbit;
						if (num2 == 0)
						{
							break;
						}
						this._digits[num2] |= this._digits[num2 - 1] >> 32 - cbit;
						num2--;
					}
				}
				else
				{
					num3 = 0U;
				}
				if (num > 0 || num3 != 0U)
				{
					int num2 = this._length + ((num3 != 0U) ? 1 : 0) + num;
					this.Ensure(num2);
					if (num > 0)
					{
						int length = this._length;
						while (length-- != 0)
						{
							this._digits[num + length] = this._digits[length];
						}
						for (int i = 0; i < num; i++)
						{
							this._digits[i] = 0U;
						}
						this._length += num;
					}
					if (num3 != 0U)
					{
						uint[] digits = this._digits;
						int length2 = this._length;
						this._length = length2 + 1;
						digits[length2] = num3;
					}
				}
			}

			// Token: 0x06002A37 RID: 10807 RVA: 0x00146768 File Offset: 0x00145368
			public void ShiftUsRight(int cu)
			{
				if (cu >= this._length)
				{
					this._length = 0;
					return;
				}
				if (cu > 0)
				{
					for (int i = 0; i < this._length - cu; i++)
					{
						this._digits[i] = this._digits[cu + i];
					}
					this._length -= cu;
				}
			}

			// Token: 0x06002A38 RID: 10808 RVA: 0x001467C0 File Offset: 0x001453C0
			public void ShiftRight(int cbit)
			{
				int num = cbit >> 5;
				cbit &= 31;
				if (num > 0)
				{
					this.ShiftUsRight(num);
				}
				if (cbit == 0 || this._length == 0)
				{
					return;
				}
				int num2 = 0;
				for (;;)
				{
					this._digits[num2] >>= cbit;
					if (++num2 >= this._length)
					{
						break;
					}
					this._digits[num2 - 1] |= this._digits[num2] << 32 - cbit;
				}
				if (this._digits[num2 - 1] == 0U)
				{
					this._length--;
					return;
				}
			}

			// Token: 0x06002A39 RID: 10809 RVA: 0x00146850 File Offset: 0x00145450
			public int CompareTo(object obj)
			{
				XPathConvert.BigInteger bigInteger = (XPathConvert.BigInteger)obj;
				if (this._length > bigInteger._length)
				{
					return 1;
				}
				if (this._length < bigInteger._length)
				{
					return -1;
				}
				if (this._length == 0)
				{
					return 0;
				}
				int num = this._length - 1;
				while (this._digits[num] == bigInteger._digits[num])
				{
					if (num == 0)
					{
						return 0;
					}
					num--;
				}
				if (this._digits[num] <= bigInteger._digits[num])
				{
					return -1;
				}
				return 1;
			}

			// Token: 0x06002A3A RID: 10810 RVA: 0x001468CC File Offset: 0x001454CC
			public void Add(XPathConvert.BigInteger bi)
			{
				int length;
				int length2;
				if ((length = this._length) < (length2 = bi._length))
				{
					length = bi._length;
					length2 = this._length;
					this.Ensure(length + 1);
				}
				uint num = 0U;
				int i;
				for (i = 0; i < length2; i++)
				{
					if (num != 0U)
					{
						num = XPathConvert.AddU(ref this._digits[i], num);
					}
					num += XPathConvert.AddU(ref this._digits[i], bi._digits[i]);
				}
				if (this._length < bi._length)
				{
					while (i < length)
					{
						this._digits[i] = bi._digits[i];
						if (num != 0U)
						{
							num = XPathConvert.AddU(ref this._digits[i], num);
						}
						i++;
					}
					this._length = length;
				}
				else
				{
					while (num != 0U && i < length)
					{
						num = XPathConvert.AddU(ref this._digits[i], num);
						i++;
					}
				}
				if (num != 0U)
				{
					this.Ensure(this._length + 1);
					uint[] digits = this._digits;
					int length3 = this._length;
					this._length = length3 + 1;
					digits[length3] = num;
				}
			}

			// Token: 0x06002A3B RID: 10811 RVA: 0x001469D4 File Offset: 0x001455D4
			public void Subtract(XPathConvert.BigInteger bi)
			{
				if (this._length >= bi._length)
				{
					uint num = 1U;
					int i;
					for (i = 0; i < bi._length; i++)
					{
						uint num2 = bi._digits[i];
						if (num2 != 0U || num == 0U)
						{
							num = XPathConvert.AddU(ref this._digits[i], ~num2 + num);
						}
					}
					while (num == 0U && i < this._length)
					{
						num = XPathConvert.AddU(ref this._digits[i], uint.MaxValue);
					}
					if (num != 0U)
					{
						if (i == this._length)
						{
							while (--i >= 0 && this._digits[i] == 0U)
							{
							}
							this._length = i + 1;
						}
						return;
					}
				}
				this._length = 0;
			}

			// Token: 0x06002A3C RID: 10812 RVA: 0x00146A7C File Offset: 0x0014567C
			public uint DivRem(XPathConvert.BigInteger bi)
			{
				int length = bi._length;
				if (this._length < length)
				{
					return 0U;
				}
				uint num = this._digits[length - 1] / (bi._digits[length - 1] + 1U);
				if (num != 0U)
				{
					if (num == 1U)
					{
						this.Subtract(bi);
					}
					else
					{
						uint u = 0U;
						uint num2 = 1U;
						int i;
						for (i = 0; i < length; i++)
						{
							uint num4;
							uint num3 = XPathConvert.MulU(num, bi._digits[i], out num4);
							u = num4 + XPathConvert.AddU(ref num3, u);
							if (num3 != 0U || num2 == 0U)
							{
								num2 = XPathConvert.AddU(ref this._digits[i], ~num3 + num2);
							}
						}
						while (--i >= 0 && this._digits[i] == 0U)
						{
						}
						this._length = i + 1;
					}
				}
				int num5;
				if (num < 9U && (num5 = this.CompareTo(bi)) >= 0)
				{
					num += 1U;
					if (num5 == 0)
					{
						this._length = 0;
					}
					else
					{
						this.Subtract(bi);
					}
				}
				return num;
			}

			// Token: 0x04001727 RID: 5927
			private int _capacity;

			// Token: 0x04001728 RID: 5928
			private int _length;

			// Token: 0x04001729 RID: 5929
			private uint[] _digits;
		}

		// Token: 0x020003FD RID: 1021
		private class FloatingDecimal
		{
			// Token: 0x17000C53 RID: 3155
			// (get) Token: 0x06002A3D RID: 10813 RVA: 0x00146B58 File Offset: 0x00145758
			// (set) Token: 0x06002A3E RID: 10814 RVA: 0x00146B60 File Offset: 0x00145760
			public int Exponent
			{
				get
				{
					return this._exponent;
				}
				set
				{
					this._exponent = value;
				}
			}

			// Token: 0x17000C54 RID: 3156
			// (get) Token: 0x06002A3F RID: 10815 RVA: 0x00146B69 File Offset: 0x00145769
			// (set) Token: 0x06002A40 RID: 10816 RVA: 0x00146B71 File Offset: 0x00145771
			public int Sign
			{
				get
				{
					return this._sign;
				}
				set
				{
					this._sign = value;
				}
			}

			// Token: 0x17000C55 RID: 3157
			// (get) Token: 0x06002A41 RID: 10817 RVA: 0x00146B7A File Offset: 0x0014577A
			public byte[] Mantissa
			{
				get
				{
					return this._mantissa;
				}
			}

			// Token: 0x17000C56 RID: 3158
			// (get) Token: 0x06002A42 RID: 10818 RVA: 0x00146B82 File Offset: 0x00145782
			// (set) Token: 0x06002A43 RID: 10819 RVA: 0x00146B8A File Offset: 0x0014578A
			public int MantissaSize
			{
				get
				{
					return this._mantissaSize;
				}
				set
				{
					this._mantissaSize = value;
				}
			}

			// Token: 0x17000C57 RID: 3159
			public byte this[int ib]
			{
				get
				{
					return this._mantissa[ib];
				}
			}

			// Token: 0x06002A45 RID: 10821 RVA: 0x00146B9D File Offset: 0x0014579D
			public FloatingDecimal()
			{
				this._exponent = 0;
				this._sign = 1;
				this._mantissaSize = 0;
			}

			// Token: 0x06002A46 RID: 10822 RVA: 0x00146BC7 File Offset: 0x001457C7
			public FloatingDecimal(double dbl)
			{
				this.InitFromDouble(dbl);
			}

			// Token: 0x06002A47 RID: 10823 RVA: 0x00146BE4 File Offset: 0x001457E4
			public static explicit operator double(XPathConvert.FloatingDecimal dec)
			{
				int mantissaSize = dec._mantissaSize;
				int num = dec._exponent - mantissaSize;
				double num3;
				if (mantissaSize <= 15 && num >= -22 && dec._exponent <= 37)
				{
					if (mantissaSize <= 9)
					{
						uint num2 = 0U;
						for (int i = 0; i < mantissaSize; i++)
						{
							num2 = num2 * 10U + (uint)dec[i];
						}
						num3 = num2;
					}
					else
					{
						num3 = 0.0;
						for (int j = 0; j < mantissaSize; j++)
						{
							num3 = num3 * 10.0 + (double)dec[j];
						}
					}
					if (num > 0)
					{
						if (num > 22)
						{
							num3 *= XPathConvert.C10toN[num - 22];
							num3 *= XPathConvert.C10toN[22];
						}
						else
						{
							num3 *= XPathConvert.C10toN[num];
						}
					}
					else if (num < 0)
					{
						num3 /= XPathConvert.C10toN[-num];
					}
				}
				else if (dec._exponent >= 310)
				{
					num3 = double.PositiveInfinity;
				}
				else if (dec._exponent <= -325)
				{
					num3 = 0.0;
				}
				else
				{
					XPathConvert.BigNumber bigNumber = new XPathConvert.BigNumber(dec);
					if (bigNumber.Error == 0U)
					{
						num3 = (double)bigNumber;
					}
					else
					{
						XPathConvert.BigNumber bn = bigNumber;
						bn.MakeUpperBound();
						XPathConvert.BigNumber bn2 = bigNumber;
						bn2.MakeLowerBound();
						num3 = (double)bn;
						double num4 = (double)bn2;
						if (num3 != num4)
						{
							num3 = dec.AdjustDbl((double)bigNumber);
						}
					}
				}
				if (dec._sign >= 0)
				{
					return num3;
				}
				return -num3;
			}

			// Token: 0x06002A48 RID: 10824 RVA: 0x00146D78 File Offset: 0x00145978
			private double AdjustDbl(double dbl)
			{
				XPathConvert.BigInteger bigInteger = new XPathConvert.BigInteger();
				XPathConvert.BigInteger bigInteger2 = new XPathConvert.BigInteger();
				bigInteger.InitFromFloatingDecimal(this);
				int num = this._exponent - this._mantissaSize;
				int num3;
				int num2;
				int num5;
				int num4;
				if (num >= 0)
				{
					num2 = (num3 = num);
					num4 = (num5 = 0);
				}
				else
				{
					num2 = (num3 = 0);
					num4 = (num5 = -num);
				}
				uint num6 = XPathConvert.DblHi(dbl);
				uint num7 = XPathConvert.DblLo(dbl);
				int num8 = (int)(num6 >> 20 & 2047U);
				num6 &= 1048575U;
				uint u = 1U;
				if (num8 != 0)
				{
					if (num6 == 0U && num7 == 0U && 1 != num8)
					{
						u = 2U;
						num6 = 2097152U;
						num8--;
					}
					else
					{
						num6 |= 1048576U;
					}
					num8 -= 1076;
				}
				else
				{
					num8 = -1075;
				}
				num6 = (num6 << 1 | num7 >> 31);
				num7 <<= 1;
				int cu;
				if (num7 == 0U && num6 == 0U)
				{
					cu = 0;
				}
				else if (num6 == 0U)
				{
					cu = 1;
				}
				else
				{
					cu = 2;
				}
				bigInteger2.InitFromDigits(num7, num6, cu);
				if (num8 >= 0)
				{
					num4 += num8;
				}
				else
				{
					num2 += -num8;
				}
				if (num4 > num2)
				{
					num4 -= num2;
					num2 = 0;
					int num9 = 0;
					while (num4 >= 32 && bigInteger[num9] == 0U)
					{
						num4 -= 32;
						num9++;
					}
					if (num9 > 0)
					{
						bigInteger.ShiftUsRight(num9);
					}
					uint num10 = bigInteger[0];
					num9 = 0;
					while (num9 < num4 && ((ulong)num10 & 1UL << num9) == 0UL)
					{
						num9++;
					}
					if (num9 > 0)
					{
						num4 -= num9;
						bigInteger.ShiftRight(num9);
					}
				}
				else
				{
					num2 -= num4;
					num4 = 0;
				}
				if (num5 > 0)
				{
					bigInteger2.MulPow5(num5);
				}
				else if (num3 > 0)
				{
					bigInteger.MulPow5(num3);
				}
				if (num4 > 0)
				{
					bigInteger2.ShiftLeft(num4);
				}
				else if (num2 > 0)
				{
					bigInteger.ShiftLeft(num2);
				}
				int num11 = bigInteger2.CompareTo(bigInteger);
				if (num11 == 0)
				{
					return dbl;
				}
				if (num11 > 0)
				{
					if (XPathConvert.AddU(ref num7, 4294967295U) == 0U)
					{
						XPathConvert.AddU(ref num6, uint.MaxValue);
					}
					bigInteger2.InitFromDigits(num7, num6, 1 + ((num6 != 0U) ? 1 : 0));
					if (num5 > 0)
					{
						bigInteger2.MulPow5(num5);
					}
					if (num4 > 0)
					{
						bigInteger2.ShiftLeft(num4);
					}
					num11 = bigInteger2.CompareTo(bigInteger);
					if (num11 > 0 || (num11 == 0 && (XPathConvert.DblLo(dbl) & 1U) != 0U))
					{
						dbl = BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits(dbl) - 1L);
					}
				}
				else
				{
					if (XPathConvert.AddU(ref num7, u) != 0U)
					{
						XPathConvert.AddU(ref num6, 1U);
					}
					bigInteger2.InitFromDigits(num7, num6, 1 + ((num6 != 0U) ? 1 : 0));
					if (num5 > 0)
					{
						bigInteger2.MulPow5(num5);
					}
					if (num4 > 0)
					{
						bigInteger2.ShiftLeft(num4);
					}
					num11 = bigInteger2.CompareTo(bigInteger);
					if (num11 < 0 || (num11 == 0 && (XPathConvert.DblLo(dbl) & 1U) != 0U))
					{
						dbl = BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits(dbl) + 1L);
					}
				}
				return dbl;
			}

			// Token: 0x06002A49 RID: 10825 RVA: 0x00147014 File Offset: 0x00145C14
			private void InitFromDouble(double dbl)
			{
				if (0.0 == dbl || XPathConvert.IsSpecial(dbl))
				{
					this._exponent = 0;
					this._sign = 1;
					this._mantissaSize = 0;
					return;
				}
				if (dbl < 0.0)
				{
					this._sign = -1;
					dbl = -dbl;
				}
				else
				{
					this._sign = 1;
				}
				if (!XPathConvert.BigNumber.DblToRgbFast(dbl, this._mantissa, out this._exponent, out this._mantissaSize))
				{
					XPathConvert.BigNumber.DblToRgbPrecise(dbl, this._mantissa, out this._exponent, out this._mantissaSize);
				}
			}

			// Token: 0x0400172A RID: 5930
			private int _exponent;

			// Token: 0x0400172B RID: 5931
			private int _sign;

			// Token: 0x0400172C RID: 5932
			private int _mantissaSize;

			// Token: 0x0400172D RID: 5933
			private readonly byte[] _mantissa = new byte[50];
		}
	}
}
