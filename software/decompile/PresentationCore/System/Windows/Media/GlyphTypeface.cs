using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Markup;
using System.Windows.Media.Composition;
using System.Windows.Media.TextFormatting;
using MS.Internal;
using MS.Internal.FontCache;
using MS.Internal.FontFace;
using MS.Internal.PresentationCore;
using MS.Internal.Text.TextInterface;
using MS.Internal.TextFormatting;
using MS.Win32.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x02000177 RID: 375
	public class GlyphTypeface : ITypefaceMetrics, ISupportInitialize
	{
		// Token: 0x06001282 RID: 4738 RVA: 0x00084533 File Offset: 0x00082B33
		public GlyphTypeface()
		{
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x000B6D93 File Offset: 0x000B5393
		public GlyphTypeface(Uri typefaceSource) : this(typefaceSource, StyleSimulations.None)
		{
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x000B6D9D File Offset: 0x000B539D
		public GlyphTypeface(Uri typefaceSource, StyleSimulations styleSimulations)
		{
			this.Initialize(typefaceSource, styleSimulations);
		}

		// Token: 0x06001285 RID: 4741 RVA: 0x000B6DB0 File Offset: 0x000B53B0
		internal GlyphTypeface(Font font)
		{
			StyleSimulations simulationFlags = (StyleSimulations)font.SimulationFlags;
			this._font = font;
			FontFace fontFace = this._font.GetFontFace();
			string uriPath;
			try
			{
				using (FontFile fileZero = fontFace.GetFileZero())
				{
					uriPath = fileZero.GetUriPath();
				}
				this._originalUri = new SecurityCriticalDataClass<Uri>(Util.CombineUriWithFaceIndex(uriPath, checked((int)fontFace.Index)));
			}
			finally
			{
				fontFace.Release();
			}
			Uri fontUri = new Uri(uriPath);
			this._fontFace = new FontFaceLayoutInfo(font);
			this._fontSource = new FontSource(fontUri, true);
			Invariant.Assert(simulationFlags == StyleSimulations.None || simulationFlags == StyleSimulations.ItalicSimulation || simulationFlags == StyleSimulations.BoldSimulation || simulationFlags == StyleSimulations.BoldItalicSimulation);
			this._styleSimulations = simulationFlags;
			this._initializationState = GlyphTypeface.InitializationState.IsInitialized;
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x000B6E80 File Offset: 0x000B5480
		private void Initialize(Uri typefaceSource, StyleSimulations styleSimulations)
		{
			if (typefaceSource == null)
			{
				throw new ArgumentNullException("typefaceSource");
			}
			if (!typefaceSource.IsAbsoluteUri)
			{
				throw new ArgumentException(SR.Get("UriNotAbsolute"), "typefaceSource");
			}
			this._originalUri = new SecurityCriticalDataClass<Uri>(typefaceSource);
			Uri uri;
			int faceIndex;
			Util.SplitFontFaceIndex(typefaceSource, out uri, out faceIndex);
			if (styleSimulations != StyleSimulations.None && styleSimulations != StyleSimulations.ItalicSimulation && styleSimulations != StyleSimulations.BoldSimulation && styleSimulations != StyleSimulations.BoldItalicSimulation)
			{
				throw new InvalidEnumArgumentException("styleSimulations", (int)styleSimulations, typeof(StyleSimulations));
			}
			this._styleSimulations = styleSimulations;
			FontCollection fontCollectionFromFile = DWriteFactory.GetFontCollectionFromFile(uri);
			using (FontFace fontFace = DWriteFactory.Instance.CreateFontFace(uri, (uint)faceIndex, (FontSimulations)styleSimulations))
			{
				if (fontFace == null)
				{
					throw new FileFormatException(typefaceSource);
				}
				this._font = fontCollectionFromFile.GetFontFromFontFace(fontFace);
			}
			this._fontFace = new FontFaceLayoutInfo(this._font);
			this._fontSource = new FontSource(uri, true);
			this._initializationState = GlyphTypeface.InitializationState.IsInitialized;
		}

		// Token: 0x06001287 RID: 4743 RVA: 0x000B6F70 File Offset: 0x000B5570
		public override int GetHashCode()
		{
			this.CheckInitialized();
			return this._originalUri.Value.GetHashCode() ^ (int)this.StyleSimulations;
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x000B6F90 File Offset: 0x000B5590
		public override bool Equals(object o)
		{
			this.CheckInitialized();
			GlyphTypeface glyphTypeface = o as GlyphTypeface;
			return glyphTypeface != null && this.StyleSimulations == glyphTypeface.StyleSimulations && this._originalUri.Value == glyphTypeface._originalUri.Value;
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x000B6FDA File Offset: 0x000B55DA
		[CLSCompliant(false)]
		public Geometry GetGlyphOutline(ushort glyphIndex, double renderingEmSize, double hintingEmSize)
		{
			this.CheckInitialized();
			return this.ComputeGlyphOutline(glyphIndex, false, renderingEmSize);
		}

		// Token: 0x0600128A RID: 4746 RVA: 0x000B6FEC File Offset: 0x000B55EC
		[CLSCompliant(false)]
		public byte[] ComputeSubset(ICollection<ushort> glyphs)
		{
			this.CheckInitialized();
			if (glyphs == null)
			{
				throw new ArgumentNullException("glyphs");
			}
			if (glyphs.Count <= 0)
			{
				throw new ArgumentException(SR.Get("CollectionNumberOfElementsMustBeGreaterThanZero"), "glyphs");
			}
			if (glyphs.Count > 65535)
			{
				throw new ArgumentException(SR.Get("CollectionNumberOfElementsMustBeLessOrEqualTo", new object[]
				{
					ushort.MaxValue
				}), "glyphs");
			}
			UnmanagedMemoryStream unmanagedStream = this.FontSource.GetUnmanagedStream();
			byte[] result;
			try
			{
				TrueTypeFontDriver trueTypeFontDriver = new TrueTypeFontDriver(unmanagedStream, this._originalUri.Value);
				trueTypeFontDriver.SetFace(this.FaceIndex);
				result = trueTypeFontDriver.ComputeFontSubset(glyphs);
			}
			catch (SEHException e)
			{
				throw Util.ConvertInPageException(this.FontSource, e);
			}
			finally
			{
				unmanagedStream.Close();
			}
			return result;
		}

		// Token: 0x0600128B RID: 4747 RVA: 0x000B70C4 File Offset: 0x000B56C4
		public Stream GetFontStream()
		{
			this.CheckInitialized();
			return this.FontSource.GetStream();
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x0600128C RID: 4748 RVA: 0x000B70D7 File Offset: 0x000B56D7
		// (set) Token: 0x0600128D RID: 4749 RVA: 0x000B70EC File Offset: 0x000B56EC
		public Uri FontUri
		{
			get
			{
				this.CheckInitialized();
				return this._originalUri.Value;
			}
			set
			{
				this.CheckInitializing();
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (!value.IsAbsoluteUri)
				{
					throw new ArgumentException(SR.Get("UriNotAbsolute"), "value");
				}
				this._originalUri = new SecurityCriticalDataClass<Uri>(value);
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x0600128E RID: 4750 RVA: 0x000B713C File Offset: 0x000B573C
		public IDictionary<CultureInfo, string> FamilyNames
		{
			get
			{
				this.CheckInitialized();
				LocalizedStrings result;
				if (this._font.GetInformationalStrings(InformationalStringID.PreferredFamilyNames, out result) || this._font.GetInformationalStrings(InformationalStringID.WIN32FamilyNames, out result))
				{
					return result;
				}
				return null;
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x0600128F RID: 4751 RVA: 0x000B7174 File Offset: 0x000B5774
		public IDictionary<CultureInfo, string> FaceNames
		{
			get
			{
				this.CheckInitialized();
				LocalizedStrings result;
				if (this._font.GetInformationalStrings(InformationalStringID.PreferredSubFamilyNames, out result) || this._font.GetInformationalStrings(InformationalStringID.Win32SubFamilyNames, out result))
				{
					return result;
				}
				return null;
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06001290 RID: 4752 RVA: 0x000B71AC File Offset: 0x000B57AC
		public IDictionary<CultureInfo, string> Win32FamilyNames
		{
			get
			{
				this.CheckInitialized();
				return this.GetFontInfo(InformationalStringID.WIN32FamilyNames);
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06001291 RID: 4753 RVA: 0x000B71BC File Offset: 0x000B57BC
		IDictionary<XmlLanguage, string> ITypefaceMetrics.AdjustedFaceNames
		{
			get
			{
				this.CheckInitialized();
				LocalizedStrings faceNames = this._font.FaceNames;
				IDictionary<XmlLanguage, string> dictionary = new Dictionary<XmlLanguage, string>(((ICollection<KeyValuePair<CultureInfo, string>>)faceNames).Count);
				foreach (KeyValuePair<CultureInfo, string> keyValuePair in ((IEnumerable<KeyValuePair<CultureInfo, string>>)faceNames))
				{
					dictionary[XmlLanguage.GetLanguage(keyValuePair.Key.IetfLanguageTag)] = keyValuePair.Value;
				}
				return dictionary;
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06001292 RID: 4754 RVA: 0x000B7238 File Offset: 0x000B5838
		public IDictionary<CultureInfo, string> Win32FaceNames
		{
			get
			{
				this.CheckInitialized();
				return this.GetFontInfo(InformationalStringID.Win32SubFamilyNames);
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06001293 RID: 4755 RVA: 0x000B7248 File Offset: 0x000B5848
		public IDictionary<CultureInfo, string> VersionStrings
		{
			get
			{
				this.CheckInitialized();
				return this.GetFontInfo(InformationalStringID.VersionStrings);
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06001294 RID: 4756 RVA: 0x000B7257 File Offset: 0x000B5857
		public IDictionary<CultureInfo, string> Copyrights
		{
			get
			{
				this.CheckInitialized();
				return this.GetFontInfo(InformationalStringID.CopyrightNotice);
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06001295 RID: 4757 RVA: 0x000B7266 File Offset: 0x000B5866
		public IDictionary<CultureInfo, string> ManufacturerNames
		{
			get
			{
				this.CheckInitialized();
				return this.GetFontInfo(InformationalStringID.Manufacturer);
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06001296 RID: 4758 RVA: 0x000B7275 File Offset: 0x000B5875
		public IDictionary<CultureInfo, string> Trademarks
		{
			get
			{
				this.CheckInitialized();
				return this.GetFontInfo(InformationalStringID.Trademark);
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06001297 RID: 4759 RVA: 0x000B7284 File Offset: 0x000B5884
		public IDictionary<CultureInfo, string> DesignerNames
		{
			get
			{
				this.CheckInitialized();
				return this.GetFontInfo(InformationalStringID.Designer);
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06001298 RID: 4760 RVA: 0x000B7293 File Offset: 0x000B5893
		public IDictionary<CultureInfo, string> Descriptions
		{
			get
			{
				this.CheckInitialized();
				return this.GetFontInfo(InformationalStringID.Description);
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06001299 RID: 4761 RVA: 0x000B72A2 File Offset: 0x000B58A2
		public IDictionary<CultureInfo, string> VendorUrls
		{
			get
			{
				this.CheckInitialized();
				return this.GetFontInfo(InformationalStringID.FontVendorURL);
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x0600129A RID: 4762 RVA: 0x000B72B1 File Offset: 0x000B58B1
		public IDictionary<CultureInfo, string> DesignerUrls
		{
			get
			{
				this.CheckInitialized();
				return this.GetFontInfo(InformationalStringID.DesignerURL);
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x0600129B RID: 4763 RVA: 0x000B72C0 File Offset: 0x000B58C0
		public IDictionary<CultureInfo, string> LicenseDescriptions
		{
			get
			{
				this.CheckInitialized();
				return this.GetFontInfo(InformationalStringID.LicenseDescription);
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x0600129C RID: 4764 RVA: 0x000B72D0 File Offset: 0x000B58D0
		public IDictionary<CultureInfo, string> SampleTexts
		{
			get
			{
				this.CheckInitialized();
				return this.GetFontInfo(InformationalStringID.SampleText);
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x0600129D RID: 4765 RVA: 0x000B72E0 File Offset: 0x000B58E0
		public FontStyle Style
		{
			get
			{
				this.CheckInitialized();
				return new FontStyle((int)this._font.Style);
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x0600129E RID: 4766 RVA: 0x000B72F8 File Offset: 0x000B58F8
		public FontWeight Weight
		{
			get
			{
				this.CheckInitialized();
				return new FontWeight((int)this._font.Weight);
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x0600129F RID: 4767 RVA: 0x000B7310 File Offset: 0x000B5910
		public FontStretch Stretch
		{
			get
			{
				this.CheckInitialized();
				return new FontStretch((int)this._font.Stretch);
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x060012A0 RID: 4768 RVA: 0x000B7328 File Offset: 0x000B5928
		public double Version
		{
			get
			{
				this.CheckInitialized();
				return this._font.Version;
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x060012A1 RID: 4769 RVA: 0x000B733B File Offset: 0x000B593B
		public double Height
		{
			get
			{
				this.CheckInitialized();
				return (double)(this._font.Metrics.Ascent + this._font.Metrics.Descent) / (double)this._font.Metrics.DesignUnitsPerEm;
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x060012A2 RID: 4770 RVA: 0x000B7377 File Offset: 0x000B5977
		public double Baseline
		{
			get
			{
				this.CheckInitialized();
				return (double)this._font.Metrics.Ascent / (double)this._font.Metrics.DesignUnitsPerEm;
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x060012A3 RID: 4771 RVA: 0x000B73A2 File Offset: 0x000B59A2
		public double CapsHeight
		{
			get
			{
				this.CheckInitialized();
				return (double)this._font.Metrics.CapHeight / (double)this._font.Metrics.DesignUnitsPerEm;
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x060012A4 RID: 4772 RVA: 0x000B73CD File Offset: 0x000B59CD
		public double XHeight
		{
			get
			{
				this.CheckInitialized();
				return (double)this._font.Metrics.XHeight / (double)this._font.Metrics.DesignUnitsPerEm;
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x060012A5 RID: 4773 RVA: 0x000B73F8 File Offset: 0x000B59F8
		public bool Symbol
		{
			get
			{
				this.CheckInitialized();
				return this._font.IsSymbolFont;
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x060012A6 RID: 4774 RVA: 0x000B740B File Offset: 0x000B5A0B
		public double UnderlinePosition
		{
			get
			{
				this.CheckInitialized();
				return (double)this._font.Metrics.UnderlinePosition / (double)this._font.Metrics.DesignUnitsPerEm;
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x060012A7 RID: 4775 RVA: 0x000B7436 File Offset: 0x000B5A36
		public double UnderlineThickness
		{
			get
			{
				this.CheckInitialized();
				return (double)this._font.Metrics.UnderlineThickness / (double)this._font.Metrics.DesignUnitsPerEm;
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x060012A8 RID: 4776 RVA: 0x000B7461 File Offset: 0x000B5A61
		public double StrikethroughPosition
		{
			get
			{
				this.CheckInitialized();
				return (double)this._font.Metrics.StrikethroughPosition / (double)this._font.Metrics.DesignUnitsPerEm;
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x060012A9 RID: 4777 RVA: 0x000B748C File Offset: 0x000B5A8C
		public double StrikethroughThickness
		{
			get
			{
				this.CheckInitialized();
				return (double)this._font.Metrics.StrikethroughThickness / (double)this._font.Metrics.DesignUnitsPerEm;
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x060012AA RID: 4778 RVA: 0x000B74B7 File Offset: 0x000B5AB7
		public FontEmbeddingRight EmbeddingRights
		{
			get
			{
				this.CheckInitialized();
				return this._fontFace.EmbeddingRights;
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x060012AB RID: 4779 RVA: 0x000B74CA File Offset: 0x000B5ACA
		double ITypefaceMetrics.CapsHeight
		{
			get
			{
				return this.CapsHeight;
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x060012AC RID: 4780 RVA: 0x000B74D2 File Offset: 0x000B5AD2
		double ITypefaceMetrics.XHeight
		{
			get
			{
				return this.XHeight;
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x060012AD RID: 4781 RVA: 0x000B74DA File Offset: 0x000B5ADA
		bool ITypefaceMetrics.Symbol
		{
			get
			{
				return this.Symbol;
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x060012AE RID: 4782 RVA: 0x000B74E2 File Offset: 0x000B5AE2
		double ITypefaceMetrics.UnderlinePosition
		{
			get
			{
				return this.UnderlinePosition;
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x060012AF RID: 4783 RVA: 0x000B74EA File Offset: 0x000B5AEA
		double ITypefaceMetrics.UnderlineThickness
		{
			get
			{
				return this.UnderlineThickness;
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x060012B0 RID: 4784 RVA: 0x000B74F2 File Offset: 0x000B5AF2
		double ITypefaceMetrics.StrikethroughPosition
		{
			get
			{
				return this.StrikethroughPosition;
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x060012B1 RID: 4785 RVA: 0x000B74FA File Offset: 0x000B5AFA
		double ITypefaceMetrics.StrikethroughThickness
		{
			get
			{
				return this.StrikethroughThickness;
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x060012B2 RID: 4786 RVA: 0x000B7502 File Offset: 0x000B5B02
		public IDictionary<ushort, double> AdvanceWidths
		{
			get
			{
				this.CheckInitialized();
				return this.CreateGlyphIndexer(new GlyphTypeface.GlyphAccessor(this.GetAdvanceWidth));
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x060012B3 RID: 4787 RVA: 0x000B751C File Offset: 0x000B5B1C
		public IDictionary<ushort, double> AdvanceHeights
		{
			get
			{
				this.CheckInitialized();
				return this.CreateGlyphIndexer(new GlyphTypeface.GlyphAccessor(this.GetAdvanceHeight));
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x060012B4 RID: 4788 RVA: 0x000B7536 File Offset: 0x000B5B36
		public IDictionary<ushort, double> LeftSideBearings
		{
			get
			{
				this.CheckInitialized();
				return this.CreateGlyphIndexer(new GlyphTypeface.GlyphAccessor(this.GetLeftSidebearing));
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x060012B5 RID: 4789 RVA: 0x000B7550 File Offset: 0x000B5B50
		public IDictionary<ushort, double> RightSideBearings
		{
			get
			{
				this.CheckInitialized();
				return this.CreateGlyphIndexer(new GlyphTypeface.GlyphAccessor(this.GetRightSidebearing));
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x060012B6 RID: 4790 RVA: 0x000B756A File Offset: 0x000B5B6A
		public IDictionary<ushort, double> TopSideBearings
		{
			get
			{
				this.CheckInitialized();
				return this.CreateGlyphIndexer(new GlyphTypeface.GlyphAccessor(this.GetTopSidebearing));
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x060012B7 RID: 4791 RVA: 0x000B7584 File Offset: 0x000B5B84
		public IDictionary<ushort, double> BottomSideBearings
		{
			get
			{
				this.CheckInitialized();
				return this.CreateGlyphIndexer(new GlyphTypeface.GlyphAccessor(this.GetBottomSidebearing));
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x060012B8 RID: 4792 RVA: 0x000B759E File Offset: 0x000B5B9E
		public IDictionary<ushort, double> DistancesFromHorizontalBaselineToBlackBoxBottom
		{
			get
			{
				this.CheckInitialized();
				return this.CreateGlyphIndexer(new GlyphTypeface.GlyphAccessor(this.GetBaseline));
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x060012B9 RID: 4793 RVA: 0x000B75B8 File Offset: 0x000B5BB8
		public IDictionary<int, ushort> CharacterToGlyphMap
		{
			get
			{
				this.CheckInitialized();
				return this._fontFace.CharacterMap;
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x060012BA RID: 4794 RVA: 0x000B75CB File Offset: 0x000B5BCB
		// (set) Token: 0x060012BB RID: 4795 RVA: 0x000B75D9 File Offset: 0x000B5BD9
		public StyleSimulations StyleSimulations
		{
			get
			{
				this.CheckInitialized();
				return this._styleSimulations;
			}
			set
			{
				this.CheckInitializing();
				this._styleSimulations = value;
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x060012BC RID: 4796 RVA: 0x000B75E8 File Offset: 0x000B5BE8
		public int GlyphCount
		{
			get
			{
				this.CheckInitialized();
				FontFace fontFace = this._font.GetFontFace();
				int glyphCount;
				try
				{
					glyphCount = (int)fontFace.GlyphCount;
				}
				finally
				{
					fontFace.Release();
				}
				return glyphCount;
			}
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x000B7628 File Offset: 0x000B5C28
		internal bool HasCharacter(uint unicodeValue)
		{
			return this.FontDWrite.HasCharacter(unicodeValue);
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x060012BE RID: 4798 RVA: 0x000B7636 File Offset: 0x000B5C36
		internal Font FontDWrite
		{
			get
			{
				this.CheckInitialized();
				return this._font;
			}
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x000B7644 File Offset: 0x000B5C44
		internal double GetAdvanceWidth(ushort glyph, float pixelsPerDip, TextFormattingMode textFormattingMode, bool isSideways)
		{
			this.CheckInitialized();
			return this.GlyphMetrics(glyph, (double)this.DesignEmHeight, pixelsPerDip, textFormattingMode, isSideways).AdvanceWidth / (double)this.DesignEmHeight;
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x000B7670 File Offset: 0x000B5C70
		private double GetAdvanceHeight(ushort glyph, float pixelsPerDip, TextFormattingMode textFormattingMode, bool isSideways)
		{
			double num;
			double result;
			double num2;
			double num3;
			double num4;
			double num5;
			double num6;
			this.GetGlyphMetrics(glyph, 1.0, 1.0, pixelsPerDip, textFormattingMode, isSideways, out num, out result, out num2, out num3, out num4, out num5, out num6);
			return result;
		}

		// Token: 0x060012C1 RID: 4801 RVA: 0x000B76AC File Offset: 0x000B5CAC
		private unsafe GlyphMetrics GlyphMetrics(ushort glyphIndex, double emSize, float pixelsPerDip, TextFormattingMode textFormattingMode, bool isSideways)
		{
			FontFace fontFace = this._font.GetFontFace();
			GlyphMetrics result;
			try
			{
				if (glyphIndex >= fontFace.GlyphCount)
				{
					throw new ArgumentOutOfRangeException("glyphIndex", SR.Get("GlyphIndexOutOfRange", new object[]
					{
						glyphIndex
					}));
				}
				result = default(GlyphMetrics);
				if (textFormattingMode == TextFormattingMode.Ideal)
				{
					fontFace.GetDesignGlyphMetrics((ushort*)(&glyphIndex), 1U, &result);
				}
				else
				{
					fontFace.GetDisplayGlyphMetrics((ushort*)(&glyphIndex), 1U, &result, (float)emSize, textFormattingMode != TextFormattingMode.Display, isSideways, pixelsPerDip);
				}
			}
			finally
			{
				fontFace.Release();
			}
			return result;
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x000B7744 File Offset: 0x000B5D44
		private unsafe void GlyphMetrics(ushort* pGlyphIndices, int characterCount, GlyphMetrics* pGlyphMetrics, double emSize, float pixelsPerDip, TextFormattingMode textFormattingMode, bool isSideways)
		{
			FontFace fontFace = this._font.GetFontFace();
			checked
			{
				try
				{
					if (textFormattingMode == TextFormattingMode.Ideal)
					{
						fontFace.GetDesignGlyphMetrics((ushort*)pGlyphIndices, (uint)characterCount, pGlyphMetrics);
					}
					else
					{
						fontFace.GetDisplayGlyphMetrics((ushort*)pGlyphIndices, (uint)characterCount, pGlyphMetrics, (float)emSize, textFormattingMode != TextFormattingMode.Display, isSideways, pixelsPerDip);
					}
				}
				finally
				{
					fontFace.Release();
				}
			}
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x000B77A0 File Offset: 0x000B5DA0
		private double GetLeftSidebearing(ushort glyph, float pixelsPerDip, TextFormattingMode textFormattingMode, bool isSideways)
		{
			return (double)this.GlyphMetrics(glyph, (double)this.DesignEmHeight, pixelsPerDip, textFormattingMode, isSideways).LeftSideBearing / (double)this.DesignEmHeight;
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x000B77C2 File Offset: 0x000B5DC2
		private double GetRightSidebearing(ushort glyph, float pixelsPerDip, TextFormattingMode textFormattingMode, bool isSideways)
		{
			return (double)this.GlyphMetrics(glyph, (double)this.DesignEmHeight, pixelsPerDip, textFormattingMode, isSideways).RightSideBearing / (double)this.DesignEmHeight;
		}

		// Token: 0x060012C5 RID: 4805 RVA: 0x000B77E4 File Offset: 0x000B5DE4
		private double GetTopSidebearing(ushort glyph, float pixelsPerDip, TextFormattingMode textFormattingMode, bool isSideways)
		{
			return (double)this.GlyphMetrics(glyph, (double)this.DesignEmHeight, pixelsPerDip, textFormattingMode, isSideways).TopSideBearing / (double)this.DesignEmHeight;
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x000B7806 File Offset: 0x000B5E06
		private double GetBottomSidebearing(ushort glyph, float pixelsPerDip, TextFormattingMode textFormattingMode, bool isSideways)
		{
			return (double)this.GlyphMetrics(glyph, (double)this.DesignEmHeight, pixelsPerDip, textFormattingMode, isSideways).BottomSideBearing / (double)this.DesignEmHeight;
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x000B7828 File Offset: 0x000B5E28
		private double GetBaseline(ushort glyph, float pixelsPerDip, TextFormattingMode textFormattingMode, bool isSideways)
		{
			return GlyphTypeface.BaselineHelper(this.GlyphMetrics(glyph, (double)this.DesignEmHeight, pixelsPerDip, textFormattingMode, isSideways)) / (double)this.DesignEmHeight;
		}

		// Token: 0x060012C8 RID: 4808 RVA: 0x000B7849 File Offset: 0x000B5E49
		internal static double BaselineHelper(GlyphMetrics metrics)
		{
			return -1.0 * ((double)metrics.BottomSideBearing + (double)metrics.VerticalOriginY - metrics.AdvanceHeight);
		}

		// Token: 0x060012C9 RID: 4809 RVA: 0x000B7870 File Offset: 0x000B5E70
		internal void GetGlyphMetrics(ushort glyph, double renderingEmSize, double scalingFactor, float pixelsPerDip, TextFormattingMode textFormattingMode, bool isSideways, out double aw, out double ah, out double lsb, out double rsb, out double tsb, out double bsb, out double baseline)
		{
			this.CheckInitialized();
			GlyphMetrics glyphMetrics = this.GlyphMetrics(glyph, renderingEmSize, pixelsPerDip, textFormattingMode, isSideways);
			double num = renderingEmSize / (double)this.DesignEmHeight;
			if (TextFormattingMode.Display == textFormattingMode)
			{
				aw = TextFormatterImp.RoundDipForDisplayMode(num * glyphMetrics.AdvanceWidth, (double)pixelsPerDip) * scalingFactor;
				ah = TextFormatterImp.RoundDipForDisplayMode(num * glyphMetrics.AdvanceHeight, (double)pixelsPerDip) * scalingFactor;
				lsb = TextFormatterImp.RoundDipForDisplayMode(num * (double)glyphMetrics.LeftSideBearing, (double)pixelsPerDip) * scalingFactor;
				rsb = TextFormatterImp.RoundDipForDisplayMode(num * (double)glyphMetrics.RightSideBearing, (double)pixelsPerDip) * scalingFactor;
				tsb = TextFormatterImp.RoundDipForDisplayMode(num * (double)glyphMetrics.TopSideBearing, (double)pixelsPerDip) * scalingFactor;
				bsb = TextFormatterImp.RoundDipForDisplayMode(num * (double)glyphMetrics.BottomSideBearing, (double)pixelsPerDip) * scalingFactor;
				baseline = TextFormatterImp.RoundDipForDisplayMode(num * GlyphTypeface.BaselineHelper(glyphMetrics), (double)pixelsPerDip) * scalingFactor;
				return;
			}
			aw = num * glyphMetrics.AdvanceWidth * scalingFactor;
			ah = num * glyphMetrics.AdvanceHeight * scalingFactor;
			lsb = num * (double)glyphMetrics.LeftSideBearing * scalingFactor;
			rsb = num * (double)glyphMetrics.RightSideBearing * scalingFactor;
			tsb = num * (double)glyphMetrics.TopSideBearing * scalingFactor;
			bsb = num * (double)glyphMetrics.BottomSideBearing * scalingFactor;
			baseline = num * GlyphTypeface.BaselineHelper(glyphMetrics) * scalingFactor;
		}

		// Token: 0x060012CA RID: 4810 RVA: 0x000B79A4 File Offset: 0x000B5FA4
		internal unsafe void GetGlyphMetrics(ushort[] glyphs, int glyphsLength, double renderingEmSize, float pixelsPerDip, TextFormattingMode textFormattingMode, bool isSideways, GlyphMetrics[] glyphMetrics)
		{
			this.CheckInitialized();
			Invariant.Assert(glyphsLength <= glyphs.Length);
			fixed (GlyphMetrics[] array = glyphMetrics)
			{
				GlyphMetrics* pGlyphMetrics;
				if (glyphMetrics == null || array.Length == 0)
				{
					pGlyphMetrics = null;
				}
				else
				{
					pGlyphMetrics = &array[0];
				}
				fixed (ushort* ptr = &glyphs[0])
				{
					ushort* pGlyphIndices = ptr;
					this.GlyphMetrics(pGlyphIndices, glyphsLength, pGlyphMetrics, renderingEmSize, pixelsPerDip, textFormattingMode, isSideways);
				}
			}
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x000B7A00 File Offset: 0x000B6000
		internal unsafe Geometry ComputeGlyphOutline(ushort glyphIndex, bool sideways, double renderingEmSize)
		{
			this.CheckInitialized();
			FontFace fontFace = this._font.GetFontFace();
			byte* ptr;
			uint num;
			FillRule fillRule;
			try
			{
				HRESULT.Check(MS.Win32.PresentationCore.UnsafeNativeMethods.MilCoreApi.MilGlyphRun_GetGlyphOutline(fontFace.DWriteFontFaceAddRef, glyphIndex, sideways, renderingEmSize, out ptr, out num, out fillRule));
			}
			finally
			{
				fontFace.Release();
			}
			Geometry.PathGeometryData pathData = default(Geometry.PathGeometryData);
			byte[] array = new byte[num];
			Marshal.Copy(new IntPtr((void*)ptr), array, 0, checked((int)num));
			HRESULT.Check(MS.Win32.PresentationCore.UnsafeNativeMethods.MilCoreApi.MilGlyphRun_ReleasePathGeometryData(ptr));
			pathData.SerializedData = array;
			pathData.FillRule = fillRule;
			pathData.Matrix = CompositionResourceManager.MatrixToMilMatrix3x2D(Matrix.Identity);
			PathStreamGeometryContext pathStreamGeometryContext = new PathStreamGeometryContext(fillRule, null);
			PathGeometry.ParsePathGeometryData(pathData, pathStreamGeometryContext);
			return pathStreamGeometryContext.GetPathGeometry();
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x000B7AB8 File Offset: 0x000B60B8
		internal unsafe void GetAdvanceWidthsUnshaped(char* unsafeCharString, int stringLength, double emSize, float pixelsPerDip, double scalingFactor, int* advanceWidthsUnshaped, bool nullFont, TextFormattingMode textFormattingMode, bool isSideways)
		{
			this.CheckInitialized();
			Invariant.Assert(stringLength > 0);
			if (!nullFont)
			{
				CharacterBufferRange characters = new CharacterBufferRange(unsafeCharString, stringLength);
				GlyphMetrics[] glyphMetrics = BufferCache.GetGlyphMetrics(stringLength);
				this.GetGlyphMetricsOptimized(characters, emSize, pixelsPerDip, textFormattingMode, isSideways, glyphMetrics);
				if (TextFormattingMode.Display == textFormattingMode)
				{
					double num = emSize / (double)this.DesignEmHeight;
					for (int i = 0; i < stringLength; i++)
					{
						advanceWidthsUnshaped[i] = (int)Math.Round(TextFormatterImp.RoundDipForDisplayMode(glyphMetrics[i].AdvanceWidth * num, (double)pixelsPerDip) * scalingFactor);
					}
				}
				else
				{
					double num2 = emSize * scalingFactor / (double)this.DesignEmHeight;
					for (int j = 0; j < stringLength; j++)
					{
						advanceWidthsUnshaped[j] = (int)Math.Round(glyphMetrics[j].AdvanceWidth * num2);
					}
				}
				BufferCache.ReleaseGlyphMetrics(glyphMetrics);
				return;
			}
			int num3 = (int)Math.Round(TextFormatterImp.RoundDip(emSize * this.GetAdvanceWidth(0, pixelsPerDip, textFormattingMode, isSideways), (double)pixelsPerDip, textFormattingMode) * scalingFactor);
			for (int k = 0; k < stringLength; k++)
			{
				advanceWidthsUnshaped[k] = num3;
			}
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x000B7BC8 File Offset: 0x000B61C8
		internal GlyphRun ComputeUnshapedGlyphRun(Point origin, CharacterBufferRange charBufferRange, IList<double> charWidths, double emSize, float pixelsPerDip, double emHintingSize, bool nullGlyph, CultureInfo cultureInfo, string deviceFontName, TextFormattingMode textFormattingMode)
		{
			this.CheckInitialized();
			ushort[] array = new ushort[charBufferRange.Length];
			if (nullGlyph)
			{
				for (int i = 0; i < charBufferRange.Length; i++)
				{
					array[i] = 0;
				}
			}
			else
			{
				this.GetGlyphIndicesOptimized(charBufferRange, array, pixelsPerDip);
			}
			return GlyphRun.TryCreate(this, 0, false, emSize, pixelsPerDip, array, origin, charWidths, null, new PartialList<char>(charBufferRange.CharacterBuffer, charBufferRange.OffsetToFirstChar, charBufferRange.Length), deviceFontName, null, null, XmlLanguage.GetLanguage(cultureInfo.IetfLanguageTag), textFormattingMode);
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x000B7C4A File Offset: 0x000B624A
		internal void GetGlyphIndicesOptimized(CharacterBufferRange characters, ushort[] glyphIndices, float pixelsPerDip)
		{
			this.GetGlyphMetricsOptimized(characters, 0.0, pixelsPerDip, glyphIndices, null, TextFormattingMode.Ideal, false);
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x000B7C61 File Offset: 0x000B6261
		internal void GetGlyphMetricsOptimized(CharacterBufferRange characters, double emSize, float pixelsPerDip, TextFormattingMode textFormattingMode, bool isSideways, GlyphMetrics[] glyphMetrics)
		{
			this.GetGlyphMetricsOptimized(characters, emSize, pixelsPerDip, null, glyphMetrics, textFormattingMode, isSideways);
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x000B7C74 File Offset: 0x000B6274
		internal unsafe void GetGlyphMetricsOptimized(CharacterBufferRange characters, double emSize, float pixelsPerDip, ushort[] glyphIndices, GlyphMetrics[] glyphMetrics, TextFormattingMode textFormattingMode, bool isSideways)
		{
			if (characters.Length * 4 < 1024)
			{
				uint* ptr = stackalloc uint[checked(unchecked((UIntPtr)characters.Length) * 4)];
				for (int i = 0; i < characters.Length; i++)
				{
					ptr[i] = (uint)characters[i];
				}
				this.GetGlyphMetricsAndIndicesOptimized(ptr, characters.Length, emSize, pixelsPerDip, glyphIndices, glyphMetrics, textFormattingMode, isSideways);
				return;
			}
			uint[] array = new uint[characters.Length];
			for (int j = 0; j < characters.Length; j++)
			{
				array[j] = (uint)characters[j];
			}
			fixed (uint* ptr2 = &array[0])
			{
				uint* pCodepoints = ptr2;
				this.GetGlyphMetricsAndIndicesOptimized(pCodepoints, characters.Length, emSize, pixelsPerDip, glyphIndices, glyphMetrics, textFormattingMode, isSideways);
			}
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x000B7D30 File Offset: 0x000B6330
		private unsafe void GetGlyphMetricsAndIndicesOptimized(uint* pCodepoints, int characterCount, double emSize, float pixelsPerDip, ushort[] glyphIndices, GlyphMetrics[] glyphMetrics, TextFormattingMode textFormattingMode, bool isSideways)
		{
			bool flag = false;
			if (glyphIndices == null)
			{
				glyphIndices = BufferCache.GetUShorts(characterCount);
				flag = true;
			}
			fixed (ushort* ptr = &glyphIndices[0])
			{
				ushort* ptr2 = ptr;
				this._fontFace.CharacterMap.TryGetValues(pCodepoints, checked((uint)characterCount), ptr2);
				if (glyphMetrics != null)
				{
					fixed (GlyphMetrics* ptr3 = &glyphMetrics[0])
					{
						GlyphMetrics* pGlyphMetrics = ptr3;
						this.GlyphMetrics(ptr2, characterCount, pGlyphMetrics, emSize, pixelsPerDip, textFormattingMode, isSideways);
					}
				}
			}
			if (flag)
			{
				BufferCache.ReleaseUShorts(glyphIndices);
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x060012D2 RID: 4818 RVA: 0x000B7DA0 File Offset: 0x000B63A0
		internal FontSource FontSource
		{
			get
			{
				this.CheckInitialized();
				return this._fontSource;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x060012D3 RID: 4819 RVA: 0x000B7DB0 File Offset: 0x000B63B0
		internal int FaceIndex
		{
			get
			{
				this.CheckInitialized();
				FontFace fontFace = this._font.GetFontFace();
				int result;
				try
				{
					result = checked((int)fontFace.Index);
				}
				finally
				{
					fontFace.Release();
				}
				return result;
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x060012D4 RID: 4820 RVA: 0x000B7DF4 File Offset: 0x000B63F4
		internal FontFaceLayoutInfo FontFaceLayoutInfo
		{
			get
			{
				this.CheckInitialized();
				return this._fontFace;
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x060012D5 RID: 4821 RVA: 0x000B7E02 File Offset: 0x000B6402
		internal ushort BlankGlyphIndex
		{
			get
			{
				this.CheckInitialized();
				return this._fontFace.BlankGlyph;
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x060012D6 RID: 4822 RVA: 0x000B7E15 File Offset: 0x000B6415
		internal FontTechnology FontTechnology
		{
			get
			{
				this.CheckInitialized();
				return this._fontFace.FontTechnology;
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x060012D7 RID: 4823 RVA: 0x000B7E28 File Offset: 0x000B6428
		internal ushort DesignEmHeight
		{
			get
			{
				this.CheckInitialized();
				return this._font.Metrics.DesignUnitsPerEm;
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x060012D8 RID: 4824 RVA: 0x000B7E40 File Offset: 0x000B6440
		internal IntPtr GetDWriteFontAddRef
		{
			get
			{
				this.CheckInitialized();
				return this._font.DWriteFontAddRef;
			}
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x000B7E54 File Offset: 0x000B6454
		private IDictionary<CultureInfo, string> GetFontInfo(InformationalStringID informationalStringID)
		{
			LocalizedStrings result;
			if (this._font.GetInformationalStrings(informationalStringID, out result))
			{
				return result;
			}
			return new LocalizedStrings();
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x000B7E78 File Offset: 0x000B6478
		void ISupportInitialize.BeginInit()
		{
			if (this._initializationState == GlyphTypeface.InitializationState.IsInitialized)
			{
				throw new InvalidOperationException(SR.Get("OnlyOneInitialization"));
			}
			if (this._initializationState == GlyphTypeface.InitializationState.IsInitializing)
			{
				throw new InvalidOperationException(SR.Get("InInitialization"));
			}
			this._initializationState = GlyphTypeface.InitializationState.IsInitializing;
		}

		// Token: 0x060012DB RID: 4827 RVA: 0x000B7EB3 File Offset: 0x000B64B3
		void ISupportInitialize.EndInit()
		{
			if (this._initializationState != GlyphTypeface.InitializationState.IsInitializing)
			{
				throw new InvalidOperationException(SR.Get("NotInInitialization"));
			}
			this.Initialize((this._originalUri == null) ? null : this._originalUri.Value, this._styleSimulations);
		}

		// Token: 0x060012DC RID: 4828 RVA: 0x000B7EF0 File Offset: 0x000B64F0
		private void CheckInitialized()
		{
			if (this._initializationState != GlyphTypeface.InitializationState.IsInitialized)
			{
				throw new InvalidOperationException(SR.Get("InitializationIncomplete"));
			}
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x000B7F0B File Offset: 0x000B650B
		private void CheckInitializing()
		{
			if (this._initializationState != GlyphTypeface.InitializationState.IsInitializing)
			{
				throw new InvalidOperationException(SR.Get("NotInInitialization"));
			}
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x000B7F28 File Offset: 0x000B6528
		private GlyphTypeface.GlyphIndexer CreateGlyphIndexer(GlyphTypeface.GlyphAccessor accessor)
		{
			FontFace fontFace = this._font.GetFontFace();
			GlyphTypeface.GlyphIndexer result;
			try
			{
				result = new GlyphTypeface.GlyphIndexer(accessor, fontFace.GlyphCount);
			}
			finally
			{
				fontFace.Release();
			}
			return result;
		}

		// Token: 0x04000CB5 RID: 3253
		private FontFaceLayoutInfo _fontFace;

		// Token: 0x04000CB6 RID: 3254
		private StyleSimulations _styleSimulations;

		// Token: 0x04000CB7 RID: 3255
		private Font _font;

		// Token: 0x04000CB8 RID: 3256
		private FontSource _fontSource;

		// Token: 0x04000CB9 RID: 3257
		private SecurityCriticalDataClass<Uri> _originalUri;

		// Token: 0x04000CBA RID: 3258
		private const double CFFConversionFactor = 1.52587890625E-05;

		// Token: 0x04000CBB RID: 3259
		private GlyphTypeface.InitializationState _initializationState;

		// Token: 0x02000659 RID: 1625
		// (Invoke) Token: 0x06004060 RID: 16480
		private delegate double GlyphAccessor(ushort glyphIndex, float pixelsPerDip, TextFormattingMode textFormattingMode, bool isSideways);

		// Token: 0x0200065A RID: 1626
		private class GlyphIndexer : IDictionary<ushort, double>, ICollection<KeyValuePair<ushort, double>>, IEnumerable<KeyValuePair<ushort, double>>, IEnumerable
		{
			// Token: 0x06004063 RID: 16483 RVA: 0x001622B5 File Offset: 0x001608B5
			internal GlyphIndexer(GlyphTypeface.GlyphAccessor accessor, ushort numberOfGlyphs)
			{
				this._accessor = accessor;
				this._numberOfGlyphs = numberOfGlyphs;
			}

			// Token: 0x06004064 RID: 16484 RVA: 0x00087AF7 File Offset: 0x000860F7
			public void Add(ushort key, double value)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004065 RID: 16485 RVA: 0x001622CB File Offset: 0x001608CB
			public bool ContainsKey(ushort key)
			{
				return key < this._numberOfGlyphs;
			}

			// Token: 0x17000E06 RID: 3590
			// (get) Token: 0x06004066 RID: 16486 RVA: 0x001622D6 File Offset: 0x001608D6
			public ICollection<ushort> Keys
			{
				get
				{
					return new SequentialUshortCollection(this._numberOfGlyphs);
				}
			}

			// Token: 0x06004067 RID: 16487 RVA: 0x00087AF7 File Offset: 0x000860F7
			public bool Remove(ushort key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004068 RID: 16488 RVA: 0x001622E3 File Offset: 0x001608E3
			public bool TryGetValue(ushort key, out double value)
			{
				if (this.ContainsKey(key))
				{
					value = this[key];
					return true;
				}
				value = 0.0;
				return false;
			}

			// Token: 0x17000E07 RID: 3591
			// (get) Token: 0x06004069 RID: 16489 RVA: 0x00162305 File Offset: 0x00160905
			public ICollection<double> Values
			{
				get
				{
					return new GlyphTypeface.GlyphIndexer.ValueCollection(this);
				}
			}

			// Token: 0x17000E08 RID: 3592
			public double this[ushort key]
			{
				get
				{
					return this._accessor(key, 1f, TextFormattingMode.Ideal, false);
				}
				set
				{
					throw new NotSupportedException();
				}
			}

			// Token: 0x0600406C RID: 16492 RVA: 0x00087AF7 File Offset: 0x000860F7
			public void Add(KeyValuePair<ushort, double> item)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600406D RID: 16493 RVA: 0x00087AF7 File Offset: 0x000860F7
			public void Clear()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600406E RID: 16494 RVA: 0x00162322 File Offset: 0x00160922
			public bool Contains(KeyValuePair<ushort, double> item)
			{
				return this.ContainsKey(item.Key);
			}

			// Token: 0x0600406F RID: 16495 RVA: 0x00162334 File Offset: 0x00160934
			public void CopyTo(KeyValuePair<ushort, double>[] array, int arrayIndex)
			{
				if (array == null)
				{
					throw new ArgumentNullException("array");
				}
				if (array.Rank != 1)
				{
					throw new ArgumentException(SR.Get("Collection_BadRank"));
				}
				if (arrayIndex < 0 || arrayIndex >= array.Length || arrayIndex + this.Count > array.Length)
				{
					throw new ArgumentOutOfRangeException("arrayIndex");
				}
				ushort num = 0;
				while ((int)num < this.Count)
				{
					array[arrayIndex + (int)num] = new KeyValuePair<ushort, double>(num, this[num]);
					num += 1;
				}
			}

			// Token: 0x17000E09 RID: 3593
			// (get) Token: 0x06004070 RID: 16496 RVA: 0x001623B2 File Offset: 0x001609B2
			public int Count
			{
				get
				{
					return (int)this._numberOfGlyphs;
				}
			}

			// Token: 0x17000E0A RID: 3594
			// (get) Token: 0x06004071 RID: 16497 RVA: 0x00087B3A File Offset: 0x0008613A
			public bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06004072 RID: 16498 RVA: 0x00087AF7 File Offset: 0x000860F7
			public bool Remove(KeyValuePair<ushort, double> item)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004073 RID: 16499 RVA: 0x001623BA File Offset: 0x001609BA
			public IEnumerator<KeyValuePair<ushort, double>> GetEnumerator()
			{
				ushort i = 0;
				while ((int)i < this.Count)
				{
					yield return new KeyValuePair<ushort, double>(i, this[i]);
					ushort num = i + 1;
					i = num;
				}
				yield break;
			}

			// Token: 0x06004074 RID: 16500 RVA: 0x001623C9 File Offset: 0x001609C9
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<KeyValuePair<ushort, double>>)this).GetEnumerator();
			}

			// Token: 0x04002920 RID: 10528
			private GlyphTypeface.GlyphAccessor _accessor;

			// Token: 0x04002921 RID: 10529
			private ushort _numberOfGlyphs;

			// Token: 0x0200065B RID: 1627
			private class ValueCollection : ICollection<double>, IEnumerable<double>, IEnumerable
			{
				// Token: 0x06004075 RID: 16501 RVA: 0x001623D1 File Offset: 0x001609D1
				public ValueCollection(GlyphTypeface.GlyphIndexer glyphIndexer)
				{
					this._glyphIndexer = glyphIndexer;
				}

				// Token: 0x06004076 RID: 16502 RVA: 0x00087AF7 File Offset: 0x000860F7
				public void Add(double item)
				{
					throw new NotSupportedException();
				}

				// Token: 0x06004077 RID: 16503 RVA: 0x00087AF7 File Offset: 0x000860F7
				public void Clear()
				{
					throw new NotSupportedException();
				}

				// Token: 0x06004078 RID: 16504 RVA: 0x001623E0 File Offset: 0x001609E0
				public bool Contains(double item)
				{
					using (IEnumerator<double> enumerator = this.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current == item)
							{
								return true;
							}
						}
					}
					return false;
				}

				// Token: 0x06004079 RID: 16505 RVA: 0x0016242C File Offset: 0x00160A2C
				public void CopyTo(double[] array, int arrayIndex)
				{
					if (array == null)
					{
						throw new ArgumentNullException("array");
					}
					if (array.Rank != 1)
					{
						throw new ArgumentException(SR.Get("Collection_BadRank"));
					}
					if (arrayIndex < 0 || arrayIndex >= array.Length || arrayIndex + this.Count > array.Length)
					{
						throw new ArgumentOutOfRangeException("arrayIndex");
					}
					ushort num = 0;
					while ((int)num < this.Count)
					{
						array[arrayIndex + (int)num] = this._glyphIndexer[num];
						num += 1;
					}
				}

				// Token: 0x17000E0B RID: 3595
				// (get) Token: 0x0600407A RID: 16506 RVA: 0x001624A5 File Offset: 0x00160AA5
				public int Count
				{
					get
					{
						return (int)this._glyphIndexer._numberOfGlyphs;
					}
				}

				// Token: 0x17000E0C RID: 3596
				// (get) Token: 0x0600407B RID: 16507 RVA: 0x00087B3A File Offset: 0x0008613A
				public bool IsReadOnly
				{
					get
					{
						return true;
					}
				}

				// Token: 0x0600407C RID: 16508 RVA: 0x00087AF7 File Offset: 0x000860F7
				public bool Remove(double item)
				{
					throw new NotSupportedException();
				}

				// Token: 0x0600407D RID: 16509 RVA: 0x001624B2 File Offset: 0x00160AB2
				public IEnumerator<double> GetEnumerator()
				{
					ushort i = 0;
					while ((int)i < this.Count)
					{
						yield return this._glyphIndexer[i];
						ushort num = i + 1;
						i = num;
					}
					yield break;
				}

				// Token: 0x0600407E RID: 16510 RVA: 0x000DE24E File Offset: 0x000DC84E
				IEnumerator IEnumerable.GetEnumerator()
				{
					return ((IEnumerable<double>)this).GetEnumerator();
				}

				// Token: 0x04002922 RID: 10530
				private GlyphTypeface.GlyphIndexer _glyphIndexer;
			}
		}

		// Token: 0x0200065E RID: 1630
		private enum InitializationState
		{
			// Token: 0x0400292C RID: 10540
			Uninitialized,
			// Token: 0x0400292D RID: 10541
			IsInitializing,
			// Token: 0x0400292E RID: 10542
			IsInitialized
		}
	}
}
