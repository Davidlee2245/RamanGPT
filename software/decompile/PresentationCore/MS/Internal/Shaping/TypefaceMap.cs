using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;
using MS.Internal.FontCache;
using MS.Internal.FontFace;
using MS.Internal.Generic;
using MS.Internal.Text.TextInterface;
using MS.Internal.TextFormatting;
using MS.Utility;

namespace MS.Internal.Shaping
{
	// Token: 0x02000171 RID: 369
	internal class TypefaceMap
	{
		// Token: 0x06001243 RID: 4675 RVA: 0x000B6150 File Offset: 0x000B4750
		internal TypefaceMap(FontFamily fontFamily, FontFamily fallbackFontFamily, FontStyle canonicalStyle, FontWeight canonicalWeight, FontStretch canonicalStretch, bool nullFont)
		{
			Invariant.Assert(fontFamily != null);
			FontFamily[] fontFamilies;
			if (fallbackFontFamily != null)
			{
				FontFamily[] array = new FontFamily[2];
				array[0] = fontFamily;
				fontFamilies = array;
				array[1] = fallbackFontFamily;
			}
			else
			{
				(fontFamilies = new FontFamily[1])[0] = fontFamily;
			}
			this._fontFamilies = fontFamilies;
			this._canonicalStyle = canonicalStyle;
			this._canonicalWeight = canonicalWeight;
			this._canonicalStretch = canonicalStretch;
			this._nullFont = nullFont;
		}

		// Token: 0x06001244 RID: 4676 RVA: 0x000B61C8 File Offset: 0x000B47C8
		internal unsafe void GetShapeableText(CharacterBufferReference characterBufferReference, int stringLength, TextRunProperties textRunProperties, CultureInfo digitCulture, bool isRightToLeftParagraph, IList<TextShapeableSymbols> shapeableList, IShapeableTextCollector collector, TextFormattingMode textFormattingMode)
		{
			int num = 0;
			CharacterBufferRange characterBufferRange = new CharacterBufferRange(characterBufferReference, stringLength);
			CultureInfo cultureInfo = textRunProperties.CultureInfo;
			GCHandle gcHandle;
			IntPtr intPtr = characterBufferReference.CharacterBuffer.PinAndGetCharacterPointer(characterBufferReference.OffsetToFirstChar, out gcHandle);
			bool ignoreUserOverride;
			NumberSubstitutionMethod resolvedSubstitutionMethod = DigitState.GetResolvedSubstitutionMethod(textRunProperties, digitCulture, out ignoreUserOverride);
			IList<Span> collection = checked(TextAnalyzer.Itemize((char*)intPtr.ToPointer(), (uint)stringLength, cultureInfo, DWriteFactory.Instance, isRightToLeftParagraph, digitCulture, ignoreUserOverride, (uint)resolvedSubstitutionMethod, ClassificationUtility.Instance, new CreateTextAnalysisSink(UnsafeNativeMethods.CreateTextAnalysisSink), new GetScriptAnalysisList(UnsafeNativeMethods.GetScriptAnalysisList), new GetNumberSubstitutionList(UnsafeNativeMethods.GetNumberSubstitutionList), new CreateTextAnalysisSource(UnsafeNativeMethods.CreateTextAnalysisSource)));
			characterBufferReference.CharacterBuffer.UnpinCharacterPointer(gcHandle);
			SpanVector spanVector = new SpanVector(null, new FrugalStructList<Span>(collection));
			SpanVector<int> vector = new SpanVector<int>(-1);
			foreach (object obj in spanVector)
			{
				Span span = (Span)obj;
				this.MapItem(new CharacterBufferRange(characterBufferRange, num, span.length), cultureInfo, span, ref vector, num);
				num += span.length;
			}
			int i = 0;
			SpanRider spanRider = new SpanRider(spanVector);
			SpanRider<int> spanRider2 = new SpanRider<int>(vector);
			while (i < characterBufferRange.Length)
			{
				spanRider.At(i);
				spanRider2.At(i);
				int currentValue = spanRider2.CurrentValue;
				int num2 = characterBufferRange.Length - i;
				num2 = Math.Min(num2, spanRider.Length);
				num2 = Math.Min(num2, spanRider2.Length);
				ScaledShapeTypeface scaledShapeTypeface = this._cachedScaledTypefaces[currentValue];
				collector.Add(shapeableList, new CharacterBufferRange(characterBufferRange, i, num2), textRunProperties, (ItemProps)spanRider.CurrentElement, scaledShapeTypeface.ShapeTypeface, scaledShapeTypeface.ScaleInEm, scaledShapeTypeface.NullShape, textFormattingMode);
				i += num2;
			}
		}

