using System;
using System.Globalization;
using System.Windows.Markup;
using MS.Internal.PresentationCore;

namespace MS.Internal.TextFormatting
{
	// Token: 0x020001FE RID: 510
	internal static class CultureMapper
	{
		// Token: 0x0600185D RID: 6237 RVA: 0x000CD21C File Offset: 0x000CB81C
		public static CultureInfo GetSpecificCulture(CultureInfo runCulture)
		{
			CultureInfo cultureInfo = TypeConverterHelper.InvariantEnglishUS;
			if (runCulture != null)
			{
				CultureMapper.CachedCultureMap cachedCultureMap = CultureMapper._cachedCultureMap;
				if (cachedCultureMap != null && cachedCultureMap.OriginalCulture == runCulture)
				{
					return cachedCultureMap.SpecificCulture;
				}
				if (runCulture != CultureInfo.InvariantCulture)
				{
					if (!runCulture.IsNeutralCulture)
					{
						cultureInfo = runCulture;
					}
					else
					{
						string name = runCulture.Name;
						if (!string.IsNullOrEmpty(name))
						{
							try
							{
								cultureInfo = SafeSecurityHelper.GetCultureInfoByIetfLanguageTag(CultureInfo.CreateSpecificCulture(name).IetfLanguageTag);
							}
							catch (ArgumentException)
							{
								cultureInfo = TypeConverterHelper.InvariantEnglishUS;
							}
						}
					}
				}
				CultureMapper._cachedCultureMap = new CultureMapper.CachedCultureMap(runCulture, cultureInfo);
			}
			return cultureInfo;
		}

		// Token: 0x04000F4D RID: 3917
		private static CultureMapper.CachedCultureMap _cachedCultureMap;

		// Token: 0x020001FF RID: 511
		private class CachedCultureMap
		{
			// Token: 0x0600185E RID: 6238 RVA: 0x000CD2A8 File Offset: 0x000CB8A8
			public CachedCultureMap(CultureInfo originalCulture, CultureInfo specificCulture)
			{
				this._originalCulture = originalCulture;
				this._specificCulture = specificCulture;
			}

			// Token: 0x170003F2 RID: 1010
			// (get) Token: 0x0600185F RID: 6239 RVA: 0x000CD2BE File Offset: 0x000CB8BE
			public CultureInfo OriginalCulture
			{
				get
				{
					return this._originalCulture;
				}
			}

			// Token: 0x170003F3 RID: 1011
			// (get) Token: 0x06001860 RID: 6240 RVA: 0x000CD2C6 File Offset: 0x000CB8C6
			public CultureInfo SpecificCulture
			{
				get
				{
					return this._specificCulture;
				}
			}

			// Token: 0x04000F4E RID: 3918
			private CultureInfo _originalCulture;

			// Token: 0x04000F4F RID: 3919
			private CultureInfo _specificCulture;
		}
	}
}
