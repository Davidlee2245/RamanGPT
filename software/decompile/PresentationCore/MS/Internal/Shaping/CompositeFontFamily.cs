using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;
using MS.Internal.FontFace;
using MS.Internal.TextFormatting;

namespace MS.Internal.Shaping
{
	// Token: 0x02000134 RID: 308
	internal sealed class CompositeFontFamily : IFontFamily
	{
		// Token: 0x06000FB6 RID: 4022 RVA: 0x000AE565 File Offset: 0x000ACB65
		internal CompositeFontFamily() : this(new CompositeFontInfo())
		{
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x000AE572 File Offset: 0x000ACB72
		internal CompositeFontFamily(CompositeFontInfo fontInfo)
		{
			this._fontInfo = fontInfo;
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x000AE581 File Offset: 0x000ACB81
		internal CompositeFontFamily(string friendlyName) : this(friendlyName, null)
		{
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x000AE58B File Offset: 0x000ACB8B
		internal CompositeFontFamily(string friendlyName, IFontFamily firstFontFamily) : this()
		{
			this.FamilyMaps.Add(new FontFamilyMap(0, 1114111, null, friendlyName, 1.0));
			this._firstFontFamily = firstFontFamily;
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000FBA RID: 4026 RVA: 0x000AE5BB File Offset: 0x000ACBBB
		IDictionary<XmlLanguage, string> IFontFamily.Names
		{
			get
			{
				return this._fontInfo.FamilyNames;
			}
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x000AE5C8 File Offset: 0x000ACBC8
		public double Baseline(double emSize, double toReal, double pixelsPerDip, TextFormattingMode textFormattingMode)
		{
			if (textFormattingMode == TextFormattingMode.Ideal)
			{
				return ((IFontFamily)this).BaselineDesign * emSize;
			}
			if (this._fontInfo.Baseline != 0.0)
			{
				return Math.Round(this._fontInfo.Baseline * emSize);
			}
			return this.GetFirstFontFamily().Baseline(emSize, toReal, pixelsPerDip, textFormattingMode);
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x000AE61B File Offset: 0x000ACC1B
		public void SetBaseline(double value)
		{
			this._fontInfo.Baseline = value;
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x000AE62C File Offset: 0x000ACC2C
		public double LineSpacing(double emSize, double toReal, double pixelsPerDip, TextFormattingMode textFormattingMode)
		{
			if (textFormattingMode == TextFormattingMode.Ideal)
			{
				return ((IFontFamily)this).LineSpacingDesign * emSize;
			}
			if (this._fontInfo.LineSpacing != 0.0)
			{
				return Math.Round(this._fontInfo.LineSpacing * emSize);
			}
			return this.GetFirstFontFamily().LineSpacing(emSize, toReal, pixelsPerDip, textFormattingMode);
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000FBE RID: 4030 RVA: 0x000AE67F File Offset: 0x000ACC7F
		double IFontFamily.BaselineDesign
		{
			get
			{
				if (this._fontInfo.Baseline == 0.0)
				{
					this._fontInfo.Baseline = this.GetFirstFontFamily().BaselineDesign;
				}
				return this._fontInfo.Baseline;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000FBF RID: 4031 RVA: 0x000AE6B8 File Offset: 0x000ACCB8
		double IFontFamily.LineSpacingDesign
		{
			get
			{
				if (this._fontInfo.LineSpacing == 0.0)
				{
					this._fontInfo.LineSpacing = this.GetFirstFontFamily().LineSpacingDesign;
				}
				return this._fontInfo.LineSpacing;
			}
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x000AE6F1 File Offset: 0x000ACCF1
		public void SetLineSpacing(double value)
		{
			this._fontInfo.LineSpacing = value;
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x000AE700 File Offset: 0x000ACD00
		ITypefaceMetrics IFontFamily.GetTypefaceMetrics(FontStyle style, FontWeight weight, FontStretch stretch)
		{
			if (this._fontInfo.FamilyTypefaces == null && this._fontInfo.FamilyMaps.Count == 1 && this._fontInfo.FamilyMaps[0].IsSimpleFamilyMap)
			{
				return this.GetFirstFontFamily().GetTypefaceMetrics(style, weight, stretch);
			}
			return this.FindTypefaceMetrics(style, weight, stretch);
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x000AE760 File Offset: 0x000ACD60
		IDeviceFont IFontFamily.GetDeviceFont(FontStyle style, FontWeight weight, FontStretch stretch)
		{
			FamilyTypeface familyTypeface = this.FindExactFamilyTypeface(style, weight, stretch);
			if (familyTypeface != null && familyTypeface.DeviceFontName != null)
			{
				return familyTypeface;
			}
			return null;
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x000AE788 File Offset: 0x000ACD88
		bool IFontFamily.GetMapTargetFamilyNameAndScale(CharacterBufferRange unicodeString, CultureInfo culture, CultureInfo digitCulture, double defaultSizeInEm, out int cchAdvance, out string targetFamilyName, out double scaleInEm)
		{
			Invariant.Assert(unicodeString.CharacterBuffer != null && unicodeString.Length > 0);
			Invariant.Assert(culture != null);
			FontFamilyMap targetFamilyMap = this.GetTargetFamilyMap(unicodeString, culture, digitCulture, out cchAdvance);
			targetFamilyName = targetFamilyMap.Target;
			scaleInEm = targetFamilyMap.Scale;
			return true;
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x000AE7D8 File Offset: 0x000ACDD8
		ICollection<Typeface> IFontFamily.GetTypefaces(FontFamilyIdentifier familyIdentifier)
		{
			return new TypefaceCollection(new FontFamily(familyIdentifier), this.FamilyTypefaces);
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000FC5 RID: 4037 RVA: 0x000AE5BB File Offset: 0x000ACBBB
		internal LanguageSpecificStringDictionary FamilyNames
		{
			get
			{
				return this._fontInfo.FamilyNames;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x000AE7F0 File Offset: 0x000ACDF0
		internal FamilyTypefaceCollection FamilyTypefaces
		{
			get
			{
				return this._fontInfo.GetFamilyTypefaceList();
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x000AE7FD File Offset: 0x000ACDFD
		internal FontFamilyMapCollection FamilyMaps
		{
			get
			{
				return this._fontInfo.FamilyMaps;
			}
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x000AE80C File Offset: 0x000ACE0C
		private FontFamilyMap GetTargetFamilyMap(CharacterBufferRange unicodeString, CultureInfo culture, CultureInfo digitCulture, out int cchAdvance)
		{
			DigitMap digitMap = new DigitMap(digitCulture);
			ushort[] familyMapsOfLanguage = this._fontInfo.GetFamilyMapsOfLanguage(XmlLanguage.GetLanguage(culture.IetfLanguageTag));
			int num = 0;
			cchAdvance = Classification.AdvanceWhile(unicodeString, ItemClass.JoinerClass);
			if (cchAdvance >= unicodeString.Length)
			{
				return this._fontInfo.GetFamilyMapOfChar(familyMapsOfLanguage, Classification.UnicodeScalar(unicodeString, out num));
			}
			int num2 = Classification.UnicodeScalar(new CharacterBufferRange(unicodeString, cchAdvance, unicodeString.Length - cchAdvance), out num);
			bool flag = !Classification.IsCombining(num2);
			num2 = digitMap[num2];
			FontFamilyMap familyMapOfChar = this._fontInfo.GetFamilyMapOfChar(familyMapsOfLanguage, num2);
			Invariant.Assert(familyMapOfChar != null);
			for (cchAdvance += num; cchAdvance < unicodeString.Length; cchAdvance += num)
			{
				num2 = Classification.UnicodeScalar(new CharacterBufferRange(unicodeString, cchAdvance, unicodeString.Length - cchAdvance), out num);
				if (!Classification.IsJoiner(num2))
				{
					if (!Classification.IsCombining(num2))
					{
						flag = true;
					}
					else if (flag)
					{
						goto IL_F1;
					}
					num2 = digitMap[num2];
					if (this._fontInfo.GetFamilyMapOfChar(familyMapsOfLanguage, num2) != familyMapOfChar)
					{
						break;
					}
				}
				IL_F1:;
			}
			return familyMapOfChar;
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x000AE920 File Offset: 0x000ACF20
		private IFontFamily GetFirstFontFamily()
		{
			if (this._firstFontFamily == null)
			{
				if (this._fontInfo.FamilyMaps.Count != 0)
				{
					this._firstFontFamily = FontFamily.FindFontFamilyFromFriendlyNameList(this._fontInfo.FamilyMaps[0].Target);
				}
				else
				{
					this._firstFontFamily = FontFamily.LookupFontFamily(FontFamily.NullFontFamilyCanonicalName);
				}
				Invariant.Assert(this._firstFontFamily != null);
			}
			return this._firstFontFamily;
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x000AE990 File Offset: 0x000ACF90
		private ITypefaceMetrics FindTypefaceMetrics(FontStyle style, FontWeight weight, FontStretch stretch)
		{
			FamilyTypeface familyTypeface = this.FindNearestFamilyTypeface(style, weight, stretch);
			if (familyTypeface == null)
			{
				return new CompositeTypefaceMetrics();
			}
			return familyTypeface;
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x000AE9B4 File Offset: 0x000ACFB4
		private FamilyTypeface FindNearestFamilyTypeface(FontStyle style, FontWeight weight, FontStretch stretch)
		{
			if (this._fontInfo.FamilyTypefaces == null || this._fontInfo.FamilyTypefaces.Count == 0)
			{
				return null;
			}
			FamilyTypeface familyTypeface = this._fontInfo.FamilyTypefaces[0];
			MatchingStyle best = new MatchingStyle(familyTypeface.Style, familyTypeface.Weight, familyTypeface.Stretch);
			MatchingStyle target = new MatchingStyle(style, weight, stretch);
			for (int i = 1; i < this._fontInfo.FamilyTypefaces.Count; i++)
			{
				FamilyTypeface familyTypeface2 = this._fontInfo.FamilyTypefaces[i];
				MatchingStyle matchingStyle = new MatchingStyle(familyTypeface2.Style, familyTypeface2.Weight, familyTypeface2.Stretch);
				if (MatchingStyle.IsBetterMatch(target, best, ref matchingStyle))
				{
					familyTypeface = familyTypeface2;
					best = matchingStyle;
				}
			}
			return familyTypeface;
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x000AEA74 File Offset: 0x000AD074
		private FamilyTypeface FindExactFamilyTypeface(FontStyle style, FontWeight weight, FontStretch stretch)
		{
			if (this._fontInfo.FamilyTypefaces == null || this._fontInfo.FamilyTypefaces.Count == 0)
			{
				return null;
			}
			MatchingStyle r = new MatchingStyle(style, weight, stretch);
			foreach (FamilyTypeface familyTypeface in this._fontInfo.FamilyTypefaces)
			{
				if (new MatchingStyle(familyTypeface.Style, familyTypeface.Weight, familyTypeface.Stretch) == r)
				{
					return familyTypeface;
				}
			}
			return null;
		}

		// Token: 0x04000B60 RID: 2912
		private readonly CompositeFontInfo _fontInfo;

		// Token: 0x04000B61 RID: 2913
		private IFontFamily _firstFontFamily;
	}
}