		// Token: 0x06001245 RID: 4677 RVA: 0x000B63B0 File Offset: 0x000B49B0
		private void MapItem(CharacterBufferRange unicodeString, CultureInfo culture, Span itemSpan, ref SpanVector<int> cachedScaledTypefaceIndexSpans, int ichItem)
		{
			CultureInfo digitCulture = ((ItemProps)itemSpan.element).DigitCulture;
			if (!this.GetCachedScaledTypefaceMap(unicodeString, culture, digitCulture, ref cachedScaledTypefaceIndexSpans, ichItem))
			{
				SpanVector scaledTypefaceSpans = new SpanVector(null);
				PhysicalFontFamily firstValidFamily = null;
				int num = 0;
				if (!this._nullFont)
				{
					int num2;
					this.MapByFontFamilyList(unicodeString, culture, digitCulture, this._fontFamilies, ref firstValidFamily, ref num, null, 1.0, 0, scaledTypefaceSpans, 0, out num2);
				}
				else
				{
					int num2;
					this.MapUnresolvedCharacters(unicodeString, culture, digitCulture, firstValidFamily, ref num, scaledTypefaceSpans, 0, out num2);
				}
				this.CacheScaledTypefaceMap(unicodeString, culture, digitCulture, scaledTypefaceSpans, ref cachedScaledTypefaceIndexSpans, ichItem);
			}
		}

		// Token: 0x06001246 RID: 4678 RVA: 0x000B6438 File Offset: 0x000B4A38
		private bool GetCachedScaledTypefaceMap(CharacterBufferRange unicodeString, CultureInfo culture, CultureInfo digitCulture, ref SpanVector<int> cachedScaledTypefaceIndexSpans, int ichItem)
		{
			TypefaceMap.IntMap intMap;
			if (!this._intMaps.TryGetValue(culture, out intMap))
			{
				return false;
			}
			DigitMap digitMap = new DigitMap(digitCulture);
			int num4;
			for (int i = 0; i < unicodeString.Length; i += num4)
			{
				int num2;
				int num = digitMap[Classification.UnicodeScalar(new CharacterBufferRange(unicodeString, i, unicodeString.Length - i), out num2)];
				ushort num3 = intMap[num];
				if (num3 == 0)
				{
					return false;
				}
				num4 = num2;
				while (i + num4 < unicodeString.Length)
				{
					num = digitMap[Classification.UnicodeScalar(new CharacterBufferRange(unicodeString, i + num4, unicodeString.Length - i - num4), out num2)];
					if (intMap[num] != num3 && !Classification.IsCombining(num) && !Classification.IsJoiner(num))
					{
						break;
					}
					num4 += num2;
				}
				cachedScaledTypefaceIndexSpans.Set(ichItem + i, num4, (int)(num3 - 1));
			}
			return true;
		}

		// Token: 0x06001247 RID: 4679 RVA: 0x000B6518 File Offset: 0x000B4B18
		private void CacheScaledTypefaceMap(CharacterBufferRange unicodeString, CultureInfo culture, CultureInfo digitCulture, SpanVector scaledTypefaceSpans, ref SpanVector<int> cachedScaledTypefaceIndexSpans, int ichItem)
		{
			TypefaceMap.IntMap intMap;
			if (!this._intMaps.TryGetValue(culture, out intMap))
			{
				intMap = new TypefaceMap.IntMap();
				this._intMaps.Add(culture, intMap);
			}
			DigitMap digitMap = new DigitMap(digitCulture);
			SpanRider spanRider = new SpanRider(scaledTypefaceSpans);
			int num;
			for (int i = 0; i < unicodeString.Length; i += num)
			{
				spanRider.At(i);
				num = Math.Min(unicodeString.Length - i, spanRider.Length);
				int num2 = this.IndexOfScaledTypeface((ScaledShapeTypeface)spanRider.CurrentElement);
				cachedScaledTypefaceIndexSpans.Set(ichItem + i, num, num2);
				num2++;
				int num4;
				for (int j = 0; j < num; j += num4)
				{
					int num3 = digitMap[Classification.UnicodeScalar(new CharacterBufferRange(unicodeString, i + j, unicodeString.Length - i - j), out num4)];
					if (!Classification.IsCombining(num3) && !Classification.IsJoiner(num3))
					{
						if (intMap[num3] != 0 && (int)intMap[num3] != num2)
						{
							Invariant.Assert(false, string.Format(CultureInfo.InvariantCulture, "shapeable cache stores conflicting info, ch = {0}, map[ch] = {1}, index = {2}", num3, intMap[num3], num2));
						}
						intMap[num3] = (ushort)num2;
					}
				}
			}
		}

