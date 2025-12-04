using System;
using System.Text;
using dnSpy.Contracts.Hex.Files;

namespace dnSpy.Hex.Files
{
	// Token: 0x020003AA RID: 938
	internal readonly struct NumberFormatter
	{
		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x06001FED RID: 8173 RVA: 0x0007D3CC File Offset: 0x0007B5CC
		public HexNumberOptions Options
		{
			get
			{
				return this.options;
			}
		}

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x06001FEE RID: 8174 RVA: 0x0007D3D4 File Offset: 0x0007B5D4
		private bool Decimal
		{
			get
			{
				return (this.options & HexNumberOptions.NumberBaseMask) == HexNumberOptions.Decimal;
			}
		}

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x06001FEF RID: 8175 RVA: 0x0007D3E1 File Offset: 0x0007B5E1
		private bool MinimumDigits
		{
			get
			{
				return (this.options & HexNumberOptions.MinimumDigits) > HexNumberOptions.None;
			}
		}

		// Token: 0x06001FF0 RID: 8176 RVA: 0x0007D3F2 File Offset: 0x0007B5F2
		public NumberFormatter(HexNumberOptions options)
		{
			this.options = options;
		}

		// Token: 0x06001FF1 RID: 8177 RVA: 0x0007D3FC File Offset: 0x0007B5FC
		private string AddHexIndicator(string text, bool isSigned)
		{
			switch (this.options & HexNumberOptions.NumberBaseMask)
			{
			case HexNumberOptions.None:
				text = "0x" + text;
				break;
			case HexNumberOptions.HexVisualBasic:
				text = "&H" + text;
				break;
			case HexNumberOptions.HexAssembly:
				text += "h";
				break;
			}
			if (isSigned)
			{
				return "-" + text;
			}
			return text;
		}

		// Token: 0x06001FF2 RID: 8178 RVA: 0x0007D464 File Offset: 0x0007B664
		public string ToString(byte value)
		{
			if (this.Decimal || (this.MinimumDigits && value <= 9))
			{
				return value.ToString();
			}
			HexNumberOptions hexNumberOptions = this.options & (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits);
			string text;
			if (hexNumberOptions <= (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits))
			{
				if (hexNumberOptions == HexNumberOptions.MinimumDigits)
				{
					text = value.ToString("X");
					goto IL_89;
				}
				if (hexNumberOptions == (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits))
				{
					text = value.ToString("x");
					goto IL_89;
				}
			}
			else if (hexNumberOptions != HexNumberOptions.None && hexNumberOptions == HexNumberOptions.LowerCaseHex)
			{
				text = value.ToString("x2");
				goto IL_89;
			}
			text = value.ToString("X2");
			IL_89:
			return this.AddHexIndicator(text, false);
		}

		// Token: 0x06001FF3 RID: 8179 RVA: 0x0007D504 File Offset: 0x0007B704
		public string ToString(ushort value)
		{
			if (this.Decimal || (this.MinimumDigits && value <= 9))
			{
				return value.ToString();
			}
			HexNumberOptions hexNumberOptions = this.options & (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits);
			string text;
			if (hexNumberOptions <= (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits))
			{
				if (hexNumberOptions == HexNumberOptions.MinimumDigits)
				{
					text = value.ToString("X");
					goto IL_89;
				}
				if (hexNumberOptions == (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits))
				{
					text = value.ToString("x");
					goto IL_89;
				}
			}
			else if (hexNumberOptions != HexNumberOptions.None && hexNumberOptions == HexNumberOptions.LowerCaseHex)
			{
				text = value.ToString("x4");
				goto IL_89;
			}
			text = value.ToString("X4");
			IL_89:
			return this.AddHexIndicator(text, false);
		}

		// Token: 0x06001FF4 RID: 8180 RVA: 0x0007D5A4 File Offset: 0x0007B7A4
		public string ToString24(uint value)
		{
			if (this.Decimal || (this.MinimumDigits && value <= 9U))
			{
				return value.ToString();
			}
			HexNumberOptions hexNumberOptions = this.options & (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits);
			string text;
			if (hexNumberOptions <= (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits))
			{
				if (hexNumberOptions == HexNumberOptions.MinimumDigits)
				{
					text = value.ToString("X");
					goto IL_89;
				}
				if (hexNumberOptions == (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits))
				{
					text = value.ToString("x");
					goto IL_89;
				}
			}
			else if (hexNumberOptions != HexNumberOptions.None && hexNumberOptions == HexNumberOptions.LowerCaseHex)
			{
				text = value.ToString("x6");
				goto IL_89;
			}
			text = value.ToString("X6");
			IL_89:
			return this.AddHexIndicator(text, false);
		}

		// Token: 0x06001FF5 RID: 8181 RVA: 0x0007D644 File Offset: 0x0007B844
		public string ToString(uint value)
		{
			if (this.Decimal || (this.MinimumDigits && value <= 9U))
			{
				return value.ToString();
			}
			HexNumberOptions hexNumberOptions = this.options & (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits);
			string text;
			if (hexNumberOptions <= (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits))
			{
				if (hexNumberOptions == HexNumberOptions.MinimumDigits)
				{
					text = value.ToString("X");
					goto IL_89;
				}
				if (hexNumberOptions == (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits))
				{
					text = value.ToString("x");
					goto IL_89;
				}
			}
			else if (hexNumberOptions != HexNumberOptions.None && hexNumberOptions == HexNumberOptions.LowerCaseHex)
			{
				text = value.ToString("x8");
				goto IL_89;
			}
			text = value.ToString("X8");
			IL_89:
			return this.AddHexIndicator(text, false);
		}

		// Token: 0x06001FF6 RID: 8182 RVA: 0x0007D6E4 File Offset: 0x0007B8E4
		public string ToString(ulong value)
		{
			if (this.Decimal || (this.MinimumDigits && value <= 9UL))
			{
				return value.ToString();
			}
			HexNumberOptions hexNumberOptions = this.options & (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits);
			string text;
			if (hexNumberOptions <= (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits))
			{
				if (hexNumberOptions == HexNumberOptions.MinimumDigits)
				{
					text = value.ToString("X");
					goto IL_8A;
				}
				if (hexNumberOptions == (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits))
				{
					text = value.ToString("x");
					goto IL_8A;
				}
			}
			else if (hexNumberOptions != HexNumberOptions.None && hexNumberOptions == HexNumberOptions.LowerCaseHex)
			{
				text = value.ToString("x16");
				goto IL_8A;
			}
			text = value.ToString("X16");
			IL_8A:
			return this.AddHexIndicator(text, false);
		}

		// Token: 0x06001FF7 RID: 8183 RVA: 0x0007D784 File Offset: 0x0007B984
		public string ToString(sbyte value)
		{
			if (this.Decimal || (this.MinimumDigits && -9 <= value && value <= 9))
			{
				return value.ToString();
			}
			bool isSigned = value < 0;
			if (isSigned)
			{
				value = -value;
			}
			HexNumberOptions hexNumberOptions = this.options & (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits);
			string text;
			if (hexNumberOptions <= (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits))
			{
				if (hexNumberOptions == HexNumberOptions.MinimumDigits)
				{
					text = value.ToString("X");
					goto IL_9B;
				}
				if (hexNumberOptions == (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits))
				{
					text = value.ToString("x");
					goto IL_9B;
				}
			}
			else if (hexNumberOptions != HexNumberOptions.None && hexNumberOptions == HexNumberOptions.LowerCaseHex)
			{
				text = value.ToString("x2");
				goto IL_9B;
			}
			text = value.ToString("X2");
			IL_9B:
			return this.AddHexIndicator(text, isSigned);
		}

		// Token: 0x06001FF8 RID: 8184 RVA: 0x0007D834 File Offset: 0x0007BA34
		public string ToString(short value)
		{
			if (this.Decimal || (this.MinimumDigits && -9 <= value && value <= 9))
			{
				return value.ToString();
			}
			bool isSigned = value < 0;
			if (isSigned)
			{
				value = -value;
			}
			HexNumberOptions hexNumberOptions = this.options & (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits);
			string text;
			if (hexNumberOptions <= (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits))
			{
				if (hexNumberOptions == HexNumberOptions.MinimumDigits)
				{
					text = value.ToString("X");
					goto IL_9B;
				}
				if (hexNumberOptions == (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits))
				{
					text = value.ToString("x");
					goto IL_9B;
				}
			}
			else if (hexNumberOptions != HexNumberOptions.None && hexNumberOptions == HexNumberOptions.LowerCaseHex)
			{
				text = value.ToString("x4");
				goto IL_9B;
			}
			text = value.ToString("X4");
			IL_9B:
			return this.AddHexIndicator(text, isSigned);
		}

		// Token: 0x06001FF9 RID: 8185 RVA: 0x0007D8E4 File Offset: 0x0007BAE4
		public string ToString(int value)
		{
			if (this.Decimal || (this.MinimumDigits && -9 <= value && value <= 9))
			{
				return value.ToString();
			}
			bool isSigned = value < 0;
			if (isSigned)
			{
				value = -value;
			}
			HexNumberOptions hexNumberOptions = this.options & (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits);
			string text;
			if (hexNumberOptions <= (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits))
			{
				if (hexNumberOptions == HexNumberOptions.MinimumDigits)
				{
					text = value.ToString("X");
					goto IL_9A;
				}
				if (hexNumberOptions == (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits))
				{
					text = value.ToString("x");
					goto IL_9A;
				}
			}
			else if (hexNumberOptions != HexNumberOptions.None && hexNumberOptions == HexNumberOptions.LowerCaseHex)
			{
				text = value.ToString("x8");
				goto IL_9A;
			}
			text = value.ToString("X8");
			IL_9A:
			return this.AddHexIndicator(text, isSigned);
		}

		// Token: 0x06001FFA RID: 8186 RVA: 0x0007D994 File Offset: 0x0007BB94
		public string ToString(long value)
		{
			if (this.Decimal || (this.MinimumDigits && -9L <= value && value <= 9L))
			{
				return value.ToString();
			}
			bool isSigned = value < 0L;
			if (isSigned)
			{
				value = -value;
			}
			HexNumberOptions hexNumberOptions = this.options & (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits);
			string text;
			if (hexNumberOptions <= (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits))
			{
				if (hexNumberOptions == HexNumberOptions.MinimumDigits)
				{
					text = value.ToString("X");
					goto IL_9D;
				}
				if (hexNumberOptions == (HexNumberOptions.LowerCaseHex | HexNumberOptions.MinimumDigits))
				{
					text = value.ToString("x");
					goto IL_9D;
				}
			}
			else if (hexNumberOptions != HexNumberOptions.None && hexNumberOptions == HexNumberOptions.LowerCaseHex)
			{
				text = value.ToString("x16");
				goto IL_9D;
			}
			text = value.ToString("X16");
			IL_9D:
			return this.AddHexIndicator(text, isSigned);
		}

		// Token: 0x06001FFB RID: 8187 RVA: 0x0007DA46 File Offset: 0x0007BC46
		public string ToString(float value)
		{
			return value.ToString();
		}

		// Token: 0x06001FFC RID: 8188 RVA: 0x0007DA4F File Offset: 0x0007BC4F
		public string ToString(double value)
		{
			return value.ToString();
		}

		// Token: 0x06001FFD RID: 8189 RVA: 0x0007DA58 File Offset: 0x0007BC58
		public string ToString(decimal value)
		{
			return value.ToString();
		}

		// Token: 0x06001FFE RID: 8190 RVA: 0x0007DA64 File Offset: 0x0007BC64
		public string ToString(string value)
		{
			StringBuilder sb = new StringBuilder(value.Length + 10);
			sb.Append('"');
			int i = 0;
			while (i < value.Length)
			{
				char c = value[i];
				switch (c)
				{
				case '\0':
					sb.Append("\\0");
					break;
				case '\u0001':
				case '\u0002':
				case '\u0003':
				case '\u0004':
				case '\u0005':
				case '\u0006':
					goto IL_10E;
				case '\a':
					sb.Append("\\a");
					break;
				case '\b':
					sb.Append("\\b");
					break;
				case '\t':
					sb.Append("\\t");
					break;
				case '\n':
					sb.Append("\\n");
					break;
				case '\v':
					sb.Append("\\v");
					break;
				case '\f':
					sb.Append("\\f");
					break;
				case '\r':
					sb.Append("\\r");
					break;
				default:
					if (c != '"')
					{
						if (c != '\\')
						{
							goto IL_10E;
						}
						sb.Append("\\\\");
					}
					else
					{
						sb.Append("\\\"");
					}
					break;
				}
				IL_137:
				i++;
				continue;
				IL_10E:
				if (char.IsControl(c))
				{
					sb.Append(string.Format("\\u{0:X4}", (ushort)c));
					goto IL_137;
				}
				sb.Append(c);
				goto IL_137;
			}
			sb.Append('"');
			return sb.ToString();
		}

		// Token: 0x06001FFF RID: 8191 RVA: 0x0007DBC8 File Offset: 0x0007BDC8
		public string ToString(char value)
		{
			StringBuilder sb = new StringBuilder(8);
			sb.Append('\'');
			switch (value)
			{
			case '\0':
				sb.Append("\\0");
				goto IL_11E;
			case '\u0001':
			case '\u0002':
			case '\u0003':
			case '\u0004':
			case '\u0005':
			case '\u0006':
				break;
			case '\a':
				sb.Append("\\a");
				goto IL_11E;
			case '\b':
				sb.Append("\\b");
				goto IL_11E;
			case '\t':
				sb.Append("\\t");
				goto IL_11E;
			case '\n':
				sb.Append("\\n");
				goto IL_11E;
			case '\v':
				sb.Append("\\v");
				goto IL_11E;
			case '\f':
				sb.Append("\\f");
				goto IL_11E;
			case '\r':
				sb.Append("\\r");
				goto IL_11E;
			default:
				if (value == '\'')
				{
					sb.Append("\\'");
					goto IL_11E;
				}
				if (value == '\\')
				{
					sb.Append("\\\\");
					goto IL_11E;
				}
				break;
			}
			if (char.IsControl(value))
			{
				sb.Append(string.Format("\\u{0:X4}", (ushort)value));
			}
			else
			{
				sb.Append(value);
			}
			IL_11E:
			sb.Append('\'');
			return sb.ToString();
		}

		// Token: 0x04000BD1 RID: 3025
		private readonly HexNumberOptions options;
	}
}
