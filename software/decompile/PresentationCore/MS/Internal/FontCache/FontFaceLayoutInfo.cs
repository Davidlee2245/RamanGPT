using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Media;
using MS.Internal.FontFace;
using MS.Internal.PresentationCore;
using MS.Internal.Shaping;
using MS.Internal.Text.TextInterface;

namespace MS.Internal.FontCache
{
	// Token: 0x020002D9 RID: 729
	[FriendAccessAllowed]
	internal sealed class FontFaceLayoutInfo
	{
		// Token: 0x06001ECC RID: 7884 RVA: 0x000E5BE4 File Offset: 0x000E41E4
		internal FontFaceLayoutInfo(Font font)
		{
			this._fontTechnologyInitialized = false;
			this._typographyAvailabilitiesInitialized = false;
			this._gsubInitialized = false;
			this._gposInitialized = false;
			this._gdefInitialized = false;
			this._embeddingRightsInitialized = false;
			this._gsubCache = null;
			this._gposCache = null;
			this._gsub = null;
			this._gpos = null;
			this._gdef = null;
			this._font = font;
			this._cmap = new FontFaceLayoutInfo.IntMap(this._font);
			this._cmap.TryGetValue(32, out this._blankGlyphIndex);
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06001ECD RID: 7885 RVA: 0x000E5C70 File Offset: 0x000E4270
		internal FontFaceLayoutInfo.IntMap CharacterMap
		{
			get
			{
				return this._cmap;
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06001ECE RID: 7886 RVA: 0x000E5C78 File Offset: 0x000E4278
		internal ushort BlankGlyph
		{
			get
			{
				return this._blankGlyphIndex;
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06001ECF RID: 7887 RVA: 0x000E5C80 File Offset: 0x000E4280
		internal ushort DesignEmHeight
		{
			get
			{
				return this._font.Metrics.DesignUnitsPerEm;
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06001ED0 RID: 7888 RVA: 0x000E5C94 File Offset: 0x000E4294
		internal FontEmbeddingRight EmbeddingRights
		{
			get
			{
				if (!this._embeddingRightsInitialized)
				{
					FontEmbeddingRight embeddingRights = FontEmbeddingRight.RestrictedLicense;
					FontFace fontFace = this._font.GetFontFace();
					ushort num;
					bool flag;
					try
					{
						flag = fontFace.ReadFontEmbeddingRights(out num);
					}
					finally
					{
						fontFace.Release();
					}
					if (flag)
					{
						if ((num & 14) == 0)
						{
							int num2 = (int)(num & 768);
							if (num2 <= 256)
							{
								if (num2 != 0)
								{
									if (num2 == 256)
									{
										embeddingRights = FontEmbeddingRight.InstallableButNoSubsetting;
									}
								}
								else
								{
									embeddingRights = FontEmbeddingRight.Installable;
								}
							}
							else if (num2 != 512)
							{
								if (num2 == 768)
								{
									embeddingRights = FontEmbeddingRight.InstallableButNoSubsettingAndWithBitmapsOnly;
								}
							}
							else
							{
								embeddingRights = FontEmbeddingRight.InstallableButWithBitmapsOnly;
							}
						}
						else if ((num & 8) != 0)
						{
							int num2 = (int)(num & 768);
							if (num2 <= 256)
							{
								if (num2 != 0)
								{
									if (num2 == 256)
									{
										embeddingRights = FontEmbeddingRight.EditableButNoSubsetting;
									}
								}
								else
								{
									embeddingRights = FontEmbeddingRight.Editable;
								}
							}
							else if (num2 != 512)
							{
								if (num2 == 768)
								{
									embeddingRights = FontEmbeddingRight.EditableButNoSubsettingAndWithBitmapsOnly;
								}
							}
							else
							{
								embeddingRights = FontEmbeddingRight.EditableButWithBitmapsOnly;
							}
						}
						else if ((num & 4) != 0)
						{
							int num2 = (int)(num & 768);
							if (num2 <= 256)
							{
								if (num2 != 0)
								{
									if (num2 == 256)
									{
										embeddingRights = FontEmbeddingRight.PreviewAndPrintButNoSubsetting;
									}
								}
								else
								{
									embeddingRights = FontEmbeddingRight.PreviewAndPrint;
								}
							}
							else if (num2 != 512)
							{
								if (num2 == 768)
								{
									embeddingRights = FontEmbeddingRight.PreviewAndPrintButNoSubsettingAndWithBitmapsOnly;
								}
							}
							else
							{
								embeddingRights = FontEmbeddingRight.PreviewAndPrintButWithBitmapsOnly;
							}
						}
					}
					this._embeddingRights = embeddingRights;
					this._embeddingRightsInitialized = true;
				}
				return this._embeddingRights;
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06001ED1 RID: 7889 RVA: 0x000E5DEC File Offset: 0x000E43EC
		internal FontTechnology FontTechnology
		{
			get
			{
				if (!this._fontTechnologyInitialized)
				{
					this.ComputeFontTechnology();
					this._fontTechnologyInitialized = true;
				}
				return this._fontTechnology;
			}
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06001ED2 RID: 7890 RVA: 0x000E5E09 File Offset: 0x000E4409
		internal TypographyAvailabilities TypographyAvailabilities
		{
			get
			{
				if (!this._typographyAvailabilitiesInitialized)
				{
					this.ComputeTypographyAvailabilities();
					this._typographyAvailabilitiesInitialized = true;
				}
				return this._typographyAvailabilities;
			}
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06001ED3 RID: 7891 RVA: 0x000E5E28 File Offset: 0x000E4428
		internal ushort GlyphCount
		{
			get
			{
				FontFace fontFace = this._font.GetFontFace();
				ushort glyphCount;
				try
				{
					glyphCount = fontFace.GlyphCount;
				}
				finally
				{
					fontFace.Release();
				}
				return glyphCount;
			}
		}

		// Token: 0x06001ED4 RID: 7892 RVA: 0x000E5E64 File Offset: 0x000E4464
		private byte[] GetFontTable(OpenTypeTableTag openTypeTableTag)
		{
			FontFace fontFace = this._font.GetFontFace();
			byte[] result;
			try
			{
				if (!fontFace.TryGetFontTable(openTypeTableTag, out result))
				{
					result = null;
				}
			}
			finally
			{
				fontFace.Release();
			}
			return result;
		}

		// Token: 0x06001ED5 RID: 7893 RVA: 0x000E5EA4 File Offset: 0x000E44A4
		internal byte[] Gsub()
		{
			if (!this._gsubInitialized)
			{
				this._gsub = this.GetFontTable(OpenTypeTableTag.TTO_GSUB);
				this._gsubInitialized = true;
			}
			return this._gsub;
		}

		// Token: 0x06001ED6 RID: 7894 RVA: 0x000E5ECC File Offset: 0x000E44CC
		internal byte[] Gpos()
		{
			if (!this._gposInitialized)
			{
				this._gpos = this.GetFontTable(OpenTypeTableTag.TTO_GPOS);
				this._gposInitialized = true;
			}
			return this._gpos;
		}

		// Token: 0x06001ED7 RID: 7895 RVA: 0x000E5EF4 File Offset: 0x000E44F4
		internal byte[] Gdef()
		{
			if (!this._gdefInitialized)
			{
				this._gdef = this.GetFontTable(OpenTypeTableTag.TTO_GDEF);
				this._gdefInitialized = true;
			}
			return this._gdef;
		}

		// Token: 0x06001ED8 RID: 7896 RVA: 0x000E5F1C File Offset: 0x000E451C
		internal byte[] GetTableCache(OpenTypeTags tableTag)
		{
			if (tableTag != OpenTypeTags.GPOS)
			{
				if (tableTag != OpenTypeTags.GSUB)
				{
					throw new NotSupportedException();
				}
				if (this.Gsub() != null)
				{
					return this._gsubCache;
				}
			}
			else if (this.Gpos() != null)
			{
				return this._gposCache;
			}
			return null;
		}

		// Token: 0x06001ED9 RID: 7897 RVA: 0x000E5F53 File Offset: 0x000E4553
		internal byte[] AllocateTableCache(OpenTypeTags tableTag, int size)
		{
			if (tableTag == OpenTypeTags.GPOS)
			{
				this._gposCache = new byte[size];
				return this._gposCache;
			}
			if (tableTag == OpenTypeTags.GSUB)
			{
				this._gsubCache = new byte[size];
				return this._gsubCache;
			}
			throw new NotSupportedException();
		}

		// Token: 0x06001EDA RID: 7898 RVA: 0x000E5F90 File Offset: 0x000E4590
		private void ComputeFontTechnology()
		{
			FontFace fontFace = this._font.GetFontFace();
			try
			{
				if (fontFace.Type == FontFaceType.TrueTypeCollection)
				{
					this._fontTechnology = FontTechnology.TrueTypeCollection;
				}
				else if (fontFace.Type == FontFaceType.CFF)
				{
					this._fontTechnology = FontTechnology.PostscriptOpenType;
				}
				else
				{
					this._fontTechnology = FontTechnology.TrueType;
				}
			}
			finally
			{
				fontFace.Release();
			}
		}

		// Token: 0x06001EDB RID: 7899 RVA: 0x000E5FEC File Offset: 0x000E45EC
		private unsafe void ComputeTypographyAvailabilities()
		{
			int num = this.GlyphCount + 31 >> 5;
			uint[] uints = BufferCache.GetUInts(num);
			Array.Clear(uints, 0, num);
			ushort num2 = ushort.MaxValue;
			ushort num3 = 0;
			TypographyAvailabilities typographyAvailabilities = TypographyAvailabilities.None;
			GsubGposTables font = new GsubGposTables(this);
			for (int i = 0; i < FontFaceLayoutInfo.fastTextRanges.Length; i++)
			{
				uint[] fullRange = FontFaceLayoutInfo.fastTextRanges[i].GetFullRange();
				ushort[] ushorts = BufferCache.GetUShorts(fullRange.Length);
				fixed (uint* ptr = &fullRange[0])
				{
					uint* pKeys = ptr;
					fixed (ushort* ptr2 = &ushorts[0])
					{
						ushort* pIndices = ptr2;
						this.CharacterMap.TryGetValues(pKeys, checked((uint)fullRange.Length), pIndices);
					}
				}
				for (int j = 0; j < fullRange.Length; j++)
				{
					ushort num4 = ushorts[j];
					if (num4 != 0)
					{
						uints[num4 >> 5] |= 1U << (int)(num4 % 32);
						if (num4 > num3)
						{
							num3 = num4;
						}
						if (num4 < num2)
						{
							num2 = num4;
						}
					}
				}
				BufferCache.ReleaseUShorts(ushorts);
			}
			WritingSystem[] array;
			if (OpenTypeLayout.GetComplexLanguageList(font, FontFaceLayoutInfo.LoclFeature, uints, num2, num3, out array) != OpenTypeLayoutResult.Success)
			{
				this._typographyAvailabilities = TypographyAvailabilities.None;
				return;
			}
			if (array != null)
			{
				TypographyAvailabilities typographyAvailabilities2 = TypographyAvailabilities.FastTextMajorLanguageLocalizedFormAvailable | TypographyAvailabilities.FastTextExtraLanguageLocalizedFormAvailable;
				int num5 = 0;
				while (num5 < array.Length && typographyAvailabilities != typographyAvailabilities2)
				{
					if (MajorLanguages.Contains((ScriptTags)array[num5].scriptTag, (LanguageTags)array[num5].langSysTag))
					{
						typographyAvailabilities |= TypographyAvailabilities.FastTextMajorLanguageLocalizedFormAvailable;
					}
					else
					{
						typographyAvailabilities |= TypographyAvailabilities.FastTextExtraLanguageLocalizedFormAvailable;
					}
					num5++;
				}
			}
			if (OpenTypeLayout.GetComplexLanguageList(font, FontFaceLayoutInfo.RequiredTypographyFeatures, uints, num2, num3, out array) != OpenTypeLayoutResult.Success)
			{
				this._typographyAvailabilities = TypographyAvailabilities.None;
				return;
			}
			if (array != null)
			{
				typographyAvailabilities |= TypographyAvailabilities.FastTextTypographyAvailable;
			}
			for (int k = 0; k < num; k++)
			{
				uints[k] = uint.MaxValue;
			}
			if (OpenTypeLayout.GetComplexLanguageList(font, FontFaceLayoutInfo.RequiredFeatures, uints, num2, num3, out array) != OpenTypeLayoutResult.Success)
			{
				this._typographyAvailabilities = TypographyAvailabilities.None;
				return;
			}
			if (array != null)
			{
				for (int l = 0; l < array.Length; l++)
				{
					if (array[l].scriptTag == 1751215721U)
					{
						typographyAvailabilities |= TypographyAvailabilities.IdeoTypographyAvailable;
					}
					else
					{
						typographyAvailabilities |= TypographyAvailabilities.Available;
					}
				}
			}
			if (typographyAvailabilities != TypographyAvailabilities.None)
			{
				typographyAvailabilities |= TypographyAvailabilities.Available;
			}
			this._typographyAvailabilities = typographyAvailabilities;
			BufferCache.ReleaseUInts(uints);
		}

		// Token: 0x040014E4 RID: 5348
		private FontTechnology _fontTechnology;

		// Token: 0x040014E5 RID: 5349
		private TypographyAvailabilities _typographyAvailabilities;

		// Token: 0x040014E6 RID: 5350
		private FontEmbeddingRight _embeddingRights;

		// Token: 0x040014E7 RID: 5351
		private bool _embeddingRightsInitialized;

		// Token: 0x040014E8 RID: 5352
		private bool _gsubInitialized;

		// Token: 0x040014E9 RID: 5353
		private bool _gposInitialized;

		// Token: 0x040014EA RID: 5354
		private bool _gdefInitialized;

		// Token: 0x040014EB RID: 5355
		private bool _fontTechnologyInitialized;

		// Token: 0x040014EC RID: 5356
		private bool _typographyAvailabilitiesInitialized;

		// Token: 0x040014ED RID: 5357
		private byte[] _gsubCache;

		// Token: 0x040014EE RID: 5358
		private byte[] _gposCache;

		// Token: 0x040014EF RID: 5359
		private byte[] _gsub;

		// Token: 0x040014F0 RID: 5360
		private byte[] _gpos;

		// Token: 0x040014F1 RID: 5361
		private byte[] _gdef;

		// Token: 0x040014F2 RID: 5362
		private Font _font;

		// Token: 0x040014F3 RID: 5363
		private ushort _blankGlyphIndex;

		// Token: 0x040014F4 RID: 5364
		private FontFaceLayoutInfo.IntMap _cmap;

		// Token: 0x040014F5 RID: 5365
		private static readonly uint[] LoclFeature = new uint[]
		{
			1819239276U
		};

		// Token: 0x040014F6 RID: 5366
		private static readonly uint[] RequiredTypographyFeatures = new uint[]
		{
			1667460464U,
			1919707495U,
			1818847073U,
			1668049255U,
			1667329140U,
			1801810542U,
			1835102827U,
			1835756907U
		};

		// Token: 0x040014F7 RID: 5367
		private static readonly uint[] RequiredFeatures = new uint[]
		{
			1819239276U,
			1667460464U,
			1919707495U,
			1818847073U,
			1668049255U,
			1667329140U,
			1801810542U,
			1835102827U,
			1835756907U
		};

		// Token: 0x040014F8 RID: 5368
		private static readonly UnicodeRange[] fastTextRanges = new UnicodeRange[]
		{
			new UnicodeRange(32, 126),
			new UnicodeRange(161, 255),
			new UnicodeRange(256, 383),
			new UnicodeRange(384, 591),
			new UnicodeRange(7680, 7935),
			new UnicodeRange(12352, 12440),
			new UnicodeRange(12443, 12447),
			new UnicodeRange(12448, 12543)
		};

		// Token: 0x020002DA RID: 730
		private static class Os2EmbeddingFlags
		{
			// Token: 0x040014F9 RID: 5369
			public const ushort RestrictedLicense = 2;

			// Token: 0x040014FA RID: 5370
			public const ushort PreviewAndPrint = 4;

			// Token: 0x040014FB RID: 5371
			public const ushort Editable = 8;

			// Token: 0x040014FC RID: 5372
			public const ushort InstallableMask = 14;

			// Token: 0x040014FD RID: 5373
			public const ushort NoSubsetting = 256;

			// Token: 0x040014FE RID: 5374
			public const ushort BitmapOnly = 512;
		}

		// Token: 0x020002DB RID: 731
		internal sealed class IntMap : IDictionary<int, ushort>, ICollection<KeyValuePair<int, ushort>>, IEnumerable<KeyValuePair<int, ushort>>, IEnumerable
		{
			// Token: 0x06001EDD RID: 7901 RVA: 0x000E6302 File Offset: 0x000E4902
			internal IntMap(Font font)
			{
				this._font = font;
				this._cmap = null;
			}

			// Token: 0x17000625 RID: 1573
			// (get) Token: 0x06001EDE RID: 7902 RVA: 0x000E6318 File Offset: 0x000E4918
			private Dictionary<int, ushort> CMap
			{
				get
				{
					if (this._cmap == null)
					{
						lock (this)
						{
							if (this._cmap == null)
							{
								this._cmap = new Dictionary<int, ushort>();
								for (int i = 0; i <= 1114111; i++)
								{
									ushort value;
									if (this.TryGetValue(i, out value))
									{
										this._cmap.Add(i, value);
									}
								}
							}
						}
					}
					return this._cmap;
				}
			}

			// Token: 0x06001EDF RID: 7903 RVA: 0x00087AF7 File Offset: 0x000860F7
			public void Add(int key, ushort value)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EE0 RID: 7904 RVA: 0x000E6398 File Offset: 0x000E4998
			public bool ContainsKey(int key)
			{
				return this._font.HasCharacter(checked((uint)key));
			}

			// Token: 0x17000626 RID: 1574
			// (get) Token: 0x06001EE1 RID: 7905 RVA: 0x000E63A7 File Offset: 0x000E49A7
			public ICollection<int> Keys
			{
				get
				{
					return this.CMap.Keys;
				}
			}

			// Token: 0x06001EE2 RID: 7906 RVA: 0x00087AF7 File Offset: 0x000860F7
			public bool Remove(int key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EE3 RID: 7907 RVA: 0x000E63B4 File Offset: 0x000E49B4
			public unsafe bool TryGetValue(int key, out ushort value)
			{
				uint num = checked((uint)key);
				uint* pCodePoints = &num;
				FontFace fontFace = this._font.GetFontFace();
				ushort num2;
				try
				{
					fontFace.GetArrayOfGlyphIndices((uint*)pCodePoints, 1U, &num2);
				}
				finally
				{
					fontFace.Release();
				}
				value = num2;
				return value > 0;
			}

			// Token: 0x06001EE4 RID: 7908 RVA: 0x000E6400 File Offset: 0x000E4A00
			internal unsafe void TryGetValues(uint* pKeys, uint characterCount, ushort* pIndices)
			{
				FontFace fontFace = this._font.GetFontFace();
				try
				{
					fontFace.GetArrayOfGlyphIndices((uint*)pKeys, characterCount, pIndices);
				}
				finally
				{
					fontFace.Release();
				}
			}

			// Token: 0x17000627 RID: 1575
			// (get) Token: 0x06001EE5 RID: 7909 RVA: 0x000E643C File Offset: 0x000E4A3C
			public ICollection<ushort> Values
			{
				get
				{
					return this.CMap.Values;
				}
			}

			// Token: 0x17000628 RID: 1576
			ushort IDictionary<int, ushort>.this[int i]
			{
				get
				{
					ushort result;
					if (!this.TryGetValue(i, out result))
					{
						throw new KeyNotFoundException();
					}
					return result;
				}
				set
				{
					throw new NotSupportedException();
				}
			}

			// Token: 0x06001EE8 RID: 7912 RVA: 0x00087AF7 File Offset: 0x000860F7
			public void Add(KeyValuePair<int, ushort> item)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EE9 RID: 7913 RVA: 0x00087AF7 File Offset: 0x000860F7
			public void Clear()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EEA RID: 7914 RVA: 0x000E646B File Offset: 0x000E4A6B
			public bool Contains(KeyValuePair<int, ushort> item)
			{
				return this.ContainsKey(item.Key);
			}

			// Token: 0x06001EEB RID: 7915 RVA: 0x000E647C File Offset: 0x000E4A7C
			public void CopyTo(KeyValuePair<int, ushort>[] array, int arrayIndex)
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
				foreach (KeyValuePair<int, ushort> keyValuePair in this)
				{
					array[arrayIndex++] = keyValuePair;
				}
			}

			// Token: 0x17000629 RID: 1577
			// (get) Token: 0x06001EEC RID: 7916 RVA: 0x000E6514 File Offset: 0x000E4B14
			public int Count
			{
				get
				{
					return this.CMap.Count;
				}
			}

			// Token: 0x1700062A RID: 1578
			// (get) Token: 0x06001EED RID: 7917 RVA: 0x00087B3A File Offset: 0x0008613A
			public bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06001EEE RID: 7918 RVA: 0x00087AF7 File Offset: 0x000860F7
			public bool Remove(KeyValuePair<int, ushort> item)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EEF RID: 7919 RVA: 0x000E6521 File Offset: 0x000E4B21
			public IEnumerator<KeyValuePair<int, ushort>> GetEnumerator()
			{
				return this.CMap.GetEnumerator();
			}

			// Token: 0x06001EF0 RID: 7920 RVA: 0x000E6533 File Offset: 0x000E4B33
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<KeyValuePair<int, ushort>>)this).GetEnumerator();
			}

			// Token: 0x040014FF RID: 5375
			private Font _font;

			// Token: 0x04001500 RID: 5376
			private Dictionary<int, ushort> _cmap;
		}
	}
}