		// Token: 0x06001248 RID: 4680 RVA: 0x000B665C File Offset: 0x000B4C5C
		private int IndexOfScaledTypeface(ScaledShapeTypeface scaledTypeface)
		{
			int num = 0;
			while (num < this._cachedScaledTypefaces.Count && !scaledTypeface.Equals(this._cachedScaledTypefaces[num]))
			{
				num++;
			}
			if (num == this._cachedScaledTypefaces.Count)
			{
				num = this._cachedScaledTypefaces.Count;
				this._cachedScaledTypefaces.Add(scaledTypeface);
			}
			return num;
		}

		// Token: 0x06001249 RID: 4681 RVA: 0x000B66BC File Offset: 0x000B4CBC
		private int MapByFontFamily(CharacterBufferRange unicodeString, CultureInfo culture, CultureInfo digitCulture, IFontFamily fontFamily, CanonicalFontFamilyReference canonicalFamilyReference, FontStyle canonicalStyle, FontWeight canonicalWeight, FontStretch canonicalStretch, ref PhysicalFontFamily firstValidFamily, ref int firstValidLength, IDeviceFont deviceFont, double scaleInEm, int recursionDepth, SpanVector scaledTypefaceSpans, int firstCharIndex, out int nextValid)
		{
			if (recursionDepth >= 32)
			{
				nextValid = 0;
				return 0;
			}
			if (deviceFont == null)
			{
				deviceFont = fontFamily.GetDeviceFont(this._canonicalStyle, this._canonicalWeight, this._canonicalStretch);
			}
			DigitMap digitMap = new DigitMap(digitCulture);
			int num = 0;
			int num2 = 0;
			nextValid = 0;
			bool flag = false;
			while (num2 < unicodeString.Length && !flag)
			{
				int num3 = unicodeString.Length - num2;
				bool flag2 = false;
				if (deviceFont != null)
				{
					flag2 = deviceFont.ContainsCharacter(digitMap[(int)unicodeString[num2]]);
					int num4 = num2 + 1;
					while (num4 < unicodeString.Length && flag2 == deviceFont.ContainsCharacter(digitMap[(int)unicodeString[num4]]))
					{
						num4++;
					}
					num3 = num4 - num2;
				}
				string text;
				double scaleInEm2;
				bool mapTargetFamilyNameAndScale = fontFamily.GetMapTargetFamilyNameAndScale(new CharacterBufferRange(unicodeString, num2, num3), culture, digitCulture, scaleInEm, out num3, out text, out scaleInEm2);
				CharacterBufferRange unicodeString2 = new CharacterBufferRange(unicodeString, num2, num3);
				int num6;
				int num5;
				if (!mapTargetFamilyNameAndScale)
				{
					num5 = this.MapByFontFaceFamily(unicodeString2, culture, digitCulture, fontFamily, canonicalStyle, canonicalWeight, canonicalStretch, ref firstValidFamily, ref firstValidLength, flag2 ? deviceFont : null, false, scaleInEm2, scaledTypefaceSpans, firstCharIndex + num2, false, out num6);
				}
				else if (!string.IsNullOrEmpty(text))
				{
					Uri baseUri = (canonicalFamilyReference != null) ? canonicalFamilyReference.LocationUri : null;
					num5 = this.MapByFontFamilyName(unicodeString2, culture, digitCulture, text, baseUri, ref firstValidFamily, ref firstValidLength, flag2 ? deviceFont : null, scaleInEm2, recursionDepth + 1, scaledTypefaceSpans, firstCharIndex + num2, out num6);
				}
				else
				{
					num5 = 0;
					num6 = num3;
				}
				int num7 = num5;
				int num8 = num6;
				if (num7 < num3)
				{
					flag = true;
				}
				num += num7;
				nextValid = num2 + num8;
				num2 += num7;
			}
			return num;
		}

