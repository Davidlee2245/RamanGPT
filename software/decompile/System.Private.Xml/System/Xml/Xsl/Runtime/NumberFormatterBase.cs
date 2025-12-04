using System;
using System.Text;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004D7 RID: 1239
	internal class NumberFormatterBase
	{
		// Token: 0x06003181 RID: 12673 RVA: 0x0016DF0C File Offset: 0x0016CB0C
		public static void ConvertToAlphabetic(StringBuilder sb, double val, char firstChar, int totalChars)
		{
			char[] array = new char[7];
			int num = 7;
			int i;
			int num2;
			for (i = (int)val; i > totalChars; i = num2)
			{
				num2 = --i / totalChars;
				array[--num] = (char)((int)firstChar + (i - num2 * totalChars));
			}
			array[--num] = (char)((int)firstChar + (i - 1));
			sb.Append(array, num, 7 - num);
		}

		// Token: 0x06003182 RID: 12674 RVA: 0x0016DF60 File Offset: 0x0016CB60
		public static void ConvertToRoman(StringBuilder sb, double val, bool upperCase)
		{
			int i = (int)val;
			string value = upperCase ? "IIVIXXLXCCDCM" : "iivixxlxccdcm";
			int num = NumberFormatterBase.s_romanDigitValue.Length;
			while (num-- != 0)
			{
				while (i >= NumberFormatterBase.s_romanDigitValue[num])
				{
					i -= NumberFormatterBase.s_romanDigitValue[num];
					sb.Append(value, num, 1 + (num & 1));
				}
			}
		}

		// Token: 0x04001C0A RID: 7178
		private static readonly int[] s_romanDigitValue = new int[]
		{
			1,
			4,
			5,
			9,
			10,
			40,
			50,
			90,
			100,
			400,
			500,
			900,
			1000
		};
	}
}
