using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;

namespace MS.Internal.TextFormatting
{
	// Token: 0x020002A0 RID: 672
	internal sealed class SimpleRun
	{
		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06001D41 RID: 7489 RVA: 0x000DFDE1 File Offset: 0x000DE3E1
		internal bool EOT
		{
			get
			{
				return (this.RunFlags & SimpleRun.Flags.EOT) > SimpleRun.Flags.None;
			}
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06001D42 RID: 7490 RVA: 0x000DFDEE File Offset: 0x000DE3EE
		internal bool Ghost
		{
			get
			{
				return (this.RunFlags & SimpleRun.Flags.Ghost) > SimpleRun.Flags.None;
			}
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06001D43 RID: 7491 RVA: 0x000DFDFB File Offset: 0x000DE3FB
		internal bool Tab
		{
			get
			{
				return (this.RunFlags & SimpleRun.Flags.Tab) > SimpleRun.Flags.None;
			}
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06001D44 RID: 7492 RVA: 0x000DFE08 File Offset: 0x000DE408
		// (set) Token: 0x06001D45 RID: 7493 RVA: 0x000DFE15 File Offset: 0x000DE415
		internal bool TrimTrailingUnderline
		{
			get
			{
				return (this.RunFlags & SimpleRun.Flags.TrimTrailingUnderline) > SimpleRun.Flags.None;
			}
			set
			{
				if (value)
				{
					this.RunFlags |= SimpleRun.Flags.TrimTrailingUnderline;
					return;
				}
				this.RunFlags &= ~SimpleRun.Flags.TrimTrailingUnderline;
			}
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06001D46 RID: 7494 RVA: 0x000DFE3C File Offset: 0x000DE43C
		internal double Baseline
		{
			get
			{
				if (this.Ghost || this.EOT)
				{
					return 0.0;
				}
				return this.TextRun.Properties.Typeface.Baseline(this.TextRun.Properties.FontRenderingEmSize, 1.0, this._pixelsPerDip, this._textFormatterImp.TextFormattingMode);
			}
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06001D47 RID: 7495 RVA: 0x000DFEA4 File Offset: 0x000DE4A4
		internal double Height
		{
			get
			{
				if (this.Ghost || this.EOT)
				{
					return 0.0;
				}
				return this.TextRun.Properties.Typeface.LineSpacing(this.TextRun.Properties.FontRenderingEmSize, 1.0, this._pixelsPerDip, this._textFormatterImp.TextFormattingMode);
			}
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06001D48 RID: 7496 RVA: 0x000DFF0A File Offset: 0x000DE50A
		internal Typeface Typeface
		{
			get
			{
				return this.TextRun.Properties.Typeface;
			}
		}

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06001D49 RID: 7497 RVA: 0x000DFF1C File Offset: 0x000DE51C
		internal double EmSize
		{
			get
			{
				return this.TextRun.Properties.FontRenderingEmSize;
			}
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06001D4A RID: 7498 RVA: 0x000DFF2E File Offset: 0x000DE52E
		internal bool IsVisible
		{
			get
			{
				return this.TextRun is TextCharacters;
			}
		}

		// Token: 0x06001D4B RID: 7499 RVA: 0x000DFF3E File Offset: 0x000DE53E
		internal SimpleRun(TextFormatterImp textFormatterImp, double pixelsPerDip)
		{
			this._textFormatterImp = textFormatterImp;
			this._pixelsPerDip = pixelsPerDip;
		}

		// Token: 0x06001D4C RID: 7500 RVA: 0x000DFF54 File Offset: 0x000DE554
		public static SimpleRun Create(FormatSettings settings, int cp, int cpFirst, int widthLeft, int widthMax, int idealRunOffsetUnRounded, double pixelsPerDip)
		{
			TextRun textRun;
			int runLength;
			CharacterBufferRange charString = settings.FetchTextRun(cp, cpFirst, out textRun, out runLength);
			return SimpleRun.Create(settings, charString, textRun, cp, cpFirst, runLength, widthLeft, idealRunOffsetUnRounded, pixelsPerDip);
		}

		// Token: 0x06001D4D RID: 7501 RVA: 0x000DFF80 File Offset: 0x000DE580
		public static SimpleRun Create(FormatSettings settings, CharacterBufferRange charString, TextRun textRun, int cp, int cpFirst, int runLength, int widthLeft, int idealRunOffsetUnRounded, double pixelsPerDip)
		{
			SimpleRun simpleRun = null;
			if (textRun is TextCharacters)
			{
				if (textRun.Properties.BaselineAlignment != BaselineAlignment.Baseline || (textRun.Properties.TextEffects != null && textRun.Properties.TextEffects.Count != 0))
				{
					return null;
				}
				TextDecorationCollection textDecorations = textRun.Properties.TextDecorations;
				if (textDecorations != null && textDecorations.Count != 0 && !textDecorations.ValueEquals(TextDecorations.Underline))
				{
					return null;
				}
				settings.DigitState.SetTextRunProperties(textRun.Properties);
				if (settings.DigitState.RequiresNumberSubstitution)
				{
					return null;
				}
				bool flag = SimpleRun.CanProcessTabsInSimpleShapingPath(settings.Pap, settings.Formatter.TextFormattingMode);
				if (charString[0] == '\r')
				{
					runLength = 1;
					if (charString.Length > 1 && charString[1] == '\n')
					{
						runLength = 2;
					}
					else if (charString.Length == 1)
					{
						TextRun textRun2;
						int num;
						CharacterBufferRange characterBufferRange = settings.FetchTextRun(cp + 1, cpFirst, out textRun2, out num);
						if (characterBufferRange.Length > 0 && characterBufferRange[0] == '\n')
						{
							int num2 = 2;
							char[] array = new char[num2];
							array[0] = '\r';
							array[1] = '\n';
							TextRun textRun3 = new TextCharacters(array, 0, num2, textRun.Properties);
							return new SimpleRun(num2, textRun3, SimpleRun.Flags.EOT | SimpleRun.Flags.Ghost, settings.Formatter, pixelsPerDip);
						}
					}
					return new SimpleRun(runLength, textRun, SimpleRun.Flags.EOT | SimpleRun.Flags.Ghost, settings.Formatter, pixelsPerDip);
				}
				if (charString[0] == '\n')
				{
					runLength = 1;
					return new SimpleRun(runLength, textRun, SimpleRun.Flags.EOT | SimpleRun.Flags.Ghost, settings.Formatter, pixelsPerDip);
				}
				if (flag && charString[0] == '\t')
				{
					return SimpleRun.CreateSimpleRunForTab(settings, textRun, idealRunOffsetUnRounded, pixelsPerDip);
				}
				simpleRun = SimpleRun.CreateSimpleTextRun(charString, textRun, settings.Formatter, widthLeft, settings.Pap.EmergencyWrap, flag, pixelsPerDip);
				if (simpleRun == null)
				{
					return null;
				}
				if (textDecorations != null && textDecorations.Count == 1)
				{
					simpleRun.Underline = textDecorations[0];
				}
			}
			else if (textRun is TextEndOfLine)
			{
				simpleRun = new SimpleRun(runLength, textRun, SimpleRun.Flags.EOT | SimpleRun.Flags.Ghost, settings.Formatter, pixelsPerDip);
			}
			else if (textRun is TextHidden)
			{
				simpleRun = new SimpleRun(runLength, textRun, SimpleRun.Flags.Ghost, settings.Formatter, pixelsPerDip);
			}
			return simpleRun;
		}

		// Token: 0x06001D4E RID: 7502 RVA: 0x000E0180 File Offset: 0x000DE780
		private static SimpleRun CreateSimpleRunForTab(FormatSettings settings, TextRun textRun, int idealRunOffsetUnRounded, double pixelsPerDip)
		{
			if (settings == null || textRun == null || textRun.Properties == null || textRun.Properties.Typeface == null)
			{
				return null;
			}
			GlyphTypeface glyphTypeface = textRun.Properties.Typeface.TryGetGlyphTypeface();
			if (glyphTypeface == null || !glyphTypeface.HasCharacter(32U))
			{
				return null;
			}
			TextRun textRun2 = new TextCharacters(" ", textRun.Properties);
			CharacterBufferRange charBufferRange = new CharacterBufferRange(textRun2);
			SimpleRun simpleRun = new SimpleRun(1, textRun2, SimpleRun.Flags.Tab, settings.Formatter, pixelsPerDip);
			simpleRun.CharBufferReference = charBufferRange.CharacterBufferReference;
			simpleRun.TextRun.Properties.Typeface.GetCharacterNominalWidthsAndIdealWidth(charBufferRange, simpleRun.EmSize, (float)pixelsPerDip, TextFormatterImp.ToIdeal, settings.Formatter.TextFormattingMode, false, out simpleRun.NominalAdvances);
			int num = TextFormatterImp.RealToIdeal(settings.Pap.DefaultIncrementalTab);
			int num2 = (idealRunOffsetUnRounded / num + 1) * num;
			simpleRun.IdealWidth = (simpleRun.NominalAdvances[0] = num2 - idealRunOffsetUnRounded);
			return simpleRun;
		}

		// Token: 0x06001D4F RID: 7503 RVA: 0x000E026A File Offset: 0x000DE86A
		private static bool CanProcessTabsInSimpleShapingPath(ParaProp textParagraphProperties, TextFormattingMode textFormattingMode)
		{
			return textParagraphProperties.Tabs == null && textParagraphProperties.DefaultIncrementalTab > 0.0;
		}

		// Token: 0x06001D50 RID: 7504 RVA: 0x000E0288 File Offset: 0x000DE888
		internal static SimpleRun CreateSimpleTextRun(CharacterBufferRange charBufferRange, TextRun textRun, TextFormatterImp formatter, int widthLeft, bool emergencyWrap, bool breakOnTabs, double pixelsPerDip)
		{
			Invariant.Assert(textRun is TextCharacters);
			SimpleRun simpleRun = new SimpleRun(formatter, pixelsPerDip);
			simpleRun.CharBufferReference = charBufferRange.CharacterBufferReference;
			simpleRun.TextRun = textRun;
			if (!simpleRun.TextRun.Properties.Typeface.CheckFastPathNominalGlyphs(charBufferRange, simpleRun.EmSize, (float)pixelsPerDip, 1.0, formatter.IdealToReal((double)widthLeft, pixelsPerDip), !emergencyWrap, false, CultureMapper.GetSpecificCulture(simpleRun.TextRun.Properties.CultureInfo), formatter.TextFormattingMode, false, breakOnTabs, out simpleRun.Length))
			{
				return null;
			}
			simpleRun.TextRun.Properties.Typeface.GetCharacterNominalWidthsAndIdealWidth(new CharacterBufferRange(simpleRun.CharBufferReference, simpleRun.Length), simpleRun.EmSize, (float)pixelsPerDip, TextFormatterImp.ToIdeal, formatter.TextFormattingMode, false, out simpleRun.NominalAdvances, out simpleRun.IdealWidth);
			return simpleRun;
		}

		// Token: 0x06001D51 RID: 7505 RVA: 0x000E0368 File Offset: 0x000DE968
		private SimpleRun(int length, TextRun textRun, SimpleRun.Flags flags, TextFormatterImp textFormatterImp, double pixelsPerDip)
		{
			this.Length = length;
			this.TextRun = textRun;
			this.RunFlags = flags;
			this._textFormatterImp = textFormatterImp;
			this._pixelsPerDip = pixelsPerDip;
		}

		// Token: 0x06001D52 RID: 7506 RVA: 0x000E0398 File Offset: 0x000DE998
		internal Rect Draw(DrawingContext drawingContext, double x, double y, bool visiCodePath)
		{
			if (this.Length <= 0 || this.Ghost)
			{
				return Rect.Empty;
			}
			Brush brush = this.TextRun.Properties.ForegroundBrush;
			if (visiCodePath && brush is SolidColorBrush)
			{
				Color color = ((SolidColorBrush)brush).Color;
				brush = new SolidColorBrush(Color.FromArgb((byte)(color.A >> 2), color.R, color.G, color.B));
			}
			IList<double> list;
			if (this._textFormatterImp.TextFormattingMode == TextFormattingMode.Ideal)
			{
				list = new ThousandthOfEmRealDoubles(this.EmSize, this.NominalAdvances.Length);
				for (int i = 0; i < list.Count; i++)
				{
					list[i] = this._textFormatterImp.IdealToReal((double)this.NominalAdvances[i], this._pixelsPerDip);
				}
			}
			else
			{
				list = new List<double>(this.NominalAdvances.Length);
				for (int j = 0; j < this.NominalAdvances.Length; j++)
				{
					list.Add(this._textFormatterImp.IdealToReal((double)this.NominalAdvances[j], this._pixelsPerDip));
				}
			}
			CharacterBufferRange charBufferRange = new CharacterBufferRange(this.CharBufferReference, this.Length);
			GlyphTypeface glyphTypeface = this.Typeface.TryGetGlyphTypeface();
			Invariant.Assert(glyphTypeface != null);
			GlyphRun glyphRun = glyphTypeface.ComputeUnshapedGlyphRun(new Point(x, y), charBufferRange, list, this.EmSize, (float)this._pixelsPerDip, this.TextRun.Properties.FontHintingEmSize, this.Typeface.NullFont, CultureMapper.GetSpecificCulture(this.TextRun.Properties.CultureInfo), null, this._textFormatterImp.TextFormattingMode);
			Rect result;
			if (glyphRun != null)
			{
				result = glyphRun.ComputeInkBoundingBox();
			}
			else
			{
				result = Rect.Empty;
			}
			if (!result.IsEmpty)
			{
				result.X += glyphRun.BaselineOrigin.X;
				result.Y += glyphRun.BaselineOrigin.Y;
			}
			if (drawingContext != null)
			{
				if (glyphRun != null)
				{
					glyphRun.EmitBackground(drawingContext, this.TextRun.Properties.BackgroundBrush);
					drawingContext.DrawGlyphRun(brush, glyphRun);
				}
				if (this.Underline != null)
				{
					int num = this.Length;
					if (this.TrimTrailingUnderline)
					{
						while (num > 0 && SimpleRun.IsSpace(charBufferRange[num - 1]))
						{
							num--;
						}
					}
					double num2 = 0.0;
					for (int k = 0; k < num; k++)
					{
						num2 += this._textFormatterImp.IdealToReal((double)this.NominalAdvances[k], this._pixelsPerDip);
					}
					double num3 = -this.Typeface.UnderlinePosition * this.EmSize;
					double num4 = this.Typeface.UnderlineThickness * this.EmSize;
					Point point = new Point(x, y + num3);
					Rect rect = new Rect(point.X, point.Y - num4 * 0.5, num2, num4);
					drawingContext.PushGuidelineY2(y, point.Y - num4 * 0.5 - y);
					try
					{
						drawingContext.DrawRectangle(brush, null, rect);
					}
					finally
					{
						drawingContext.Pop();
					}
					result.Union(rect);
				}
			}
			return result;
		}

		// Token: 0x06001D53 RID: 7507 RVA: 0x000E06D0 File Offset: 0x000DECD0
		internal bool CollectTrailingSpaces(TextFormatterImp formatter, ref int trailing, ref int trailingSpaceWidth)
		{
			if (this.Ghost)
			{
				if (!this.EOT)
				{
					trailing += this.Length;
					trailingSpaceWidth += this.IdealWidth;
				}
				return true;
			}
			if (this.Tab)
			{
				return false;
			}
			int offsetToFirstChar = this.CharBufferReference.OffsetToFirstChar;
			CharacterBuffer characterBuffer = this.CharBufferReference.CharacterBuffer;
			int num = this.Length;
			if (num > 0 && SimpleRun.IsSpace(characterBuffer[offsetToFirstChar + num - 1]))
			{
				while (num > 0 && SimpleRun.IsSpace(characterBuffer[offsetToFirstChar + num - 1]))
				{
					trailingSpaceWidth += this.NominalAdvances[num - 1];
					num--;
					trailing++;
				}
				return num == 0;
			}
			return false;
		}

		// Token: 0x06001D54 RID: 7508 RVA: 0x000E077B File Offset: 0x000DED7B
		private static bool IsSpace(char ch)
		{
			return TextStore.IsSpace(ch) || Classification.CharAttributeOf((int)Classification.GetUnicodeClassUTF16(ch)).BiDi == DirectionClass.WhiteSpace;
		}

		// Token: 0x06001D55 RID: 7509 RVA: 0x000E079B File Offset: 0x000DED9B
		internal bool IsUnderlineCompatible(SimpleRun nextRun)
		{
			return this.Typeface.Equals(nextRun.Typeface) && this.EmSize == nextRun.EmSize && this.Baseline == nextRun.Baseline;
		}

		// Token: 0x06001D56 RID: 7510 RVA: 0x000E07D0 File Offset: 0x000DEDD0
		internal int DistanceFromDcp(int dcp)
		{
			if (!this.Ghost && !this.Tab)
			{
				if (dcp > this.Length)
				{
					dcp = this.Length;
				}
				int num = 0;
				for (int i = 0; i < dcp; i++)
				{
					num += this.NominalAdvances[i];
				}
				return num;
			}
			if (dcp > 0)
			{
				return this.IdealWidth;
			}
			return 0;
		}

		// Token: 0x06001D57 RID: 7511 RVA: 0x000E0828 File Offset: 0x000DEE28
		internal CharacterHit DcpFromDistance(int idealDistance)
		{
			if (this.Ghost)
			{
				if (!this.EOT && idealDistance > 0)
				{
					return new CharacterHit(this.Length, 0);
				}
				return default(CharacterHit);
			}
			else
			{
				if (this.Length <= 0)
				{
					return default(CharacterHit);
				}
				int num = 0;
				int num2 = 0;
				while (num < this.Length && idealDistance >= (this.Tab ? (num2 = this.IdealWidth / this.Length) : (num2 = this.NominalAdvances[num])))
				{
					idealDistance -= num2;
					num++;
				}
				if (num < this.Length)
				{
					return new CharacterHit(num, (idealDistance > num2 / 2) ? 1 : 0);
				}
				return new CharacterHit(this.Length - 1, 1);
			}
		}

		// Token: 0x040013B5 RID: 5045
		public CharacterBufferReference CharBufferReference;

		// Token: 0x040013B6 RID: 5046
		public int Length;

		// Token: 0x040013B7 RID: 5047
		public int[] NominalAdvances;

		// Token: 0x040013B8 RID: 5048
		public int IdealWidth;

		// Token: 0x040013B9 RID: 5049
		public TextRun TextRun;

		// Token: 0x040013BA RID: 5050
		public TextDecoration Underline;

		// Token: 0x040013BB RID: 5051
		public SimpleRun.Flags RunFlags;

		// Token: 0x040013BC RID: 5052
		private TextFormatterImp _textFormatterImp;

		// Token: 0x040013BD RID: 5053
		private double _pixelsPerDip;

		// Token: 0x020002A1 RID: 673
		[Flags]
		internal enum Flags : ushort
		{
			// Token: 0x040013BF RID: 5055
			None = 0,
			// Token: 0x040013C0 RID: 5056
			EOT = 1,
			// Token: 0x040013C1 RID: 5057
			Ghost = 2,
			// Token: 0x040013C2 RID: 5058
			TrimTrailingUnderline = 4,
			// Token: 0x040013C3 RID: 5059
			Tab = 8
		}
	}
}