		// Token: 0x0600124A RID: 4682 RVA: 0x000B6854 File Offset: 0x000B4E54
		private int MapUnresolvedCharacters(CharacterBufferRange unicodeString, CultureInfo culture, CultureInfo digitCulture, PhysicalFontFamily firstValidFamily, ref int firstValidLength, SpanVector scaledTypefaceSpans, int firstCharIndex, out int nextValid)
		{
			IFontFamily fontFamily = firstValidFamily;
			bool nullFont = false;
			if (firstValidLength <= 0)
			{
				fontFamily = FontFamily.LookupFontFamily(FontFamily.NullFontFamilyCanonicalName);
				Invariant.Assert(fontFamily != null);
				nullFont = true;
			}
			return this.MapByFontFaceFamily(unicodeString, culture, digitCulture, fontFamily, this._canonicalStyle, this._canonicalWeight, this._canonicalStretch, ref firstValidFamily, ref firstValidLength, null, nullFont, 1.0, scaledTypefaceSpans, firstCharIndex, true, out nextValid);
		}

		// Token: 0x0600124B RID: 4683 RVA: 0x000B68B4 File Offset: 0x000B4EB4
		private int MapByFontFamilyName(CharacterBufferRange unicodeString, CultureInfo culture, CultureInfo digitCulture, string familyName, Uri baseUri, ref PhysicalFontFamily firstValidFamily, ref int firstValidLength, IDeviceFont deviceFont, double scaleInEm, int fontMappingDepth, SpanVector scaledTypefaceSpans, int firstCharIndex, out int nextValid)
		{
			if (familyName == null)
			{
				return this.MapUnresolvedCharacters(unicodeString, culture, digitCulture, firstValidFamily, ref firstValidLength, scaledTypefaceSpans, firstCharIndex, out nextValid);
			}
			return this.MapByFontFamilyList(unicodeString, culture, digitCulture, new FontFamily[]
			{
				new FontFamily(baseUri, familyName)
			}, ref firstValidFamily, ref firstValidLength, deviceFont, scaleInEm, fontMappingDepth, scaledTypefaceSpans, firstCharIndex, out nextValid);
		}

		// Token: 0x0600124C RID: 4684 RVA: 0x000B6908 File Offset: 0x000B4F08
		private int MapByFontFamilyList(CharacterBufferRange unicodeString, CultureInfo culture, CultureInfo digitCulture, FontFamily[] familyList, ref PhysicalFontFamily firstValidFamily, ref int firstValidLength, IDeviceFont deviceFont, double scaleInEm, int recursionDepth, SpanVector scaledTypefaceSpans, int firstCharIndex, out int nextValid)
		{
			int num = 0;
			int num2 = 0;
			int i = 0;
			nextValid = 0;
			while (i < unicodeString.Length)
			{
				int num3 = this.MapOnceByFontFamilyList(new CharacterBufferRange(unicodeString, i, unicodeString.Length - i), culture, digitCulture, familyList, ref firstValidFamily, ref firstValidLength, deviceFont, scaleInEm, recursionDepth, scaledTypefaceSpans, firstCharIndex + i, out num2);
				if (num3 <= 0)
				{
					if (recursionDepth > 0)
					{
						break;
					}
					num3 = this.MapUnresolvedCharacters(new CharacterBufferRange(unicodeString, i, num2), culture, digitCulture, firstValidFamily, ref firstValidLength, scaledTypefaceSpans, firstCharIndex + i, out num2);
				}
				i += num3;
			}
			num += i;
			nextValid = i + num2;
			return num;
		}

