using System;
using System.Globalization;
using System.Text;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004D1 RID: 1233
	internal class DecimalFormatter
	{
		// Token: 0x0600316D RID: 12653 RVA: 0x0016D6BC File Offset: 0x0016C2BC
		public DecimalFormatter(string formatPicture, DecimalFormat decimalFormat)
		{
			if (formatPicture.Length == 0)
			{
				throw XsltException.Create(SR.Xslt_InvalidFormat, Array.Empty<string>());
			}
			this._zeroDigit = decimalFormat.zeroDigit;
			this._posFormatInfo = (NumberFormatInfo)decimalFormat.info.Clone();
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			char c = this._posFormatInfo.NumberDecimalSeparator[0];
			char c2 = this._posFormatInfo.NumberGroupSeparator[0];
			char c3 = this._posFormatInfo.PercentSymbol[0];
			char c4 = this._posFormatInfo.PerMilleSymbol[0];
			int num = 0;
			int num2 = -1;
			int num3 = -1;
			int num4;
			for (int i = 0; i < formatPicture.Length; i++)
			{
				char c5 = formatPicture[i];
				if (c5 == decimalFormat.digit)
				{
					if (flag3 && flag)
					{
						throw XsltException.Create(SR.Xslt_InvalidFormat1, new string[]
						{
							formatPicture
						});
					}
					num3 = stringBuilder.Length;
					flag6 = (flag4 = true);
					stringBuilder.Append('#');
				}
				else if (c5 == decimalFormat.zeroDigit)
				{
					if (flag4 && !flag)
					{
						throw XsltException.Create(SR.Xslt_InvalidFormat2, new string[]
						{
							formatPicture
						});
					}
					num3 = stringBuilder.Length;
					flag6 = (flag3 = true);
					stringBuilder.Append('0');
				}
				else if (c5 == decimalFormat.patternSeparator)
				{
					if (!flag6)
					{
						throw XsltException.Create(SR.Xslt_InvalidFormat8, Array.Empty<string>());
					}
					if (flag2)
					{
						throw XsltException.Create(SR.Xslt_InvalidFormat3, new string[]
						{
							formatPicture
						});
					}
					flag2 = true;
					if (num2 < 0)
					{
						num2 = num3 + 1;
					}
					num4 = DecimalFormatter.RemoveTrailingComma(stringBuilder, num, num2);
					if (num4 > 9)
					{
						num4 = 0;
					}
					this._posFormatInfo.NumberGroupSizes = new int[]
					{
						num4
					};
					if (!flag5)
					{
						this._posFormatInfo.NumberDecimalDigits = 0;
					}
					this._posFormat = stringBuilder.ToString();
					stringBuilder.Length = 0;
					num2 = -1;
					num3 = -1;
					num = 0;
					flag3 = (flag4 = (flag6 = false));
					flag5 = false;
					flag = true;
					this._negFormatInfo = (NumberFormatInfo)decimalFormat.info.Clone();
					this._negFormatInfo.NegativeSign = string.Empty;
				}
				else if (c5 == c)
				{
					if (flag5)
					{
						throw XsltException.Create(SR.Xslt_InvalidFormat5, new string[]
						{
							formatPicture
						});
					}
					num2 = stringBuilder.Length;
					flag5 = true;
					flag3 = (flag4 = (flag = false));
					stringBuilder.Append('.');
				}
				else if (c5 == c2)
				{
					num = stringBuilder.Length;
					num3 = num;
					stringBuilder.Append(',');
				}
				else if (c5 == c3)
				{
					stringBuilder.Append('%');
				}
				else if (c5 == c4)
				{
					stringBuilder.Append('‰');
				}
				else if (c5 == '\'')
				{
					int num5 = formatPicture.IndexOf('\'', i + 1);
					if (num5 < 0)
					{
						num5 = formatPicture.Length - 1;
					}
					stringBuilder.Append(formatPicture, i, num5 - i + 1);
					i = num5;
				}
				else
				{
					if ((('0' <= c5 && c5 <= '9') || c5 == '\a') && decimalFormat.zeroDigit != '0')
					{
						stringBuilder.Append('\a');
					}
					if ("0#.,%‰Ee\\'\";".Contains(c5))
					{
						stringBuilder.Append('\\');
					}
					stringBuilder.Append(c5);
				}
			}
			if (!flag6)
			{
				throw XsltException.Create(SR.Xslt_InvalidFormat8, Array.Empty<string>());
			}
			NumberFormatInfo numberFormatInfo = flag2 ? this._negFormatInfo : this._posFormatInfo;
			if (num2 < 0)
			{
				num2 = num3 + 1;
			}
			num4 = DecimalFormatter.RemoveTrailingComma(stringBuilder, num, num2);
			if (num4 > 9)
			{
				num4 = 0;
			}
			numberFormatInfo.NumberGroupSizes = new int[]
			{
				num4
			};
			if (!flag5)
			{
				numberFormatInfo.NumberDecimalDigits = 0;
			}
			if (flag2)
			{
				this._negFormat = stringBuilder.ToString();
				return;
			}
			this._posFormat = stringBuilder.ToString();
		}

		// Token: 0x0600316E RID: 12654 RVA: 0x0016DA76 File Offset: 0x0016C676
		private static int RemoveTrailingComma(StringBuilder builder, int commaIndex, int decimalIndex)
		{
			if (commaIndex > 0 && commaIndex == decimalIndex - 1)
			{
				builder.Remove(decimalIndex - 1, 1);
			}
			else if (decimalIndex > commaIndex)
			{
				return decimalIndex - commaIndex - 1;
			}
			return 0;
		}

		// Token: 0x0600316F RID: 12655 RVA: 0x0016DA9C File Offset: 0x0016C69C
		public string Format(double value)
		{
			NumberFormatInfo provider;
			string format;
			if (value < 0.0 && this._negFormatInfo != null)
			{
				provider = this._negFormatInfo;
				format = this._negFormat;
			}
			else
			{
				provider = this._posFormatInfo;
				format = this._posFormat;
			}
			string text = value.ToString(format, provider);
			if (this._zeroDigit != '0')
			{
				StringBuilder stringBuilder = new StringBuilder(text.Length);
				int num = (int)(this._zeroDigit - '0');
				for (int i = 0; i < text.Length; i++)
				{
					char c = text[i];
					if (c - '0' <= '\t')
					{
						c += (char)num;
					}
					else if (c == '\a')
					{
						c = text[++i];
					}
					stringBuilder.Append(c);
				}
				text = stringBuilder.ToString();
			}
			return text;
		}

		// Token: 0x06003170 RID: 12656 RVA: 0x0016DB5E File Offset: 0x0016C75E
		public static string Format(double value, string formatPicture, DecimalFormat decimalFormat)
		{
			return new DecimalFormatter(formatPicture, decimalFormat).Format(value);
		}

		// Token: 0x04001BD9 RID: 7129
		private readonly NumberFormatInfo _posFormatInfo;

		// Token: 0x04001BDA RID: 7130
		private readonly NumberFormatInfo _negFormatInfo;

		// Token: 0x04001BDB RID: 7131
		private readonly string _posFormat;

		// Token: 0x04001BDC RID: 7132
		private readonly string _negFormat;

		// Token: 0x04001BDD RID: 7133
		private readonly char _zeroDigit;
	}
}
