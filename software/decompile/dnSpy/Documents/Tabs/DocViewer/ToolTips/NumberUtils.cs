using System;
using System.Text;

namespace dnSpy.Documents.Tabs.DocViewer.ToolTips
{
	// Token: 0x02000649 RID: 1609
	internal static class NumberUtils
	{
		// Token: 0x060030F6 RID: 12534 RVA: 0x000C6A1A File Offset: 0x000C4C1A
		internal static string ToString(StringBuilder sb, int @base, long value)
		{
			if (value < 0L)
			{
				return "-" + NumberUtils.ToString(sb, @base, (ulong)(-(ulong)value));
			}
			return NumberUtils.ToString(sb, @base, (ulong)value);
		}

		// Token: 0x060030F7 RID: 12535 RVA: 0x000C6A40 File Offset: 0x000C4C40
		internal static string ToString(StringBuilder sb, int @base, ulong value)
		{
			if (@base <= 8)
			{
				if (@base == 2)
				{
					return NumberUtils.ToBinary(sb, value, 0);
				}
				if (@base == 8)
				{
					return NumberUtils.ToOctal(sb, value, 0);
				}
			}
			else
			{
				if (@base == 10)
				{
					return value.ToString();
				}
				if (@base == 16)
				{
					return NumberUtils.ToHexadecimal(sb, value, 0, true);
				}
			}
			throw new ArgumentOutOfRangeException("base");
		}

		// Token: 0x060030F8 RID: 12536 RVA: 0x000C6A98 File Offset: 0x000C4C98
		internal static string AddDigitSeparators(StringBuilder sb, string rawNumber, int digitGroupSize, string digitSeparator)
		{
			if (rawNumber.Length <= digitGroupSize)
			{
				return rawNumber;
			}
			sb.Clear();
			for (int i = 0; i < rawNumber.Length; i++)
			{
				int d = rawNumber.Length - i;
				if (i != 0 && d % digitGroupSize == 0 && rawNumber[i - 1] != '-')
				{
					sb.Append(digitSeparator);
				}
				sb.Append(rawNumber[i]);
			}
			return sb.ToString();
		}

		// Token: 0x060030F9 RID: 12537 RVA: 0x000C6B04 File Offset: 0x000C4D04
		private static string ToHexadecimal(StringBuilder sb, ulong value, int digits, bool upper)
		{
			sb.Clear();
			if (digits == 0)
			{
				digits = 1;
				ulong tmp = value;
				for (;;)
				{
					tmp >>= 4;
					if (tmp == 0UL)
					{
						break;
					}
					digits++;
				}
			}
			char hexHigh = upper ? '7' : 'W';
			for (int i = 0; i < digits; i++)
			{
				int digit = (int)(value >> (digits - i - 1 << 2) & 15UL);
				if (digit > 9)
				{
					sb.Append((char)(digit + (int)hexHigh));
				}
				else
				{
					sb.Append((char)(digit + 48));
				}
			}
			return sb.ToString();
		}

		// Token: 0x060030FA RID: 12538 RVA: 0x000C6B7C File Offset: 0x000C4D7C
		private static string ToOctal(StringBuilder sb, ulong value, int digits)
		{
			sb.Clear();
			if (digits == 0)
			{
				digits = 1;
				ulong tmp = value;
				for (;;)
				{
					tmp >>= 3;
					if (tmp == 0UL)
					{
						break;
					}
					digits++;
				}
			}
			for (int i = 0; i < digits; i++)
			{
				int digit = (int)(value >> (digits - i - 1) * 3 & 7UL);
				sb.Append((char)(digit + 48));
			}
			return sb.ToString();
		}

		// Token: 0x060030FB RID: 12539 RVA: 0x000C6BD8 File Offset: 0x000C4DD8
		private static string ToBinary(StringBuilder sb, ulong value, int digits)
		{
			sb.Clear();
			if (digits == 0)
			{
				digits = 1;
				ulong tmp = value;
				for (;;)
				{
					tmp >>= 1;
					if (tmp == 0UL)
					{
						break;
					}
					digits++;
				}
			}
			for (int i = 0; i < digits; i++)
			{
				int digit = (int)(value >> digits - i - 1 & 1UL);
				sb.Append((char)(digit + 48));
			}
			return sb.ToString();
		}
	}
}
