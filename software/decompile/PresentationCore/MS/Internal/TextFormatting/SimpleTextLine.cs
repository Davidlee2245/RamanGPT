using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;
using MS.Internal.PresentationCore;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200029E RID: 670
	internal class SimpleTextLine : TextLine
	{
		// Token: 0x06001D17 RID: 7447 RVA: 0x000DEDA8 File Offset: 0x000DD3A8
		public static TextLine Create(FormatSettings settings, int cpFirst, int paragraphWidth, double pixelsPerDip)
		{
			ParaProp pap = settings.Pap;
			if (pap.RightToLeft || pap.Justify || (pap.FirstLineInParagraph && pap.TextMarkerProperties != null) || settings.TextIndent != 0 || pap.ParagraphIndent != 0 || pap.LineHeight > 0 || pap.AlwaysCollapsible || (pap.TextDecorations != null && pap.TextDecorations.Count != 0))
			{
				return null;
			}
			int num = cpFirst;
			int num2 = 0;
			int num3 = (pap.Wrap && paragraphWidth > 0) ? paragraphWidth : int.MaxValue;
			int num4 = 0;
			SimpleRun simpleRun = null;
			SimpleRun simpleRun2 = SimpleRun.Create(settings, num, cpFirst, num3, paragraphWidth, num4, pixelsPerDip);
			if (simpleRun2 == null)
			{
				return null;
			}
			if (!simpleRun2.EOT && simpleRun2.IdealWidth <= num3)
			{
				num += simpleRun2.Length;
				num3 -= simpleRun2.IdealWidth;
				num4 += simpleRun2.IdealWidth;
				simpleRun = simpleRun2;
				simpleRun2 = SimpleRun.Create(settings, num, cpFirst, num3, paragraphWidth, num4, pixelsPerDip);
				if (simpleRun2 == null)
				{
					return null;
				}
			}
			int num5 = 0;
			ArrayList runs = new ArrayList(2);
			if (simpleRun != null)
			{
				SimpleTextLine.AddRun(runs, simpleRun, ref num2);
			}
			while (simpleRun2.EOT || simpleRun2.IdealWidth <= num3)
			{
				SimpleTextLine.AddRun(runs, simpleRun2, ref num2);
				if (num2 >= 9600)
				{
					return null;
				}
				simpleRun = simpleRun2;
				num += simpleRun2.Length;
				num3 -= simpleRun2.IdealWidth;
				num4 += simpleRun2.IdealWidth;
				if (simpleRun2.EOT)
				{
					int num6 = 0;
					SimpleTextLine.CollectTrailingSpaces(runs, settings.Formatter, ref num5, ref num6);
					return new SimpleTextLine(settings, cpFirst, paragraphWidth, runs, ref num5, ref num6, pixelsPerDip);
				}
				simpleRun2 = SimpleRun.Create(settings, num, cpFirst, num3, paragraphWidth, num4, pixelsPerDip);
				if (simpleRun2 == null || (simpleRun2.Underline != null && simpleRun != null && simpleRun.Underline != null && !simpleRun.IsUnderlineCompatible(simpleRun2)))
				{
					return null;
				}
			}
			return null;
		}

		// Token: 0x06001D18 RID: 7448 RVA: 0x000DEF64 File Offset: 0x000DD564
		public SimpleTextLine(FormatSettings settings, int cpFirst, int paragraphWidth, ArrayList runs, ref int trailing, ref int trailingSpaceWidth, double pixelsPerDip) : base(pixelsPerDip)
		{
			int i = 0;
			this._settings = settings;
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			ParaProp pap = settings.Pap;
			TextFormatterImp formatter = settings.Formatter;
			int num4 = 0;
			while (i < runs.Count)
			{
				SimpleRun simpleRun = (SimpleRun)runs[i];
				if (simpleRun.Length > 0)
				{
					if (simpleRun.EOT)
					{
						trailing += simpleRun.Length;
						this._cpLengthEOT += simpleRun.Length;
					}
					else
					{
						num3 = Math.Max(num3, simpleRun.Height);
						num = Math.Max(num, simpleRun.Baseline);
						num2 = Math.Max(num2, simpleRun.Height - simpleRun.Baseline);
					}
					this._cpLength += simpleRun.Length;
					num4 += simpleRun.IdealWidth;
				}
				i++;
			}
			this._baselineOffset = formatter.IdealToReal((double)TextFormatterImp.RealToIdeal(num), base.PixelsPerDip);
			if (num + num2 == num3)
			{
				this._height = formatter.IdealToReal((double)TextFormatterImp.RealToIdeal(num3), base.PixelsPerDip);
			}
			else
			{
				this._height = formatter.IdealToReal((double)(TextFormatterImp.RealToIdeal(num) + TextFormatterImp.RealToIdeal(num2)), base.PixelsPerDip);
			}
			if (this._height <= 0.0)
			{
				this._height = formatter.IdealToReal((double)((int)Math.Round(pap.DefaultTypeface.LineSpacing((double)pap.EmSize, 0.0033333333333333335, base.PixelsPerDip, this._settings.TextFormattingMode))), base.PixelsPerDip);
				this._baselineOffset = formatter.IdealToReal((double)((int)Math.Round(pap.DefaultTypeface.Baseline((double)pap.EmSize, 0.0033333333333333335, base.PixelsPerDip, this._settings.TextFormattingMode))), base.PixelsPerDip);
			}
			this._runs = new SimpleRun[i];
			int j = i - 1;
			int num5 = trailing;
			while (j >= 0)
			{
				SimpleRun simpleRun2 = (SimpleRun)runs[j];
				if (num5 > 0)
				{
					simpleRun2.TrimTrailingUnderline = true;
					num5 -= simpleRun2.Length;
				}
				this._runs[j] = simpleRun2;
				j--;
			}
			this._cpFirst = cpFirst;
			this._trailing = trailing;
			int num6 = num4 - trailingSpaceWidth;
			if (pap.Align != TextAlignment.Left)
			{
				TextAlignment align = pap.Align;
				if (align != TextAlignment.Right)
				{
					if (align == TextAlignment.Center)
					{
						this._idealOffsetUnRounded = (int)Math.Round((double)(paragraphWidth - num6) * 0.5);
						this._offset = formatter.IdealToReal((double)this._idealOffsetUnRounded, base.PixelsPerDip);
					}
				}
				else
				{
					this._idealOffsetUnRounded = paragraphWidth - num6;
					this._offset = formatter.IdealToReal((double)this._idealOffsetUnRounded, base.PixelsPerDip);
				}
			}
			this._width = formatter.IdealToReal((double)num4, base.PixelsPerDip);
			this._widthAtTrailing = formatter.IdealToReal((double)num6, base.PixelsPerDip);
			this._paragraphWidth = formatter.IdealToReal((double)paragraphWidth, base.PixelsPerDip);
			if (paragraphWidth > 0 && this._widthAtTrailing > this._paragraphWidth)
			{
				this._statusFlags |= SimpleTextLine.StatusFlags.HasOverflowed;
			}
		}

		// Token: 0x06001D19 RID: 7449 RVA: 0x00087B63 File Offset: 0x00086163
		public override void Dispose()
		{
		}

		// Token: 0x06001D1A RID: 7450 RVA: 0x000DF2AC File Offset: 0x000DD8AC
		private static void CollectTrailingSpaces(ArrayList runs, TextFormatterImp formatter, ref int trailing, ref int trailingSpaceWidth)
		{
			int num = (runs != null) ? runs.Count : 0;
			bool flag = true;
			while (num > 0 && flag)
			{
				flag = ((SimpleRun)runs[--num]).CollectTrailingSpaces(formatter, ref trailing, ref trailingSpaceWidth);
			}
		}

		// Token: 0x06001D1B RID: 7451 RVA: 0x000DF2EB File Offset: 0x000DD8EB
		private static void AddRun(ArrayList runs, SimpleRun run, ref int nonHiddenLength)
		{
			if (run.Length > 0)
			{
				runs.Add(run);
				if (!run.Ghost)
				{
					nonHiddenLength += run.Length;
				}
			}
		}

		// Token: 0x06001D1C RID: 7452 RVA: 0x000DF314 File Offset: 0x000DD914
		private double DistanceFromCp(int currentIndex)
		{
			Invariant.Assert(currentIndex >= this._cpFirst);
			int num = 0;
			int num2 = currentIndex - this._cpFirst;
			foreach (SimpleRun simpleRun in this._runs)
			{
				num += simpleRun.DistanceFromDcp(num2);
				if (num2 <= simpleRun.Length)
				{
					break;
				}
				num2 -= simpleRun.Length;
			}
			return this._settings.Formatter.IdealToReal((double)(num + this._idealOffsetUnRounded), base.PixelsPerDip);
		}

		// Token: 0x06001D1D RID: 7453 RVA: 0x000DF398 File Offset: 0x000DD998
		public override void Draw(DrawingContext drawingContext, Point origin, InvertAxes inversion)
		{
			if (drawingContext == null)
			{
				throw new ArgumentNullException("drawingContext");
			}
			MatrixTransform matrixTransform = TextFormatterImp.CreateAntiInversionTransform(inversion, this._paragraphWidth, this._height);
			if (matrixTransform == null)
			{
				this.DrawTextLine(drawingContext, origin);
				return;
			}
			drawingContext.PushTransform(matrixTransform);
			try
			{
				this.DrawTextLine(drawingContext, origin);
			}
			finally
			{
				drawingContext.Pop();
			}
		}

		// Token: 0x06001D1E RID: 7454 RVA: 0x000DF3FC File Offset: 0x000DD9FC
		public override TextLine Collapse(params TextCollapsingProperties[] collapsingPropertiesList)
		{
			if (!this.HasOverflowed)
			{
				return this;
			}
			Invariant.Assert(this._settings != null);
			TextMetrics.FullTextLine fullTextLine = new TextMetrics.FullTextLine(this._settings, this._cpFirst, 0, TextFormatterImp.RealToIdeal(this._paragraphWidth), LineFlags.None);
			if (fullTextLine.HasOverflowed)
			{
				TextLine textLine = fullTextLine.Collapse(collapsingPropertiesList);
				if (textLine != fullTextLine)
				{
					fullTextLine.Dispose();
				}
				return textLine;
			}
			return fullTextLine;
		}

		// Token: 0x06001D1F RID: 7455 RVA: 0x000DF45B File Offset: 0x000DDA5B
		private void CheckBoundingBox()
		{
			if ((this._statusFlags & SimpleTextLine.StatusFlags.BoundingBoxComputed) == SimpleTextLine.StatusFlags.None)
			{
				this.DrawTextLine(null, new Point(0.0, 0.0));
			}
		}

		// Token: 0x06001D20 RID: 7456 RVA: 0x000DF488 File Offset: 0x000DDA88
		private void DrawTextLine(DrawingContext drawingContext, Point origin)
		{
			if (this._runs.Length == 0)
			{
				this._boundingBox = Rect.Empty;
				this._statusFlags |= SimpleTextLine.StatusFlags.BoundingBoxComputed;
				return;
			}
			int num = this._idealOffsetUnRounded;
			double num2 = origin.Y + this.Baseline;
			if (drawingContext != null)
			{
				drawingContext.PushGuidelineY1(num2);
			}
			Rect empty = Rect.Empty;
			try
			{
				foreach (SimpleRun simpleRun in this._runs)
				{
					empty.Union(simpleRun.Draw(drawingContext, this._settings.Formatter.IdealToReal((double)num, base.PixelsPerDip) + origin.X, num2, false));
					num += simpleRun.IdealWidth;
				}
			}
			finally
			{
				if (drawingContext != null)
				{
					drawingContext.Pop();
				}
			}
			if (empty.IsEmpty)
			{
				empty = new Rect(this.Start, 0.0, 0.0, 0.0);
			}
			else
			{
				empty.X -= origin.X;
				empty.Y -= origin.Y;
			}
			this._boundingBox = empty;
			this._statusFlags |= SimpleTextLine.StatusFlags.BoundingBoxComputed;
		}

		// Token: 0x06001D21 RID: 7457 RVA: 0x000DF5C8 File Offset: 0x000DDBC8
		public override CharacterHit GetCharacterHitFromDistance(double distance)
		{
			int num = TextFormatterImp.RealToIdeal(distance) - this._idealOffsetUnRounded;
			int num2 = this._cpFirst;
			if (num < 0)
			{
				return new CharacterHit(this._cpFirst, 0);
			}
			CharacterHit characterHit = default(CharacterHit);
			for (int i = 0; i < this._runs.Length; i++)
			{
				SimpleRun simpleRun = this._runs[i];
				if (!simpleRun.EOT)
				{
					num2 += characterHit.TrailingLength;
					characterHit = simpleRun.DcpFromDistance(num);
					num2 += characterHit.FirstCharacterIndex;
				}
				if (num <= simpleRun.IdealWidth)
				{
					break;
				}
				num -= simpleRun.IdealWidth;
			}
			return new CharacterHit(num2, characterHit.TrailingLength);
		}

		// Token: 0x06001D22 RID: 7458 RVA: 0x000DF669 File Offset: 0x000DDC69
		public override double GetDistanceFromCharacterHit(CharacterHit characterHit)
		{
			TextFormatterImp.VerifyCaretCharacterHit(characterHit, this._cpFirst, this._cpLength);
			return this.DistanceFromCp(characterHit.FirstCharacterIndex + ((characterHit.TrailingLength != 0) ? 1 : 0));
		}

		// Token: 0x06001D23 RID: 7459 RVA: 0x000DF698 File Offset: 0x000DDC98
		public override CharacterHit GetNextCaretCharacterHit(CharacterHit characterHit)
		{
			TextFormatterImp.VerifyCaretCharacterHit(characterHit, this._cpFirst, this._cpLength);
			int firstCharacterIndex;
			if (characterHit.TrailingLength == 0 && this.FindNextVisibleCp(characterHit.FirstCharacterIndex, out firstCharacterIndex))
			{
				return new CharacterHit(firstCharacterIndex, 1);
			}
			if (this.FindNextVisibleCp(characterHit.FirstCharacterIndex + 1, out firstCharacterIndex))
			{
				return new CharacterHit(firstCharacterIndex, 1);
			}
			return characterHit;
		}

		// Token: 0x06001D24 RID: 7460 RVA: 0x000DF6F8 File Offset: 0x000DDCF8
		public override CharacterHit GetPreviousCaretCharacterHit(CharacterHit characterHit)
		{
			TextFormatterImp.VerifyCaretCharacterHit(characterHit, this._cpFirst, this._cpLength);
			int num = characterHit.FirstCharacterIndex;
			bool flag = characterHit.TrailingLength != 0;
			if (num >= this._cpFirst + this._cpLength)
			{
				num = this._cpFirst + this._cpLength - 1;
				flag = true;
			}
			int firstCharacterIndex;
			if (flag && this.FindPreviousVisibleCp(num, out firstCharacterIndex))
			{
				return new CharacterHit(firstCharacterIndex, 0);
			}
			if (this.FindPreviousVisibleCp(num - 1, out firstCharacterIndex))
			{
				return new CharacterHit(firstCharacterIndex, 0);
			}
			return characterHit;
		}

		// Token: 0x06001D25 RID: 7461 RVA: 0x000DF778 File Offset: 0x000DDD78
		public override CharacterHit GetBackspaceCaretCharacterHit(CharacterHit characterHit)
		{
			return this.GetPreviousCaretCharacterHit(characterHit);
		}

		// Token: 0x06001D26 RID: 7462 RVA: 0x000DF784 File Offset: 0x000DDD84
		public override IList<TextBounds> GetTextBounds(int firstTextSourceCharacterIndex, int textLength)
		{
			if (textLength == 0)
			{
				throw new ArgumentOutOfRangeException("textLength", SR.Get("ParameterMustBeGreaterThanZero"));
			}
			if (textLength < 0)
			{
				firstTextSourceCharacterIndex += textLength;
				textLength = -textLength;
			}
			if (firstTextSourceCharacterIndex < this._cpFirst)
			{
				textLength += firstTextSourceCharacterIndex - this._cpFirst;
				firstTextSourceCharacterIndex = this._cpFirst;
			}
			if (firstTextSourceCharacterIndex + textLength > this._cpFirst + this._cpLength)
			{
				textLength = this._cpFirst + this._cpLength - firstTextSourceCharacterIndex;
			}
			double distanceFromCharacterHit = this.GetDistanceFromCharacterHit(new CharacterHit(firstTextSourceCharacterIndex, 0));
			double distanceFromCharacterHit2 = this.GetDistanceFromCharacterHit(new CharacterHit(firstTextSourceCharacterIndex + textLength, 0));
			int num = firstTextSourceCharacterIndex - this._cpFirst;
			int num2 = 0;
			IList<TextRunBounds> list = new List<TextRunBounds>(2);
			foreach (SimpleRun simpleRun in this._runs)
			{
				if (!simpleRun.EOT && !simpleRun.Ghost && num2 + simpleRun.Length > num)
				{
					if (num2 >= num + textLength)
					{
						break;
					}
					int num3 = Math.Max(num2, num) + this._cpFirst;
					int num4 = Math.Min(num2 + simpleRun.Length, num + textLength) + this._cpFirst;
					list.Add(new TextRunBounds(new Rect(new Point(this.DistanceFromCp(num3), this._baselineOffset - simpleRun.Baseline), new Point(this.DistanceFromCp(num4), this._baselineOffset - simpleRun.Baseline + simpleRun.Height)), num3, num4, simpleRun.TextRun));
				}
				num2 += simpleRun.Length;
			}
			return new TextBounds[]
			{
				new TextBounds(new Rect(distanceFromCharacterHit, 0.0, distanceFromCharacterHit2 - distanceFromCharacterHit, this._height), FlowDirection.LeftToRight, (list == null || list.Count == 0) ? null : list)
			};
		}

		// Token: 0x06001D27 RID: 7463 RVA: 0x000DF94C File Offset: 0x000DDF4C
		public override IList<TextSpan<TextRun>> GetTextRunSpans()
		{
			TextSpan<TextRun>[] array = new TextSpan<TextRun>[this._runs.Length];
			for (int i = 0; i < this._runs.Length; i++)
			{
				array[i] = new TextSpan<TextRun>(this._runs[i].Length, this._runs[i].TextRun);
			}
			return array;
		}

		// Token: 0x06001D28 RID: 7464 RVA: 0x000DF9A0 File Offset: 0x000DDFA0
		public override IEnumerable<IndexedGlyphRun> GetIndexedGlyphRuns()
		{
			List<IndexedGlyphRun> list = new List<IndexedGlyphRun>(this._runs.Length);
			Point origin = new Point(0.0, 0.0);
			int num = this._cpFirst;
			foreach (SimpleRun simpleRun in this._runs)
			{
				if (simpleRun.Length > 0 && !simpleRun.Ghost)
				{
					IList<double> list2;
					if (this._settings.TextFormattingMode == TextFormattingMode.Ideal)
					{
						list2 = new ThousandthOfEmRealDoubles(simpleRun.EmSize, simpleRun.NominalAdvances.Length);
						for (int j = 0; j < list2.Count; j++)
						{
							list2[j] = this._settings.Formatter.IdealToReal((double)simpleRun.NominalAdvances[j], base.PixelsPerDip);
						}
					}
					else
					{
						list2 = new List<double>(simpleRun.NominalAdvances.Length);
						for (int k = 0; k < simpleRun.NominalAdvances.Length; k++)
						{
							list2.Add(this._settings.Formatter.IdealToReal((double)simpleRun.NominalAdvances[k], base.PixelsPerDip));
						}
					}
					GlyphTypeface glyphTypeface = simpleRun.Typeface.TryGetGlyphTypeface();
					Invariant.Assert(glyphTypeface != null);
					GlyphRun glyphRun = glyphTypeface.ComputeUnshapedGlyphRun(origin, new CharacterBufferRange(simpleRun.CharBufferReference, simpleRun.Length), list2, simpleRun.EmSize, (float)base.PixelsPerDip, simpleRun.TextRun.Properties.FontHintingEmSize, simpleRun.Typeface.NullFont, CultureMapper.GetSpecificCulture(simpleRun.TextRun.Properties.CultureInfo), null, this._settings.TextFormattingMode);
					if (glyphRun != null)
					{
						list.Add(new IndexedGlyphRun(num, simpleRun.Length, glyphRun));
					}
				}
				num += simpleRun.Length;
			}
			return list;
		}

		// Token: 0x06001D29 RID: 7465 RVA: 0x000884F9 File Offset: 0x00086AF9
		public override TextLineBreak GetTextLineBreak()
		{
			return null;
		}

		// Token: 0x06001D2A RID: 7466 RVA: 0x000DFB72 File Offset: 0x000DE172
		public override IList<TextCollapsedRange> GetTextCollapsedRanges()
		{
			Invariant.Assert(!this.HasCollapsed);
			return null;
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06001D2B RID: 7467 RVA: 0x000DFB83 File Offset: 0x000DE183
		public override int Length
		{
			get
			{
				return this._cpLength;
			}
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06001D2C RID: 7468 RVA: 0x000DFB8B File Offset: 0x000DE18B
		public override int TrailingWhitespaceLength
		{
			get
			{
				return this._trailing;
			}
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06001D2D RID: 7469 RVA: 0x000864F4 File Offset: 0x00084AF4
		public override int DependentLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06001D2E RID: 7470 RVA: 0x000DFB93 File Offset: 0x000DE193
		public override int NewlineLength
		{
			get
			{
				return this._cpLengthEOT;
			}
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06001D2F RID: 7471 RVA: 0x000DFB9B File Offset: 0x000DE19B
		public override double Start
		{
			get
			{
				return this._offset;
			}
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06001D30 RID: 7472 RVA: 0x000DFBA3 File Offset: 0x000DE1A3
		public override double Width
		{
			get
			{
				return this._widthAtTrailing;
			}
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06001D31 RID: 7473 RVA: 0x000DFBAB File Offset: 0x000DE1AB
		public override double WidthIncludingTrailingWhitespace
		{
			get
			{
				return this._width;
			}
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06001D32 RID: 7474 RVA: 0x000DFBB3 File Offset: 0x000DE1B3
		public override double Height
		{
			get
			{
				return this._height;
			}
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06001D33 RID: 7475 RVA: 0x000DFBB3 File Offset: 0x000DE1B3
		public override double TextHeight
		{
			get
			{
				return this._height;
			}
		}

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06001D34 RID: 7476 RVA: 0x000DFBBB File Offset: 0x000DE1BB
		public override double Extent
		{
			get
			{
				this.CheckBoundingBox();
				return this._boundingBox.Bottom - this._boundingBox.Top;
			}
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06001D35 RID: 7477 RVA: 0x000DFBDA File Offset: 0x000DE1DA
		public override double Baseline
		{
			get
			{
				return this._baselineOffset;
			}
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06001D36 RID: 7478 RVA: 0x000DFBDA File Offset: 0x000DE1DA
		public override double TextBaseline
		{
			get
			{
				return this._baselineOffset;
			}
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06001D37 RID: 7479 RVA: 0x000DFBE2 File Offset: 0x000DE1E2
		public override double MarkerBaseline
		{
			get
			{
				return this.Baseline;
			}
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06001D38 RID: 7480 RVA: 0x000DFBEA File Offset: 0x000DE1EA
		public override double MarkerHeight
		{
			get
			{
				return this.Height;
			}
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06001D39 RID: 7481 RVA: 0x000DFBF2 File Offset: 0x000DE1F2
		public override double OverhangLeading
		{
			get
			{
				this.CheckBoundingBox();
				return this._boundingBox.Left - this.Start;
			}
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06001D3A RID: 7482 RVA: 0x000DFC0C File Offset: 0x000DE20C
		public override double OverhangTrailing
		{
			get
			{
				this.CheckBoundingBox();
				return this.Start + this.Width - this._boundingBox.Right;
			}
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06001D3B RID: 7483 RVA: 0x000DFC2D File Offset: 0x000DE22D
		public override double OverhangAfter
		{
			get
			{
				this.CheckBoundingBox();
				return this._boundingBox.Bottom - this.Height;
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06001D3C RID: 7484 RVA: 0x000DFC47 File Offset: 0x000DE247
		public override bool HasOverflowed
		{
			get
			{
				return (this._statusFlags & SimpleTextLine.StatusFlags.HasOverflowed) > SimpleTextLine.StatusFlags.None;
			}
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06001D3D RID: 7485 RVA: 0x000864F4 File Offset: 0x00084AF4
		public override bool HasCollapsed
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001D3E RID: 7486 RVA: 0x000DFC54 File Offset: 0x000DE254
		private bool FindNextVisibleCp(int cp, out int cpVisible)
		{
			cpVisible = cp;
			if (cp >= this._cpFirst + this._cpLength)
			{
				return false;
			}
			int i;
			int num;
			this.GetRunIndexAtCp(cp, out i, out num);
			while (i < this._runs.Length)
			{
				if (this._runs[i].IsVisible && !this._runs[i].EOT)
				{
					cpVisible = Math.Max(num, cp);
					return true;
				}
				num += this._runs[i++].Length;
			}
			return false;
		}

		// Token: 0x06001D3F RID: 7487 RVA: 0x000DFCCC File Offset: 0x000DE2CC
		private bool FindPreviousVisibleCp(int cp, out int cpVisible)
		{
			cpVisible = cp;
			if (cp < this._cpFirst)
			{
				return false;
			}
			int i;
			int num;
			this.GetRunIndexAtCp(cp, out i, out num);
			num += this._runs[i].Length - 1;
			while (i >= 0)
			{
				if (this._runs[i].IsVisible && !this._runs[i].EOT)
				{
					cpVisible = Math.Min(num, cp);
					return true;
				}
				if (this._runs[i].EOT)
				{
					cpVisible = num - this._runs[i].Length + 1;
					return true;
				}
				num -= this._runs[i--].Length;
			}
			return false;
		}

		// Token: 0x06001D40 RID: 7488 RVA: 0x000DFD6C File Offset: 0x000DE36C
		private void GetRunIndexAtCp(int cp, out int runIndex, out int cpRunStart)
		{
			Invariant.Assert(cp >= this._cpFirst && cp < this._cpFirst + this._cpLength);
			cpRunStart = this._cpFirst;
			runIndex = 0;
			while (runIndex < this._runs.Length && cpRunStart + this._runs[runIndex].Length <= cp)
			{
				int num = cpRunStart;
				SimpleRun[] runs = this._runs;
				int num2 = runIndex;
				runIndex = num2 + 1;
				cpRunStart = num + runs[num2].Length;
			}
		}

		// Token: 0x040013A2 RID: 5026
		private SimpleRun[] _runs;

		// Token: 0x040013A3 RID: 5027
		private int _cpFirst;

		// Token: 0x040013A4 RID: 5028
		private int _cpLength;

		// Token: 0x040013A5 RID: 5029
		private int _cpLengthEOT;

		// Token: 0x040013A6 RID: 5030
		private double _widthAtTrailing;

		// Token: 0x040013A7 RID: 5031
		private double _width;

		// Token: 0x040013A8 RID: 5032
		private double _paragraphWidth;

		// Token: 0x040013A9 RID: 5033
		private double _height;

		// Token: 0x040013AA RID: 5034
		private double _offset;

		// Token: 0x040013AB RID: 5035
		private int _idealOffsetUnRounded;

		// Token: 0x040013AC RID: 5036
		private double _baselineOffset;

		// Token: 0x040013AD RID: 5037
		private int _trailing;

		// Token: 0x040013AE RID: 5038
		private Rect _boundingBox;

		// Token: 0x040013AF RID: 5039
		private SimpleTextLine.StatusFlags _statusFlags;

		// Token: 0x040013B0 RID: 5040
		private FormatSettings _settings;

		// Token: 0x0200029F RID: 671
		[Flags]
		private enum StatusFlags
		{
			// Token: 0x040013B2 RID: 5042
			None = 0,
			// Token: 0x040013B3 RID: 5043
			BoundingBoxComputed = 1,
			// Token: 0x040013B4 RID: 5044
			HasOverflowed = 2
		}
	}
}