		// Token: 0x0600124D RID: 4685 RVA: 0x000B6990 File Offset: 0x000B4F90
		private int MapOnceByFontFamilyList(CharacterBufferRange unicodeString, CultureInfo culture, CultureInfo digitCulture, FontFamily[] familyList, ref PhysicalFontFamily firstValidFamily, ref int firstValidLength, IDeviceFont deviceFont, double scaleInEm, int recursionDepth, SpanVector scaledTypefaceSpans, int firstCharIndex, out int nextValid)
		{
			Invariant.Assert(familyList != null);
			int num = 0;
			nextValid = 0;
			CharacterBufferRange unicodeString2 = unicodeString;
			FontStyle canonicalStyle = this._canonicalStyle;
			FontWeight canonicalWeight = this._canonicalWeight;
			FontStretch canonicalStretch = this._canonicalStretch;
			int i = 0;
			while (i < familyList.Length)
			{
				FontFamilyIdentifier familyIdentifier = familyList[i].FamilyIdentifier;
				CanonicalFontFamilyReference canonicalFamilyReference = null;
				IFontFamily fontFamily;
				if (familyIdentifier.Count != 0)
				{
					canonicalFamilyReference = familyIdentifier[0];
					fontFamily = FontFamily.LookupFontFamilyAndFace(canonicalFamilyReference, ref canonicalStyle, ref canonicalWeight, ref canonicalStretch);
				}
				else
				{
					fontFamily = familyList[i].FirstFontFamily;
				}
				int num2 = 0;
				for (;;)
				{
					if (fontFamily != null)
					{
						num = this.MapByFontFamily(unicodeString2, culture, digitCulture, fontFamily, canonicalFamilyReference, canonicalStyle, canonicalWeight, canonicalStretch, ref firstValidFamily, ref firstValidLength, deviceFont, scaleInEm, recursionDepth, scaledTypefaceSpans, firstCharIndex, out nextValid);
						if (nextValid < unicodeString2.Length)
						{
							unicodeString2 = new CharacterBufferRange(unicodeString.CharacterBuffer, unicodeString.OffsetToFirstChar, nextValid);
						}
						if (num > 0)
						{
							goto Block_4;
						}
					}
					else
					{
						nextValid = unicodeString2.Length;
					}
					if (++num2 >= familyIdentifier.Count)
					{
						break;
					}
					canonicalFamilyReference = familyIdentifier[num2];
					fontFamily = FontFamily.LookupFontFamilyAndFace(canonicalFamilyReference, ref canonicalStyle, ref canonicalWeight, ref canonicalStretch);
				}
				IL_101:
				i++;
				continue;
				Block_4:
				i = familyList.Length;
				goto IL_101;
			}
			nextValid = unicodeString2.Length;
			return num;
		}

		// Token: 0x0600124E RID: 4686 RVA: 0x000B6ABC File Offset: 0x000B50BC
		private int MapByFontFaceFamily(CharacterBufferRange unicodeString, CultureInfo culture, CultureInfo digitCulture, IFontFamily fontFamily, FontStyle canonicalStyle, FontWeight canonicalWeight, FontStretch canonicalStretch, ref PhysicalFontFamily firstValidFamily, ref int firstValidLength, IDeviceFont deviceFont, bool nullFont, double scaleInEm, SpanVector scaledTypefaceSpans, int firstCharIndex, bool ignoreMissing, out int nextValid)
		{
			Invariant.Assert(fontFamily != null);
			PhysicalFontFamily physicalFontFamily = fontFamily as PhysicalFontFamily;
			Invariant.Assert(physicalFontFamily != null);
			int num = unicodeString.Length;
			nextValid = 0;
			GlyphTypeface glyphTypeface;
			if (ignoreMissing)
			{
				glyphTypeface = physicalFontFamily.GetGlyphTypeface(canonicalStyle, canonicalWeight, canonicalStretch);
			}
			else if (nullFont)
			{
				glyphTypeface = physicalFontFamily.GetGlyphTypeface(canonicalStyle, canonicalWeight, canonicalStretch);
				num = 0;
				nextValid = unicodeString.Length;
			}
			else
			{
				glyphTypeface = physicalFontFamily.MapGlyphTypeface(canonicalStyle, canonicalWeight, canonicalStretch, unicodeString, digitCulture, ref num, ref nextValid);
			}
			Invariant.Assert(glyphTypeface != null);
			int length = unicodeString.Length;
			if (!ignoreMissing && num > 0)
			{
				length = num;
			}
			if (firstValidLength <= 0)
			{
				firstValidFamily = physicalFontFamily;
				firstValidLength = unicodeString.Length;
			}
			firstValidLength -= num;
			scaledTypefaceSpans.SetValue(firstCharIndex, length, new ScaledShapeTypeface(glyphTypeface, deviceFont, scaleInEm, nullFont));
			return num;
		}

		// Token: 0x04000CA7 RID: 3239
		private FontFamily[] _fontFamilies;

