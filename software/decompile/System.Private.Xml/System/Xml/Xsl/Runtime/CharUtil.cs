using System;
using System.Globalization;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004D5 RID: 1237
	internal static class CharUtil
	{
		// Token: 0x0600317F RID: 12671 RVA: 0x0016DEB0 File Offset: 0x0016CAB0
		public static bool IsAlphaNumeric(char ch)
		{
			int unicodeCategory = (int)CharUnicodeInfo.GetUnicodeCategory(ch);
			return unicodeCategory <= 4 || (unicodeCategory <= 10 && unicodeCategory >= 8);
		}

		// Token: 0x06003180 RID: 12672 RVA: 0x0016DED8 File Offset: 0x0016CAD8
		public static bool IsDecimalDigitOne(char ch)
		{
			int unicodeCategory = (int)CharUnicodeInfo.GetUnicodeCategory(ch -= '\u0001');
			return unicodeCategory == 8 && char.GetNumericValue(ch) == 0.0;
		}
	}
}
