using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows.Markup;
using MS.Internal;
using MS.Internal.FontCache;
using MS.Internal.FontFace;
using MS.Internal.PresentationCore;
using MS.Internal.Shaping;

namespace System.Windows.Media
{
	// Token: 0x02000144 RID: 324
	[Localizability(LocalizationCategory.Font)]
	[ValueSerializer(typeof(FontFamilyValueSerializer))]
	[TypeConverter(typeof(FontFamilyConverter))]
	public class FontFamily
	{
		// Token: 0x06001105 RID: 4357 RVA: 0x000B1B08 File Offset: 0x000B0108
		public FontFamily(string familyName) : this(null, familyName)
		{
		}

		// Token: 0x06001106 RID: 4358 RVA: 0x000B1B14 File Offset: 0x000B0114
		public FontFamily(Uri baseUri, string familyName)
		{
			if (familyName == null)
			{
				throw new ArgumentNullException("familyName");
			}
			if (baseUri != null && !baseUri.IsAbsoluteUri)
			{
				throw new ArgumentException(SR.Get("UriNotAbsolute"), "baseUri");
			}
			this._familyIdentifier = new FontFamilyIdentifier(familyName, baseUri);
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x000B1B68 File Offset: 0x000B0168
		internal FontFamily(FontFamilyIdentifier familyIdentifier)
		{
			this._familyIdentifier = familyIdentifier;
		}

		// Token: 0x06001108 RID: 4360 RVA: 0x000B1B77 File Offset: 0x000B0177
		public FontFamily()
		{
			this._familyIdentifier = new FontFamilyIdentifier(null, null);
			this._firstFontFamily = new CompositeFontFamily();
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06001109 RID: 4361 RVA: 0x000B1B98 File Offset: 0x000B0198
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public LanguageSpecificStringDictionary FamilyNames
		{
			get
			{
				CompositeFontFamily compositeFontFamily = this.FirstFontFamily as CompositeFontFamily;
				if (compositeFontFamily != null)
				{
					return compositeFontFamily.FamilyNames;
				}
				return new LanguageSpecificStringDictionary(this.FirstFontFamily.Names);
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x0600110A RID: 4362 RVA: 0x000B1BCC File Offset: 0x000B01CC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public FamilyTypefaceCollection FamilyTypefaces
		{
			get
			{
				CompositeFontFamily compositeFontFamily = this.FirstFontFamily as CompositeFontFamily;
				if (compositeFontFamily != null)
				{
					return compositeFontFamily.FamilyTypefaces;
				}
				return new FamilyTypefaceCollection(this.FirstFontFamily.GetTypefaces(this._familyIdentifier));
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x0600110B RID: 4363 RVA: 0x000B1C08 File Offset: 0x000B0208
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public FontFamilyMapCollection FamilyMaps
		{
			get
			{
				CompositeFontFamily compositeFontFamily = this.FirstFontFamily as CompositeFontFamily;
				if (compositeFontFamily != null)
				{
					return compositeFontFamily.FamilyMaps;
				}
				if (FontFamily._emptyFamilyMaps == null)
				{
					FontFamily._emptyFamilyMaps = new FontFamilyMapCollection(null);
				}
				return FontFamily._emptyFamilyMaps;
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x0600110C RID: 4364 RVA: 0x000B1C42 File Offset: 0x000B0242
		public string Source
		{
			get
			{
				return this._familyIdentifier.Source;
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x0600110D RID: 4365 RVA: 0x000B1C4F File Offset: 0x000B024F
		public Uri BaseUri
		{
			get
			{
				return this._familyIdentifier.BaseUri;
			}
		}

		// Token: 0x0600110E RID: 4366 RVA: 0x000B1C5C File Offset: 0x000B025C
		public override string ToString()
		{
			string source = this._familyIdentifier.Source;
			if (source == null)
			{
				return string.Empty;
			}
			return source;
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x0600110F RID: 4367 RVA: 0x000B1C7F File Offset: 0x000B027F
		internal FontFamilyIdentifier FamilyIdentifier
		{
			get
			{
				return this._familyIdentifier;
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06001110 RID: 4368 RVA: 0x000B1C87 File Offset: 0x000B0287
		// (set) Token: 0x06001111 RID: 4369 RVA: 0x000B1C94 File Offset: 0x000B0294
		public double Baseline
		{
			get
			{
				return this.FirstFontFamily.BaselineDesign;
			}
			set
			{
				this.VerifyMutable().SetBaseline(value);
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06001112 RID: 4370 RVA: 0x000B1CA2 File Offset: 0x000B02A2
		// (set) Token: 0x06001113 RID: 4371 RVA: 0x000B1CAF File Offset: 0x000B02AF
		public double LineSpacing
		{
			get
			{
				return this.FirstFontFamily.LineSpacingDesign;
			}
			set
			{
				this.VerifyMutable().SetLineSpacing(value);
			}
		}

		// Token: 0x06001114 RID: 4372 RVA: 0x000B1CBD File Offset: 0x000B02BD
		internal double GetLineSpacingForDisplayMode(double emSize, double pixelsPerDip)
		{
			return this.FirstFontFamily.LineSpacing(emSize, 1.0, pixelsPerDip, TextFormattingMode.Display);
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x000B1CD6 File Offset: 0x000B02D6
		[CLSCompliant(false)]
		public ICollection<Typeface> GetTypefaces()
		{
			return this.FirstFontFamily.GetTypefaces(this._familyIdentifier);
		}

		// Token: 0x06001116 RID: 4374 RVA: 0x000B1CE9 File Offset: 0x000B02E9
		public override int GetHashCode()
		{
			if (this._familyIdentifier.Source != null)
			{
				return this._familyIdentifier.GetHashCode();
			}
			return base.GetHashCode();
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x000B1D10 File Offset: 0x000B0310
		public override bool Equals(object o)
		{
			FontFamily fontFamily = o as FontFamily;
			if (fontFamily == null)
			{
				return false;
			}
			if (this._familyIdentifier.Source != null)
			{
				return this._familyIdentifier.Equals(fontFamily._familyIdentifier);
			}
			return base.Equals(o);
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x000B1D4F File Offset: 0x000B034F
		private CompositeFontFamily VerifyMutable()
		{
			CompositeFontFamily compositeFontFamily = this._firstFontFamily as CompositeFontFamily;
			if (compositeFontFamily == null)
			{
				throw new NotSupportedException(SR.Get("FontFamily_ReadOnly"));
			}
			return compositeFontFamily;
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06001119 RID: 4377 RVA: 0x000B1D70 File Offset: 0x000B0370
		internal IFontFamily FirstFontFamily
		{
			get
			{
				IFontFamily fontFamily = this._firstFontFamily;
				if (fontFamily == null)
				{
					this._familyIdentifier.Canonicalize();
					fontFamily = (TypefaceMetricsCache.ReadonlyLookup(this.FamilyIdentifier) as IFontFamily);
					if (fontFamily == null)
					{
						FontStyle normal = FontStyles.Normal;
						FontWeight normal2 = FontWeights.Normal;
						FontStretch normal3 = FontStretches.Normal;
						fontFamily = this.FindFirstFontFamilyAndFace(ref normal, ref normal2, ref normal3);
						if (fontFamily == null)
						{
							fontFamily = FontFamily.LookupFontFamily(FontFamily.NullFontFamilyCanonicalName);
							Invariant.Assert(fontFamily != null);
						}
						TypefaceMetricsCache.Add(this.FamilyIdentifier, fontFamily);
					}
					this._firstFontFamily = fontFamily;
				}
				return fontFamily;
			}
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x000B1DFC File Offset: 0x000B03FC
		internal static IFontFamily FindFontFamilyFromFriendlyNameList(string friendlyNameList)
		{
			IFontFamily fontFamily = null;
			FontFamilyIdentifier fontFamilyIdentifier = new FontFamilyIdentifier(friendlyNameList, null);
			int num = 0;
			int count = fontFamilyIdentifier.Count;
			while (fontFamily == null && num < count)
			{
				fontFamily = FontFamily.LookupFontFamily(fontFamilyIdentifier[num]);
				num++;
			}
			if (fontFamily == null)
			{
				fontFamily = FontFamily.LookupFontFamily(FontFamily.NullFontFamilyCanonicalName);
				Invariant.Assert(fontFamily != null);
			}
			return fontFamily;
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x000B1E54 File Offset: 0x000B0454
		internal static IFontFamily SafeLookupFontFamily(CanonicalFontFamilyReference canonicalName, out bool nullFont)
		{
			nullFont = false;
			IFontFamily fontFamily = FontFamily.LookupFontFamily(canonicalName);
			if (fontFamily == null)
			{
				nullFont = true;
				fontFamily = FontFamily.LookupFontFamily(FontFamily.NullFontFamilyCanonicalName);
				Invariant.Assert(fontFamily != null, "Unable to create null font family");
			}
			return fontFamily;
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x000B1E8C File Offset: 0x000B048C
		internal static IFontFamily LookupFontFamily(CanonicalFontFamilyReference canonicalName)
		{
			FontStyle normal = FontStyles.Normal;
			FontWeight normal2 = FontWeights.Normal;
			FontStretch normal3 = FontStretches.Normal;
			return FontFamily.LookupFontFamilyAndFace(canonicalName, ref normal, ref normal2, ref normal3);
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x000B1EB7 File Offset: 0x000B04B7
		private static FamilyCollection PreCreateDefaultFamilyCollection()
		{
			return FamilyCollection.FromWindowsFonts(Util.WindowsFontsUriObject);
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x000B1EC4 File Offset: 0x000B04C4
		internal IFontFamily FindFirstFontFamilyAndFace(ref FontStyle style, ref FontWeight weight, ref FontStretch stretch)
		{
			if (this._familyIdentifier.Source == null)
			{
				Invariant.Assert(this._firstFontFamily != null, "Unnamed FontFamily should have a non-null first font family");
				return this._firstFontFamily;
			}
			IFontFamily fontFamily = null;
			this._familyIdentifier.Canonicalize();
			int num = 0;
			int count = this._familyIdentifier.Count;
			while (fontFamily == null && num < count)
			{
				fontFamily = FontFamily.LookupFontFamilyAndFace(this._familyIdentifier[num], ref style, ref weight, ref stretch);
				num++;
			}
			return fontFamily;
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x000B1F38 File Offset: 0x000B0538
		internal static IFontFamily LookupFontFamilyAndFace(CanonicalFontFamilyReference canonicalFamilyReference, ref FontStyle style, ref FontWeight weight, ref FontStretch stretch)
		{
			if (canonicalFamilyReference == null || canonicalFamilyReference == CanonicalFontFamilyReference.Unresolved)
			{
				return null;
			}
			try
			{
				FamilyCollection familyCollection;
				if (canonicalFamilyReference.LocationUri == null && canonicalFamilyReference.EscapedFileName == null)
				{
					familyCollection = FontFamily._defaultFamilyCollection;
				}
				else if (canonicalFamilyReference.LocationUri != null)
				{
					familyCollection = FamilyCollection.FromUri(canonicalFamilyReference.LocationUri);
				}
				else
				{
					familyCollection = FamilyCollection.FromWindowsFonts(new Uri(Util.WindowsFontsUriObject, canonicalFamilyReference.EscapedFileName));
				}
				return familyCollection.LookupFamily(canonicalFamilyReference.FamilyName, ref style, ref weight, ref stretch);
			}
			catch (FileFormatException)
			{
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
			catch (ArgumentException)
			{
			}
			catch (NotSupportedException)
			{
			}
			catch (UriFormatException)
			{
			}
			return null;
		}

		// Token: 0x04000BA3 RID: 2979
		private FontFamilyIdentifier _familyIdentifier;

		// Token: 0x04000BA4 RID: 2980
		private IFontFamily _firstFontFamily;

		// Token: 0x04000BA5 RID: 2981
		internal static readonly CanonicalFontFamilyReference NullFontFamilyCanonicalName = CanonicalFontFamilyReference.Create(null, "#ARIAL");

		// Token: 0x04000BA6 RID: 2982
		internal const string GlobalUI = "#GLOBAL USER INTERFACE";

		// Token: 0x04000BA7 RID: 2983
		internal static FontFamily FontFamilyGlobalUI = new FontFamily("#GLOBAL USER INTERFACE");

		// Token: 0x04000BA8 RID: 2984
		private static volatile FamilyCollection _defaultFamilyCollection = FontFamily.PreCreateDefaultFamilyCollection();

		// Token: 0x04000BA9 RID: 2985
		private static FontFamilyMapCollection _emptyFamilyMaps = null;
	}
}
