using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;
using MS.Internal.FontCache;
using MS.Internal.Shaping;
using MS.Internal.Text.TextInterface;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000211 RID: 529
	internal sealed class FormattedTextSymbols
	{
		// Token: 0x060019AA RID: 6570 RVA: 0x000D33D4 File Offset: 0x000D19D4
		public unsafe FormattedTextSymbols(GlyphingCache glyphingCache, TextRun textSymbols, bool rightToLeft, double scalingFactor, float pixelsPerDip, TextFormattingMode textFormattingMode, bool isSideways)
		{
			this._textFormattingMode = textFormattingMode;
			this._isSideways = isSideways;
			IList<TextShapeableSymbols> textShapeableSymbols = (textSymbols as ITextSymbols).GetTextShapeableSymbols(glyphingCache, textSymbols.CharacterBufferReference, textSymbols.Length, rightToLeft, rightToLeft, null, null, this._textFormattingMode, this._isSideways);
			this._rightToLeft = rightToLeft;
			this._glyphs = new FormattedTextSymbols.Glyphs[textShapeableSymbols.Count];
			CharacterBuffer characterBuffer = textSymbols.CharacterBufferReference.CharacterBuffer;
			int offsetToFirstChar = textSymbols.CharacterBufferReference.OffsetToFirstChar;
			int i = 0;
			int num = 0;
			while (i < textShapeableSymbols.Count)
			{
				TextShapeableSymbols textShapeableSymbols2 = textShapeableSymbols[i];
				int length = textShapeableSymbols2.Length;
				char[] array = new char[length];
				for (int j = 0; j < length; j++)
				{
					array[j] = characterBuffer[offsetToFirstChar + num + j];
				}
				if (textShapeableSymbols2.IsShapingRequired)
				{
					ushort[] clusterMap;
					ushort[] glyphIndices;
					int[] glyphAdvances;
					GlyphOffset[] glyphOffsets;
					fixed (char* ptr = &array[0])
					{
						char* textString = ptr;
						TextAnalyzer textAnalyzer = DWriteFactory.Instance.CreateTextAnalyzer();
						GlyphTypeface glyphTypeFace = textShapeableSymbols2.GlyphTypeFace;
						uint num2 = checked((uint)length);
						DWriteFontFeature[][] features;
						uint[] featureRangeLengths;
						LSRun.CompileFeatureSet(textShapeableSymbols2.Properties.TypographyProperties, num2, out features, out featureRangeLengths);
						textAnalyzer.GetGlyphsAndTheirPlacements((char*)textString, num2, glyphTypeFace.FontDWrite, glyphTypeFace.BlankGlyphIndex, false, rightToLeft, textShapeableSymbols2.Properties.CultureInfo, features, featureRangeLengths, textShapeableSymbols2.Properties.FontRenderingEmSize, scalingFactor, pixelsPerDip, this._textFormattingMode, textShapeableSymbols2.ItemProps, out clusterMap, out glyphIndices, out glyphAdvances, out glyphOffsets);
					}
					this._glyphs[i] = new FormattedTextSymbols.Glyphs(textShapeableSymbols2, array, glyphAdvances, clusterMap, glyphIndices, glyphOffsets, scalingFactor);
				}
				else
				{
					int[] array2 = new int[array.Length];
					fixed (char* ptr = &array[0])
					{
						char* characterString = ptr;
						fixed (int* ptr2 = &array2[0])
						{
							int* advanceWidthsUnshaped = ptr2;
							textShapeableSymbols2.GetAdvanceWidthsUnshaped(characterString, length, scalingFactor, advanceWidthsUnshaped);
						}
					}
					this._glyphs[i] = new FormattedTextSymbols.Glyphs(textShapeableSymbols2, array, array2, scalingFactor);
				}
				i++;
				num += length;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x060019AB RID: 6571 RVA: 0x000D35C8 File Offset: 0x000D1BC8
		public double Width
		{
			get
			{
				double num = 0.0;
				foreach (FormattedTextSymbols.Glyphs glyphs2 in this._glyphs)
				{
					num += glyphs2.Width;
				}
				return num;
			}
		}

		// Token: 0x060019AC RID: 6572 RVA: 0x000D3604 File Offset: 0x000D1C04
		public Rect Draw(DrawingContext drawingContext, Point currentOrigin)
		{
			Rect empty = Rect.Empty;
			FormattedTextSymbols.Glyphs[] glyphs = this._glyphs;
			int i = 0;
			while (i < glyphs.Length)
			{
				FormattedTextSymbols.Glyphs glyphs2 = glyphs[i];
				GlyphRun glyphRun = glyphs2.CreateGlyphRun(currentOrigin, this._rightToLeft);
				if (glyphRun == null)
				{
					goto IL_69;
				}
				Rect rect = glyphRun.ComputeInkBoundingBox();
				if (drawingContext != null)
				{
					glyphRun.EmitBackground(drawingContext, glyphs2.BackgroundBrush);
					drawingContext.PushGuidelineY1(currentOrigin.Y);
					try
					{
						drawingContext.DrawGlyphRun(glyphs2.ForegroundBrush, glyphRun);
						goto IL_70;
					}
					finally
					{
						drawingContext.Pop();
					}
					goto IL_69;
				}
				IL_70:
				if (!rect.IsEmpty)
				{
					rect.X += glyphRun.BaselineOrigin.X;
					rect.Y += glyphRun.BaselineOrigin.Y;
				}
				empty.Union(rect);
				if (this._rightToLeft)
				{
					currentOrigin.X -= glyphs2.Width;
				}
				else
				{
					currentOrigin.X += glyphs2.Width;
				}
				i++;
				continue;
				IL_69:
				rect = Rect.Empty;
				goto IL_70;
			}
			return empty;
		}

		// Token: 0x04000FD3 RID: 4051
		private FormattedTextSymbols.Glyphs[] _glyphs;

		// Token: 0x04000FD4 RID: 4052
		private bool _rightToLeft;

		// Token: 0x04000FD5 RID: 4053
		private TextFormattingMode _textFormattingMode;

		// Token: 0x04000FD6 RID: 4054
		private bool _isSideways;

		// Token: 0x02000212 RID: 530
		private sealed class Glyphs
		{
			// Token: 0x060019AD RID: 6573 RVA: 0x000D3720 File Offset: 0x000D1D20
			internal Glyphs(TextShapeableSymbols shapeable, char[] charArray, int[] nominalAdvances, double scalingFactor) : this(shapeable, charArray, nominalAdvances, null, null, null, scalingFactor)
			{
			}

			// Token: 0x060019AE RID: 6574 RVA: 0x000D3730 File Offset: 0x000D1D30
			internal Glyphs(TextShapeableSymbols shapeable, char[] charArray, int[] glyphAdvances, ushort[] clusterMap, ushort[] glyphIndices, GlyphOffset[] glyphOffsets, double scalingFactor)
			{
				this._shapeable = shapeable;
				this._charArray = charArray;
				this._glyphAdvances = new double[glyphAdvances.Length];
				double num = 1.0 / scalingFactor;
				for (int i = 0; i < glyphAdvances.Length; i++)
				{
					this._glyphAdvances[i] = (double)glyphAdvances[i] * num;
					this._width += this._glyphAdvances[i];
				}
				if (glyphIndices != null)
				{
					this._clusterMap = clusterMap;
					if (glyphOffsets != null)
					{
						this._glyphOffsets = new PartialArray<Point>(new Point[glyphOffsets.Length]);
						for (int j = 0; j < glyphOffsets.Length; j++)
						{
							this._glyphOffsets[j] = new Point((double)glyphOffsets[j].du * num, (double)glyphOffsets[j].dv * num);
						}
					}
					if (glyphAdvances.Length != glyphIndices.Length)
					{
						this._glyphIndices = new ushort[glyphAdvances.Length];
						for (int k = 0; k < glyphAdvances.Length; k++)
						{
							this._glyphIndices[k] = glyphIndices[k];
						}
						return;
					}
					this._glyphIndices = glyphIndices;
				}
			}

			// Token: 0x17000479 RID: 1145
			// (get) Token: 0x060019AF RID: 6575 RVA: 0x000D3843 File Offset: 0x000D1E43
			public double Width
			{
				get
				{
					return this._width;
				}
			}

			// Token: 0x060019B0 RID: 6576 RVA: 0x000D384C File Offset: 0x000D1E4C
			internal GlyphRun CreateGlyphRun(Point currentOrigin, bool rightToLeft)
			{
				if (!this._shapeable.IsShapingRequired)
				{
					return this._shapeable.ComputeUnshapedGlyphRun(currentOrigin, this._charArray, this._glyphAdvances);
				}
				return this._shapeable.ComputeShapedGlyphRun(currentOrigin, this._charArray, this._clusterMap, this._glyphIndices, this._glyphAdvances, this._glyphOffsets, rightToLeft, false);
			}

			// Token: 0x1700047A RID: 1146
			// (get) Token: 0x060019B1 RID: 6577 RVA: 0x000D38AB File Offset: 0x000D1EAB
			public Brush ForegroundBrush
			{
				get
				{
					return this._shapeable.Properties.ForegroundBrush;
				}
			}

			// Token: 0x1700047B RID: 1147
			// (get) Token: 0x060019B2 RID: 6578 RVA: 0x000D38BD File Offset: 0x000D1EBD
			public Brush BackgroundBrush
			{
				get
				{
					return this._shapeable.Properties.BackgroundBrush;
				}
			}

			// Token: 0x04000FD7 RID: 4055
			private TextShapeableSymbols _shapeable;

			// Token: 0x04000FD8 RID: 4056
			private char[] _charArray;

			// Token: 0x04000FD9 RID: 4057
			private ushort[] _clusterMap;

			// Token: 0x04000FDA RID: 4058
			private ushort[] _glyphIndices;

			// Token: 0x04000FDB RID: 4059
			private double[] _glyphAdvances;

			// Token: 0x04000FDC RID: 4060
			private IList<Point> _glyphOffsets;

			// Token: 0x04000FDD RID: 4061
			private double _width;
		}
	}
}
