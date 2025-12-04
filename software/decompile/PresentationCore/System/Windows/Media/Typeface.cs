using System;
using System.Globalization;
using System.Windows.Media.TextFormatting;
using MS.Internal;
using MS.Internal.FontCache;
using MS.Internal.FontFace;
using MS.Internal.Text.TextInterface;
using MS.Internal.TextFormatting;

namespace System.Windows.Media
{
	// Token: 0x02000142 RID: 322
	public class Typeface
	{
		// Token: 0x060010D6 RID: 4310 RVA: 0x000B0F2F File Offset: 0x000AF52F
		public Typeface(string typefaceName) : this(new FontFamily(typefaceName), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal)
		{
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x000B0F4C File Offset: 0x000AF54C
		public Typeface(FontFamily fontFamily, FontStyle style, FontWeight weight, FontStretch stretch) : this(fontFamily, style, weight, stretch, FontFamily.FontFamilyGlobalUI)
		{
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x000B0F5E File Offset: 0x000AF55E
		public Typeface(FontFamily fontFamily, FontStyle style, FontWeight weight, FontStretch stretch, FontFamily fallbackFontFamily)
		{
			if (fontFamily == null)
			{
				throw new ArgumentNullException("fontFamily");
			}
			this._fontFamily = fontFamily;
			this._style = style;
			this._weight = weight;
			this._stretch = stretch;
			this._fallbackFontFamily = fallbackFontFamily;
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060010D9 RID: 4313 RVA: 0x000B0F99 File Offset: 0x000AF599
		public FontFamily FontFamily
		{
			get
			{
				return this._fontFamily;
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060010DA RID: 4314 RVA: 0x000B0FA1 File Offset: 0x000AF5A1
		public FontWeight Weight
		{
			get
			{
				return this._weight;
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060010DB RID: 4315 RVA: 0x000B0FA9 File Offset: 0x000AF5A9
		public FontStyle Style
		{
			get
			{
				return this._style;
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060010DC RID: 4316 RVA: 0x000B0FB1 File Offset: 0x000AF5B1
		public FontStretch Stretch
		{
			get
			{
				return this._stretch;
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060010DD RID: 4317 RVA: 0x000B0FB9 File Offset: 0x000AF5B9
		public bool IsObliqueSimulated
		{
			get
			{
				return (this.CachedTypeface.TypefaceMetrics.StyleSimulations & StyleSimulations.ItalicSimulation) > StyleSimulations.None;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060010DE RID: 4318 RVA: 0x000B0FD0 File Offset: 0x000AF5D0
		public bool IsBoldSimulated
		{
			get
			{
				return (this.CachedTypeface.TypefaceMetrics.StyleSimulations & StyleSimulations.BoldSimulation) > StyleSimulations.None;
			}
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x000B0FE7 File Offset: 0x000AF5E7
		public bool TryGetGlyphTypeface(out GlyphTypeface glyphTypeface)
		{
			glyphTypeface = (this.CachedTypeface.TypefaceMetrics as GlyphTypeface);
			return glyphTypeface != null;
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060010E0 RID: 4320 RVA: 0x000B1000 File Offset: 0x000AF600
		internal FontFamily FallbackFontFamily
		{
			get
			{
				return this._fallbackFontFamily;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060010E1 RID: 4321 RVA: 0x000B1008 File Offset: 0x000AF608
		public double XHeight
		{
			get
			{
				return this.CachedTypeface.TypefaceMetrics.XHeight;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060010E2 RID: 4322 RVA: 0x000B101A File Offset: 0x000AF61A
		public double CapsHeight
		{
			get
			{
				return this.CachedTypeface.TypefaceMetrics.CapsHeight;
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060010E3 RID: 4323 RVA: 0x000B102C File Offset: 0x000AF62C
		public double UnderlinePosition
		{
			get
			{
				return this.CachedTypeface.TypefaceMetrics.UnderlinePosition;
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060010E4 RID: 4324 RVA: 0x000B103E File Offset: 0x000AF63E
		public double UnderlineThickness
		{
			get
			{
				return this.CachedTypeface.TypefaceMetrics.UnderlineThickness;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x060010E5 RID: 4325 RVA: 0x000B1050 File Offset: 0x000AF650
		public double StrikethroughPosition
		{
			get
			{
				return this.CachedTypeface.TypefaceMetrics.StrikethroughPosition;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x060010E6 RID: 4326 RVA: 0x000B1062 File Offset: 0x000AF662
		public double StrikethroughThickness
		{
			get
			{
				return this.CachedTypeface.TypefaceMetrics.StrikethroughThickness;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x060010E7 RID: 4327 RVA: 0x000B1074 File Offset: 0x000AF674
		public LanguageSpecificStringDictionary FaceNames
		{
			get
			{
				return new LanguageSpecificStringDictionary(this.CachedTypeface.TypefaceMetrics.AdjustedFaceNames);
			}
		}

		// Token: 0x060010E8 RID: 4328 RVA: 0x000B108B File Offset: 0x000AF68B
		internal double Baseline(double emSize, double toReal, double pixelsPerDip, TextFormattingMode textFormattingMode)
		{
			return this.CachedTypeface.FirstFontFamily.Baseline(emSize, toReal, pixelsPerDip, textFormattingMode);
		}

		// Token: 0x060010E9 RID: 4329 RVA: 0x000B10A2 File Offset: 0x000AF6A2
		internal double LineSpacing(double emSize, double toReal, double pixelsPerDip, TextFormattingMode textFormattingMode)
		{
			return this.CachedTypeface.FirstFontFamily.LineSpacing(emSize, toReal, pixelsPerDip, textFormattingMode);
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x060010EA RID: 4330 RVA: 0x000B10B9 File Offset: 0x000AF6B9
		internal bool Symbol
		{
			get
			{
				return this.CachedTypeface.TypefaceMetrics.Symbol;
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x060010EB RID: 4331 RVA: 0x000B10CB File Offset: 0x000AF6CB
		internal bool NullFont
		{
			get
			{
				return this.CachedTypeface.NullFont;
			}
		}

		// Token: 0x060010EC RID: 4332 RVA: 0x000B10D8 File Offset: 0x000AF6D8
		internal GlyphTypeface TryGetGlyphTypeface()
		{
			return this.CachedTypeface.TypefaceMetrics as GlyphTypeface;
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x060010ED RID: 4333 RVA: 0x000B10EA File Offset: 0x000AF6EA
		internal FontStyle CanonicalStyle
		{
			get
			{
				return this.CachedTypeface.CanonicalStyle;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x060010EE RID: 4334 RVA: 0x000B10F7 File Offset: 0x000AF6F7
		internal FontWeight CanonicalWeight
		{
			get
			{
				return this.CachedTypeface.CanonicalWeight;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x060010EF RID: 4335 RVA: 0x000B1104 File Offset: 0x000AF704
		internal FontStretch CanonicalStretch
		{
			get
			{
				return this.CachedTypeface.CanonicalStretch;
			}
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x000B1114 File Offset: 0x000AF714
		internal bool CheckFastPathNominalGlyphs(CharacterBufferRange charBufferRange, double emSize, float pixelsPerDip, double scalingFactor, double widthMax, bool keepAWord, bool numberSubstitution, CultureInfo cultureInfo, TextFormattingMode textFormattingMode, bool isSideways, bool breakOnTabs, out int stringLengthFit)
		{
			stringLengthFit = 0;
			if (this.CachedTypeface.NullFont)
			{
				return false;
			}
			GlyphTypeface glyphTypeface = this.TryGetGlyphTypeface();
			if (glyphTypeface == null)
			{
				return false;
			}
			double num = 0.0;
			int num2 = 0;
			ushort blankGlyphIndex = glyphTypeface.BlankGlyphIndex;
			ushort num3 = blankGlyphIndex;
			ushort num4 = numberSubstitution ? 257 : 1;
			ushort num5 = 0;
			ushort num6 = 48;
			bool symbol = glyphTypeface.Symbol;
			if (symbol)
			{
				num4 = 0;
			}
			bool flag = widthMax == double.MaxValue;
			ushort[] ushorts = BufferCache.GetUShorts(charBufferRange.Length);
			GlyphMetrics[] array = flag ? null : BufferCache.GetGlyphMetrics(charBufferRange.Length);
			glyphTypeface.GetGlyphMetricsOptimized(charBufferRange, emSize, pixelsPerDip, ushorts, array, textFormattingMode, isSideways);
			double num7 = emSize / (double)glyphTypeface.DesignEmHeight;
			if (keepAWord)
			{
				for (;;)
				{
					char c = charBufferRange[num2++];
					if (c == '\n' || c == '\r' || (breakOnTabs && c == '\t'))
					{
						break;
					}
					num5 = Classification.CharAttributeOf((int)Classification.GetUnicodeClassUTF16(c)).Flags;
					num6 &= num5;
					num3 = ushorts[num2 - 1];
					if (!flag)
					{
						num += TextFormatterImp.RoundDip(array[num2 - 1].AdvanceWidth * num7, (double)pixelsPerDip, textFormattingMode) * scalingFactor;
					}
					if (num2 >= charBufferRange.Length || (num5 & num4) != 0 || (num3 <= 0 && !symbol))
					{
						goto IL_1C4;
					}
					if (num3 == blankGlyphIndex)
					{
						goto Block_13;
					}
				}
				num2--;
				Block_13:;
			}
			IL_1C4:
			while (num2 < charBufferRange.Length && (flag || num <= widthMax) && (num5 & num4) == 0 && (num3 > 0 || symbol))
			{
				char c2 = charBufferRange[num2++];
				if (c2 == '\n' || c2 == '\r' || (breakOnTabs && c2 == '\t'))
				{
					num2--;
					break;
				}
				num5 = Classification.CharAttributeOf((int)Classification.GetUnicodeClassUTF16(c2)).Flags;
				num6 &= num5;
				num3 = ushorts[num2 - 1];
				if (!flag)
				{
					num += TextFormatterImp.RoundDip(array[num2 - 1].AdvanceWidth * num7, (double)pixelsPerDip, textFormattingMode) * scalingFactor;
				}
			}
			BufferCache.ReleaseUShorts(ushorts);
			BufferCache.ReleaseGlyphMetrics(array);
			if (symbol)
			{
				stringLengthFit = num2;
				return true;
			}
			if (num3 == 0)
			{
				return false;
			}
			if ((num5 & num4) != 0 && --num2 <= 0)
			{
				return false;
			}
			stringLengthFit = num2;
			TypographyAvailabilities typographyAvailabilities = glyphTypeface.FontFaceLayoutInfo.TypographyAvailabilities;
			if ((num6 & 16) != 0)
			{
				return (typographyAvailabilities & (TypographyAvailabilities.FastTextTypographyAvailable | TypographyAvailabilities.FastTextMajorLanguageLocalizedFormAvailable)) == TypographyAvailabilities.None && ((typographyAvailabilities & TypographyAvailabilities.FastTextExtraLanguageLocalizedFormAvailable) == TypographyAvailabilities.None || MajorLanguages.Contains(cultureInfo));
			}
			if ((num6 & 32) != 0)
			{
				return (typographyAvailabilities & TypographyAvailabilities.IdeoTypographyAvailable) == TypographyAvailabilities.None;
			}
			return (typographyAvailabilities & TypographyAvailabilities.Available) == TypographyAvailabilities.None;
		}

		// Token: 0x060010F1 RID: 4337 RVA: 0x000B138C File Offset: 0x000AF98C
		internal void GetCharacterNominalWidthsAndIdealWidth(CharacterBufferRange charBufferRange, double emSize, float pixelsPerDip, double toIdeal, TextFormattingMode textFormattingMode, bool isSideways, out int[] nominalWidths)
		{
			int num;
			this.GetCharacterNominalWidthsAndIdealWidth(charBufferRange, emSize, pixelsPerDip, toIdeal, textFormattingMode, isSideways, out nominalWidths, out num);
		}

		// Token: 0x060010F2 RID: 4338 RVA: 0x000B13AC File Offset: 0x000AF9AC
		internal void GetCharacterNominalWidthsAndIdealWidth(CharacterBufferRange charBufferRange, double emSize, float pixelsPerDip, double toIdeal, TextFormattingMode textFormattingMode, bool isSideways, out int[] nominalWidths, out int idealWidth)
		{
			GlyphTypeface glyphTypeface = this.TryGetGlyphTypeface();
			Invariant.Assert(glyphTypeface != null);
			GlyphMetrics[] glyphMetrics = BufferCache.GetGlyphMetrics(charBufferRange.Length);
			glyphTypeface.GetGlyphMetricsOptimized(charBufferRange, emSize, pixelsPerDip, textFormattingMode, isSideways, glyphMetrics);
			nominalWidths = new int[charBufferRange.Length];
			idealWidth = 0;
			if (TextFormattingMode.Display == textFormattingMode)
			{
				double num = emSize / (double)glyphTypeface.DesignEmHeight;
				for (int i = 0; i < charBufferRange.Length; i++)
				{
					nominalWidths[i] = (int)Math.Round(TextFormatterImp.RoundDipForDisplayMode(glyphMetrics[i].AdvanceWidth * num, (double)pixelsPerDip) * toIdeal);
					idealWidth += nominalWidths[i];
				}
			}
			else
			{
				double num2 = emSize * toIdeal / (double)glyphTypeface.DesignEmHeight;
				for (int j = 0; j < charBufferRange.Length; j++)
				{
					nominalWidths[j] = (int)Math.Round(glyphMetrics[j].AdvanceWidth * num2);
					idealWidth += nominalWidths[j];
				}
			}
			BufferCache.ReleaseGlyphMetrics(glyphMetrics);
		}

		// Token: 0x060010F3 RID: 4339 RVA: 0x000B14A0 File Offset: 0x000AFAA0
		public override int GetHashCode()
		{
			int hash = this._fontFamily.GetHashCode();
			if (this._fallbackFontFamily != null)
			{
				hash = HashFn.HashMultiply(hash) + this._fallbackFontFamily.GetHashCode();
			}
			hash = HashFn.HashMultiply(hash) + this._style.GetHashCode();
			hash = HashFn.HashMultiply(hash) + this._weight.GetHashCode();
			hash = HashFn.HashMultiply(hash) + this._stretch.GetHashCode();
			return HashFn.HashScramble(hash);
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x000B1528 File Offset: 0x000AFB28
		public override bool Equals(object o)
		{
			Typeface typeface = o as Typeface;
			return typeface != null && (this._style == typeface._style && this._weight == typeface._weight && this._stretch == typeface._stretch && this._fontFamily.Equals(typeface._fontFamily)) && this.CompareFallbackFontFamily(typeface._fallbackFontFamily);
		}

		// Token: 0x060010F5 RID: 4341 RVA: 0x000B159B File Offset: 0x000AFB9B
		internal bool CompareFallbackFontFamily(FontFamily fallbackFontFamily)
		{
			if (fallbackFontFamily == null || this._fallbackFontFamily == null)
			{
				return fallbackFontFamily == this._fallbackFontFamily;
			}
			return this._fallbackFontFamily.Equals(fallbackFontFamily);
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x060010F6 RID: 4342 RVA: 0x000B15C0 File Offset: 0x000AFBC0
		private CachedTypeface CachedTypeface
		{
			get
			{
				if (this._cachedTypeface == null)
				{
					CachedTypeface cachedTypeface = TypefaceMetricsCache.ReadonlyLookup(this) as CachedTypeface;
					if (cachedTypeface == null)
					{
						cachedTypeface = this.ConstructCachedTypeface();
						TypefaceMetricsCache.Add(this, cachedTypeface);
					}
					this._cachedTypeface = cachedTypeface;
				}
				return this._cachedTypeface;
			}
		}

		// Token: 0x060010F7 RID: 4343 RVA: 0x000B1600 File Offset: 0x000AFC00
		private CachedTypeface ConstructCachedTypeface()
		{
			FontStyle style = this._style;
			FontWeight weight = this._weight;
			FontStretch stretch = this._stretch;
			FontFamily fontFamily = this.FontFamily;
			IFontFamily fontFamily2 = fontFamily.FindFirstFontFamilyAndFace(ref style, ref weight, ref stretch);
			if (fontFamily2 == null)
			{
				if (this.FallbackFontFamily != null)
				{
					fontFamily = this.FallbackFontFamily;
					fontFamily2 = fontFamily.FindFirstFontFamilyAndFace(ref style, ref weight, ref stretch);
				}
				if (fontFamily2 == null)
				{
					fontFamily = null;
					fontFamily2 = FontFamily.LookupFontFamily(FontFamily.NullFontFamilyCanonicalName);
				}
			}
			if (fontFamily != null && fontFamily.Source != null)
			{
				IFontFamily fontFamily3 = TypefaceMetricsCache.ReadonlyLookup(fontFamily.FamilyIdentifier) as IFontFamily;
				if (fontFamily3 != null)
				{
					fontFamily2 = fontFamily3;
				}
				else
				{
					TypefaceMetricsCache.Add(fontFamily.FamilyIdentifier, fontFamily2);
				}
			}
			ITypefaceMetrics typefaceMetrics = fontFamily2.GetTypefaceMetrics(style, weight, stretch);
			return new CachedTypeface(style, weight, stretch, fontFamily2, typefaceMetrics, fontFamily == null);
		}

		// Token: 0x04000B97 RID: 2967
		private FontFamily _fontFamily;

		// Token: 0x04000B98 RID: 2968
		private FontStyle _style;

		// Token: 0x04000B99 RID: 2969
		private FontWeight _weight;

		// Token: 0x04000B9A RID: 2970
		private FontStretch _stretch;

		// Token: 0x04000B9B RID: 2971
		private FontFamily _fallbackFontFamily;

		// Token: 0x04000B9C RID: 2972
		private CachedTypeface _cachedTypeface;
	}
}
