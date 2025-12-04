using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace dnSpy.Culture
{
	// Token: 0x020006B3 RID: 1715
	internal sealed class LanguageInfoComparer : IComparer<LanguageInfo>
	{
		// Token: 0x06003402 RID: 13314 RVA: 0x000D05F8 File Offset: 0x000CE7F8
		public int Compare([AllowNull] LanguageInfo x, [AllowNull] LanguageInfo y)
		{
			if (x == y)
			{
				return 0;
			}
			if (x == null)
			{
				return -1;
			}
			if (y == null)
			{
				return 1;
			}
			int o = LanguageInfoComparer.ToNumber(x.Type).CompareTo(LanguageInfoComparer.ToNumber(y.Type));
			if (o != 0)
			{
				return o;
			}
			if (x.Type == LanguageType.CultureInfo)
			{
				StringComparer currentCultureIgnoreCase = StringComparer.CurrentCultureIgnoreCase;
				CultureInfo cultureInfo = x.CultureInfo;
				string x2 = (cultureInfo != null) ? cultureInfo.NativeName : null;
				CultureInfo cultureInfo2 = y.CultureInfo;
				o = currentCultureIgnoreCase.Compare(x2, (cultureInfo2 != null) ? cultureInfo2.NativeName : null);
				if (o != 0)
				{
					return o;
				}
			}
			return 0;
		}

		// Token: 0x06003403 RID: 13315 RVA: 0x000D0677 File Offset: 0x000CE877
		private static int ToNumber(LanguageType type)
		{
			if (type == LanguageType.SystemLanguage)
			{
				return 0;
			}
			if (type != LanguageType.CultureInfo)
			{
				throw new InvalidOperationException();
			}
			return 1;
		}

		// Token: 0x04001438 RID: 5176
		public static readonly LanguageInfoComparer Instance = new LanguageInfoComparer();
	}
}
