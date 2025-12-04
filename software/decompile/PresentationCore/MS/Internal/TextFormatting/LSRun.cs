using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;
using MS.Internal.PresentationCore;
using MS.Internal.Text.TextInterface;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000217 RID: 535
	internal sealed class LSRun
	{
		// Token: 0x06001A30 RID: 6704 RVA: 0x000D561C File Offset: 0x000D3C1C
		internal LSRun(TextRunInfo runInfo, IList<TextEffect> textEffects, Plsrun type, int offsetToFirstCp, int textRunLength, int emSize, ushort charFlags, CharacterBufferRange charBufferRange, TextShapeableSymbols shapeable, double realToIdeal, byte bidiLevel) : this(runInfo, textEffects, type, offsetToFirstCp, textRunLength, emSize, charFlags, charBufferRange, (shapeable != null) ? ((int)Math.Round(shapeable.Baseline * realToIdeal)) : 0, (shapeable != null) ? ((int)Math.Round(shapeable.Height * realToIdeal)) : 0, shapeable, bidiLevel)
		{
		}

		// Token: 0x06001A31 RID: 6705 RVA: 0x000D5670 File Offset: 0x000D3C70
		private LSRun(TextRunInfo runInfo, IList<TextEffect> textEffects, Plsrun type, int offsetToFirstCp, int textRunLength, int emSize, ushort charFlags, CharacterBufferRange charBufferRange, int baselineOffset, int height, TextShapeableSymbols shapeable, byte bidiLevel)
		{
			this._runInfo = runInfo;
			this._type = type;
			this._offsetToFirstCp = offsetToFirstCp;
			this._textRunLength = textRunLength;
			this._emSize = emSize;
			this._charFlags = charFlags;
			this._charBufferRange = charBufferRange;
			this._baselineOffset = baselineOffset;
			this._height = height;
			this._bidiLevel = bidiLevel;
			this._shapeable = shapeable;
			this._textEffects = textEffects;
		}

		// Token: 0x06001A32 RID: 6706 RVA: 0x000D56E0 File Offset: 0x000D3CE0
		internal LSRun(Plsrun type, IntPtr controlChar) : this(null, type, controlChar, 0, -1, 0)
		{
		}

		// Token: 0x06001A33 RID: 6707 RVA: 0x000D56EE File Offset: 0x000D3CEE
		internal unsafe LSRun(TextRunInfo runInfo, Plsrun type, IntPtr controlChar, int textRunLength, int offsetToFirstCp, byte bidiLevel)
		{
			this._runInfo = runInfo;
			this._type = type;
			this._charBufferRange = new CharacterBufferRange((char*)((void*)controlChar), 1);
			this._textRunLength = textRunLength;
			this._offsetToFirstCp = offsetToFirstCp;
			this._bidiLevel = bidiLevel;
		}

		// Token: 0x06001A34 RID: 6708 RVA: 0x000D572E File Offset: 0x000D3D2E
		internal void Truncate(int newLength)
		{
			this._charBufferRange = new CharacterBufferRange(this._charBufferRange.CharacterBufferReference, newLength);
			this._textRunLength = newLength;
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06001A35 RID: 6709 RVA: 0x000D574E File Offset: 0x000D3D4E
		internal bool IsHitTestable
		{
			get
			{
				return this._type == Plsrun.Text;
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06001A36 RID: 6710 RVA: 0x000D5759 File Offset: 0x000D3D59
		internal bool IsVisible
		{
			get
			{
				return this._type == Plsrun.Text || this._type == Plsrun.InlineObject;
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06001A37 RID: 6711 RVA: 0x000D576F File Offset: 0x000D3D6F
		internal bool IsNewline
		{
			get
			{
				return this._type == Plsrun.LineBreak || this._type == Plsrun.ParaBreak;
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06001A38 RID: 6712 RVA: 0x000D5785 File Offset: 0x000D3D85
		internal bool NeedsCaretInfo
		{
			get
			{
				return this._shapeable != null && this._shapeable.NeedsCaretInfo;
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06001A39 RID: 6713 RVA: 0x000D579C File Offset: 0x000D3D9C
		internal bool HasExtendedCharacter
		{
			get
			{
				return this._shapeable != null && this._shapeable.HasExtendedCharacter;
			}
		}

		// Token: 0x06001A3A RID: 6714 RVA: 0x000D57B4 File Offset: 0x000D3DB4
		internal Rect DrawGlyphRun(DrawingContext drawingContext, Brush foregroundBrush, GlyphRun glyphRun)
		{
			Rect result = glyphRun.ComputeInkBoundingBox();
			if (!result.IsEmpty)
			{
				result.X += glyphRun.BaselineOrigin.X;
				result.Y += glyphRun.BaselineOrigin.Y;
			}
			if (drawingContext != null)
			{
				int num = 0;
				try
				{
					if (this._textEffects != null)
					{
						for (int i = 0; i < this._textEffects.Count; i++)
						{
							TextEffect textEffect = this._textEffects[i];
							if (textEffect.Transform != null && textEffect.Transform != Transform.Identity)
							{
								drawingContext.PushTransform(textEffect.Transform);
								num++;
							}
							if (textEffect.Clip != null)
							{
								drawingContext.PushClip(textEffect.Clip);
								num++;
							}
							if (textEffect.Foreground != null)
							{
								foregroundBrush = textEffect.Foreground;
							}
						}
					}
					this._shapeable.Draw(drawingContext, foregroundBrush, glyphRun);
				}
				finally
				{
					for (int j = 0; j < num; j++)
					{
						drawingContext.Pop();
					}
				}
			}
			return result;
		}

		// Token: 0x06001A3B RID: 6715 RVA: 0x000D58CC File Offset: 0x000D3ECC
		internal static Point UVToXY(Point origin, Point vectorToOrigin, double u, double v, TextMetrics.FullTextLine line)
		{
			origin.Y += vectorToOrigin.Y;
			Point result;
			if (line.RightToLeft)
			{
				result = new Point(line.Formatter.IdealToReal((double)line.ParagraphWidth, line.PixelsPerDip) - vectorToOrigin.X - u + origin.X, v + origin.Y);
			}
			else
			{
				result = new Point(u + vectorToOrigin.X + origin.X, v + origin.Y);
			}
			return result;
		}

		// Token: 0x06001A3C RID: 6716 RVA: 0x000D5958 File Offset: 0x000D3F58
		internal static Point UVToXY(Point origin, Point vectorToOrigin, int u, int v, TextMetrics.FullTextLine line)
		{
			origin.Y += vectorToOrigin.Y;
			Point result;
			if (line.RightToLeft)
			{
				result = new Point(line.Formatter.IdealToReal((double)(line.ParagraphWidth - u), line.PixelsPerDip) - vectorToOrigin.X + origin.X, line.Formatter.IdealToReal((double)v, line.PixelsPerDip) + origin.Y);
			}
			else
			{
				result = new Point(line.Formatter.IdealToReal((double)u, line.PixelsPerDip) + vectorToOrigin.X + origin.X, line.Formatter.IdealToReal((double)v, line.PixelsPerDip) + origin.Y);
			}
			return result;
		}

		// Token: 0x06001A3D RID: 6717 RVA: 0x000D5A20 File Offset: 0x000D4020
		internal static void UVToNominalXY(Point origin, Point vectorToOrigin, int u, int v, TextMetrics.FullTextLine line, out int nominalX, out int nominalY)
		{
			origin.Y += vectorToOrigin.Y;
			if (line.RightToLeft)
			{
				nominalX = line.ParagraphWidth - u + TextFormatterImp.RealToIdeal(-vectorToOrigin.X + origin.X);
			}
			else
			{
				nominalX = u + TextFormatterImp.RealToIdeal(vectorToOrigin.X + origin.X);
			}
			nominalY = v + TextFormatterImp.RealToIdeal(origin.Y);
		}

		// Token: 0x06001A3E RID: 6718 RVA: 0x000D5A9C File Offset: 0x000D409C
		internal static Rect RectUV(Point origin, LSPOINT topLeft, LSPOINT bottomRight, TextMetrics.FullTextLine line)
		{
			int num = topLeft.x - bottomRight.x;
			if (num == 1 || num == -1)
			{
				bottomRight.x = topLeft.x;
			}
			Rect result = new Rect(new Point(line.Formatter.IdealToReal((double)topLeft.x, line.PixelsPerDip), line.Formatter.IdealToReal((double)topLeft.y, line.PixelsPerDip)), new Point(line.Formatter.IdealToReal((double)bottomRight.x, line.PixelsPerDip), line.Formatter.IdealToReal((double)bottomRight.y, line.PixelsPerDip)));
			if (DoubleUtil.AreClose(result.TopLeft.X, result.BottomRight.X))
			{
				result.Width = 0.0;
			}
			if (DoubleUtil.AreClose(result.TopLeft.Y, result.BottomRight.Y))
			{
				result.Height = 0.0;
			}
			return result;
		}

		// Token: 0x06001A3F RID: 6719 RVA: 0x000D5BA8 File Offset: 0x000D41A8
		internal void Move(int baselineMoveOffset)
		{
			this._baselineMoveOffset += baselineMoveOffset;
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06001A40 RID: 6720 RVA: 0x000D5BB8 File Offset: 0x000D41B8
		internal byte BidiLevel
		{
			get
			{
				return this._bidiLevel;
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06001A41 RID: 6721 RVA: 0x000D5BC0 File Offset: 0x000D41C0
		internal bool IsSymbol
		{
			get
			{
				TextShapeableCharacters textShapeableCharacters = this._shapeable as TextShapeableCharacters;
				return textShapeableCharacters != null && textShapeableCharacters.IsSymbol;
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06001A42 RID: 6722 RVA: 0x000D5BE4 File Offset: 0x000D41E4
		internal int OffsetToFirstCp
		{
			get
			{
				return this._offsetToFirstCp;
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06001A43 RID: 6723 RVA: 0x000D5BEC File Offset: 0x000D41EC
		internal int Length
		{
			get
			{
				return this._textRunLength;
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06001A44 RID: 6724 RVA: 0x000D5BF4 File Offset: 0x000D41F4
		internal TextModifierScope TextModifierScope
		{
			get
			{
				return this._runInfo.TextModifierScope;
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06001A45 RID: 6725 RVA: 0x000D5C01 File Offset: 0x000D4201
		internal Plsrun Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06001A46 RID: 6726 RVA: 0x000D5C09 File Offset: 0x000D4209
		internal ushort CharacterAttributeFlags
		{
			get
			{
				return this._charFlags;
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06001A47 RID: 6727 RVA: 0x000D5C11 File Offset: 0x000D4211
		internal CharacterBuffer CharacterBuffer
		{
			get
			{
				return this._charBufferRange.CharacterBuffer;
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06001A48 RID: 6728 RVA: 0x000D5C1E File Offset: 0x000D421E
		internal int StringLength
		{
			get
			{
				return this._charBufferRange.Length;
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06001A49 RID: 6729 RVA: 0x000D5C2B File Offset: 0x000D422B
		internal int OffsetToFirstChar
		{
			get
			{
				return this._charBufferRange.OffsetToFirstChar;
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06001A4A RID: 6730 RVA: 0x000D5C38 File Offset: 0x000D4238
		internal TextRun TextRun
		{
			get
			{
				return this._runInfo.TextRun;
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06001A4B RID: 6731 RVA: 0x000D5C45 File Offset: 0x000D4245
		internal TextShapeableSymbols Shapeable
		{
			get
			{
				return this._shapeable;
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06001A4C RID: 6732 RVA: 0x000D5C4D File Offset: 0x000D424D
		// (set) Token: 0x06001A4D RID: 6733 RVA: 0x000D5C55 File Offset: 0x000D4255
		internal int BaselineOffset
		{
			get
			{
				return this._baselineOffset;
			}
			set
			{
				this._baselineOffset = value;
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06001A4E RID: 6734 RVA: 0x000D5C5E File Offset: 0x000D425E
		// (set) Token: 0x06001A4F RID: 6735 RVA: 0x000D5C66 File Offset: 0x000D4266
		internal int Height
		{
			get
			{
				return this._height;
			}
			set
			{
				this._height = value;
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06001A50 RID: 6736 RVA: 0x000D5C6F File Offset: 0x000D426F
		internal int Descent
		{
			get
			{
				return this.Height - this.BaselineOffset;
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06001A51 RID: 6737 RVA: 0x000D5C7E File Offset: 0x000D427E
		internal TextRunProperties RunProp
		{
			get
			{
				return this._runInfo.Properties;
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06001A52 RID: 6738 RVA: 0x000D5C8B File Offset: 0x000D428B
		internal CultureInfo TextCulture
		{
			get
			{
				return CultureMapper.GetSpecificCulture((this.RunProp != null) ? this.RunProp.CultureInfo : null);
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06001A53 RID: 6739 RVA: 0x000D5CA8 File Offset: 0x000D42A8
		internal int EmSize
		{
			get
			{
				return this._emSize;
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06001A54 RID: 6740 RVA: 0x000D5CB0 File Offset: 0x000D42B0
		internal int BaselineMoveOffset
		{
			get
			{
				return this._baselineMoveOffset;
			}
		}

		// Token: 0x06001A55 RID: 6741 RVA: 0x000D5CB8 File Offset: 0x000D42B8
		private static DWriteFontFeature[] CreateDWriteFontFeatures(TextRunTypographyProperties textRunTypographyProperties)
		{
			if (textRunTypographyProperties == null)
			{
				return null;
			}
			if (textRunTypographyProperties.CachedFeatureSet != null)
			{
				return textRunTypographyProperties.CachedFeatureSet;
			}
			List<DWriteFontFeature> list = new List<DWriteFontFeature>(73);
			if (textRunTypographyProperties.CapitalSpacing)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.CapitalSpacing, 1U));
			}
			if (textRunTypographyProperties.CaseSensitiveForms)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.CaseSensitiveForms, 1U));
			}
			if (textRunTypographyProperties.ContextualAlternates)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.ContextualAlternates, 1U));
			}
			if (textRunTypographyProperties.ContextualLigatures)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.ContextualLigatures, 1U));
			}
			if (textRunTypographyProperties.DiscretionaryLigatures)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.DiscretionaryLigatures, 1U));
			}
			if (textRunTypographyProperties.HistoricalForms)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.HistoricalForms, 1U));
			}
			if (textRunTypographyProperties.HistoricalLigatures)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.HistoricalLigatures, 1U));
			}
			if (textRunTypographyProperties.Kerning)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.Kerning, 1U));
			}
			if (textRunTypographyProperties.MathematicalGreek)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.MathematicalGreek, 1U));
			}
			if (textRunTypographyProperties.SlashedZero)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.SlashedZero, 1U));
			}
			if (textRunTypographyProperties.StandardLigatures)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.StandardLigatures, 1U));
			}
			if (textRunTypographyProperties.StylisticSet1)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.StylisticSet1, 1U));
			}
			if (textRunTypographyProperties.StylisticSet10)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.StylisticSet10, 1U));
			}
			if (textRunTypographyProperties.StylisticSet11)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.StylisticSet11, 1U));
			}
			if (textRunTypographyProperties.StylisticSet12)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.StylisticSet12, 1U));
			}
			if (textRunTypographyProperties.StylisticSet13)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.StylisticSet13, 1U));
			}
			if (textRunTypographyProperties.StylisticSet14)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.StylisticSet14, 1U));
			}
			if (textRunTypographyProperties.StylisticSet15)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.StylisticSet15, 1U));
			}
			if (textRunTypographyProperties.StylisticSet16)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.StylisticSet16, 1U));
			}
			if (textRunTypographyProperties.StylisticSet17)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.StylisticSet17, 1U));
			}
			if (textRunTypographyProperties.StylisticSet18)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.StylisticSet18, 1U));
			}
			if (textRunTypographyProperties.StylisticSet19)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.StylisticSet19, 1U));
			}
			if (textRunTypographyProperties.StylisticSet2)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.StylisticSet2, 1U));
			}
			if (textRunTypographyProperties.StylisticSet20)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.StylisticSet20, 1U));
			}
			if (textRunTypographyProperties.StylisticSet3)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.StylisticSet3, 1U));
			}
			if (textRunTypographyProperties.StylisticSet4)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.StylisticSet4, 1U));
			}
			if (textRunTypographyProperties.StylisticSet5)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.StylisticSet5, 1U));
			}
			if (textRunTypographyProperties.StylisticSet6)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.StylisticSet6, 1U));
			}
			if (textRunTypographyProperties.StylisticSet7)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.StylisticSet7, 1U));
			}
			if (textRunTypographyProperties.StylisticSet8)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.StylisticSet8, 1U));
			}
			if (textRunTypographyProperties.StylisticSet9)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.StylisticSet9, 1U));
			}
			if (textRunTypographyProperties.EastAsianExpertForms)
			{
				list.Add(new DWriteFontFeature(DWriteFontFeatureTag.ExpertForms, 1U));
			}
			checked
			{
				if (textRunTypographyProperties.AnnotationAlternates > 0)
				{
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.AlternateAnnotationForms, (uint)textRunTypographyProperties.AnnotationAlternates));
				}
				if (textRunTypographyProperties.ContextualSwashes > 0)
				{
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.ContextualSwash, (uint)textRunTypographyProperties.ContextualSwashes));
				}
				if (textRunTypographyProperties.StylisticAlternates > 0)
				{
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.StylisticAlternates, (uint)textRunTypographyProperties.StylisticAlternates));
				}
				if (textRunTypographyProperties.StandardSwashes > 0)
				{
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.Swash, (uint)textRunTypographyProperties.StandardSwashes));
				}
				switch (textRunTypographyProperties.Capitals)
				{
				case FontCapitals.AllSmallCaps:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.SmallCapitals, 1U));
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.SmallCapitalsFromCapitals, 1U));
					break;
				case FontCapitals.SmallCaps:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.SmallCapitals, 1U));
					break;
				case FontCapitals.AllPetiteCaps:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.PetiteCapitals, 1U));
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.PetiteCapitalsFromCapitals, 1U));
					break;
				case FontCapitals.PetiteCaps:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.PetiteCapitals, 1U));
					break;
				case FontCapitals.Unicase:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.Unicase, 1U));
					break;
				case FontCapitals.Titling:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.Titling, 1U));
					break;
				}
				switch (textRunTypographyProperties.EastAsianLanguage)
				{
				case FontEastAsianLanguage.Jis78:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.JIS78Forms, 1U));
					break;
				case FontEastAsianLanguage.Jis83:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.JIS83Forms, 1U));
					break;
				case FontEastAsianLanguage.Jis90:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.JIS90Forms, 1U));
					break;
				case FontEastAsianLanguage.Jis04:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.JIS04Forms, 1U));
					break;
				case FontEastAsianLanguage.HojoKanji:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.HojoKanjiForms, 1U));
					break;
				case FontEastAsianLanguage.NlcKanji:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.NLCKanjiForms, 1U));
					break;
				case FontEastAsianLanguage.Simplified:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.SimplifiedForms, 1U));
					break;
				case FontEastAsianLanguage.Traditional:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.TraditionalForms, 1U));
					break;
				case FontEastAsianLanguage.TraditionalNames:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.TraditionalNameForms, 1U));
					break;
				}
				FontFraction fraction = textRunTypographyProperties.Fraction;
				if (fraction != FontFraction.Slashed)
				{
					if (fraction == FontFraction.Stacked)
					{
						list.Add(new DWriteFontFeature(DWriteFontFeatureTag.AlternativeFractions, 1U));
					}
				}
				else
				{
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.Fractions, 1U));
				}
				FontNumeralAlignment numeralAlignment = textRunTypographyProperties.NumeralAlignment;
				if (numeralAlignment != FontNumeralAlignment.Proportional)
				{
					if (numeralAlignment == FontNumeralAlignment.Tabular)
					{
						list.Add(new DWriteFontFeature(DWriteFontFeatureTag.TabularFigures, 1U));
					}
				}
				else
				{
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.ProportionalFigures, 1U));
				}
				FontNumeralStyle numeralStyle = textRunTypographyProperties.NumeralStyle;
				if (numeralStyle != FontNumeralStyle.Lining)
				{
					if (numeralStyle == FontNumeralStyle.OldStyle)
					{
						list.Add(new DWriteFontFeature(DWriteFontFeatureTag.OldStyleFigures, 1U));
					}
				}
				else
				{
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.LiningFigures, 1U));
				}
				switch (textRunTypographyProperties.Variants)
				{
				case FontVariants.Superscript:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.Superscript, 1U));
					break;
				case FontVariants.Subscript:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.Subscript, 1U));
					break;
				case FontVariants.Ordinal:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.Ordinals, 1U));
					break;
				case FontVariants.Inferior:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.ScientificInferiors, 1U));
					break;
				case FontVariants.Ruby:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.RubyNotationForms, 1U));
					break;
				}
				switch (textRunTypographyProperties.EastAsianWidths)
				{
				case FontEastAsianWidths.Proportional:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.ProportionalWidths, 1U));
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.ProportionalAlternateWidth, 1U));
					break;
				case FontEastAsianWidths.Full:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.FullWidth, 1U));
					break;
				case FontEastAsianWidths.Half:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.HalfWidth, 1U));
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.AlternateHalfWidth, 1U));
					break;
				case FontEastAsianWidths.Third:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.ThirdWidths, 1U));
					break;
				case FontEastAsianWidths.Quarter:
					list.Add(new DWriteFontFeature(DWriteFontFeatureTag.QuarterWidths, 1U));
					break;
				}
				textRunTypographyProperties.CachedFeatureSet = list.ToArray();
				return textRunTypographyProperties.CachedFeatureSet;
			}
		}

		// Token: 0x06001A56 RID: 6742 RVA: 0x000D6408 File Offset: 0x000D4A08
		internal unsafe static void CompileFeatureSet(LSRun[] lsruns, int* pcchRuns, uint totalLength, out DWriteFontFeature[][] fontFeatures, out uint[] fontFeatureRanges)
		{
			if (lsruns[0].RunProp.TypographyProperties == null)
			{
				for (int i = 1; i < lsruns.Length; i++)
				{
					if (lsruns[i].RunProp.TypographyProperties != null)
					{
						throw new ArgumentException(SR.Get("CompileFeatureSet_InvalidTypographyProperties"));
					}
				}
				fontFeatures = null;
				fontFeatureRanges = null;
				return;
			}
			fontFeatures = new DWriteFontFeature[lsruns.Length][];
			fontFeatureRanges = new uint[lsruns.Length];
			for (int j = 0; j < lsruns.Length; j++)
			{
				TextRunTypographyProperties typographyProperties = lsruns[j].RunProp.TypographyProperties;
				fontFeatures[j] = LSRun.CreateDWriteFontFeatures(typographyProperties);
				fontFeatureRanges[j] = checked((uint)unchecked(pcchRuns[j]));
			}
		}

		// Token: 0x06001A57 RID: 6743 RVA: 0x000D64A1 File Offset: 0x000D4AA1
		internal static void CompileFeatureSet(TextRunTypographyProperties textRunTypographyProperties, uint totalLength, out DWriteFontFeature[][] fontFeatures, out uint[] fontFeatureRanges)
		{
			if (textRunTypographyProperties == null)
			{
				fontFeatures = null;
				fontFeatureRanges = null;
				return;
			}
			fontFeatures = new DWriteFontFeature[1][];
			fontFeatureRanges = new uint[1];
			fontFeatures[0] = LSRun.CreateDWriteFontFeatures(textRunTypographyProperties);
			fontFeatureRanges[0] = totalLength;
		}

		// Token: 0x04000FF9 RID: 4089
		private TextRunInfo _runInfo;

		// Token: 0x04000FFA RID: 4090
		private Plsrun _type;

		// Token: 0x04000FFB RID: 4091
		private int _offsetToFirstCp;

		// Token: 0x04000FFC RID: 4092
		private int _textRunLength;

		// Token: 0x04000FFD RID: 4093
		private CharacterBufferRange _charBufferRange;

		// Token: 0x04000FFE RID: 4094
		private int _baselineOffset;

		// Token: 0x04000FFF RID: 4095
		private int _height;

		// Token: 0x04001000 RID: 4096
		private int _baselineMoveOffset;

		// Token: 0x04001001 RID: 4097
		private int _emSize;

		// Token: 0x04001002 RID: 4098
		private TextShapeableSymbols _shapeable;

		// Token: 0x04001003 RID: 4099
		private ushort _charFlags;

		// Token: 0x04001004 RID: 4100
		private byte _bidiLevel;

		// Token: 0x04001005 RID: 4101
		private IList<TextEffect> _textEffects;

		// Token: 0x04001006 RID: 4102
		private const ushort FeatureNotEnabled = 65535;

		// Token: 0x02000294 RID: 660
		private enum CustomOpenTypeFeatures
		{
			// Token: 0x0400131A RID: 4890
			AlternativeFractions,
			// Token: 0x0400131B RID: 4891
			PetiteCapitalsFromCapitals,
			// Token: 0x0400131C RID: 4892
			SmallCapitalsFromCapitals,
			// Token: 0x0400131D RID: 4893
			ContextualAlternates,
			// Token: 0x0400131E RID: 4894
			CaseSensitiveForms,
			// Token: 0x0400131F RID: 4895
			ContextualLigatures,
			// Token: 0x04001320 RID: 4896
			CapitalSpacing,
			// Token: 0x04001321 RID: 4897
			ContextualSwash,
			// Token: 0x04001322 RID: 4898
			CursivePositioning,
			// Token: 0x04001323 RID: 4899
			DiscretionaryLigatures,
			// Token: 0x04001324 RID: 4900
			ExpertForms,
			// Token: 0x04001325 RID: 4901
			Fractions,
			// Token: 0x04001326 RID: 4902
			FullWidth,
			// Token: 0x04001327 RID: 4903
			HalfForms,
			// Token: 0x04001328 RID: 4904
			HalantForms,
			// Token: 0x04001329 RID: 4905
			AlternateHalfWidth,
			// Token: 0x0400132A RID: 4906
			HistoricalForms,
			// Token: 0x0400132B RID: 4907
			HorizontalKanaAlternates,
			// Token: 0x0400132C RID: 4908
			HistoricalLigatures,
			// Token: 0x0400132D RID: 4909
			HojoKanjiForms,
			// Token: 0x0400132E RID: 4910
			HalfWidth,
			// Token: 0x0400132F RID: 4911
			JIS78Forms,
			// Token: 0x04001330 RID: 4912
			JIS83Forms,
			// Token: 0x04001331 RID: 4913
			JIS90Forms,
			// Token: 0x04001332 RID: 4914
			JIS04Forms,
			// Token: 0x04001333 RID: 4915
			Kerning,
			// Token: 0x04001334 RID: 4916
			StandardLigatures,
			// Token: 0x04001335 RID: 4917
			LiningFigures,
			// Token: 0x04001336 RID: 4918
			MathematicalGreek,
			// Token: 0x04001337 RID: 4919
			AlternateAnnotationForms,
			// Token: 0x04001338 RID: 4920
			NLCKanjiForms,
			// Token: 0x04001339 RID: 4921
			OldStyleFigures,
			// Token: 0x0400133A RID: 4922
			Ordinals,
			// Token: 0x0400133B RID: 4923
			ProportionalAlternateWidth,
			// Token: 0x0400133C RID: 4924
			PetiteCapitals,
			// Token: 0x0400133D RID: 4925
			ProportionalFigures,
			// Token: 0x0400133E RID: 4926
			ProportionalWidths,
			// Token: 0x0400133F RID: 4927
			QuarterWidths,
			// Token: 0x04001340 RID: 4928
			RubyNotationForms,
			// Token: 0x04001341 RID: 4929
			StylisticAlternates,
			// Token: 0x04001342 RID: 4930
			ScientificInferiors,
			// Token: 0x04001343 RID: 4931
			SmallCapitals,
			// Token: 0x04001344 RID: 4932
			SimplifiedForms,
			// Token: 0x04001345 RID: 4933
			StylisticSet1,
			// Token: 0x04001346 RID: 4934
			StylisticSet2,
			// Token: 0x04001347 RID: 4935
			StylisticSet3,
			// Token: 0x04001348 RID: 4936
			StylisticSet4,
			// Token: 0x04001349 RID: 4937
			StylisticSet5,
			// Token: 0x0400134A RID: 4938
			StylisticSet6,
			// Token: 0x0400134B RID: 4939
			StylisticSet7,
			// Token: 0x0400134C RID: 4940
			StylisticSet8,
			// Token: 0x0400134D RID: 4941
			StylisticSet9,
			// Token: 0x0400134E RID: 4942
			StylisticSet10,
			// Token: 0x0400134F RID: 4943
			StylisticSet11,
			// Token: 0x04001350 RID: 4944
			StylisticSet12,
			// Token: 0x04001351 RID: 4945
			StylisticSet13,
			// Token: 0x04001352 RID: 4946
			StylisticSet14,
			// Token: 0x04001353 RID: 4947
			StylisticSet15,
			// Token: 0x04001354 RID: 4948
			StylisticSet16,
			// Token: 0x04001355 RID: 4949
			StylisticSet17,
			// Token: 0x04001356 RID: 4950
			StylisticSet18,
			// Token: 0x04001357 RID: 4951
			StylisticSet19,
			// Token: 0x04001358 RID: 4952
			StylisticSet20,
			// Token: 0x04001359 RID: 4953
			Subscript,
			// Token: 0x0400135A RID: 4954
			Superscript,
			// Token: 0x0400135B RID: 4955
			Swash,
			// Token: 0x0400135C RID: 4956
			Titling,
			// Token: 0x0400135D RID: 4957
			TraditionalNameForms,
			// Token: 0x0400135E RID: 4958
			TabularFigures,
			// Token: 0x0400135F RID: 4959
			TraditionalForms,
			// Token: 0x04001360 RID: 4960
			ThirdWidths,
			// Token: 0x04001361 RID: 4961
			Unicase,
			// Token: 0x04001362 RID: 4962
			SlashedZero,
			// Token: 0x04001363 RID: 4963
			Count
		}
	}
}