		// Token: 0x04000CA8 RID: 3240
		private FontStyle _canonicalStyle;

		// Token: 0x04000CA9 RID: 3241
		private FontWeight _canonicalWeight;

		// Token: 0x04000CAA RID: 3242
		private FontStretch _canonicalStretch;

		// Token: 0x04000CAB RID: 3243
		private bool _nullFont;

		// Token: 0x04000CAC RID: 3244
		private IList<ScaledShapeTypeface> _cachedScaledTypefaces = new List<ScaledShapeTypeface>(2);

		// Token: 0x04000CAD RID: 3245
		private IDictionary<CultureInfo, TypefaceMap.IntMap> _intMaps = new Dictionary<CultureInfo, TypefaceMap.IntMap>();

		// Token: 0x04000CAE RID: 3246
		private const int InitialScaledGlyphableTypefaceCount = 2;

		// Token: 0x04000CAF RID: 3247
		private const int MaxTypefaceMapDepths = 32;

		// Token: 0x020001A5 RID: 421
		internal class IntMap
		{
			// Token: 0x060013E4 RID: 5092 RVA: 0x000BBD50 File Offset: 0x000BA350
			public IntMap()
			{
				this._planes = new TypefaceMap.Plane[17];
				for (int i = 0; i < 17; i++)
				{
					this._planes[i] = TypefaceMap.IntMap.EmptyPlane;
				}
			}

			// Token: 0x060013E5 RID: 5093 RVA: 0x000BBD8C File Offset: 0x000BA38C
			private void CreatePlane(int i)
			{
				Invariant.Assert(i < 17);
				if (this._planes[i] == TypefaceMap.IntMap.EmptyPlane)
				{
					TypefaceMap.Plane plane = new TypefaceMap.Plane();
					this._planes[i] = plane;
				}
			}

			// Token: 0x17000322 RID: 802
			public ushort this[int i]
			{
				get
				{
					return this._planes[i >> 16][i >> 8 & 255][i & 255];
				}
				set
				{
					this.CreatePlane(i >> 16);
					this._planes[i >> 16].CreatePage(i >> 8 & 255, this);
					this._planes[i >> 16][i >> 8 & 255][i & 255] = value;
				}
			}

			// Token: 0x04000DA0 RID: 3488
			private const byte NumberOfPlanes = 17;

			// Token: 0x04000DA1 RID: 3489
			private TypefaceMap.Plane[] _planes;

			// Token: 0x04000DA2 RID: 3490
			private static TypefaceMap.Plane EmptyPlane = new TypefaceMap.Plane();
		}

		// Token: 0x020001A6 RID: 422
		internal class Plane
		{
			// Token: 0x060013E9 RID: 5097 RVA: 0x000BBE4C File Offset: 0x000BA44C
			public Plane()
			{
				this._data = new TypefaceMap.Page[256];
				for (int i = 0; i < 256; i++)
				{
					this._data[i] = TypefaceMap.Plane.EmptyPage;
				}
			}

			// Token: 0x17000323 RID: 803
			public TypefaceMap.Page this[int index]
			{
				get
				{
					return this._data[index];
				}
				set
				{
					this._data[index] = value;
				}
			}

			// Token: 0x060013EC RID: 5100 RVA: 0x000BBEA4 File Offset: 0x000BA4A4
			internal void CreatePage(int i, TypefaceMap.IntMap intMap)
			{
				if (this[i] == TypefaceMap.Plane.EmptyPage)
				{
					TypefaceMap.Page value = new TypefaceMap.Page();
					this[i] = value;
				}
			}

			// Token: 0x04000DA3 RID: 3491
			private TypefaceMap.Page[] _data;

			// Token: 0x04000DA4 RID: 3492
			private static TypefaceMap.Page EmptyPage = new TypefaceMap.Page();
		}

		// Token: 0x020001A7 RID: 423
		internal class Page
		{
			// Token: 0x060013EE RID: 5102 RVA: 0x000BBED9 File Offset: 0x000BA4D9
			public Page()
			{
				this._data = new ushort[256];
			}

			// Token: 0x17000324 RID: 804
			public ushort this[int index]
			{
				get
				{
					return this._data[index];
				}
				set
				{
					this._data[index] = value;
				}
			}

			// Token: 0x04000DA5 RID: 3493
			private ushort[] _data;
		}
	}
}
