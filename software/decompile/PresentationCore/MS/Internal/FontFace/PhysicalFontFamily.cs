using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;
using MS.Internal.Text.TextInterface;
using MS.Internal.TextFormatting;

namespace MS.Internal.FontFace
{
	// Token: 0x020001AE RID: 430
	internal sealed class PhysicalFontFamily : IFontFamily
	{
		// Token: 0x06001432 RID: 5170 RVA: 0x000BCDE8 File Offset: 0x000BB3E8
		private static IDictionary<XmlLanguage, string> ConvertDictionary(IDictionary<CultureInfo, string> dictionary)
		{
			Dictionary<XmlLanguage, string> dictionary2 = new Dictionary<XmlLanguage, string>();
			foreach (KeyValuePair<CultureInfo, string> keyValuePair in dictionary)
			{
				XmlLanguage language = XmlLanguage.GetLanguage(keyValuePair.Key.Name);
				if (!dictionary2.ContainsKey(language))
				{
					dictionary2.Add(language, keyValuePair.Value);
				}
			}
			return dictionary2;
		}

		// Token: 0x06001433 RID: 5171 RVA: 0x000BCE5C File Offset: 0x000BB45C
		internal PhysicalFontFamily(FontFamily family)
		{
			Invariant.Assert(family != null);
			this._family = family;
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x000BCE74 File Offset: 0x000BB474
		ITypefaceMetrics IFontFamily.GetTypefaceMetrics(FontStyle style, FontWeight weight, FontStretch stretch)
		{
			return this.GetGlyphTypeface(style, weight, stretch);
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x000884F9 File Offset: 0x00086AF9
		IDeviceFont IFontFamily.GetDeviceFont(FontStyle style, FontWeight weight, FontStretch stretch)
		{
			return null;
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06001436 RID: 5174 RVA: 0x000BCE7F File Offset: 0x000BB47F
		IDictionary<XmlLanguage, string> IFontFamily.Names
		{
			get
			{
				if (this._familyNames == null)
				{
					this._familyNames = PhysicalFontFamily.ConvertDictionary(this._family.FamilyNames);
				}
				return this._familyNames;
			}
		}

		// Token: 0x06001437 RID: 5175 RVA: 0x000BCEA5 File Offset: 0x000BB4A5
		internal GlyphTypeface GetGlyphTypeface(FontStyle style, FontWeight weight, FontStretch stretch)
		{
			return new GlyphTypeface(this._family.GetFirstMatchingFont((FontWeight)weight.ToOpenTypeWeight(), (FontStretch)stretch.ToOpenTypeStretch(), (FontStyle)style.GetStyleForInternalConstruction()));
		}

		// Token: 0x06001438 RID: 5176 RVA: 0x000BCECC File Offset: 0x000BB4CC
		internal GlyphTypeface MapGlyphTypeface(FontStyle style, FontWeight weight, FontStretch stretch, CharacterBufferRange charString, CultureInfo digitCulture, ref int advance, ref int nextValid)
		{
			int num = charString.Length;
			MatchingStyle targetStyle = new MatchingStyle(style, weight, stretch);
			LegacyPriorityQueue<PhysicalFontFamily.MatchingFace> legacyPriorityQueue = new LegacyPriorityQueue<PhysicalFontFamily.MatchingFace>(checked((int)this._family.Count), new PhysicalFontFamily.MatchingFaceComparer(targetStyle));
			foreach (Font face in this._family)
			{
				legacyPriorityQueue.Push(new PhysicalFontFamily.MatchingFace(face));
			}
			Font font = null;
			while (legacyPriorityQueue.Count != 0)
			{
				int num2 = 0;
				Font fontFace = legacyPriorityQueue.Top.FontFace;
				int num3 = this.MapCharacters(fontFace, charString, digitCulture, ref num2);
				if (num3 > 0)
				{
					if (num > 0 && num < num3)
					{
						advance = num;
						nextValid = 0;
					}
					else
					{
						advance = num3;
						nextValid = num2;
					}
					return new GlyphTypeface(fontFace);
				}
				if (num2 < num)
				{
					num = num2;
				}
				if (font == null)
				{
					font = fontFace;
				}
				legacyPriorityQueue.Pop();
			}
			advance = 0;
			nextValid = num;
			return new GlyphTypeface(font);
		}

		// Token: 0x06001439 RID: 5177 RVA: 0x000BCFCC File Offset: 0x000BB5CC
		private int MapCharacters(Font font, CharacterBufferRange unicodeString, CultureInfo digitCulture, ref int nextValid)
		{
			DigitMap digitMap = new DigitMap(digitCulture);
			int num = 0;
			int i = Classification.AdvanceWhile(unicodeString, ItemClass.JoinerClass);
			if (i >= unicodeString.Length)
			{
				return i;
			}
			bool flag = false;
			while (i < unicodeString.Length)
			{
				int num2 = Classification.UnicodeScalar(new CharacterBufferRange(unicodeString, i, unicodeString.Length - i), out num);
				checked
				{
					if (!Classification.IsJoiner(num2))
					{
						if (!Classification.IsCombining(num2))
						{
							flag = true;
						}
						else if (flag)
						{
							goto IL_89;
						}
						int num3 = digitMap[num2];
						if (!font.HasCharacter((uint)num3))
						{
							if (num3 == num2)
							{
								break;
							}
							num3 = DigitMap.GetFallbackCharacter(num3);
							if (num3 == 0 || !font.HasCharacter((uint)num3))
							{
								break;
							}
						}
					}
					IL_89:;
				}
				i += num;
			}
			if (i < unicodeString.Length)
			{
				for (nextValid = i + num; nextValid < unicodeString.Length; nextValid += num)
				{
					int num4 = Classification.UnicodeScalar(new CharacterBufferRange(unicodeString, nextValid, unicodeString.Length - nextValid), out num);
					int num5 = digitMap[num4];
					checked
					{
						if (!Classification.IsJoiner(num5) && (!flag || !Classification.IsCombining(num5)))
						{
							if (font.HasCharacter((uint)num5))
							{
								break;
							}
							if (num5 != num4)
							{
								num5 = DigitMap.GetFallbackCharacter(num5);
								if (num5 != 0 && font.HasCharacter((uint)num5))
								{
									break;
								}
							}
						}
					}
				}
			}
			return i;
		}

		// Token: 0x0600143A RID: 5178 RVA: 0x000BD100 File Offset: 0x000BB700
		double IFontFamily.Baseline(double emSize, double toReal, double pixelsPerDip, TextFormattingMode textFormattingMode)
		{
			if (textFormattingMode == TextFormattingMode.Ideal)
			{
				return emSize * this._family.Metrics.Baseline;
			}
			double num = emSize * toReal;
			return TextFormatterImp.RoundDipForDisplayMode(this._family.DisplayMetrics((float)num, (float)pixelsPerDip).Baseline * num, pixelsPerDip) / toReal;
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x0600143B RID: 5179 RVA: 0x000BD146 File Offset: 0x000BB746
		double IFontFamily.BaselineDesign
		{
			get
			{
				return ((IFontFamily)this).Baseline(1.0, 1.0, 1.0, TextFormattingMode.Ideal);
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x0600143C RID: 5180 RVA: 0x000BD16A File Offset: 0x000BB76A
		double IFontFamily.LineSpacingDesign
		{
			get
			{
				return ((IFontFamily)this).LineSpacing(1.0, 1.0, 1.0, TextFormattingMode.Ideal);
			}
		}

		// Token: 0x0600143D RID: 5181 RVA: 0x000BD190 File Offset: 0x000BB790
		double IFontFamily.LineSpacing(double emSize, double toReal, double pixelsPerDip, TextFormattingMode textFormattingMode)
		{
			if (textFormattingMode == TextFormattingMode.Ideal)
			{
				return emSize * this._family.Metrics.LineSpacing;
			}
			double num = emSize * toReal;
			return TextFormatterImp.RoundDipForDisplayMode(this._family.DisplayMetrics((float)num, (float)pixelsPerDip).LineSpacing * num, pixelsPerDip) / toReal;
		}

		// Token: 0x0600143E RID: 5182 RVA: 0x000BD1D6 File Offset: 0x000BB7D6
		ICollection<Typeface> IFontFamily.GetTypefaces(FontFamilyIdentifier familyIdentifier)
		{
			return new TypefaceCollection(new FontFamily(familyIdentifier), this._family);
		}

		// Token: 0x0600143F RID: 5183 RVA: 0x000BD1EE File Offset: 0x000BB7EE
		bool IFontFamily.GetMapTargetFamilyNameAndScale(CharacterBufferRange unicodeString, CultureInfo culture, CultureInfo digitCulture, double defaultSizeInEm, out int cchAdvance, out string targetFamilyName, out double scaleInEm)
		{
			cchAdvance = unicodeString.Length;
			targetFamilyName = null;
			scaleInEm = defaultSizeInEm;
			return false;
		}

		// Token: 0x04000DBD RID: 3517
		private FontFamily _family;

		// Token: 0x04000DBE RID: 3518
		private IDictionary<XmlLanguage, string> _familyNames;

		// Token: 0x020002C7 RID: 711
		private struct MatchingFace
		{
			// Token: 0x06001E62 RID: 7778 RVA: 0x000E4304 File Offset: 0x000E2904
			internal MatchingFace(Font face)
			{
				this._face = face;
				this._style = new MatchingStyle(new FontStyle((int)face.Style), new FontWeight((int)face.Weight), new FontStretch((int)face.Stretch));
			}

			// Token: 0x17000603 RID: 1539
			// (get) Token: 0x06001E63 RID: 7779 RVA: 0x000E4339 File Offset: 0x000E2939
			internal Font FontFace
			{
				get
				{
					return this._face;
				}
			}

			// Token: 0x17000604 RID: 1540
			// (get) Token: 0x06001E64 RID: 7780 RVA: 0x000E4341 File Offset: 0x000E2941
			internal MatchingStyle MatchingStyle
			{
				get
				{
					return this._style;
				}
			}

			// Token: 0x040014A0 RID: 5280
			private Font _face;

			// Token: 0x040014A1 RID: 5281
			private MatchingStyle _style;
		}

		// Token: 0x020002C8 RID: 712
		private class MatchingFaceComparer : IComparer<PhysicalFontFamily.MatchingFace>
		{
			// Token: 0x06001E65 RID: 7781 RVA: 0x000E4349 File Offset: 0x000E2949
			internal MatchingFaceComparer(MatchingStyle targetStyle)
			{
				this._targetStyle = targetStyle;
			}

			// Token: 0x06001E66 RID: 7782 RVA: 0x000E4358 File Offset: 0x000E2958
			int IComparer<PhysicalFontFamily.MatchingFace>.Compare(PhysicalFontFamily.MatchingFace a, PhysicalFontFamily.MatchingFace b)
			{
				if (!a.MatchingStyle.IsBetterMatch(this._targetStyle, b.MatchingStyle))
				{
					return 1;
				}
				return -1;
			}

			// Token: 0x040014A2 RID: 5282
			private MatchingStyle _targetStyle;
		}
	}
}
