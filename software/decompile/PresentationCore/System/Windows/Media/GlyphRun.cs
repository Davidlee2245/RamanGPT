using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Markup;
using System.Windows.Media.Composition;
using System.Windows.Media.Converters;
using System.Windows.Media.TextFormatting;
using MS.Internal;
using MS.Internal.FontCache;
using MS.Internal.PresentationCore;
using MS.Internal.Text.TextInterface;
using MS.Internal.TextFormatting;

namespace System.Windows.Media
{
	// Token: 0x02000213 RID: 531
	public class GlyphRun : DUCE.IResource, ISupportInitialize
	{
		// Token: 0x060019B3 RID: 6579 RVA: 0x000D38CF File Offset: 0x000D1ECF
		[Obsolete("Use the PixelsPerDip override", false)]
		public GlyphRun()
		{
		}

		// Token: 0x060019B4 RID: 6580 RVA: 0x000D38E2 File Offset: 0x000D1EE2
		public GlyphRun(float pixelsPerDip)
		{
			this._pixelsPerDip = pixelsPerDip;
		}

		// Token: 0x060019B5 RID: 6581 RVA: 0x000D38FC File Offset: 0x000D1EFC
		[CLSCompliant(false)]
		public GlyphRun(GlyphTypeface glyphTypeface, int bidiLevel, bool isSideways, double renderingEmSize, float pixelsPerDip, IList<ushort> glyphIndices, Point baselineOrigin, IList<double> advanceWidths, IList<Point> glyphOffsets, IList<char> characters, string deviceFontName, IList<ushort> clusterMap, IList<bool> caretStops, XmlLanguage language)
		{
			this.Initialize(glyphTypeface, bidiLevel, isSideways, renderingEmSize, pixelsPerDip, glyphIndices, baselineOrigin, advanceWidths, glyphOffsets, characters, deviceFontName, clusterMap, caretStops, language, TextFormattingMode.Ideal);
			this._flags |= GlyphRun.GlyphRunFlags.CacheInkBounds;
		}

		// Token: 0x060019B6 RID: 6582 RVA: 0x000D394C File Offset: 0x000D1F4C
		[Obsolete("Use the PixelsPerDip override", false)]
		[CLSCompliant(false)]
		public GlyphRun(GlyphTypeface glyphTypeface, int bidiLevel, bool isSideways, double renderingEmSize, IList<ushort> glyphIndices, Point baselineOrigin, IList<double> advanceWidths, IList<Point> glyphOffsets, IList<char> characters, string deviceFontName, IList<ushort> clusterMap, IList<bool> caretStops, XmlLanguage language)
		{
			this.Initialize(glyphTypeface, bidiLevel, isSideways, renderingEmSize, Util.PixelsPerDip, glyphIndices, baselineOrigin, advanceWidths, glyphOffsets, characters, deviceFontName, clusterMap, caretStops, language, TextFormattingMode.Ideal);
			this._flags |= GlyphRun.GlyphRunFlags.CacheInkBounds;
		}

		// Token: 0x060019B7 RID: 6583 RVA: 0x000D399C File Offset: 0x000D1F9C
		internal static GlyphRun TryCreate(GlyphTypeface glyphTypeface, int bidiLevel, bool isSideways, double renderingEmSize, float pixelsPerDip, IList<ushort> glyphIndices, Point baselineOrigin, IList<double> advanceWidths, IList<Point> glyphOffsets, IList<char> characters, string deviceFontName, IList<ushort> clusterMap, IList<bool> caretStops, XmlLanguage language, TextFormattingMode textLayout)
		{
			GlyphRun glyphRun = new GlyphRun(pixelsPerDip);
			glyphRun.Initialize(glyphTypeface, bidiLevel, isSideways, renderingEmSize, pixelsPerDip, glyphIndices, baselineOrigin, advanceWidths, glyphOffsets, characters, deviceFontName, clusterMap, caretStops, language, textLayout);
			glyphRun._flags |= GlyphRun.GlyphRunFlags.CacheInkBounds;
			if (glyphRun.IsInitialized)
			{
				return glyphRun;
			}
			return null;
		}

		// Token: 0x060019B8 RID: 6584 RVA: 0x000D39EC File Offset: 0x000D1FEC
		private void Initialize(GlyphTypeface glyphTypeface, int bidiLevel, bool isSideways, double renderingEmSize, float pixelsPerDip, IList<ushort> glyphIndices, Point baselineOrigin, IList<double> advanceWidths, IList<Point> glyphOffsets, IList<char> characters, string deviceFontName, IList<ushort> clusterMap, IList<bool> caretStops, XmlLanguage language, TextFormattingMode textFormattingMode)
		{
			if (glyphTypeface != null && glyphIndices != null && advanceWidths != null && renderingEmSize >= 0.0 && glyphIndices.Count > 0 && glyphIndices.Count <= 65535 && advanceWidths.Count == glyphIndices.Count && (glyphOffsets == null || (glyphOffsets != null && glyphOffsets.Count != 0 && glyphOffsets.Count == glyphIndices.Count)))
			{
				this._textFormattingMode = textFormattingMode;
				this._glyphIndices = glyphIndices;
				this._characters = characters;
				this._clusterMap = clusterMap;
				this._baselineOrigin = baselineOrigin;
				this._renderingEmSize = renderingEmSize;
				this._advanceWidths = advanceWidths;
				this._glyphOffsets = glyphOffsets;
				this._glyphTypeface = glyphTypeface;
				this._flags = (isSideways ? GlyphRun.GlyphRunFlags.IsSideways : GlyphRun.GlyphRunFlags.None);
				this._bidiLevel = bidiLevel;
				this._caretStops = caretStops;
				this._language = language;
				this._deviceFontName = deviceFontName;
				this._pixelsPerDip = pixelsPerDip;
				if (characters != null && characters.Count != 0)
				{
					if (clusterMap != null && clusterMap.Count != 0)
					{
						if (clusterMap.Count != characters.Count)
						{
							throw new ArgumentException(SR.Get("CollectionNumberOfElementsShouldBeEqualTo", new object[]
							{
								characters.Count
							}), "clusterMap");
						}
						if (clusterMap[0] != 0)
						{
							throw new ArgumentException(SR.Get("ClusterMapFirstEntryMustBeZero"), "clusterMap");
						}
						int glyphCount = this.GlyphCount;
						int count = clusterMap.Count;
						ushort num = clusterMap[0];
						for (int i = 1; i < count; i++)
						{
							ushort num2 = clusterMap[i];
							if (num2 >= num && (int)num2 < glyphCount)
							{
								num = num2;
							}
							else
							{
								if (clusterMap[i] < clusterMap[i - 1])
								{
									throw new ArgumentException(SR.Get("ClusterMapEntriesShouldNotDecrease"), "clusterMap");
								}
								if ((int)clusterMap[i] >= this.GlyphCount)
								{
									throw new ArgumentException(SR.Get("ClusterMapEntryShouldPointWithinGlyphIndices"), "clusterMap");
								}
							}
						}
					}
					else if (this.GlyphCount != characters.Count)
					{
						throw new ArgumentException(SR.Get("CollectionNumberOfElementsShouldBeEqualTo", new object[]
						{
							this.GlyphCount
						}), "clusterMap");
					}
				}
				if (caretStops != null && caretStops.Count != 0 && caretStops.Count != this.CodepointCount + 1)
				{
					throw new ArgumentException(SR.Get("CollectionNumberOfElementsShouldBeEqualTo", new object[]
					{
						this.CodepointCount + 1
					}), "caretStops");
				}
				if (isSideways && (bidiLevel & 1) != 0)
				{
					throw new ArgumentException(SR.Get("SidewaysRTLTextIsNotSupported"));
				}
			}
			else
			{
				if (DoubleUtil.IsNaN(renderingEmSize))
				{
					throw new ArgumentOutOfRangeException("renderingEmSize", SR.Get("ParameterValueCannotBeNaN"));
				}
				if (renderingEmSize < 0.0)
				{
					throw new ArgumentOutOfRangeException("renderingEmSize", SR.Get("ParameterValueCannotBeNegative"));
				}
				if (glyphTypeface == null)
				{
					throw new ArgumentNullException("glyphTypeface");
				}
				if (glyphIndices == null)
				{
					throw new ArgumentNullException("glyphIndices");
				}
				if (glyphIndices.Count <= 0)
				{
					throw new ArgumentException(SR.Get("CollectionNumberOfElementsMustBeGreaterThanZero"), "glyphIndices");
				}
				if (glyphIndices.Count > 65535)
				{
					throw new ArgumentException(SR.Get("CollectionNumberOfElementsMustBeLessOrEqualTo", new object[]
					{
						65535
					}), "glyphIndices");
				}
				if (advanceWidths == null)
				{
					throw new ArgumentNullException("advanceWidths");
				}
				if (advanceWidths.Count != glyphIndices.Count)
				{
					throw new ArgumentException(SR.Get("CollectionNumberOfElementsShouldBeEqualTo", new object[]
					{
						glyphIndices.Count
					}), "advanceWidths");
				}
				if (glyphOffsets != null && glyphOffsets.Count != 0 && glyphOffsets.Count != glyphIndices.Count)
				{
					throw new ArgumentException(SR.Get("CollectionNumberOfElementsShouldBeEqualTo", new object[]
					{
						glyphIndices.Count
					}), "glyphOffsets");
				}
				Invariant.Assert(false);
			}
			this.IsInitialized = true;
		}

