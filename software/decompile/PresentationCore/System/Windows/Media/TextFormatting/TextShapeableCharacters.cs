using System;
using System.Collections.Generic;
using System.Windows.Markup;
using MS.Internal;
using MS.Internal.FontCache;
using MS.Internal.Shaping;
using MS.Internal.Text.TextInterface;
using MS.Internal.TextFormatting;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x02000296 RID: 662
	internal sealed class TextShapeableCharacters : TextShapeableSymbols
	{
		// Token: 0x06001CFE RID: 7422 RVA: 0x000DE744 File Offset: 0x000DCD44
		internal TextShapeableCharacters(CharacterBufferRange characterRange, TextRunProperties properties, double emSize, ItemProps textItem, ShapeTypeface shapeTypeface, bool nullShape, TextFormattingMode textFormattingMode, bool isSideways)
		{
			this._isSideways = isSideways;
			this._textFormattingMode = textFormattingMode;
			this._characterBufferRange = characterRange;
			this._properties = properties;
			this._emSize = emSize;
			this._textItem = textItem;
			this._shapeTypeface = shapeTypeface;
			this._nullShape = nullShape;
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06001CFF RID: 7423 RVA: 0x000DE794 File Offset: 0x000DCD94
		public sealed override CharacterBufferReference CharacterBufferReference
		{
			get
			{
				return this._characterBufferRange.CharacterBufferReference;
			}
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06001D00 RID: 7424 RVA: 0x000DE7A1 File Offset: 0x000DCDA1
		public sealed override int Length
		{
			get
			{
				return this._characterBufferRange.Length;
			}
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06001D01 RID: 7425 RVA: 0x000DE7AE File Offset: 0x000DCDAE
		public sealed override TextRunProperties Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x06001D02 RID: 7426 RVA: 0x000DE7B8 File Offset: 0x000DCDB8
		internal sealed override GlyphRun ComputeShapedGlyphRun(Point origin, char[] characterString, ushort[] clusterMap, ushort[] glyphIndices, IList<double> glyphAdvances, IList<Point> glyphOffsets, bool rightToLeft, bool sideways)
		{
			Invariant.Assert(this._shapeTypeface != null);
			Invariant.Assert(glyphIndices != null);
			Invariant.Assert(this._shapeTypeface.DeviceFont == null || this._textItem.DigitCulture != null);
			bool[] array = null;
			if (clusterMap != null && (this.HasExtendedCharacter || this.NeedsCaretInfo))
			{
				array = new bool[clusterMap.Length + 1];
				array[0] = true;
				array[clusterMap.Length] = true;
				ushort num = clusterMap[0];
				for (int i = 1; i < clusterMap.Length; i++)
				{
					ushort num2 = clusterMap[i];
					if (num2 != num)
					{
						array[i] = true;
						num = num2;
					}
				}
			}
			return GlyphRun.TryCreate(this._shapeTypeface.GlyphTypeface, rightToLeft ? 1 : 0, sideways, this._emSize, (float)this._properties.PixelsPerDip, glyphIndices, origin, glyphAdvances, glyphOffsets, characterString, null, clusterMap, array, XmlLanguage.GetLanguage(CultureMapper.GetSpecificCulture(this._properties.CultureInfo).IetfLanguageTag), this._textFormattingMode);
		}

		// Token: 0x06001D03 RID: 7427 RVA: 0x000DE8A4 File Offset: 0x000DCEA4
		private GlyphTypeface GetGlyphTypeface(out bool nullFont)
		{
			GlyphTypeface glyphTypeface;
			if (this._shapeTypeface == null)
			{
				Typeface typeface = this._properties.Typeface;
				glyphTypeface = typeface.TryGetGlyphTypeface();
				nullFont = typeface.NullFont;
			}
			else
			{
				glyphTypeface = this._shapeTypeface.GlyphTypeface;
				nullFont = this._nullShape;
			}
			Invariant.Assert(glyphTypeface != null);
			return glyphTypeface;
		}

		// Token: 0x06001D04 RID: 7428 RVA: 0x000DE8F4 File Offset: 0x000DCEF4
		internal sealed override GlyphRun ComputeUnshapedGlyphRun(Point origin, char[] characterString, IList<double> characterAdvances)
		{
			bool nullGlyph;
			GlyphTypeface glyphTypeface = this.GetGlyphTypeface(out nullGlyph);
			Invariant.Assert(glyphTypeface != null);
			return glyphTypeface.ComputeUnshapedGlyphRun(origin, new CharacterBufferRange(characterString, 0, characterString.Length), characterAdvances, this._emSize, (float)this._properties.PixelsPerDip, this._properties.FontHintingEmSize, nullGlyph, CultureMapper.GetSpecificCulture(this._properties.CultureInfo), (this._shapeTypeface == null || this._shapeTypeface.DeviceFont == null) ? null : this._shapeTypeface.DeviceFont.Name, this._textFormattingMode);
		}

		// Token: 0x06001D05 RID: 7429 RVA: 0x000DE97F File Offset: 0x000DCF7F
		internal sealed override void Draw(DrawingContext drawingContext, Brush foregroundBrush, GlyphRun glyphRun)
		{
			if (drawingContext == null)
			{
				throw new ArgumentNullException("drawingContext");
			}
			glyphRun.EmitBackground(drawingContext, this._properties.BackgroundBrush);
			drawingContext.DrawGlyphRun((foregroundBrush != null) ? foregroundBrush : this._properties.ForegroundBrush, glyphRun);
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06001D06 RID: 7430 RVA: 0x000DE9B9 File Offset: 0x000DCFB9
		internal override double EmSize
		{
			get
			{
				return this._emSize;
			}
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06001D07 RID: 7431 RVA: 0x000DE9C1 File Offset: 0x000DCFC1
		internal override ItemProps ItemProps
		{
			get
			{
				return this._textItem;
			}
		}

		// Token: 0x06001D08 RID: 7432 RVA: 0x000DE9CC File Offset: 0x000DCFCC
		internal unsafe sealed override void GetAdvanceWidthsUnshaped(char* characterString, int characterLength, double scalingFactor, int* advanceWidthsUnshaped)
		{
			if (this.IsShapingRequired)
			{
				GlyphTypeface glyphTypeface = this._shapeTypeface.GlyphTypeface;
				Invariant.Assert(glyphTypeface != null);
				Invariant.Assert(characterLength > 0);
				CharacterBufferRange characters = new CharacterBufferRange(characterString, characterLength);
				GlyphMetrics[] glyphMetrics = BufferCache.GetGlyphMetrics(characterLength);
				glyphTypeface.GetGlyphMetricsOptimized(characters, this._emSize, (float)this._properties.PixelsPerDip, this._textFormattingMode, this._isSideways, glyphMetrics);
				if (this._textFormattingMode == TextFormattingMode.Display && TextFormatterContext.IsSpecialCharacter(*characterString))
				{
					double num = this._emSize / (double)glyphTypeface.DesignEmHeight;
					double pixelsPerDip = this._properties.PixelsPerDip;
					for (int i = 0; i < characterLength; i++)
					{
						advanceWidthsUnshaped[i] = (int)Math.Round(TextFormatterImp.RoundDipForDisplayMode(glyphMetrics[i].AdvanceWidth * num, pixelsPerDip) * scalingFactor);
					}
				}
				else
				{
					double num2 = this._emSize * scalingFactor / (double)glyphTypeface.DesignEmHeight;
					for (int j = 0; j < characterLength; j++)
					{
						advanceWidthsUnshaped[j] = (int)Math.Round(glyphMetrics[j].AdvanceWidth * num2);
					}
				}
				BufferCache.ReleaseGlyphMetrics(glyphMetrics);
				return;
			}
			if (this._shapeTypeface != null && this._shapeTypeface.DeviceFont != null)
			{
				this._shapeTypeface.DeviceFont.GetAdvanceWidths(characterString, characterLength, this._emSize * scalingFactor, advanceWidthsUnshaped);
				return;
			}
			bool nullFont;
			GlyphTypeface glyphTypeface2 = this.GetGlyphTypeface(out nullFont);
			Invariant.Assert(glyphTypeface2 != null);
			glyphTypeface2.GetAdvanceWidthsUnshaped(characterString, characterLength, this._emSize, (float)this._properties.PixelsPerDip, scalingFactor, advanceWidthsUnshaped, nullFont, this._textFormattingMode, this._isSideways);
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06001D09 RID: 7433 RVA: 0x000DEB56 File Offset: 0x000DD156
		internal sealed override bool NeedsMaxClusterSize
		{
			get
			{
				return !this._textItem.IsLatin || this._textItem.HasCombiningMark || this._textItem.HasExtendedCharacter;
			}
		}

		// Token: 0x06001D0A RID: 7434 RVA: 0x000DEB84 File Offset: 0x000DD184
		internal sealed override bool CanShapeTogether(TextShapeableSymbols shapeable)
		{
			TextShapeableCharacters textShapeableCharacters = shapeable as TextShapeableCharacters;
			return textShapeableCharacters != null && (this._shapeTypeface.Equals(textShapeableCharacters._shapeTypeface) && this._textItem.HasExtendedCharacter == textShapeableCharacters._textItem.HasExtendedCharacter && this._emSize == textShapeableCharacters._emSize && ((this._properties.CultureInfo == null) ? (textShapeableCharacters._properties.CultureInfo == null) : this._properties.CultureInfo.Equals(textShapeableCharacters._properties.CultureInfo)) && this._nullShape == textShapeableCharacters._nullShape) && this._textItem.CanShapeTogether(textShapeableCharacters._textItem);
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06001D0B RID: 7435 RVA: 0x000DEC34 File Offset: 0x000DD234
		internal sealed override bool IsShapingRequired
		{
			get
			{
				return this._shapeTypeface != null && (this._shapeTypeface.DeviceFont == null || this._textItem.DigitCulture != null) && !this.IsSymbol;
			}
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06001D0C RID: 7436 RVA: 0x000DEC63 File Offset: 0x000DD263
		internal sealed override bool NeedsCaretInfo
		{
			get
			{
				return this._textItem.HasCombiningMark || this._textItem.NeedsCaretInfo;
			}
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06001D0D RID: 7437 RVA: 0x000DEC7F File Offset: 0x000DD27F
		internal sealed override bool HasExtendedCharacter
		{
			get
			{
				return this._textItem.HasExtendedCharacter;
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06001D0E RID: 7438 RVA: 0x000DEC8C File Offset: 0x000DD28C
		internal sealed override double Height
		{
			get
			{
				return this._properties.Typeface.LineSpacing(this._properties.FontRenderingEmSize, 1.0, this._properties.PixelsPerDip, this._textFormattingMode);
			}
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06001D0F RID: 7439 RVA: 0x000DECC3 File Offset: 0x000DD2C3
		internal sealed override double Baseline
		{
			get
			{
				return this._properties.Typeface.Baseline(this._properties.FontRenderingEmSize, 1.0, this._properties.PixelsPerDip, this._textFormattingMode);
			}
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06001D10 RID: 7440 RVA: 0x000DECFA File Offset: 0x000DD2FA
		internal sealed override double UnderlinePosition
		{
			get
			{
				return this._properties.Typeface.UnderlinePosition;
			}
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06001D11 RID: 7441 RVA: 0x000DED0C File Offset: 0x000DD30C
		internal sealed override double UnderlineThickness
		{
			get
			{
				return this._properties.Typeface.UnderlineThickness;
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06001D12 RID: 7442 RVA: 0x000DED1E File Offset: 0x000DD31E
		internal sealed override double StrikethroughPosition
		{
			get
			{
				return this._properties.Typeface.StrikethroughPosition;
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06001D13 RID: 7443 RVA: 0x000DED30 File Offset: 0x000DD330
		internal sealed override double StrikethroughThickness
		{
			get
			{
				return this._properties.Typeface.StrikethroughThickness;
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06001D14 RID: 7444 RVA: 0x000DED42 File Offset: 0x000DD342
		internal bool IsSymbol
		{
			get
			{
				if (this._shapeTypeface != null)
				{
					return this._shapeTypeface.GlyphTypeface.Symbol;
				}
				return this._properties.Typeface.Symbol;
			}
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06001D15 RID: 7445 RVA: 0x000DED6D File Offset: 0x000DD36D
		internal override GlyphTypeface GlyphTypeFace
		{
			get
			{
				if (this._shapeTypeface != null)
				{
					return this._shapeTypeface.GlyphTypeface;
				}
				return this._properties.Typeface.TryGetGlyphTypeface();
			}
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06001D16 RID: 7446 RVA: 0x000DED93 File Offset: 0x000DD393
		internal sealed override ushort MaxClusterSize
		{
			get
			{
				if (this._textItem.IsIndic)
				{
					return 15;
				}
				return 8;
			}
		}

		// Token: 0x0400136B RID: 4971
		private CharacterBufferRange _characterBufferRange;

		// Token: 0x0400136C RID: 4972
		private TextFormattingMode _textFormattingMode;

		// Token: 0x0400136D RID: 4973
		private bool _isSideways;

		// Token: 0x0400136E RID: 4974
		private TextRunProperties _properties;

		// Token: 0x0400136F RID: 4975
		private double _emSize;

		// Token: 0x04001370 RID: 4976
		private ItemProps _textItem;

		// Token: 0x04001371 RID: 4977
		private ShapeTypeface _shapeTypeface;

		// Token: 0x04001372 RID: 4978
		private bool _nullShape;

		// Token: 0x04001373 RID: 4979
		internal const ushort DefaultMaxClusterSize = 8;

		// Token: 0x04001374 RID: 4980
		private const ushort IndicMaxClusterSize = 15;
	}
}
