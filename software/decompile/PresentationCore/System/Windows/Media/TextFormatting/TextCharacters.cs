using System;
using System.Collections.Generic;
using System.Globalization;
using MS.Internal.PresentationCore;
using MS.Internal.Shaping;
using MS.Internal.Text.TextInterface;
using MS.Internal.TextFormatting;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x020002A2 RID: 674
	public class TextCharacters : TextRun, ITextSymbols, IShapeableTextCollector
	{
		// Token: 0x06001D58 RID: 7512 RVA: 0x000E08D9 File Offset: 0x000DEED9
		public TextCharacters(char[] characterArray, int offsetToFirstChar, int length, TextRunProperties textRunProperties) : this(new CharacterBufferReference(characterArray, offsetToFirstChar), length, textRunProperties)
		{
		}

		// Token: 0x06001D59 RID: 7513 RVA: 0x000E08EB File Offset: 0x000DEEEB
		public TextCharacters(string characterString, TextRunProperties textRunProperties) : this(characterString, 0, (characterString == null) ? 0 : characterString.Length, textRunProperties)
		{
		}

		// Token: 0x06001D5A RID: 7514 RVA: 0x000E0902 File Offset: 0x000DEF02
		public TextCharacters(string characterString, int offsetToFirstChar, int length, TextRunProperties textRunProperties) : this(new CharacterBufferReference(characterString, offsetToFirstChar), length, textRunProperties)
		{
		}

		// Token: 0x06001D5B RID: 7515 RVA: 0x000E0914 File Offset: 0x000DEF14
		[CLSCompliant(false)]
		public unsafe TextCharacters(char* unsafeCharacterString, int length, TextRunProperties textRunProperties) : this(new CharacterBufferReference(unsafeCharacterString, length), length, textRunProperties)
		{
		}

		// Token: 0x06001D5C RID: 7516 RVA: 0x000E0928 File Offset: 0x000DEF28
		private TextCharacters(CharacterBufferReference characterBufferReference, int length, TextRunProperties textRunProperties)
		{
			if (length <= 0)
			{
				throw new ArgumentOutOfRangeException("length", SR.Get("ParameterMustBeGreaterThanZero"));
			}
			if (textRunProperties == null)
			{
				throw new ArgumentNullException("textRunProperties");
			}
			if (textRunProperties.Typeface == null)
			{
				throw new ArgumentNullException("textRunProperties.Typeface");
			}
			if (textRunProperties.CultureInfo == null)
			{
				throw new ArgumentNullException("textRunProperties.CultureInfo");
			}
			if (textRunProperties.FontRenderingEmSize <= 0.0)
			{
				throw new ArgumentOutOfRangeException("textRunProperties.FontRenderingEmSize", SR.Get("ParameterMustBeGreaterThanZero"));
			}
			this._characterBufferReference = characterBufferReference;
			this._length = length;
			this._textRunProperties = textRunProperties;
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06001D5D RID: 7517 RVA: 0x000E09C3 File Offset: 0x000DEFC3
		public sealed override CharacterBufferReference CharacterBufferReference
		{
			get
			{
				return this._characterBufferReference;
			}
		}

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06001D5E RID: 7518 RVA: 0x000E09CB File Offset: 0x000DEFCB
		public sealed override int Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06001D5F RID: 7519 RVA: 0x000E09D3 File Offset: 0x000DEFD3
		public sealed override TextRunProperties Properties
		{
			get
			{
				return this._textRunProperties;
			}
		}

		// Token: 0x06001D60 RID: 7520 RVA: 0x000E09DC File Offset: 0x000DEFDC
		IList<TextShapeableSymbols> ITextSymbols.GetTextShapeableSymbols(GlyphingCache glyphingCache, CharacterBufferReference characterBufferReference, int length, bool rightToLeft, bool isRightToLeftParagraph, CultureInfo digitCulture, TextModifierScope textModifierScope, TextFormattingMode textFormattingMode, bool isSideways)
		{
			if (characterBufferReference.CharacterBuffer == null)
			{
				throw new ArgumentNullException("characterBufferReference.CharacterBuffer");
			}
			int num = characterBufferReference.OffsetToFirstChar - this._characterBufferReference.OffsetToFirstChar;
			if (length < 0 || num + length > this._length)
			{
				length = this._length - num;
			}
			TextRunProperties textRunProperties = this._textRunProperties;
			if (textModifierScope != null)
			{
				textRunProperties = textModifierScope.ModifyProperties(textRunProperties);
			}
			int num2;
			if (!rightToLeft && textRunProperties.Typeface.CheckFastPathNominalGlyphs(new CharacterBufferRange(characterBufferReference, length), textRunProperties.FontRenderingEmSize, (float)textRunProperties.PixelsPerDip, 1.0, 1.7976931348623157E+308, true, digitCulture != null, CultureMapper.GetSpecificCulture(textRunProperties.CultureInfo), textFormattingMode, isSideways, false, out num2) && length == num2)
			{
				return new TextShapeableCharacters[]
				{
					new TextShapeableCharacters(new CharacterBufferRange(characterBufferReference, num2), textRunProperties, textRunProperties.FontRenderingEmSize, new ItemProps(), null, false, textFormattingMode, isSideways)
				};
			}
			IList<TextShapeableSymbols> list = new List<TextShapeableSymbols>(2);
			glyphingCache.GetShapeableText(textRunProperties.Typeface, characterBufferReference, length, textRunProperties, digitCulture, isRightToLeftParagraph, list, this, textFormattingMode);
			return list;
		}

		// Token: 0x06001D61 RID: 7521 RVA: 0x000E0AD8 File Offset: 0x000DF0D8
		void IShapeableTextCollector.Add(IList<TextShapeableSymbols> shapeables, CharacterBufferRange characterBufferRange, TextRunProperties textRunProperties, ItemProps textItem, ShapeTypeface shapeTypeface, double emScale, bool nullShape, TextFormattingMode textFormattingMode)
		{
			shapeables.Add(new TextShapeableCharacters(characterBufferRange, textRunProperties, textRunProperties.FontRenderingEmSize * emScale, textItem, shapeTypeface, nullShape, textFormattingMode, false));
		}

		// Token: 0x040013C4 RID: 5060
		private CharacterBufferReference _characterBufferReference;

		// Token: 0x040013C5 RID: 5061
		private int _length;

		// Token: 0x040013C6 RID: 5062
		private TextRunProperties _textRunProperties;
	}
}