		// Token: 0x060019B9 RID: 6585 RVA: 0x000D3DF4 File Offset: 0x000D23F4
		public double GetDistanceFromCaretCharacterHit(CharacterHit characterHit)
		{
			this.CheckInitialized();
			IList<bool> list2;
			if (this.CaretStops == null || this.CaretStops.Count == 0)
			{
				IList<bool> list = new GlyphRun.DefaultCaretStopList(this.CodepointCount);
				list2 = list;
			}
			else
			{
				list2 = this.CaretStops;
			}
			IList<bool> caretStops = list2;
			if (characterHit.FirstCharacterIndex < 0 || characterHit.FirstCharacterIndex > this.CodepointCount)
			{
				throw new ArgumentOutOfRangeException("characterHit");
			}
			int num;
			int num2;
			this.FindNearestCaretStop(characterHit.FirstCharacterIndex, caretStops, out num, out num2);
			if (num == -1)
			{
				return 0.0;
			}
			if (num2 == -1 && characterHit.TrailingLength != 0)
			{
				return 0.0;
			}
			int num3 = (characterHit.TrailingLength == 0) ? num : (num + num2);
			double num4 = 0.0;
			IList<ushort> list3 = this.ClusterMap;
			if (list3 == null)
			{
				list3 = new GlyphRun.DefaultClusterMap(this.CodepointCount);
			}
			int num5 = 0;
			int num6 = num5;
			IList<double> advanceWidths = this.AdvanceWidths;
			double num7;
			for (;;)
			{
				num6++;
				if (num6 >= list3.Count || list3[num6] != list3[num5])
				{
					num7 = 0.0;
					int num8;
					if (num6 >= list3.Count)
					{
						num8 = advanceWidths.Count;
					}
					else
					{
						num8 = (int)list3[num6];
					}
					for (int i = (int)list3[num5]; i < num8; i++)
					{
						num7 += advanceWidths[i];
					}
					if (num3 < num6 || num6 >= list3.Count)
					{
						break;
					}
					num4 += num7;
					num5 = num6;
				}
			}
			num7 *= (double)(num3 - num5) / (double)(num6 - num5);
			return num4 + num7;
		}

		// Token: 0x060019BA RID: 6586 RVA: 0x000D3F88 File Offset: 0x000D2588
		public CharacterHit GetCaretCharacterHitFromDistance(double distance, out bool isInside)
		{
			this.CheckInitialized();
			IList<double> advanceWidths = this.AdvanceWidths;
			IList<bool> list2;
			if (this.CaretStops == null || this.CaretStops.Count == 0)
			{
				IList<bool> list = new GlyphRun.DefaultCaretStopList(this.CodepointCount);
				list2 = list;
			}
			else
			{
				list2 = this.CaretStops;
			}
			IList<bool> list3 = list2;
			IList<ushort> list4 = this.ClusterMap;
			if (list4 == null)
			{
				list4 = new GlyphRun.DefaultClusterMap(this.CodepointCount);
			}
			int num = -1;
			double num2 = 0.0;
			int num3 = -1;
			double num4 = 0.0;
			int num5 = 0;
			for (int i = 1; i < list3.Count; i++)
			{
				if (i >= list4.Count || list4[i] != list4[num5])
				{
					ushort num6 = (i < list4.Count) ? list4[i] : ((ushort)advanceWidths.Count);
					double num7 = 0.0;
					for (int j = (int)list4[num5]; j < (int)num6; j++)
					{
						num7 += advanceWidths[j];
					}
					num7 /= (double)(i - num5);
					for (int k = num5; k < i; k++)
					{
						if (list3[k])
						{
							if (num4 > distance)
							{
								num3 = k;
								goto IL_15A;
							}
							num = k;
							num2 = num4;
						}
						num4 += num7;
					}
					num5 = i;
					goto IL_128;
					IL_15A:
					if (num == -1 && num3 == -1)
					{
						isInside = false;
						if (list3[list3.Count - 1])
						{
							return new CharacterHit(list3.Count - 1, 0);
						}
						return new CharacterHit(0, 0);
					}
					else
					{
						if (num == -1)
						{
							isInside = false;
							return new CharacterHit(num3, 0);
						}
						if (num3 == -1)
						{
							isInside = false;
							return new CharacterHit(num, list3.Count - 1 - num);
						}
						isInside = true;
						if (distance <= (num2 + num4) / 2.0)
						{
							return new CharacterHit(num, 0);
						}
						return new CharacterHit(num, num3 - num);
					}
				}
				IL_128:;
			}
			if (list3[list3.Count - 1] && num4 > distance)
			{
				num3 = list3.Count - 1;
				goto IL_15A;
			}
			goto IL_15A;
		}

		// Token: 0x060019BB RID: 6587 RVA: 0x000D4174 File Offset: 0x000D2774
		public CharacterHit GetNextCaretCharacterHit(CharacterHit characterHit)
		{
			this.CheckInitialized();
			IList<bool> list2;
			if (this.CaretStops == null || this.CaretStops.Count == 0)
			{
				IList<bool> list = new GlyphRun.DefaultCaretStopList(this.CodepointCount);
				list2 = list;
			}
			else
			{
				list2 = this.CaretStops;
			}
			IList<bool> caretStops = list2;
			if (characterHit.FirstCharacterIndex < 0 || characterHit.FirstCharacterIndex > this.CodepointCount)
			{
				throw new ArgumentOutOfRangeException("characterHit");
			}
			int num;
			int num2;
			this.FindNearestCaretStop(characterHit.FirstCharacterIndex, caretStops, out num, out num2);
			if (num == -1 || num2 == -1)
			{
				return characterHit;
			}
			if (characterHit.TrailingLength == 0)
			{
				return new CharacterHit(num, num2);
			}
			int firstCharacterIndex;
			int num3;
			this.FindNearestCaretStop(num + num2, caretStops, out firstCharacterIndex, out num3);
			if (num3 == -1)
			{
				return characterHit;
			}
			return new CharacterHit(firstCharacterIndex, num3);
		}

