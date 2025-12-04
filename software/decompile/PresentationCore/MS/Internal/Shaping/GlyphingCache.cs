using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;
using MS.Internal.Text.TextInterface;
using MS.Internal.TextFormatting;

namespace MS.Internal.Shaping
{
	// Token: 0x02000170 RID: 368
	internal class GlyphingCache
	{
		// Token: 0x06001240 RID: 4672 RVA: 0x000B607E File Offset: 0x000B467E
		internal GlyphingCache(int capacity)
		{
			this._sizeLimitedCache = new SizeLimitedCache<Typeface, TypefaceMap>(capacity);
		}

		// Token: 0x06001241 RID: 4673 RVA: 0x000B6094 File Offset: 0x000B4694
		internal void GetShapeableText(Typeface typeface, CharacterBufferReference characterBufferReference, int stringLength, TextRunProperties textRunProperties, CultureInfo digitCulture, bool isRightToLeftParagraph, IList<TextShapeableSymbols> shapeableList, IShapeableTextCollector collector, TextFormattingMode textFormattingMode)
		{
			if (!typeface.Symbol)
			{
				this.Lookup(typeface).GetShapeableText(characterBufferReference, stringLength, textRunProperties, digitCulture, isRightToLeftParagraph, shapeableList, collector, textFormattingMode);
				return;
			}
			ShapeTypeface shapeTypeface = new ShapeTypeface(typeface.TryGetGlyphTypeface(), null);
			collector.Add(shapeableList, new CharacterBufferRange(characterBufferReference, stringLength), textRunProperties, new ItemProps(), shapeTypeface, 1.0, false, textFormattingMode);
		}

		// Token: 0x06001242 RID: 4674 RVA: 0x000B60F8 File Offset: 0x000B46F8
		private TypefaceMap Lookup(Typeface key)
		{
			TypefaceMap typefaceMap = this._sizeLimitedCache.Get(key);
			if (typefaceMap == null)
			{
				typefaceMap = new TypefaceMap(key.FontFamily, key.FallbackFontFamily, key.CanonicalStyle, key.CanonicalWeight, key.CanonicalStretch, key.NullFont);
				this._sizeLimitedCache.Add(key, typefaceMap, false);
			}
			return typefaceMap;
		}

		// Token: 0x04000CA6 RID: 3238
		private SizeLimitedCache<Typeface, TypefaceMap> _sizeLimitedCache;
	}
}
