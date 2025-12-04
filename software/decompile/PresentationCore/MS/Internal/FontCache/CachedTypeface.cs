using System;
using System.Windows;
using MS.Internal.FontFace;

namespace MS.Internal.FontCache
{
	// Token: 0x020002CB RID: 715
	internal class CachedTypeface
	{
		// Token: 0x06001E76 RID: 7798 RVA: 0x000E4664 File Offset: 0x000E2C64
		internal CachedTypeface(FontStyle canonicalStyle, FontWeight canonicalWeight, FontStretch canonicalStretch, IFontFamily firstFontFamily, ITypefaceMetrics typefaceMetrics, bool nullFont)
		{
			this._canonicalStyle = canonicalStyle;
			this._canonicalWeight = canonicalWeight;
			this._canonicalStretch = canonicalStretch;
			Invariant.Assert(firstFontFamily != null && typefaceMetrics != null);
			this._firstFontFamily = firstFontFamily;
			this._typefaceMetrics = typefaceMetrics;
			this._nullFont = nullFont;
		}

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06001E77 RID: 7799 RVA: 0x000E46B5 File Offset: 0x000E2CB5
		internal FontStyle CanonicalStyle
		{
			get
			{
				return this._canonicalStyle;
			}
		}

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06001E78 RID: 7800 RVA: 0x000E46BD File Offset: 0x000E2CBD
		internal FontWeight CanonicalWeight
		{
			get
			{
				return this._canonicalWeight;
			}
		}

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06001E79 RID: 7801 RVA: 0x000E46C5 File Offset: 0x000E2CC5
		internal FontStretch CanonicalStretch
		{
			get
			{
				return this._canonicalStretch;
			}
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06001E7A RID: 7802 RVA: 0x000E46CD File Offset: 0x000E2CCD
		internal IFontFamily FirstFontFamily
		{
			get
			{
				return this._firstFontFamily;
			}
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06001E7B RID: 7803 RVA: 0x000E46D5 File Offset: 0x000E2CD5
		internal ITypefaceMetrics TypefaceMetrics
		{
			get
			{
				return this._typefaceMetrics;
			}
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06001E7C RID: 7804 RVA: 0x000E46DD File Offset: 0x000E2CDD
		internal bool NullFont
		{
			get
			{
				return this._nullFont;
			}
		}

		// Token: 0x040014AD RID: 5293
		private FontStyle _canonicalStyle;

		// Token: 0x040014AE RID: 5294
		private FontWeight _canonicalWeight;

		// Token: 0x040014AF RID: 5295
		private FontStretch _canonicalStretch;

		// Token: 0x040014B0 RID: 5296
		private IFontFamily _firstFontFamily;

		// Token: 0x040014B1 RID: 5297
		private ITypefaceMetrics _typefaceMetrics;

		// Token: 0x040014B2 RID: 5298
		private bool _nullFont;
	}
}
