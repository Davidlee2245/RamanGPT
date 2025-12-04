using System;
using System.Collections.Generic;
using System.Windows.Markup;
using System.Windows.Media;
using MS.Internal.PresentationCore;

namespace MS.Internal.FontFace
{
	// Token: 0x02000136 RID: 310
	internal sealed class CompositeFontInfo
	{
		// Token: 0x06000FD6 RID: 4054 RVA: 0x000AEB10 File Offset: 0x000AD110
		internal CompositeFontInfo()
		{
			this._familyNames = new LanguageSpecificStringDictionary(new Dictionary<XmlLanguage, string>(1));
			this._familyMaps = new FontFamilyMapCollection(this);
			this._defaultFamilyMapRanges = CompositeFontInfo.EmptyFamilyMapRanges;
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x000AEB40 File Offset: 0x000AD140
		internal void PrepareToAddFamilyMap(FontFamilyMap familyMap)
		{
			if (familyMap == null)
			{
				throw new ArgumentNullException("familyMap");
			}
			if (string.IsNullOrEmpty(familyMap.Target))
			{
				throw new ArgumentException(SR.Get("FamilyMap_TargetNotSet"));
			}
			if (familyMap.Language != null)
			{
				if (this._familyMapRangesByLanguage == null)
				{
					this._familyMapRangesByLanguage = new Dictionary<XmlLanguage, ushort[]>(1);
					this._familyMapRangesByLanguage.Add(familyMap.Language, CompositeFontInfo.EmptyFamilyMapRanges);
					return;
				}
				if (!this._familyMapRangesByLanguage.ContainsKey(familyMap.Language))
				{
					this._familyMapRangesByLanguage.Add(familyMap.Language, CompositeFontInfo.EmptyFamilyMapRanges);
				}
			}
		}

		// Token: 0x06000FD8 RID: 4056 RVA: 0x000AEBD4 File Offset: 0x000AD1D4
		internal void InvalidateFamilyMapRanges()
		{
			this._defaultFamilyMapRanges = CompositeFontInfo.EmptyFamilyMapRanges;
			if (this._familyMapRangesByLanguage != null)
			{
				Dictionary<XmlLanguage, ushort[]> dictionary = new Dictionary<XmlLanguage, ushort[]>(this._familyMapRangesByLanguage.Count);
				foreach (XmlLanguage key in this._familyMapRangesByLanguage.Keys)
				{
					dictionary.Add(key, CompositeFontInfo.EmptyFamilyMapRanges);
				}
				this._familyMapRangesByLanguage = dictionary;
			}
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x000AEC5C File Offset: 0x000AD25C
		internal ushort[] GetFamilyMapsOfLanguage(XmlLanguage language)
		{
			ushort[] array = null;
			if (this._familyMapRangesByLanguage != null && language != null)
			{
				foreach (XmlLanguage xmlLanguage in language.MatchingLanguages)
				{
					if (xmlLanguage.IetfLanguageTag.Length == 0)
					{
						break;
					}
					if (this._familyMapRangesByLanguage.TryGetValue(xmlLanguage, out array))
					{
						if (!this.IsFamilyMapRangesValid(array))
						{
							array = this.CreateFamilyMapRanges(xmlLanguage);
							this._familyMapRangesByLanguage[xmlLanguage] = array;
						}
						return array;
					}
				}
			}
			if (!this.IsFamilyMapRangesValid(this._defaultFamilyMapRanges))
			{
				this._defaultFamilyMapRanges = this.CreateFamilyMapRanges(null);
			}
			return this._defaultFamilyMapRanges;
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x000AED20 File Offset: 0x000AD320
		internal FontFamilyMap GetFamilyMapOfChar(ushort[] familyMapRanges, int ch)
		{
			for (int i = 1; i < familyMapRanges.Length; i += 2)
			{
				int num = (int)familyMapRanges[i];
				int num2 = (int)familyMapRanges[i + 1];
				for (int j = num; j < num2; j++)
				{
					FontFamilyMap fontFamilyMap = this._familyMaps[j];
					Invariant.Assert(fontFamilyMap != null);
					if (fontFamilyMap.InRange(ch))
					{
						return fontFamilyMap;
					}
				}
			}
			return FontFamilyMap.Default;
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x000AED75 File Offset: 0x000AD375
		private bool IsFamilyMapRangesValid(ushort[] familyMapRanges)
		{
			return (int)familyMapRanges[0] == this._familyMaps.Count;
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x000AED88 File Offset: 0x000AD388
		private ushort[] CreateFamilyMapRanges(XmlLanguage language)
		{
			ushort[] array = new ushort[7];
			array[0] = (ushort)this._familyMaps.Count;
			int num = 1;
			for (int i = 0; i < this._familyMaps.Count; i++)
			{
				if (FontFamilyMap.MatchLanguage(this._familyMaps[i].Language, language))
				{
					if (num + 2 > array.Length)
					{
						ushort[] array2 = new ushort[array.Length * 2 - 1];
						array.CopyTo(array2, 0);
						array = array2;
					}
					array[num++] = (ushort)i;
					i++;
					while (i < this._familyMaps.Count && FontFamilyMap.MatchLanguage(this._familyMaps[i].Language, language))
					{
						i++;
					}
					array[num++] = (ushort)i;
				}
			}
			if (num < array.Length)
			{
				ushort[] array3 = new ushort[num];
				Array.Copy(array, array3, num);
				array = array3;
			}
			return array;
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000FDD RID: 4061 RVA: 0x000AEE5C File Offset: 0x000AD45C
		internal FamilyTypefaceCollection FamilyTypefaces
		{
			get
			{
				return this._familyTypefaces;
			}
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x000AEE64 File Offset: 0x000AD464
		internal FamilyTypefaceCollection GetFamilyTypefaceList()
		{
			if (this._familyTypefaces == null)
			{
				this._familyTypefaces = new FamilyTypefaceCollection();
			}
			return this._familyTypefaces;
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000FDF RID: 4063 RVA: 0x000AEE7F File Offset: 0x000AD47F
		// (set) Token: 0x06000FE0 RID: 4064 RVA: 0x000AEE87 File Offset: 0x000AD487
		internal double Baseline
		{
			get
			{
				return this._baseline;
			}
			set
			{
				CompositeFontParser.VerifyNonNegativeMultiplierOfEm("Baseline", ref value);
				this._baseline = value;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000FE1 RID: 4065 RVA: 0x000AEE9C File Offset: 0x000AD49C
		// (set) Token: 0x06000FE2 RID: 4066 RVA: 0x000AEEA4 File Offset: 0x000AD4A4
		internal double LineSpacing
		{
			get
			{
				return this._lineSpacing;
			}
			set
			{
				CompositeFontParser.VerifyPositiveMultiplierOfEm("LineSpacing", ref value);
				this._lineSpacing = value;
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000FE3 RID: 4067 RVA: 0x000AEEB9 File Offset: 0x000AD4B9
		internal LanguageSpecificStringDictionary FamilyNames
		{
			get
			{
				return this._familyNames;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000FE4 RID: 4068 RVA: 0x000AEEC1 File Offset: 0x000AD4C1
		internal FontFamilyMapCollection FamilyMaps
		{
			get
			{
				return this._familyMaps;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000FE5 RID: 4069 RVA: 0x000AEEC9 File Offset: 0x000AD4C9
		internal ICollection<XmlLanguage> FamilyMapLanguages
		{
			get
			{
				if (this._familyMapRangesByLanguage != null)
				{
					return this._familyMapRangesByLanguage.Keys;
				}
				return null;
			}
		}

		// Token: 0x04000B62 RID: 2914
		private LanguageSpecificStringDictionary _familyNames;

		// Token: 0x04000B63 RID: 2915
		private double _baseline;

		// Token: 0x04000B64 RID: 2916
		private double _lineSpacing;

		// Token: 0x04000B65 RID: 2917
		private FamilyTypefaceCollection _familyTypefaces;

		// Token: 0x04000B66 RID: 2918
		private FontFamilyMapCollection _familyMaps;

		// Token: 0x04000B67 RID: 2919
		private ushort[] _defaultFamilyMapRanges;

		// Token: 0x04000B68 RID: 2920
		private Dictionary<XmlLanguage, ushort[]> _familyMapRangesByLanguage;

		// Token: 0x04000B69 RID: 2921
		private const int InitialCultureCount = 1;

		// Token: 0x04000B6A RID: 2922
		private const int InitialTargetFamilyCount = 1;

		// Token: 0x04000B6B RID: 2923
		private static readonly ushort[] EmptyFamilyMapRanges = new ushort[1];

		// Token: 0x04000B6C RID: 2924
		private const int InitialFamilyMapRangesCapacity = 7;

		// Token: 0x04000B6D RID: 2925
		internal const int FirstFamilyMapRange = 1;
	}
}
