using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using MS.Internal.FontFace;
using MS.Internal.PresentationCore;
using MS.Internal.Shaping;
using MS.Internal.Text.TextInterface;

namespace MS.Internal.FontCache
{
	// Token: 0x020002CE RID: 718
	[FriendAccessAllowed]
	internal class FamilyCollection
	{
		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06001E81 RID: 7809 RVA: 0x000E4701 File Offset: 0x000E2D01
		internal static string SxSFontsResourcePrefix { get; } = "/" + Path.GetFileNameWithoutExtension("PresentationCore.dll") + ";component/fonts/";

		// Token: 0x06001E82 RID: 7810 RVA: 0x000E4708 File Offset: 0x000E2D08
		private static List<CompositeFontFamily> GetCompositeFontList(FontSourceCollection fontSourceCollection)
		{
			List<CompositeFontFamily> list = new List<CompositeFontFamily>();
			foreach (IFontSource fontSource in ((IEnumerable<IFontSource>)fontSourceCollection))
			{
				FontSource fontSource2 = (FontSource)fontSource;
				if (fontSource2.IsComposite)
				{
					CompositeFontFamily item = new CompositeFontFamily(CompositeFontParser.LoadXml(fontSource2.GetStream()));
					list.Add(item);
				}
			}
			return list;
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06001E83 RID: 7811 RVA: 0x000E4778 File Offset: 0x000E2D78
		private bool UseSystemFonts
		{
			get
			{
				return this._fontCollection == DWriteFactory.SystemFontCollection;
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06001E84 RID: 7812 RVA: 0x000E4787 File Offset: 0x000E2D87
		private IList<CompositeFontFamily> UserCompositeFonts
		{
			get
			{
				if (this._userCompositeFonts == null)
				{
					this._userCompositeFonts = FamilyCollection.GetCompositeFontList(new FontSourceCollection(this._folderUri, false, true));
				}
				return this._userCompositeFonts;
			}
		}

		// Token: 0x06001E85 RID: 7813 RVA: 0x000E47AF File Offset: 0x000E2DAF
		private FamilyCollection(Uri folderUri, FontCollection fontCollection)
		{
			this._folderUri = folderUri;
			this._fontCollection = fontCollection;
		}

		// Token: 0x06001E86 RID: 7814 RVA: 0x000E47C5 File Offset: 0x000E2DC5
		internal static FamilyCollection FromUri(Uri folderUri)
		{
			return new FamilyCollection(folderUri, DWriteFactory.GetFontCollectionFromFolder(folderUri));
		}

		// Token: 0x06001E87 RID: 7815 RVA: 0x000E47D3 File Offset: 0x000E2DD3
		internal static FamilyCollection FromWindowsFonts(Uri folderUri)
		{
			return new FamilyCollection(folderUri, DWriteFactory.SystemFontCollection);
		}

		// Token: 0x06001E88 RID: 7816 RVA: 0x000E47E0 File Offset: 0x000E2DE0
		internal IFontFamily LookupFamily(string familyName, ref FontStyle fontStyle, ref FontWeight fontWeight, ref FontStretch fontStretch)
		{
			if (familyName == null || familyName.Length == 0)
			{
				return null;
			}
			familyName = familyName.Trim();
			if (this.UseSystemFonts)
			{
				CompositeFontFamily compositeFontFamily = FamilyCollection.SystemCompositeFonts.FindFamily(familyName);
				if (compositeFontFamily != null)
				{
					return compositeFontFamily;
				}
			}
			FontFamily fontFamily = this._fontCollection[familyName];
			if (fontFamily == null)
			{
				if (!this.UseSystemFonts)
				{
					CompositeFontFamily compositeFontFamily2 = this.LookUpUserCompositeFamily(familyName);
					if (compositeFontFamily2 != null)
					{
						return compositeFontFamily2;
					}
				}
				StringBuilder stringBuilder = new StringBuilder();
				do
				{
					int num = familyName.LastIndexOf(' ');
					if (num < 0)
					{
						break;
					}
					stringBuilder.Insert(0, familyName.Substring(num));
					familyName = familyName.Substring(0, num);
					fontFamily = this._fontCollection[familyName];
				}
				while (fontFamily == null);
				if (fontFamily == null)
				{
					return null;
				}
				if (stringBuilder.Length > 0)
				{
					Font fontFromFamily = FamilyCollection.GetFontFromFamily(fontFamily, stringBuilder.ToString(1, stringBuilder.Length - 1));
					if (fontFromFamily != null)
					{
						fontStyle = new FontStyle((int)fontFromFamily.Style);
						fontWeight = new FontWeight((int)fontFromFamily.Weight);
						fontStretch = new FontStretch((int)fontFromFamily.Stretch);
					}
				}
			}
			if (this.UseSystemFonts && FamilyCollection.LegacyArabicFonts.UsePrivateFontCollectionForLegacyArabicFonts && FamilyCollection.LegacyArabicFonts.IsLegacyArabicFont(familyName))
			{
				fontFamily = FamilyCollection.LegacyArabicFonts.LegacyArabicFontCollection[familyName];
				if (fontFamily == null)
				{
					return FamilyCollection.SystemCompositeFonts.GetFallbackFontForArabicLegacyFonts();
				}
			}
			return new PhysicalFontFamily(fontFamily);
		}

		// Token: 0x06001E89 RID: 7817 RVA: 0x000E4914 File Offset: 0x000E2F14
		private CompositeFontFamily LookUpUserCompositeFamily(string familyName)
		{
			if (this.UserCompositeFonts != null)
			{
				foreach (CompositeFontFamily compositeFontFamily in this.UserCompositeFonts)
				{
					foreach (KeyValuePair<XmlLanguage, string> keyValuePair in compositeFontFamily.FamilyNames)
					{
						if (string.Compare(keyValuePair.Value, familyName, StringComparison.OrdinalIgnoreCase) == 0)
						{
							return compositeFontFamily;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06001E8A RID: 7818 RVA: 0x000E49B0 File Offset: 0x000E2FB0
		private static Font GetFontFromFamily(FontFamily fontFamily, string faceName)
		{
			faceName = faceName.ToUpper(CultureInfo.InvariantCulture);
			foreach (Font font in fontFamily)
			{
				foreach (KeyValuePair<CultureInfo, string> keyValuePair in font.FaceNames)
				{
					if (keyValuePair.Value.ToUpper(CultureInfo.InvariantCulture) == faceName)
					{
						return font;
					}
				}
			}
			Dictionary<string, Font> dictionary = new Dictionary<string, Font>();
			foreach (Font font2 in fontFamily)
			{
				foreach (KeyValuePair<CultureInfo, string> keyValuePair2 in font2.FaceNames)
				{
					string key = keyValuePair2.Value.ToUpper(CultureInfo.InvariantCulture);
					if (!dictionary.ContainsKey(key))
					{
						dictionary.Add(key, font2);
					}
				}
			}
			Font result = null;
			for (int i = faceName.LastIndexOf(' '); i > 0; i = faceName.LastIndexOf(' '))
			{
				faceName = faceName.Substring(0, i);
				if (dictionary.TryGetValue(faceName, out result))
				{
					return result;
				}
			}
			return null;
		}

		// Token: 0x06001E8B RID: 7819 RVA: 0x000E4B2C File Offset: 0x000E312C
		private IEnumerable<FontFamily> GetPhysicalFontFamilies()
		{
			return new FamilyCollection.FamilyEnumerator(this._fontCollection);
		}

		// Token: 0x06001E8C RID: 7820 RVA: 0x000E4B40 File Offset: 0x000E3140
		internal FontFamily[] GetFontFamilies(Uri fontFamilyBaseUri, string fontFamilyLocationReference)
		{
			FontFamily[] array = new FontFamily[this.FamilyCount];
			int num = 0;
			foreach (FontFamily fontFamily in this.GetPhysicalFontFamilies())
			{
				string familyName = Util.ConvertFontFamilyReferenceToFriendlyName(Util.ConvertFamilyNameAndLocationToFontFamilyReference(fontFamily.OrdinalName, fontFamilyLocationReference));
				array[num++] = new FontFamily(fontFamilyBaseUri, familyName);
			}
			if (this.UseSystemFonts)
			{
				for (int i = 0; i < 4; i++)
				{
					FontFamily fontFamily2 = this.CreateFontFamily(FamilyCollection.SystemCompositeFonts.GetCompositeFontFamilyAtIndex(i), fontFamilyBaseUri, fontFamilyLocationReference);
					if (fontFamily2 != null)
					{
						array[num++] = fontFamily2;
					}
				}
			}
			else
			{
				foreach (CompositeFontFamily compositeFontFamily in this.UserCompositeFonts)
				{
					FontFamily fontFamily2 = this.CreateFontFamily(compositeFontFamily, fontFamilyBaseUri, fontFamilyLocationReference);
					if (fontFamily2 != null)
					{
						array[num++] = fontFamily2;
					}
				}
			}
			return array;
		}

		// Token: 0x06001E8D RID: 7821 RVA: 0x000E4C3C File Offset: 0x000E323C
		private FontFamily CreateFontFamily(CompositeFontFamily compositeFontFamily, Uri fontFamilyBaseUri, string fontFamilyLocationReference)
		{
			IEnumerator<string> enumerator = ((IFontFamily)compositeFontFamily).Names.Values.GetEnumerator();
			if (enumerator.MoveNext())
			{
				string familyName = Util.ConvertFontFamilyReferenceToFriendlyName(Util.ConvertFamilyNameAndLocationToFontFamilyReference(enumerator.Current, fontFamilyLocationReference));
				return new FontFamily(fontFamilyBaseUri, familyName);
			}
			return null;
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06001E8E RID: 7822 RVA: 0x000E4C7D File Offset: 0x000E327D
		internal uint FamilyCount
		{
			get
			{
				return this._fontCollection.FamilyCount + (this.UseSystemFonts ? 4U : checked((uint)this.UserCompositeFonts.Count));
			}
		}

		// Token: 0x040014B3 RID: 5299
		private FontCollection _fontCollection;

		// Token: 0x040014B4 RID: 5300
		private Uri _folderUri;

		// Token: 0x040014B5 RID: 5301
		private List<CompositeFontFamily> _userCompositeFonts;

		// Token: 0x040014B6 RID: 5302
		private static object _staticLock = new object();

		// Token: 0x020002CF RID: 719
		private static class LegacyArabicFonts
		{
			// Token: 0x17000611 RID: 1553
			// (get) Token: 0x06001E91 RID: 7825 RVA: 0x000E4D0C File Offset: 0x000E330C
			internal static FontCollection LegacyArabicFontCollection
			{
				get
				{
					if (FamilyCollection.LegacyArabicFonts._legacyArabicFontCollection == null)
					{
						object staticLock = FamilyCollection.LegacyArabicFonts._staticLock;
						lock (staticLock)
						{
							if (FamilyCollection.LegacyArabicFonts._legacyArabicFontCollection == null)
							{
								FamilyCollection.LegacyArabicFonts._legacyArabicFontCollection = DWriteFactory.GetFontCollectionFromFolder(new Uri(FamilyCollection.SxSFontsResourcePrefix));
							}
						}
					}
					return FamilyCollection.LegacyArabicFonts._legacyArabicFontCollection;
				}
			}

			// Token: 0x06001E92 RID: 7826 RVA: 0x000E4D6C File Offset: 0x000E336C
			internal static bool IsLegacyArabicFont(string familyName)
			{
				for (int i = 0; i < FamilyCollection.LegacyArabicFonts._legacyArabicFonts.Length; i++)
				{
					if (string.Compare(familyName, FamilyCollection.LegacyArabicFonts._legacyArabicFonts[i], StringComparison.OrdinalIgnoreCase) == 0)
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x17000612 RID: 1554
			// (get) Token: 0x06001E93 RID: 7827 RVA: 0x000E4DA0 File Offset: 0x000E33A0
			internal static bool UsePrivateFontCollectionForLegacyArabicFonts
			{
				get
				{
					if (!FamilyCollection.LegacyArabicFonts._usePrivateFontCollectionIsInitialized)
					{
						object staticLock = FamilyCollection.LegacyArabicFonts._staticLock;
						lock (staticLock)
						{
							if (!FamilyCollection.LegacyArabicFonts._usePrivateFontCollectionIsInitialized)
							{
								try
								{
									OperatingSystem osversion = Environment.OSVersion;
									FamilyCollection.LegacyArabicFonts._usePrivateFontCollectionForLegacyArabicFonts = (osversion.Version.Major < 6 || (osversion.Version.Major == 6 && osversion.Version.Minor == 0));
								}
								catch (InvalidOperationException)
								{
									FamilyCollection.LegacyArabicFonts._usePrivateFontCollectionForLegacyArabicFonts = true;
								}
								FamilyCollection.LegacyArabicFonts._usePrivateFontCollectionIsInitialized = true;
							}
						}
					}
					return FamilyCollection.LegacyArabicFonts._usePrivateFontCollectionForLegacyArabicFonts;
				}
			}

			// Token: 0x040014B8 RID: 5304
			private static bool _usePrivateFontCollectionIsInitialized = false;

			// Token: 0x040014B9 RID: 5305
			private static object _staticLock = new object();

			// Token: 0x040014BA RID: 5306
			private static bool _usePrivateFontCollectionForLegacyArabicFonts;

			// Token: 0x040014BB RID: 5307
			private static readonly string[] _legacyArabicFonts = new string[]
			{
				"Traditional Arabic",
				"Andalus",
				"Simplified Arabic",
				"Simplified Arabic Fixed"
			};

			// Token: 0x040014BC RID: 5308
			private static FontCollection _legacyArabicFontCollection;
		}

		// Token: 0x020002D0 RID: 720
		private static class SystemCompositeFonts
		{
			// Token: 0x06001E95 RID: 7829 RVA: 0x000E4EBC File Offset: 0x000E34BC
			internal static CompositeFontFamily GetFallbackFontForArabicLegacyFonts()
			{
				return FamilyCollection.SystemCompositeFonts.GetCompositeFontFamilyAtIndex(1);
			}

			// Token: 0x06001E96 RID: 7830 RVA: 0x000E4EC4 File Offset: 0x000E34C4
			internal static CompositeFontFamily FindFamily(string familyName)
			{
				int indexOfFamily = FamilyCollection.SystemCompositeFonts.GetIndexOfFamily(familyName);
				if (indexOfFamily >= 0)
				{
					return FamilyCollection.SystemCompositeFonts.GetCompositeFontFamilyAtIndex(indexOfFamily);
				}
				return null;
			}

			// Token: 0x06001E97 RID: 7831 RVA: 0x000E4EE4 File Offset: 0x000E34E4
			internal static CompositeFontFamily GetCompositeFontFamilyAtIndex(int index)
			{
				if (FamilyCollection.SystemCompositeFonts._systemCompositeFonts[index] == null)
				{
					object systemCompositeFontsLock = FamilyCollection.SystemCompositeFonts._systemCompositeFontsLock;
					lock (systemCompositeFontsLock)
					{
						if (FamilyCollection.SystemCompositeFonts._systemCompositeFonts[index] == null)
						{
							CompositeFontInfo fontInfo = CompositeFontParser.LoadXml(new FontSource(new Uri(Path.Combine(FamilyCollection.SxSFontsResourcePrefix, FamilyCollection.SystemCompositeFonts._systemCompositeFontsFileNames[index] + Util.CompositeFontExtension), UriKind.RelativeOrAbsolute), true, true, true).GetStream());
							FamilyCollection.SystemCompositeFonts._systemCompositeFonts[index] = new CompositeFontFamily(fontInfo);
						}
					}
				}
				return FamilyCollection.SystemCompositeFonts._systemCompositeFonts[index];
			}

			// Token: 0x06001E98 RID: 7832 RVA: 0x000E4F78 File Offset: 0x000E3578
			private static int GetIndexOfFamily(string familyName)
			{
				for (int i = 0; i < FamilyCollection.SystemCompositeFonts._systemCompositeFontsNames.Length; i++)
				{
					if (string.Compare(FamilyCollection.SystemCompositeFonts._systemCompositeFontsNames[i], familyName, StringComparison.OrdinalIgnoreCase) == 0)
					{
						return i;
					}
				}
				return -1;
			}

			// Token: 0x040014BD RID: 5309
			internal const int NumOfSystemCompositeFonts = 4;

			// Token: 0x040014BE RID: 5310
			private static object _systemCompositeFontsLock = new object();

			// Token: 0x040014BF RID: 5311
			private static readonly string[] _systemCompositeFontsNames = new string[]
			{
				"Global User Interface",
				"Global Monospace",
				"Global Sans Serif",
				"Global Serif"
			};

			// Token: 0x040014C0 RID: 5312
			private static readonly string[] _systemCompositeFontsFileNames = new string[]
			{
				"GlobalUserInterface",
				"GlobalMonospace",
				"GlobalSansSerif",
				"GlobalSerif"
			};

			// Token: 0x040014C1 RID: 5313
			private static CompositeFontFamily[] _systemCompositeFonts = new CompositeFontFamily[4];
		}

		// Token: 0x020002D2 RID: 722
		private struct FamilyEnumerator : IEnumerator<FontFamily>, IEnumerator, IDisposable, IEnumerable<FontFamily>, IEnumerable
		{
			// Token: 0x06001EAD RID: 7853 RVA: 0x000E53B4 File Offset: 0x000E39B4
			internal FamilyEnumerator(FontCollection fontCollection)
			{
				this._fontCollection = fontCollection;
				this._currentFamily = 0U;
				this._firstEnumeration = true;
				this._familyCount = fontCollection.FamilyCount;
			}

			// Token: 0x06001EAE RID: 7854 RVA: 0x000E53D7 File Offset: 0x000E39D7
			public bool MoveNext()
			{
				if (this._firstEnumeration)
				{
					this._firstEnumeration = false;
				}
				else
				{
					this._currentFamily += 1U;
				}
				if (this._currentFamily >= this._familyCount)
				{
					this._currentFamily = this._familyCount;
					return false;
				}
				return true;
			}

			// Token: 0x17000617 RID: 1559
			// (get) Token: 0x06001EAF RID: 7855 RVA: 0x000E5415 File Offset: 0x000E3A15
			FontFamily IEnumerator<FontFamily>.Current
			{
				get
				{
					if (this._currentFamily < 0U || this._currentFamily >= this._familyCount)
					{
						throw new InvalidOperationException();
					}
					return this._fontCollection[this._currentFamily];
				}
			}

			// Token: 0x17000618 RID: 1560
			// (get) Token: 0x06001EB0 RID: 7856 RVA: 0x000E5445 File Offset: 0x000E3A45
			object IEnumerator.Current
			{
				get
				{
					return ((IEnumerator<FontFamily>)this).Current;
				}
			}

			// Token: 0x06001EB1 RID: 7857 RVA: 0x000E5457 File Offset: 0x000E3A57
			public void Reset()
			{
				this._currentFamily = 0U;
				this._firstEnumeration = true;
			}

			// Token: 0x06001EB2 RID: 7858 RVA: 0x00087B63 File Offset: 0x00086163
			public void Dispose()
			{
			}

			// Token: 0x06001EB3 RID: 7859 RVA: 0x000E5467 File Offset: 0x000E3A67
			IEnumerator<FontFamily> IEnumerable<FontFamily>.GetEnumerator()
			{
				return this;
			}

			// Token: 0x06001EB4 RID: 7860 RVA: 0x000E5474 File Offset: 0x000E3A74
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<FontFamily>)this).GetEnumerator();
			}

			// Token: 0x040014C9 RID: 5321
			private uint _familyCount;

			// Token: 0x040014CA RID: 5322
			private FontCollection _fontCollection;

			// Token: 0x040014CB RID: 5323
			private bool _firstEnumeration;

			// Token: 0x040014CC RID: 5324
			private uint _currentFamily;
		}
	}
}
