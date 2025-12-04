using System;

namespace System.Xml
{
	// Token: 0x02000078 RID: 120
	internal struct BinXmlSqlDecimal
	{
		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x0600083C RID: 2108 RVA: 0x000847C1 File Offset: 0x000833C1
		public bool IsPositive
		{
			get
			{
				return this.m_bSign == 0;
			}
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x000847CC File Offset: 0x000833CC
		public BinXmlSqlDecimal(byte[] data, int offset, bool trim)
		{
			byte b = data[offset];
			byte bLen;
			if (b <= 11)
			{
				if (b == 7)
				{
					bLen = 1;
					goto IL_3C;
				}
				if (b == 11)
				{
					bLen = 2;
					goto IL_3C;
				}
			}
			else
			{
				if (b == 15)
				{
					bLen = 3;
					goto IL_3C;
				}
				if (b == 19)
				{
					bLen = 4;
					goto IL_3C;
				}
			}
			throw new XmlException(SR.XmlBinary_InvalidSqlDecimal, null);
			IL_3C:
			this.m_bLen = bLen;
			this.m_bPrec = data[offset + 1];
			this.m_bScale = data[offset + 2];
			this.m_bSign = ((data[offset + 3] == 0) ? 1 : 0);
			this.m_data1 = BinXmlSqlDecimal.UIntFromByteArray(data, offset + 4);
			this.m_data2 = ((this.m_bLen > 1) ? BinXmlSqlDecimal.UIntFromByteArray(data, offset + 8) : 0U);
			this.m_data3 = ((this.m_bLen > 2) ? BinXmlSqlDecimal.UIntFromByteArray(data, offset + 12) : 0U);
			this.m_data4 = ((this.m_bLen > 3) ? BinXmlSqlDecimal.UIntFromByteArray(data, offset + 16) : 0U);
			if (this.m_bLen == 4 && this.m_data4 == 0U)
			{
				this.m_bLen = 3;
			}
			if (this.m_bLen == 3 && this.m_data3 == 0U)
			{
				this.m_bLen = 2;
			}
			if (this.m_bLen == 2 && this.m_data2 == 0U)
			{
				this.m_bLen = 1;
			}
			if (trim)
			{
				this.TrimTrailingZeros();
			}
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x000848F8 File Offset: 0x000834F8
		private static uint UIntFromByteArray(byte[] data, int offset)
		{
			int num = (int)data[offset];
			num |= (int)data[offset + 1] << 8;
			num |= (int)data[offset + 2] << 16;
			return (uint)(num | (int)data[offset + 3] << 24);
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x0008492C File Offset: 0x0008352C
		private static void MpDiv1(uint[] rgulU, ref int ciulU, uint iulD, out uint iulR)
		{
			uint num = 0U;
			ulong num2 = (ulong)iulD;
			int i = ciulU;
			while (i > 0)
			{
				i--;
				ulong num3 = ((ulong)num << 32) + (ulong)rgulU[i];
				rgulU[i] = (uint)(num3 / num2);
				num = (uint)(num3 - (ulong)rgulU[i] * num2);
			}
			iulR = num;
			BinXmlSqlDecimal.MpNormalize(rgulU, ref ciulU);
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x00084971 File Offset: 0x00083571
		private static void MpNormalize(uint[] rgulU, ref int ciulU)
		{
			while (ciulU > 1 && rgulU[ciulU - 1] == 0U)
			{
				ciulU--;
			}
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x00084988 File Offset: 0x00083588
		private static char ChFromDigit(uint uiDigit)
		{
			return (char)(uiDigit + 48U);
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x00084990 File Offset: 0x00083590
		public decimal ToDecimal()
		{
			if (this.m_data4 != 0U || this.m_bScale > 28)
			{
				throw new XmlException(SR.SqlTypes_ArithOverflow, null);
			}
			return new decimal((int)this.m_data1, (int)this.m_data2, (int)this.m_data3, !this.IsPositive, this.m_bScale);
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x000849E4 File Offset: 0x000835E4
		private void TrimTrailingZeros()
		{
			uint[] array = new uint[]
			{
				this.m_data1,
				this.m_data2,
				this.m_data3,
				this.m_data4
			};
			int bLen = (int)this.m_bLen;
			if (bLen == 1 && array[0] == 0U)
			{
				this.m_bScale = 0;
				return;
			}
			while (this.m_bScale > 0 && (bLen > 1 || array[0] != 0U))
			{
				uint num;
				BinXmlSqlDecimal.MpDiv1(array, ref bLen, 10U, out num);
				if (num != 0U)
				{
					break;
				}
				this.m_data1 = array[0];
				this.m_data2 = array[1];
				this.m_data3 = array[2];
				this.m_data4 = array[3];
				this.m_bScale -= 1;
			}
			if (this.m_bLen == 4 && this.m_data4 == 0U)
			{
				this.m_bLen = 3;
			}
			if (this.m_bLen == 3 && this.m_data3 == 0U)
			{
				this.m_bLen = 2;
			}
			if (this.m_bLen == 2 && this.m_data2 == 0U)
			{
				this.m_bLen = 1;
			}
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x00084AD0 File Offset: 0x000836D0
		public override string ToString()
		{
			uint[] array = new uint[]
			{
				this.m_data1,
				this.m_data2,
				this.m_data3,
				this.m_data4
			};
			int bLen = (int)this.m_bLen;
			char[] array2 = new char[39];
			int i = 0;
			while (bLen > 1 || array[0] != 0U)
			{
				uint uiDigit;
				BinXmlSqlDecimal.MpDiv1(array, ref bLen, 10U, out uiDigit);
				array2[i++] = BinXmlSqlDecimal.ChFromDigit(uiDigit);
			}
			while (i <= (int)this.m_bScale)
			{
				array2[i++] = BinXmlSqlDecimal.ChFromDigit(0U);
			}
			bool isPositive = this.IsPositive;
			int num = isPositive ? i : (i + 1);
			if (this.m_bScale > 0)
			{
				num++;
			}
			char[] array3 = new char[num];
			int num2 = 0;
			if (!isPositive)
			{
				array3[num2++] = '-';
			}
			while (i > 0)
			{
				if (i-- == (int)this.m_bScale)
				{
					array3[num2++] = '.';
				}
				array3[num2++] = array2[i];
			}
			return new string(array3);
		}

		// Token: 0x0400021A RID: 538
		internal byte m_bLen;

		// Token: 0x0400021B RID: 539
		internal byte m_bPrec;

		// Token: 0x0400021C RID: 540
		internal byte m_bScale;

		// Token: 0x0400021D RID: 541
		internal byte m_bSign;

		// Token: 0x0400021E RID: 542
		internal uint m_data1;

		// Token: 0x0400021F RID: 543
		internal uint m_data2;

		// Token: 0x04000220 RID: 544
		internal uint m_data3;

		// Token: 0x04000221 RID: 545
		internal uint m_data4;
	}
}
