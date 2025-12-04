using System;
using System.Globalization;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000146 RID: 326
	internal struct DigitMap
	{
		// Token: 0x0600112C RID: 4396 RVA: 0x000B2194 File Offset: 0x000B0794
		internal DigitMap(CultureInfo digitCulture)
		{
			if (digitCulture != null)
			{
				this._format = digitCulture.NumberFormat;
				this._digits = this._format.NativeDigits;
				return;
			}
			this._format = null;
			this._digits = null;
		}

		// Token: 0x1700027B RID: 635
		internal int this[int ch]
		{
			get
			{
				if (this._format != null && DigitMap.IsDigitOrSymbol(ch))
				{
					uint num = (uint)(ch - 48);
					if (num < 10U)
					{
						ch = DigitMap.StringToScalar(this._digits[(int)num], ch);
					}
					else if (ch == 37)
					{
						ch = DigitMap.StringToScalar(this._format.PercentSymbol, ch);
					}
					else if (ch == 44)
					{
						ch = DigitMap.StringToScalar(this._format.NumberGroupSeparator, ch);
					}
					else
					{
						ch = DigitMap.StringToScalar(this._format.NumberDecimalSeparator, ch);
					}
				}
				return ch;
			}
		}

		// Token: 0x0600112E RID: 4398 RVA: 0x000B2249 File Offset: 0x000B0849
		internal static int GetFallbackCharacter(int ch)
		{
			if (ch == 1643)
			{
				return 44;
			}
			if (ch == 1644)
			{
				return 1548;
			}
			if (ch != 3046)
			{
				return 0;
			}
			return 48;
		}

		// Token: 0x0600112F RID: 4399 RVA: 0x000B2274 File Offset: 0x000B0874
		private static int StringToScalar(string s, int defaultValue)
		{
			if (s.Length == 1)
			{
				return (int)s[0];
			}
			if (s.Length == 2 && DigitMap.IsHighSurrogate((int)s[0]) && DigitMap.IsLowSurrogate((int)s[1]))
			{
				return DigitMap.MakeUnicodeScalar((int)s[0], (int)s[1]);
			}
			return defaultValue;
		}

		// Token: 0x06001130 RID: 4400 RVA: 0x000B22CC File Offset: 0x000B08CC
		internal static bool IsHighSurrogate(int ch)
		{
			return ch >= 55296 && ch < 56320;
		}

		// Token: 0x06001131 RID: 4401 RVA: 0x000B22E0 File Offset: 0x000B08E0
		internal static bool IsLowSurrogate(int ch)
		{
			return ch >= 56320 && ch < 57344;
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x000B22F4 File Offset: 0x000B08F4
		internal static bool IsSurrogate(int ch)
		{
			return DigitMap.IsHighSurrogate(ch) || DigitMap.IsLowSurrogate(ch);
		}

		// Token: 0x06001133 RID: 4403 RVA: 0x000B2306 File Offset: 0x000B0906
		internal static int MakeUnicodeScalar(int hi, int lo)
		{
			return ((hi & 1023) << 10 | (lo & 1023)) + 65536;
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x000B2320 File Offset: 0x000B0920
		private static bool IsDigitOrSymbol(int ch)
		{
			return ch - 37 <= 20 && (2095745U >> ch - 37 & 1U) > 0U;
		}

		// Token: 0x04000BAD RID: 2989
		private NumberFormatInfo _format;

		// Token: 0x04000BAE RID: 2990
		private string[] _digits;
	}
}