		// Token: 0x060019BC RID: 6588 RVA: 0x000D4224 File Offset: 0x000D2824
		public CharacterHit GetPreviousCaretCharacterHit(CharacterHit characterHit)
		{
			this.CheckInitialized();
			IList<bool> list2;
			if (this.CaretStops == null || this.CaretStops.Count == 0)
			{
				IList<bool> list = new GlyphRun.DefaultCaretStopList(this.CodepointCount);
				list2 = list;
			}
			else
			{
				list2 = this.CaretStops;
			}
			IList<bool> caretStops = list2;
			if (characterHit.FirstCharacterIndex < 0 || characterHit.FirstCharacterIndex > this.CodepointCount)
			{
				throw new ArgumentOutOfRangeException("characterHit");
			}
			int num;
			int num2;
			this.FindNearestCaretStop(characterHit.FirstCharacterIndex, caretStops, out num, out num2);
			if (num == -1)
			{
				return characterHit;
			}
			if (characterHit.TrailingLength != 0)
			{
				return new CharacterHit(num, 0);
			}
			int num3;
			this.FindNearestCaretStop(num - 1, caretStops, out num3, out num2);
			if (num3 == -1 || num3 == num)
			{
				return characterHit;
			}
			return new CharacterHit(num3, 0);
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x060019BD RID: 6589 RVA: 0x000D42D0 File Offset: 0x000D28D0
		// (set) Token: 0x060019BE RID: 6590 RVA: 0x000D42DE File Offset: 0x000D28DE
		public float PixelsPerDip
		{
			get
			{
				this.CheckInitialized();
				return this._pixelsPerDip;
			}
			set
			{
				this.CheckInitializing();
				this._pixelsPerDip = value;
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x060019BF RID: 6591 RVA: 0x000D42F0 File Offset: 0x000D28F0
		private double AdvanceWidth
		{
			get
			{
				double num = 0.0;
				if (this._advanceWidths != null)
				{
					foreach (double num2 in this._advanceWidths)
					{
						num += num2;
					}
				}
				return num;
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x060019C0 RID: 6592 RVA: 0x000D4350 File Offset: 0x000D2950
		private double Ascent
		{
			get
			{
				if (this.IsSideways)
				{
					return this._renderingEmSize * this._glyphTypeface.Height / 2.0;
				}
				return this._glyphTypeface.Baseline * this._renderingEmSize;
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x060019C1 RID: 6593 RVA: 0x000D4389 File Offset: 0x000D2989
		private double Height
		{
			get
			{
				return this._glyphTypeface.Height * this._renderingEmSize;
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x060019C2 RID: 6594 RVA: 0x000D439D File Offset: 0x000D299D
		// (set) Token: 0x060019C3 RID: 6595 RVA: 0x000D43AB File Offset: 0x000D29AB
		public Point BaselineOrigin
		{
			get
			{
				this.CheckInitialized();
				return this._baselineOrigin;
			}
			set
			{
				this.CheckInitializing();
				this._baselineOrigin = value;
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x060019C4 RID: 6596 RVA: 0x000D43BA File Offset: 0x000D29BA
		// (set) Token: 0x060019C5 RID: 6597 RVA: 0x000D43C8 File Offset: 0x000D29C8
		public double FontRenderingEmSize
		{
			get
			{
				this.CheckInitialized();
				return this._renderingEmSize;
			}
			set
			{
				this.CheckInitializing();
				this._renderingEmSize = value;
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x060019C6 RID: 6598 RVA: 0x000D43D7 File Offset: 0x000D29D7
		// (set) Token: 0x060019C7 RID: 6599 RVA: 0x000D43E5 File Offset: 0x000D29E5
		public GlyphTypeface GlyphTypeface
		{
			get
			{
				this.CheckInitialized();
				return this._glyphTypeface;
			}
			set
			{
				this.CheckInitializing();
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._glyphTypeface = value;
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x060019C8 RID: 6600 RVA: 0x000D4402 File Offset: 0x000D2A02
		// (set) Token: 0x060019C9 RID: 6601 RVA: 0x000D4410 File Offset: 0x000D2A10
		public int BidiLevel
		{
			get
			{
				this.CheckInitialized();
				return this._bidiLevel;
			}
			set
			{
				this.CheckInitializing();
				this._bidiLevel = value;
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x060019CA RID: 6602 RVA: 0x000D441F File Offset: 0x000D2A1F
		private bool IsLeftToRight
		{
			get
			{
				return (this._bidiLevel & 1) == 0;
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x060019CB RID: 6603 RVA: 0x000D442C File Offset: 0x000D2A2C
		// (set) Token: 0x060019CC RID: 6604 RVA: 0x000D443F File Offset: 0x000D2A3F
		public bool IsSideways
		{
			get
			{
				this.CheckInitialized();
				return (this._flags & GlyphRun.GlyphRunFlags.IsSideways) > GlyphRun.GlyphRunFlags.None;
			}
			set
			{
				this.CheckInitializing();
				if (value)
				{
					this._flags |= GlyphRun.GlyphRunFlags.IsSideways;
					return;
				}
				this._flags &= ~GlyphRun.GlyphRunFlags.IsSideways;
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x060019CD RID: 6605 RVA: 0x000D446B File Offset: 0x000D2A6B
		// (set) Token: 0x060019CE RID: 6606 RVA: 0x000D4479 File Offset: 0x000D2A79
		[CLSCompliant(false)]
		[TypeConverter(typeof(BoolIListConverter))]
		public IList<bool> CaretStops
		{
			get
			{
				this.CheckInitialized();
				return this._caretStops;
			}
			set
			{
				this.CheckInitializing();
				this._caretStops = value;
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x060019CF RID: 6607 RVA: 0x000D4488 File Offset: 0x000D2A88
		public bool IsHitTestable
		{
			get
			{
				this.CheckInitialized();
				if (this.CaretStops == null || this.CaretStops.Count == 0)
				{
					return true;
				}
				using (IEnumerator<bool> enumerator = this.CaretStops.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current)
						{
							return true;
						}
					}
				}
				return false;
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x060019D0 RID: 6608 RVA: 0x000D44F4 File Offset: 0x000D2AF4
		// (set) Token: 0x060019D1 RID: 6609 RVA: 0x000D4502 File Offset: 0x000D2B02
		[TypeConverter(typeof(UShortIListConverter))]
		[CLSCompliant(false)]
		public IList<ushort> ClusterMap
		{
			get
			{
				this.CheckInitialized();
				return this._clusterMap;
			}
			set
			{
				this.CheckInitializing();
				this._clusterMap = value;
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x060019D2 RID: 6610 RVA: 0x000D4511 File Offset: 0x000D2B11
		// (set) Token: 0x060019D3 RID: 6611 RVA: 0x000D451F File Offset: 0x000D2B1F
		[TypeConverter(typeof(CharIListConverter))]
		[CLSCompliant(false)]
		public IList<char> Characters
		{
			get
			{
				this.CheckInitialized();
				return this._characters;
			}
			set
			{
				this.CheckInitializing();
				this._characters = value;
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x060019D4 RID: 6612 RVA: 0x000D452E File Offset: 0x000D2B2E
		// (set) Token: 0x060019D5 RID: 6613 RVA: 0x000D453C File Offset: 0x000D2B3C
		[CLSCompliant(false)]
		[TypeConverter(typeof(UShortIListConverter))]
		public IList<ushort> GlyphIndices
		{
			get
			{
				this.CheckInitialized();
				return this._glyphIndices;
			}
			set
			{
				this.CheckInitializing();
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Count <= 0)
				{
					throw new ArgumentException(SR.Get("CollectionNumberOfElementsMustBeGreaterThanZero"), "value");
				}
				this._glyphIndices = value;
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x060019D6 RID: 6614 RVA: 0x000D4577 File Offset: 0x000D2B77
		// (set) Token: 0x060019D7 RID: 6615 RVA: 0x000D4585 File Offset: 0x000D2B85
		[TypeConverter(typeof(DoubleIListConverter))]
		[CLSCompliant(false)]
		public IList<double> AdvanceWidths
		{
			get
			{
				this.CheckInitialized();
				return this._advanceWidths;
			}
			set
			{
				this.CheckInitializing();
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Count <= 0)
				{
					throw new ArgumentException(SR.Get("CollectionNumberOfElementsMustBeGreaterThanZero"), "value");
				}
				this._advanceWidths = value;
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x060019D8 RID: 6616 RVA: 0x000D45C0 File Offset: 0x000D2BC0
		// (set) Token: 0x060019D9 RID: 6617 RVA: 0x000D45CE File Offset: 0x000D2BCE
		[TypeConverter(typeof(PointIListConverter))]
		[CLSCompliant(false)]
		public IList<Point> GlyphOffsets
		{
			get
			{
				this.CheckInitialized();
				return this._glyphOffsets;
			}
			set
			{
				this.CheckInitializing();
				this._glyphOffsets = value;
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x060019DA RID: 6618 RVA: 0x000D45DD File Offset: 0x000D2BDD
		// (set) Token: 0x060019DB RID: 6619 RVA: 0x000D45EB File Offset: 0x000D2BEB
		public XmlLanguage Language
		{
			get
			{
				this.CheckInitialized();
				return this._language;
			}
			set
			{
				this.CheckInitializing();
				this._language = value;
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x060019DC RID: 6620 RVA: 0x000D45FA File Offset: 0x000D2BFA
		// (set) Token: 0x060019DD RID: 6621 RVA: 0x000D4608 File Offset: 0x000D2C08
		public string DeviceFontName
		{
			get
			{
				this.CheckInitialized();
				return this._deviceFontName;
			}
			set
			{
				this.CheckInitializing();
				this._deviceFontName = value;
			}
		}

		// Token: 0x060019DE RID: 6622 RVA: 0x000D4617 File Offset: 0x000D2C17
		internal Point GetGlyphOffset(int i)
		{
			if (this._glyphOffsets == null || this._glyphOffsets.Count == 0)
			{
				return new Point(0.0, 0.0);
			}
			return this._glyphOffsets[i];
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x060019DF RID: 6623 RVA: 0x000D4652 File Offset: 0x000D2C52
		internal int GlyphCount
		{
			get
			{
				return this._glyphIndices.Count;
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x060019E0 RID: 6624 RVA: 0x000D4660 File Offset: 0x000D2C60
		internal int CodepointCount
		{
			get
			{
				if (this._characters != null && this._characters.Count != 0)
				{
					return this._characters.Count;
				}
				if (this._clusterMap != null && this._clusterMap.Count != 0)
				{
					return this._clusterMap.Count;
				}
				return this._glyphIndices.Count;
			}
		}

		// Token: 0x060019E1 RID: 6625 RVA: 0x000D46BC File Offset: 0x000D2CBC
		public Rect ComputeInkBoundingBox()
		{
			this.CheckInitialized();
			if ((this._flags & GlyphRun.GlyphRunFlags.CacheInkBounds) != GlyphRun.GlyphRunFlags.None && this._inkBoundingBox != null)
			{
				return (Rect)this._inkBoundingBox;
			}
			int count = this._glyphIndices.Count;
			ushort[] ushorts = BufferCache.GetUShorts(count);
			this._glyphIndices.CopyTo(ushorts, 0);
			GlyphMetrics[] glyphMetrics = BufferCache.GetGlyphMetrics(count);
			this._glyphTypeface.GetGlyphMetrics(ushorts, count, this._renderingEmSize, this._pixelsPerDip, this._textFormattingMode, this.IsSideways, glyphMetrics);
			BufferCache.ReleaseUShorts(ushorts);
			Rect rect;
			if (this.IsLeftToRight && !this.IsSideways)
			{
				rect = this.ComputeInkBoundingBoxLtoR(glyphMetrics);
			}
			else
			{
				double num = 0.0;
				double num2 = double.PositiveInfinity;
				double num3 = double.PositiveInfinity;
				double num4 = double.NegativeInfinity;
				double num5 = double.NegativeInfinity;
				double designToEm = this._renderingEmSize / (double)this._glyphTypeface.DesignEmHeight;
				for (int i = 0; i < this.GlyphCount; i++)
				{
					GlyphRun.EmGlyphMetrics emGlyphMetrics = new GlyphRun.EmGlyphMetrics(glyphMetrics[i], designToEm, (double)this._pixelsPerDip, this._textFormattingMode);
					if (TextFormattingMode.Display == this._textFormattingMode)
					{
						emGlyphMetrics.AdvanceHeight = this.AdjustAdvanceForDisplayLayout(emGlyphMetrics.AdvanceHeight, emGlyphMetrics.TopSideBearing, emGlyphMetrics.BottomSideBearing);
						emGlyphMetrics.AdvanceWidth = this.AdjustAdvanceForDisplayLayout(emGlyphMetrics.AdvanceWidth, emGlyphMetrics.LeftSideBearing, emGlyphMetrics.RightSideBearing);
					}
					Point glyphOffset = this.GetGlyphOffset(i);
					double num6;
					if (this.IsLeftToRight)
					{
						num6 = num + glyphOffset.X;
					}
					else
					{
						num6 = -num - (emGlyphMetrics.AdvanceWidth + glyphOffset.X);
					}
					num += this._advanceWidths[i];
					double num7 = -glyphOffset.Y;
					double num8;
					double num9;
					double num10;
					double num11;
					if (this.IsSideways)
					{
						num7 += emGlyphMetrics.AdvanceWidth / 2.0;
						num8 = num7 - emGlyphMetrics.LeftSideBearing;
						num9 = num7 - emGlyphMetrics.AdvanceWidth + emGlyphMetrics.RightSideBearing;
						num10 = num6 + emGlyphMetrics.TopSideBearing;
						num11 = num10 + emGlyphMetrics.AdvanceHeight - emGlyphMetrics.TopSideBearing - emGlyphMetrics.BottomSideBearing;
					}
					else
					{
						num10 = num6 + emGlyphMetrics.LeftSideBearing;
						num11 = num6 + emGlyphMetrics.AdvanceWidth - emGlyphMetrics.RightSideBearing;
						num8 = num7 + emGlyphMetrics.Baseline;
						num9 = num8 - emGlyphMetrics.AdvanceHeight + emGlyphMetrics.TopSideBearing + emGlyphMetrics.BottomSideBearing;
					}
					if (num10 + 1E-07 < num11 && num9 + 1E-07 < num8)
					{
						if (num2 > num10)
						{
							num2 = num10;
						}
						if (num3 > num9)
						{
							num3 = num9;
						}
						if (num4 < num11)
						{
							num4 = num11;
						}
						if (num5 < num8)
						{
							num5 = num8;
						}
					}
				}
				if (num2 > num4)
				{
					rect = Rect.Empty;
				}
				else
				{
					rect = new Rect(num2, num3, num4 - num2, num5 - num3);
				}
			}
			BufferCache.ReleaseGlyphMetrics(glyphMetrics);
			if (CoreCompatibilityPreferences.GetIncludeAllInkInBoundingBox())
			{
				if (!rect.IsEmpty)
				{
					double num12 = Math.Min(this._renderingEmSize / 7.0, 1.0);
					rect.Inflate(num12, num12);
				}
			}
			else if (TextFormattingMode.Display == this._textFormattingMode && !rect.IsEmpty)
			{
				rect.Inflate(1.0, 1.0);
			}
			if ((this._flags & GlyphRun.GlyphRunFlags.CacheInkBounds) != GlyphRun.GlyphRunFlags.None)
			{
				this._inkBoundingBox = rect;
			}
			return rect;
		}

		// Token: 0x060019E2 RID: 6626 RVA: 0x000D4A24 File Offset: 0x000D3024
		private double AdjustAdvanceForDisplayLayout(double advance, double oneSideBearing, double otherSideBearing)
		{
			return Math.Max(advance, oneSideBearing + otherSideBearing + 1.0);
		}

		// Token: 0x060019E3 RID: 6627 RVA: 0x000D4A3C File Offset: 0x000D303C
		private Rect ComputeInkBoundingBoxLtoR(GlyphMetrics[] glyphMetrics)
		{
			double num = double.PositiveInfinity;
			double num2 = double.PositiveInfinity;
			double num3 = double.NegativeInfinity;
			double num4 = double.NegativeInfinity;
			double num5 = 0.0;
			double designToEm = this._renderingEmSize / (double)this._glyphTypeface.DesignEmHeight;
			int glyphCount = this.GlyphCount;
			for (int i = 0; i < glyphCount; i++)
			{
				GlyphRun.EmGlyphMetrics emGlyphMetrics = new GlyphRun.EmGlyphMetrics(glyphMetrics[i], designToEm, (double)this._pixelsPerDip, this._textFormattingMode);
				if (TextFormattingMode.Display == this._textFormattingMode)
				{
					emGlyphMetrics.AdvanceHeight = this.AdjustAdvanceForDisplayLayout(emGlyphMetrics.AdvanceHeight, emGlyphMetrics.TopSideBearing, emGlyphMetrics.BottomSideBearing);
					emGlyphMetrics.AdvanceWidth = this.AdjustAdvanceForDisplayLayout(emGlyphMetrics.AdvanceWidth, emGlyphMetrics.LeftSideBearing, emGlyphMetrics.RightSideBearing);
				}
				if (this.GlyphOffsets != null)
				{
					Point glyphOffset = this.GetGlyphOffset(i);
					double num6 = num5 + glyphOffset.X;
					num5 += this._advanceWidths[i];
					double num7 = -glyphOffset.Y;
					double num8 = num6 + emGlyphMetrics.LeftSideBearing;
					double num9 = num6 + emGlyphMetrics.AdvanceWidth - emGlyphMetrics.RightSideBearing;
					double num10 = num7 + emGlyphMetrics.Baseline;
					double num11 = num10 - emGlyphMetrics.AdvanceHeight + emGlyphMetrics.TopSideBearing + emGlyphMetrics.BottomSideBearing;
					if (num8 + 1E-07 < num9 && num11 + 1E-07 < num10)
					{
						if (num > num8)
						{
							num = num8;
						}
						if (num2 > num11)
						{
							num2 = num11;
						}
						if (num3 < num9)
						{
							num3 = num9;
						}
						if (num4 < num10)
						{
							num4 = num10;
						}
					}
				}
				else
				{
					double num12 = num5 + emGlyphMetrics.LeftSideBearing;
					double num13 = num5 + emGlyphMetrics.AdvanceWidth - emGlyphMetrics.RightSideBearing;
					double num14 = emGlyphMetrics.Baseline - emGlyphMetrics.AdvanceHeight + emGlyphMetrics.TopSideBearing + emGlyphMetrics.BottomSideBearing;
					num5 += this._advanceWidths[i];
					if (num12 + 1E-07 < num13 && num14 + 1E-07 < emGlyphMetrics.Baseline)
					{
						if (num > num12)
						{
							num = num12;
						}
						if (num2 > num14)
						{
							num2 = num14;
						}
						if (num3 < num13)
						{
							num3 = num13;
						}
						if (num4 < emGlyphMetrics.Baseline)
						{
							num4 = emGlyphMetrics.Baseline;
						}
					}
				}
			}
			if (num > num3)
			{
				return Rect.Empty;
			}
			return new Rect(num, num2, num3 - num, num4 - num2);
		}

		// Token: 0x060019E4 RID: 6628 RVA: 0x000D4CA4 File Offset: 0x000D32A4
		public Geometry BuildGeometry()
		{
			this.CheckInitialized();
			GeometryGroup geometryGroup = null;
			double num = 0.0;
			for (int i = 0; i < this.GlyphCount; i++)
			{
				ushort num2 = this._glyphIndices[i];
				double num3;
				if (this.IsLeftToRight)
				{
					num3 = num;
					num3 += this.GetGlyphOffset(i).X;
				}
				else
				{
					double num4 = TextFormatterImp.RoundDip(this._glyphTypeface.GetAdvanceWidth(num2, this._pixelsPerDip, this._textFormattingMode, this.IsSideways) * this._renderingEmSize, (double)this._pixelsPerDip, this._textFormattingMode);
					num3 = -num;
					num3 -= num4 + this.GetGlyphOffset(i).X;
				}
				num += this._advanceWidths[i];
				double num5 = -this.GetGlyphOffset(i).Y;
				Geometry geometry = this._glyphTypeface.ComputeGlyphOutline(num2, this.IsSideways, this._renderingEmSize);
				if (!geometry.IsEmpty())
				{
					geometry.Transform = new TranslateTransform(num3 + this._baselineOrigin.X, num5 + this._baselineOrigin.Y);
					if (geometryGroup == null)
					{
						geometryGroup = new GeometryGroup();
						geometryGroup.FillRule = FillRule.Nonzero;
					}
					geometryGroup.Children.Add(geometry.GetOutlinedPathGeometry(GlyphRun.RelativeFlatteningTolerance, ToleranceType.Relative));
				}
			}
			if (geometryGroup == null || geometryGroup.IsEmpty())
			{
				return Geometry.Empty;
			}
			return geometryGroup;
		}

		// Token: 0x060019E5 RID: 6629 RVA: 0x000D4E08 File Offset: 0x000D3408
		public Rect ComputeAlignmentBox()
		{
			this.CheckInitialized();
			double num = this.AdvanceWidth;
			bool flag = this.IsLeftToRight;
			if (num < 0.0)
			{
				flag = !flag;
				num = -num;
			}
			if (flag)
			{
				return new Rect(0.0, -this.Ascent, num, this.Height);
			}
			return new Rect(-num, -this.Ascent, num, this.Height);
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x000D4E74 File Offset: 0x000D3474
		internal void EmitBackground(DrawingContext dc, Brush backgroundBrush)
		{
			double advanceWidth;
			if (backgroundBrush != null && (advanceWidth = this.AdvanceWidth) > 0.0)
			{
				Rect rectangle;
				if (this.IsLeftToRight)
				{
					rectangle = new Rect(this._baselineOrigin.X, this._baselineOrigin.Y - this.Ascent, advanceWidth, this.Height);
				}
				else
				{
					rectangle = new Rect(this._baselineOrigin.X - advanceWidth, this._baselineOrigin.Y - this.Ascent, advanceWidth, this.Height);
				}
				dc.DrawRectangle(backgroundBrush, null, rectangle);
			}
		}

		// Token: 0x060019E7 RID: 6631 RVA: 0x000D4F04 File Offset: 0x000D3504
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			this.CheckInitialized();
			DUCE.ResourceHandle handle;
			using (CompositionEngineLock.Acquire())
			{
				if (this._mcr.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_GLYPHRUN))
				{
					this.CreateOnChannel(channel);
				}
				handle = this._mcr.GetHandle(channel);
			}
			return handle;
		}

		// Token: 0x060019E8 RID: 6632 RVA: 0x000D4F64 File Offset: 0x000D3564
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
			this.CheckInitialized();
			using (CompositionEngineLock.Acquire())
			{
				this._mcr.ReleaseOnChannel(channel);
			}
		}

		// Token: 0x060019E9 RID: 6633 RVA: 0x00088FFD File Offset: 0x000875FD
		void DUCE.IResource.RemoveChildFromParent(DUCE.IResource parent, DUCE.Channel channel)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060019EA RID: 6634 RVA: 0x00088FFD File Offset: 0x000875FD
		DUCE.ResourceHandle DUCE.IResource.Get3DHandle(DUCE.Channel channel)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060019EB RID: 6635 RVA: 0x000D4FAC File Offset: 0x000D35AC
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			this.CheckInitialized();
			return this._mcr.GetHandle(channel);
		}

		// Token: 0x060019EC RID: 6636 RVA: 0x000D4FC0 File Offset: 0x000D35C0
		int DUCE.IResource.GetChannelCount()
		{
			return this._mcr.GetChannelCount();
		}

		// Token: 0x060019ED RID: 6637 RVA: 0x000D4FCD File Offset: 0x000D35CD
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this._mcr.GetChannel(index);
		}

		// Token: 0x060019EE RID: 6638 RVA: 0x000D4FDC File Offset: 0x000D35DC
		private unsafe void CreateOnChannel(DUCE.Channel channel)
		{
			int glyphCount = this.GlyphCount;
			Rect managedBounds = this.ComputeInkBoundingBox();
			if (!managedBounds.IsEmpty)
			{
				managedBounds.Offset((Vector)this.BaselineOrigin);
			}
			DUCE.MILCMD_GLYPHRUN_CREATE milcmd_GLYPHRUN_CREATE;
			milcmd_GLYPHRUN_CREATE.Type = MILCMD.MilCmdGlyphRunCreate;
			milcmd_GLYPHRUN_CREATE.Handle = this._mcr.GetHandle(channel);
			milcmd_GLYPHRUN_CREATE.GlyphRunFlags = this.ComposeFlags();
			milcmd_GLYPHRUN_CREATE.Origin.X = (float)this._baselineOrigin.X;
			milcmd_GLYPHRUN_CREATE.Origin.Y = (float)this._baselineOrigin.Y;
			milcmd_GLYPHRUN_CREATE.MuSize = (float)this._renderingEmSize;
			milcmd_GLYPHRUN_CREATE.ManagedBounds = managedBounds;
			checked
			{
				milcmd_GLYPHRUN_CREATE.GlyphCount = (ushort)glyphCount;
				milcmd_GLYPHRUN_CREATE.BidiLevel = (ushort)this._bidiLevel;
				milcmd_GLYPHRUN_CREATE.pIDWriteFont = (ulong)((long)this._glyphTypeface.GetDWriteFontAddRef);
			}
			milcmd_GLYPHRUN_CREATE.DWriteTextMeasuringMethod = (ushort)DWriteTypeConverter.Convert(this._textFormattingMode);
			int num = glyphCount * 2;
			num += glyphCount * 4;
			if (this._glyphOffsets != null && this._glyphOffsets.Count != 0)
			{
				num += glyphCount * 8;
			}
			channel.BeginCommand((byte*)(&milcmd_GLYPHRUN_CREATE), sizeof(DUCE.MILCMD_GLYPHRUN_CREATE), num);
			if (glyphCount <= 512)
			{
				ushort* ptr = stackalloc ushort[checked(unchecked((UIntPtr)glyphCount) * 2)];
				for (int i = 0; i < glyphCount; i++)
				{
					ptr[i] = this._glyphIndices[i];
				}
				channel.AppendCommandData((byte*)ptr, glyphCount * 2);
			}
			else
			{
				for (int j = 0; j < glyphCount; j++)
				{
					ushort num2 = this._glyphIndices[j];
					channel.AppendCommandData((byte*)(&num2), 2);
				}
			}
			if (glyphCount <= 256)
			{
				float* ptr2 = stackalloc float[checked(unchecked((UIntPtr)glyphCount) * 4)];
				for (int k = 0; k < glyphCount; k++)
				{
					ptr2[k] = (float)this._advanceWidths[k];
				}
				channel.AppendCommandData((byte*)ptr2, glyphCount * 4);
			}
			else
			{
				for (int l = 0; l < glyphCount; l++)
				{
					float num3 = (float)this._advanceWidths[l];
					channel.AppendCommandData((byte*)(&num3), 4);
				}
			}
			if (this._glyphOffsets != null && this._glyphOffsets.Count != 0)
			{
				if (glyphCount <= 128)
				{
					float* ptr3 = stackalloc float[checked(unchecked((UIntPtr)(2 * glyphCount)) * 4)];
					for (int m = 0; m < glyphCount; m++)
					{
						ptr3[2 * m] = (float)this._glyphOffsets[m].X;
						ptr3[2 * m + 1] = (float)this._glyphOffsets[m].Y;
					}
					channel.AppendCommandData((byte*)ptr3, 2 * glyphCount * 4);
				}
				else
				{
					for (int n = 0; n < glyphCount; n++)
					{
						float num4 = (float)this._glyphOffsets[n].X;
						float num5 = (float)this._glyphOffsets[n].Y;
						channel.AppendCommandData((byte*)(&num4), 4);
						channel.AppendCommandData((byte*)(&num5), 4);
					}
				}
			}
			channel.EndCommand();
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x000D52C0 File Offset: 0x000D38C0
		private ushort ComposeFlags()
		{
			ushort num = 0;
			if (this.IsSideways)
			{
				num |= 1;
			}
			if (this._glyphOffsets != null && this._glyphOffsets.Count != 0)
			{
				num |= 16;
			}
			return num;
		}

		// Token: 0x060019F0 RID: 6640 RVA: 0x000D52F8 File Offset: 0x000D38F8
		private void FindNearestCaretStop(int characterIndex, IList<bool> caretStops, out int caretStopIndex, out int codePointsUntilNextStop)
		{
			caretStopIndex = -1;
			codePointsUntilNextStop = -1;
			if (characterIndex < 0 || characterIndex >= caretStops.Count)
			{
				return;
			}
			for (int i = characterIndex; i >= 0; i--)
			{
				if (caretStops[i])
				{
					caretStopIndex = i;
					break;
				}
			}
			if (caretStopIndex == -1)
			{
				for (int j = characterIndex + 1; j < caretStops.Count; j++)
				{
					if (caretStops[j])
					{
						caretStopIndex = j;
						break;
					}
				}
			}
			if (caretStopIndex == -1)
			{
				return;
			}
			for (int k = caretStopIndex + 1; k < caretStops.Count; k++)
			{
				if (caretStops[k])
				{
					codePointsUntilNextStop = k - caretStopIndex;
					return;
				}
			}
		}

		// Token: 0x060019F1 RID: 6641 RVA: 0x000D5385 File Offset: 0x000D3985
		void ISupportInitialize.BeginInit()
		{
			if (this.IsInitialized)
			{
				throw new InvalidOperationException(SR.Get("OnlyOneInitialization"));
			}
			if (this.IsInitializing)
			{
				throw new InvalidOperationException(SR.Get("InInitialization"));
			}
			this.IsInitializing = true;
		}

		// Token: 0x060019F2 RID: 6642 RVA: 0x000D53C0 File Offset: 0x000D39C0
		void ISupportInitialize.EndInit()
		{
			if (!this.IsInitializing)
			{
				throw new InvalidOperationException(SR.Get("NotInInitialization"));
			}
			GlyphTypeface glyphTypeface = this._glyphTypeface;
			int bidiLevel = this._bidiLevel;
			bool isSideways = (this._flags & GlyphRun.GlyphRunFlags.IsSideways) > GlyphRun.GlyphRunFlags.None;
			double renderingEmSize = this._renderingEmSize;
			float pixelsPerDip = this._pixelsPerDip;
			IList<ushort> glyphIndices = this._glyphIndices;
			Point baselineOrigin = this._baselineOrigin;
			IList<double> advanceWidths;
			if (this._advanceWidths != null)
			{
				if (this._textFormattingMode == TextFormattingMode.Ideal)
				{
					IList<double> list = new ThousandthOfEmRealDoubles(this._renderingEmSize, this._advanceWidths);
					advanceWidths = list;
				}
				else
				{
					IList<double> list = new List<double>();
					advanceWidths = list;
				}
			}
			else
			{
				advanceWidths = null;
			}
			IList<Point> glyphOffsets;
			if (this._glyphOffsets != null)
			{
				if (this._textFormattingMode == TextFormattingMode.Ideal)
				{
					IList<Point> list2 = new ThousandthOfEmRealPoints(this._renderingEmSize, this._glyphOffsets);
					glyphOffsets = list2;
				}
				else
				{
					IList<Point> list2 = new List<Point>();
					glyphOffsets = list2;
				}
			}
			else
			{
				glyphOffsets = null;
			}
			this.Initialize(glyphTypeface, bidiLevel, isSideways, renderingEmSize, pixelsPerDip, glyphIndices, baselineOrigin, advanceWidths, glyphOffsets, this._characters, this._deviceFontName, this._clusterMap, this._caretStops, this._language, TextFormattingMode.Ideal);
			this.IsInitializing = false;
		}

		// Token: 0x060019F3 RID: 6643 RVA: 0x000D549E File Offset: 0x000D3A9E
		private void CheckInitialized()
		{
			if (!this.IsInitialized)
			{
				throw new InvalidOperationException(SR.Get("InitializationIncomplete"));
			}
		}

		// Token: 0x060019F4 RID: 6644 RVA: 0x000D54B8 File Offset: 0x000D3AB8
		private void CheckInitializing()
		{
			if (!this.IsInitializing)
			{
				throw new InvalidOperationException(SR.Get("NotInInitialization"));
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x060019F5 RID: 6645 RVA: 0x000D54D2 File Offset: 0x000D3AD2
		// (set) Token: 0x060019F6 RID: 6646 RVA: 0x000D54E0 File Offset: 0x000D3AE0
		private bool IsInitializing
		{
			get
			{
				return (this._flags & GlyphRun.GlyphRunFlags.IsInitializing) > GlyphRun.GlyphRunFlags.None;
			}
			set
			{
				if (value)
				{
					this._flags |= GlyphRun.GlyphRunFlags.IsInitializing;
					return;
				}
				this._flags &= ~GlyphRun.GlyphRunFlags.IsInitializing;
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x060019F7 RID: 6647 RVA: 0x000D5507 File Offset: 0x000D3B07
		// (set) Token: 0x060019F8 RID: 6648 RVA: 0x000D5514 File Offset: 0x000D3B14
		private bool IsInitialized
		{
			get
			{
				return (this._flags & GlyphRun.GlyphRunFlags.IsInitialized) > GlyphRun.GlyphRunFlags.None;
			}
			set
			{
				if (value)
				{
					this._flags |= GlyphRun.GlyphRunFlags.IsInitialized;
					return;
				}
				this._flags &= ~GlyphRun.GlyphRunFlags.IsInitialized;
			}
		}

		// Token: 0x04000FDE RID: 4062
		private DUCE.MultiChannelResource _mcr;

		// Token: 0x04000FDF RID: 4063
		private Point _baselineOrigin;

		// Token: 0x04000FE0 RID: 4064
		private GlyphRun.GlyphRunFlags _flags;

		// Token: 0x04000FE1 RID: 4065
		private double _renderingEmSize;

		// Token: 0x04000FE2 RID: 4066
		private IList<ushort> _glyphIndices;

		// Token: 0x04000FE3 RID: 4067
		private IList<double> _advanceWidths;

		// Token: 0x04000FE4 RID: 4068
		private IList<Point> _glyphOffsets;

		// Token: 0x04000FE5 RID: 4069
		private int _bidiLevel;

		// Token: 0x04000FE6 RID: 4070
		private GlyphTypeface _glyphTypeface;

		// Token: 0x04000FE7 RID: 4071
		private IList<char> _characters;

		// Token: 0x04000FE8 RID: 4072
		private IList<ushort> _clusterMap;

		// Token: 0x04000FE9 RID: 4073
		private IList<bool> _caretStops;

		// Token: 0x04000FEA RID: 4074
		private XmlLanguage _language;

		// Token: 0x04000FEB RID: 4075
		private string _deviceFontName;

		// Token: 0x04000FEC RID: 4076
		private object _inkBoundingBox;

		// Token: 0x04000FED RID: 4077
		private TextFormattingMode _textFormattingMode;

		// Token: 0x04000FEE RID: 4078
		private float _pixelsPerDip = Util.PixelsPerDip;

		// Token: 0x04000FEF RID: 4079
		private const double Sin20 = 0.3420201433256687;

		// Token: 0x04000FF0 RID: 4080
		private const double InkMetricsEpsilon = 1E-07;

		// Token: 0x04000FF1 RID: 4081
		private const double DefaultFontHintingSize = 12.0;

		// Token: 0x04000FF2 RID: 4082
		internal static double RelativeFlatteningTolerance = 0.01;

		// Token: 0x04000FF3 RID: 4083
		internal const int MaxGlyphCount = 65535;

		// Token: 0x04000FF4 RID: 4084
		internal const int MaxStackAlloc = 1024;

		// Token: 0x02000651 RID: 1617
		private struct EmGlyphMetrics
		{
			// Token: 0x06004037 RID: 16439 RVA: 0x00161A38 File Offset: 0x00160038
			internal EmGlyphMetrics(GlyphMetrics glyphMetrics, double designToEm, double pixelsPerDip, TextFormattingMode textFormattingMode)
			{
				if (TextFormattingMode.Display == textFormattingMode)
				{
					this.AdvanceWidth = TextFormatterImp.RoundDipForDisplayMode(designToEm * glyphMetrics.AdvanceWidth, pixelsPerDip);
					this.AdvanceHeight = TextFormatterImp.RoundDipForDisplayMode(designToEm * glyphMetrics.AdvanceHeight, pixelsPerDip);
					this.LeftSideBearing = TextFormatterImp.RoundDipForDisplayMode(designToEm * (double)glyphMetrics.LeftSideBearing, pixelsPerDip);
					this.RightSideBearing = TextFormatterImp.RoundDipForDisplayMode(designToEm * (double)glyphMetrics.RightSideBearing, pixelsPerDip);
					this.TopSideBearing = TextFormatterImp.RoundDipForDisplayMode(designToEm * (double)glyphMetrics.TopSideBearing, pixelsPerDip);
					this.BottomSideBearing = TextFormatterImp.RoundDipForDisplayMode(designToEm * (double)glyphMetrics.BottomSideBearing, pixelsPerDip);
					this.Baseline = TextFormatterImp.RoundDipForDisplayMode(designToEm * GlyphTypeface.BaselineHelper(glyphMetrics), pixelsPerDip);
					return;
				}
				this.AdvanceWidth = designToEm * glyphMetrics.AdvanceWidth;
				this.AdvanceHeight = designToEm * glyphMetrics.AdvanceHeight;
				this.LeftSideBearing = designToEm * (double)glyphMetrics.LeftSideBearing;
				this.RightSideBearing = designToEm * (double)glyphMetrics.RightSideBearing;
				this.TopSideBearing = designToEm * (double)glyphMetrics.TopSideBearing;
				this.BottomSideBearing = designToEm * (double)glyphMetrics.BottomSideBearing;
				this.Baseline = designToEm * GlyphTypeface.BaselineHelper(glyphMetrics);
			}

			// Token: 0x040028F1 RID: 10481
			internal double LeftSideBearing;

			// Token: 0x040028F2 RID: 10482
			internal double AdvanceWidth;

			// Token: 0x040028F3 RID: 10483
			internal double RightSideBearing;

			// Token: 0x040028F4 RID: 10484
			internal double TopSideBearing;

			// Token: 0x040028F5 RID: 10485
			internal double AdvanceHeight;

			// Token: 0x040028F6 RID: 10486
			internal double BottomSideBearing;

			// Token: 0x040028F7 RID: 10487
			internal double Baseline;
		}

		// Token: 0x02000652 RID: 1618
		internal struct Scale
		{
			// Token: 0x06004038 RID: 16440 RVA: 0x00161B4C File Offset: 0x0016014C
			internal Scale(ref Matrix matrix)
			{
				double m = matrix.M11;
				double m2 = matrix.M12;
				double m3 = matrix.M21;
				double m4 = matrix.M22;
				this._baseVectorX = Math.Sqrt(m * m + m2 * m2);
				if (DoubleUtil.IsNaN(this._baseVectorX))
				{
					this._baseVectorX = 0.0;
				}
				this._baseVectorY = ((this._baseVectorX == 0.0) ? 0.0 : (Math.Abs(m * m4 - m2 * m3) / this._baseVectorX));
				if (DoubleUtil.IsNaN(this._baseVectorY))
				{
					this._baseVectorY = 0.0;
				}
			}

			// Token: 0x17000DFF RID: 3583
			// (get) Token: 0x06004039 RID: 16441 RVA: 0x00161BF4 File Offset: 0x001601F4
			internal bool IsValid
			{
				get
				{
					return this._baseVectorX != 0.0 && this._baseVectorY != 0.0;
				}
			}

			// Token: 0x0600403A RID: 16442 RVA: 0x00161C20 File Offset: 0x00160220
			internal bool IsSame(ref GlyphRun.Scale scale)
			{
				return this._baseVectorX * 0.999999999 <= scale._baseVectorX && this._baseVectorX * 1.000000001 >= scale._baseVectorX && this._baseVectorY * 0.999999999 <= scale._baseVectorY && this._baseVectorY * 1.000000001 >= scale._baseVectorY;
			}

			// Token: 0x040028F8 RID: 10488
			internal double _baseVectorX;

			// Token: 0x040028F9 RID: 10489
			internal double _baseVectorY;
		}

		// Token: 0x02000653 RID: 1619
		private class DefaultCaretStopList : IList<bool>, ICollection<bool>, IEnumerable<bool>, IEnumerable
		{
			// Token: 0x0600403B RID: 16443 RVA: 0x00161C92 File Offset: 0x00160292
			public DefaultCaretStopList(int codePointCount)
			{
				this._count = codePointCount + 1;
			}

			// Token: 0x0600403C RID: 16444 RVA: 0x00087AF7 File Offset: 0x000860F7
			public int IndexOf(bool item)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600403D RID: 16445 RVA: 0x00087AF7 File Offset: 0x000860F7
			public void Insert(int index, bool item)
			{
				throw new NotSupportedException();
			}

			// Token: 0x17000E00 RID: 3584
			public bool this[int index]
			{
				get
				{
					return true;
				}
				set
				{
					throw new NotSupportedException();
				}
			}

			// Token: 0x06004040 RID: 16448 RVA: 0x00087AF7 File Offset: 0x000860F7
			public void RemoveAt(int index)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004041 RID: 16449 RVA: 0x00087AF7 File Offset: 0x000860F7
			public void Add(bool item)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004042 RID: 16450 RVA: 0x00087AF7 File Offset: 0x000860F7
			public void Clear()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004043 RID: 16451 RVA: 0x00087AF7 File Offset: 0x000860F7
			public bool Contains(bool item)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004044 RID: 16452 RVA: 0x00087AF7 File Offset: 0x000860F7
			public void CopyTo(bool[] array, int arrayIndex)
			{
				throw new NotSupportedException();
			}

			// Token: 0x17000E01 RID: 3585
			// (get) Token: 0x06004045 RID: 16453 RVA: 0x00161CA3 File Offset: 0x001602A3
			public int Count
			{
				get
				{
					return this._count;
				}
			}

			// Token: 0x17000E02 RID: 3586
			// (get) Token: 0x06004046 RID: 16454 RVA: 0x00087B3A File Offset: 0x0008613A
			public bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06004047 RID: 16455 RVA: 0x00087AF7 File Offset: 0x000860F7
			public bool Remove(bool item)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004048 RID: 16456 RVA: 0x00087AF7 File Offset: 0x000860F7
			IEnumerator<bool> IEnumerable<bool>.GetEnumerator()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004049 RID: 16457 RVA: 0x00087AF7 File Offset: 0x000860F7
			IEnumerator IEnumerable.GetEnumerator()
			{
				throw new NotSupportedException();
			}

			// Token: 0x040028FA RID: 10490
			private int _count;
		}

		// Token: 0x02000654 RID: 1620
		private class DefaultClusterMap : IList<ushort>, ICollection<ushort>, IEnumerable<ushort>, IEnumerable
		{
			// Token: 0x0600404A RID: 16458 RVA: 0x00161CAB File Offset: 0x001602AB
			public DefaultClusterMap(int count)
			{
				this._count = count;
			}

			// Token: 0x0600404B RID: 16459 RVA: 0x00087AF7 File Offset: 0x000860F7
			public int IndexOf(ushort item)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600404C RID: 16460 RVA: 0x00087AF7 File Offset: 0x000860F7
			public void Insert(int index, ushort item)
			{
				throw new NotSupportedException();
			}

			// Token: 0x17000E03 RID: 3587
			public ushort this[int index]
			{
				get
				{
					return (ushort)index;
				}
				set
				{
					throw new NotSupportedException();
				}
			}

			// Token: 0x0600404F RID: 16463 RVA: 0x00087AF7 File Offset: 0x000860F7
			public void RemoveAt(int index)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004050 RID: 16464 RVA: 0x00087AF7 File Offset: 0x000860F7
			public void Add(ushort item)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004051 RID: 16465 RVA: 0x00087AF7 File Offset: 0x000860F7
			public void Clear()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004052 RID: 16466 RVA: 0x00087AF7 File Offset: 0x000860F7
			public bool Contains(ushort item)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004053 RID: 16467 RVA: 0x00087AF7 File Offset: 0x000860F7
			public void CopyTo(ushort[] array, int arrayIndex)
			{
				throw new NotSupportedException();
			}

			// Token: 0x17000E04 RID: 3588
			// (get) Token: 0x06004054 RID: 16468 RVA: 0x00161CBE File Offset: 0x001602BE
			public int Count
			{
				get
				{
					return this._count;
				}
			}

			// Token: 0x17000E05 RID: 3589
			// (get) Token: 0x06004055 RID: 16469 RVA: 0x00087B3A File Offset: 0x0008613A
			public bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06004056 RID: 16470 RVA: 0x00087AF7 File Offset: 0x000860F7
			public bool Remove(ushort item)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004057 RID: 16471 RVA: 0x00087AF7 File Offset: 0x000860F7
			IEnumerator<ushort> IEnumerable<ushort>.GetEnumerator()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004058 RID: 16472 RVA: 0x00087AF7 File Offset: 0x000860F7
			IEnumerator IEnumerable.GetEnumerator()
			{
				throw new NotSupportedException();
			}

			// Token: 0x040028FB RID: 10491
			private int _count;
		}

		// Token: 0x02000655 RID: 1621
		[Flags]
		private enum GlyphRunFlags : byte
		{
			// Token: 0x040028FD RID: 10493
			None = 0,
			// Token: 0x040028FE RID: 10494
			IsSideways = 1,
			// Token: 0x040028FF RID: 10495
			IsInitialized = 8,
			// Token: 0x04002900 RID: 10496
			IsInitializing = 16,
			// Token: 0x04002901 RID: 10497
			CacheInkBounds = 32
		}
	}
}
