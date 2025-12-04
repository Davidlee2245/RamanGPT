using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;
using MS.Internal.PresentationCore;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000201 RID: 513
	internal struct TextMetrics : ITextMetrics
	{
		// Token: 0x0600186A RID: 6250 RVA: 0x000CD3C8 File Offset: 0x000CB9C8
		internal unsafe void Compute(FullTextState fullText, int firstCharIndex, int paragraphWidth, FormattedTextSymbols collapsingSymbol, ref LsLineWidths lineWidths, LsLInfo* plsLineInfo)
		{
			this._formatter = fullText.Formatter;
			TextStore textStore = fullText.TextStore;
			this._pixelsPerDip = textStore.Settings.TextSource.PixelsPerDip;
			this._textStart = lineWidths.upStartMainText;
			this._textWidthAtTrailing = lineWidths.upStartTrailing;
			this._textWidth = lineWidths.upLimLine;
			if (collapsingSymbol != null)
			{
				this.AppendCollapsingSymbolWidth(TextFormatterImp.RealToIdeal(collapsingSymbol.Width));
			}
			this._textWidth -= this._textStart;
			this._textWidthAtTrailing -= this._textStart;
			this._cchNewline = textStore.CchEol;
			this._lscpLim = plsLineInfo->cpLimToContinue;
			this._lastRun = fullText.CountText(this._lscpLim, firstCharIndex, out this._cchLength);
			if (plsLineInfo->endr != LsEndRes.endrEndPara && plsLineInfo->endr != LsEndRes.endrSoftCR)
			{
				this._cchNewline = 0;
				if (plsLineInfo->dcpDepend >= 0)
				{
					int lscpLim = Math.Max(plsLineInfo->cpLimToContinue + plsLineInfo->dcpDepend, fullText.LscpHyphenationLookAhead);
					fullText.CountText(lscpLim, firstCharIndex, out this._cchDepend);
					this._cchDepend -= this._cchLength;
				}
			}
			ParaProp pap = textStore.Pap;
			if (this._height <= 0)
			{
				if (pap.LineHeight > 0)
				{
					this._height = pap.LineHeight;
					this._baselineOffset = (int)Math.Round((double)this._height * pap.DefaultTypeface.Baseline((double)pap.EmSize, 0.0033333333333333335, this._pixelsPerDip, fullText.TextFormattingMode) / pap.DefaultTypeface.LineSpacing((double)pap.EmSize, 0.0033333333333333335, this._pixelsPerDip, fullText.TextFormattingMode));
				}
				if (plsLineInfo->dvrMultiLineHeight == 2147483647)
				{
					this._textAscent = (int)Math.Round(pap.DefaultTypeface.Baseline((double)pap.EmSize, 0.0033333333333333335, this._pixelsPerDip, fullText.TextFormattingMode));
					this._textHeight = (int)Math.Round(pap.DefaultTypeface.LineSpacing((double)pap.EmSize, 0.0033333333333333335, this._pixelsPerDip, fullText.TextFormattingMode));
				}
				else
				{
					this._textAscent = plsLineInfo->dvrAscent;
					this._textHeight = this._textAscent + plsLineInfo->dvrDescent;
					if (fullText.VerticalAdjust)
					{
						textStore.AdjustRunsVerticalOffset(plsLineInfo->cpLimToContinue - firstCharIndex, this._height, this._baselineOffset, out this._textHeight, out this._textAscent);
					}
				}
				if (this._height <= 0)
				{
					this._height = this._textHeight;
					this._baselineOffset = this._textAscent;
				}
			}
			TextAlignment align = pap.Align;
			if (align == TextAlignment.Right)
			{
				this._paragraphToText = paragraphWidth - this._textWidthAtTrailing;
				return;
			}
			if (align != TextAlignment.Center)
			{
				this._paragraphToText = pap.ParagraphIndent + this._textStart;
				return;
			}
			this._paragraphToText = (int)Math.Round((double)(paragraphWidth + this._textStart - this._textWidthAtTrailing) * 0.5);
		}

		// Token: 0x0600186B RID: 6251 RVA: 0x000CD6C4 File Offset: 0x000CBCC4
		internal TextLineBreak GetTextLineBreak(IntPtr ploline)
		{
			IntPtr zero = IntPtr.Zero;
			if (ploline != IntPtr.Zero)
			{
				LsErr lsErr = UnsafeNativeMethods.LoAcquireBreakRecord(ploline, out zero);
				if (lsErr != LsErr.None)
				{
					TextFormatterContext.ThrowExceptionFromLsError(SR.Get("AcquireBreakRecordFailure", new object[]
					{
						lsErr
					}), lsErr);
				}
			}
			if (this._lastRun != null && this._lastRun.TextModifierScope != null && !(this._lastRun.TextRun is TextEndOfParagraph))
			{
				return new TextLineBreak(this._lastRun.TextModifierScope, new SecurityCriticalDataForSet<IntPtr>(zero));
			}
			if (!(zero != IntPtr.Zero))
			{
				return null;
			}
			return new TextLineBreak(null, new SecurityCriticalDataForSet<IntPtr>(zero));
		}

		// Token: 0x0600186C RID: 6252 RVA: 0x000CD768 File Offset: 0x000CBD68
		private void AppendCollapsingSymbolWidth(int symbolIdealWidth)
		{
			this._textWidth += symbolIdealWidth;
			this._textWidthAtTrailing += symbolIdealWidth;
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x0600186D RID: 6253 RVA: 0x000CD786 File Offset: 0x000CBD86
		public int Length
		{
			get
			{
				return this._cchLength;
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x0600186E RID: 6254 RVA: 0x000CD78E File Offset: 0x000CBD8E
		public int DependentLength
		{
			get
			{
				return this._cchDepend;
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x0600186F RID: 6255 RVA: 0x000CD796 File Offset: 0x000CBD96
		public int NewlineLength
		{
			get
			{
				return this._cchNewline;
			}
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06001870 RID: 6256 RVA: 0x000CD79E File Offset: 0x000CBD9E
		public double Start
		{
			get
			{
				return this._formatter.IdealToReal((double)(this._paragraphToText - this._textStart), this._pixelsPerDip);
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06001871 RID: 6257 RVA: 0x000CD7BF File Offset: 0x000CBDBF
		public double Width
		{
			get
			{
				return this._formatter.IdealToReal((double)(this._textWidthAtTrailing + this._textStart), this._pixelsPerDip);
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06001872 RID: 6258 RVA: 0x000CD7E0 File Offset: 0x000CBDE0
		public double WidthIncludingTrailingWhitespace
		{
			get
			{
				return this._formatter.IdealToReal((double)(this._textWidth + this._textStart), this._pixelsPerDip);
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06001873 RID: 6259 RVA: 0x000CD801 File Offset: 0x000CBE01
		public double Height
		{
			get
			{
				return this._formatter.IdealToReal((double)this._height, this._pixelsPerDip);
			}
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06001874 RID: 6260 RVA: 0x000CD81B File Offset: 0x000CBE1B
		public double TextHeight
		{
			get
			{
				return this._formatter.IdealToReal((double)this._textHeight, this._pixelsPerDip);
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06001875 RID: 6261 RVA: 0x000CD835 File Offset: 0x000CBE35
		public double Baseline
		{
			get
			{
				return this._formatter.IdealToReal((double)this._baselineOffset, this._pixelsPerDip);
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06001876 RID: 6262 RVA: 0x000CD84F File Offset: 0x000CBE4F
		public double TextBaseline
		{
			get
			{
				return this._formatter.IdealToReal((double)this._textAscent, this._pixelsPerDip);
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06001877 RID: 6263 RVA: 0x000CD869 File Offset: 0x000CBE69
		public double MarkerBaseline
		{
			get
			{
				return this.Baseline;
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06001878 RID: 6264 RVA: 0x000CD871 File Offset: 0x000CBE71
		public double MarkerHeight
		{
			get
			{
				return this.Height;
			}
		}

		// Token: 0x04000F57 RID: 3927
		private TextFormatterImp _formatter;

		// Token: 0x04000F58 RID: 3928
		private int _lscpLim;

		// Token: 0x04000F59 RID: 3929
		private int _cchLength;

		// Token: 0x04000F5A RID: 3930
		private int _cchDepend;

		// Token: 0x04000F5B RID: 3931
		private int _cchNewline;

		// Token: 0x04000F5C RID: 3932
		private int _height;

		// Token: 0x04000F5D RID: 3933
		private int _textHeight;

		// Token: 0x04000F5E RID: 3934
		private int _baselineOffset;

		// Token: 0x04000F5F RID: 3935
		private int _textAscent;

		// Token: 0x04000F60 RID: 3936
		private int _textStart;

		// Token: 0x04000F61 RID: 3937
		private int _textWidth;

		// Token: 0x04000F62 RID: 3938
		private int _textWidthAtTrailing;

		// Token: 0x04000F63 RID: 3939
		private int _paragraphToText;

		// Token: 0x04000F64 RID: 3940
		private LSRun _lastRun;

		// Token: 0x04000F65 RID: 3941
		private double _pixelsPerDip;

		// Token: 0x02000202 RID: 514
		internal class FullTextLine : TextLine
		{
			// Token: 0x06001879 RID: 6265 RVA: 0x000CD87C File Offset: 0x000CBE7C
			internal FullTextLine(FormatSettings settings, int cpFirst, int lineLength, int paragraphWidth, LineFlags lineFlags) : this(settings.TextFormattingMode, settings.Pap.Justify, settings.TextSource.PixelsPerDip)
			{
				if ((lineFlags & LineFlags.KeepState) != LineFlags.None || settings.Pap.AlwaysCollapsible)
				{
					this._statusFlags |= TextMetrics.FullTextLine.StatusFlags.KeepState;
				}
				int finiteFormatWidth = settings.GetFiniteFormatWidth(paragraphWidth);
				FullTextState fullTextState = FullTextState.Create(settings, cpFirst, finiteFormatWidth);
				this.FormatLine(fullTextState, cpFirst, lineLength, fullTextState.FormatWidth, finiteFormatWidth, paragraphWidth, lineFlags, null);
			}

			// Token: 0x0600187A RID: 6266 RVA: 0x000CD8F8 File Offset: 0x000CBEF8
			~FullTextLine()
			{
				this.DisposeInternal(true);
			}

			// Token: 0x0600187B RID: 6267 RVA: 0x000CD928 File Offset: 0x000CBF28
			public override void Dispose()
			{
				this.DisposeInternal(false);
				GC.SuppressFinalize(this);
			}

			// Token: 0x0600187C RID: 6268 RVA: 0x000CD938 File Offset: 0x000CBF38
			private void DisposeInternal(bool finalizing)
			{
				if (this._ploline.Value != IntPtr.Zero)
				{
					UnsafeNativeMethods.LoDisposeLine(this._ploline.Value, finalizing);
					this._ploline.Value = IntPtr.Zero;
					GC.KeepAlive(this);
				}
			}

			// Token: 0x0600187D RID: 6269 RVA: 0x000CD984 File Offset: 0x000CBF84
			private FullTextLine(TextFormattingMode textFormattingMode, bool justify, double pixelsPerDip) : base(pixelsPerDip)
			{
				this._textFormattingMode = textFormattingMode;
				if (justify)
				{
					this._statusFlags |= TextMetrics.FullTextLine.StatusFlags.IsJustified;
				}
				this._metrics = default(TextMetrics);
				this._metrics._pixelsPerDip = pixelsPerDip;
				this._ploline = new SecurityCriticalDataForSet<IntPtr>(IntPtr.Zero);
			}

			// Token: 0x0600187E RID: 6270 RVA: 0x000CD9DC File Offset: 0x000CBFDC
			private unsafe void FormatLine(FullTextState fullText, int cpFirst, int lineLength, int formatWidth, int finiteFormatWidth, int paragraphWidth, LineFlags lineFlags, FormattedTextSymbols collapsingSymbol)
			{
				this._metrics._formatter = fullText.Formatter;
				TextStore textStore = fullText.TextStore;
				TextStore textMarkerStore = fullText.TextMarkerStore;
				FormatSettings settings = textStore.Settings;
				ParaProp pap = settings.Pap;
				this._paragraphTextDecorations = pap.TextDecorations;
				if (this._paragraphTextDecorations != null)
				{
					if (this._paragraphTextDecorations.Count != 0)
					{
						this._defaultTextDecorationsBrush = pap.DefaultTextDecorationsBrush;
					}
					else
					{
						this._paragraphTextDecorations = null;
					}
				}
				TextFormatterContext textFormatterContext = this._metrics._formatter.AcquireContext(fullText, IntPtr.Zero);
				LsLInfo lsLInfo = default(LsLInfo);
				LsLineWidths lsLineWidths = default(LsLineWidths);
				fullText.SetTabs(textFormatterContext);
				int lineLength2 = 0;
				if (lineLength > 0)
				{
					lineLength2 = this.PrefetchLSRuns(textStore, cpFirst, lineLength);
				}
				IntPtr value;
				LsErr lsErr = textFormatterContext.CreateLine(cpFirst, lineLength2, formatWidth, lineFlags, IntPtr.Zero, out value, out lsLInfo, out this._depthQueryMax, out lsLineWidths);
				if (lsErr == LsErr.TooLongParagraph)
				{
					int num = fullText.CpMeasured;
					int num2 = 1;
					for (;;)
					{
						if (num < 1)
						{
							num = 1;
						}
						textStore.InsertFakeLineBreak(num);
						lsErr = textFormatterContext.CreateLine(cpFirst, lineLength2, formatWidth, lineFlags, IntPtr.Zero, out value, out lsLInfo, out this._depthQueryMax, out lsLineWidths);
						if (lsErr != LsErr.TooLongParagraph || num == 1)
						{
							break;
						}
						num = fullText.CpMeasured - num2;
						num2 *= 2;
					}
				}
				this._ploline.Value = value;
				Exception callbackException = textFormatterContext.CallbackException;
				textFormatterContext.Release();
				if (lsErr != LsErr.None)
				{
					GC.SuppressFinalize(this);
					if (callbackException != null)
					{
						throw TextMetrics.FullTextLine.WrapException(callbackException);
					}
					TextFormatterContext.ThrowExceptionFromLsError(SR.Get("CreateLineFailure", new object[]
					{
						lsErr
					}), lsErr);
				}
				GC.KeepAlive(textFormatterContext);
				this._metrics.Compute(fullText, cpFirst, paragraphWidth, collapsingSymbol, ref lsLineWidths, &lsLInfo);
				this._textMinWidthAtTrailing = lsLineWidths.upMinStartTrailing - this._metrics._textStart;
				if (collapsingSymbol != null)
				{
					this._collapsingSymbol = collapsingSymbol;
					this._textMinWidthAtTrailing += TextFormatterImp.RealToIdeal(collapsingSymbol.Width);
				}
				else if (this._metrics._textStart + this._metrics._textWidthAtTrailing > finiteFormatWidth)
				{
					bool flag = true;
					if (this._textFormattingMode == TextFormattingMode.Display)
					{
						double width = this.Width;
						double y = this._metrics._formatter.IdealToReal((double)finiteFormatWidth, base.PixelsPerDip);
						flag = (TextFormatterImp.CompareReal(width, y, base.PixelsPerDip, this._textFormattingMode) > 0);
					}
					if (flag)
					{
						this._statusFlags |= TextMetrics.FullTextLine.StatusFlags.HasOverflowed;
						this._fullText = fullText;
					}
				}
				if (fullText != null && (fullText.KeepState || (this._statusFlags & TextMetrics.FullTextLine.StatusFlags.KeepState) != TextMetrics.FullTextLine.StatusFlags.None))
				{
					this._fullText = fullText;
				}
				this._ploc = textFormatterContext.Ploc;
				this._cpFirst = cpFirst;
				this._paragraphWidth = paragraphWidth;
				if (pap.RightToLeft)
				{
					this._statusFlags |= TextMetrics.FullTextLine.StatusFlags.RightToLeft;
				}
				if (lsLInfo.fForcedBreak != 0)
				{
					this._statusFlags |= TextMetrics.FullTextLine.StatusFlags.IsTruncated;
				}
				this._plsrunVector = textStore.PlsrunVector;
				this._lsrunsMainText = textStore.LsrunList;
				if (textMarkerStore != null)
				{
					this._lsrunsMarkerText = textMarkerStore.LsrunList;
				}
				this._textSource = settings.TextSource;
			}

			// Token: 0x0600187F RID: 6271 RVA: 0x000CDCD4 File Offset: 0x000CC2D4
			private static Exception WrapException(Exception caughtException)
			{
				Type type = caughtException.GetType();
				if (type.IsPublic)
				{
					ConstructorInfo constructor = type.GetConstructor(new Type[]
					{
						typeof(Exception)
					});
					if (constructor != null)
					{
						return (Exception)constructor.Invoke(new object[]
						{
							caughtException
						});
					}
					constructor = type.GetConstructor(new Type[]
					{
						typeof(string),
						typeof(Exception)
					});
					if (constructor != null)
					{
						return (Exception)constructor.Invoke(new object[]
						{
							caughtException.Message,
							caughtException
						});
					}
				}
				return caughtException;
			}

			// Token: 0x06001880 RID: 6272 RVA: 0x000CDD7C File Offset: 0x000CC37C
			private void AppendCollapsingSymbol(FormattedTextSymbols symbol)
			{
				this._collapsingSymbol = symbol;
				int num = TextFormatterImp.RealToIdeal(symbol.Width);
				this._metrics.AppendCollapsingSymbolWidth(num);
				this._textMinWidthAtTrailing += num;
			}

			// Token: 0x06001881 RID: 6273 RVA: 0x000CDDB8 File Offset: 0x000CC3B8
			private int PrefetchLSRuns(TextStore store, int cpFirst, int lineLength)
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				LSRun lsrun;
				do
				{
					Plsrun plsrun;
					int num5;
					int num6;
					lsrun = store.FetchLSRun(cpFirst + num2, this._textFormattingMode, false, out plsrun, out num5, out num6);
					if (lineLength == num && lsrun.Type == Plsrun.Reverse)
					{
						break;
					}
					num3 = num6;
					num4 = lsrun.Length;
					num2 += num3;
					num += num4;
				}
				while (!TextStore.IsNewline(lsrun.Type) && lineLength >= num);
				if (num == lineLength || num3 == num4)
				{
					return num2 - num + lineLength;
				}
				Invariant.Assert(num - lineLength == num4);
				return num2 - num3;
			}

			// Token: 0x06001882 RID: 6274 RVA: 0x000CDE38 File Offset: 0x000CC438
			public override void Draw(DrawingContext drawingContext, Point origin, InvertAxes inversion)
			{
				if (drawingContext == null)
				{
					throw new ArgumentNullException("drawingContext");
				}
				if ((this._statusFlags & TextMetrics.FullTextLine.StatusFlags.IsDisposed) != TextMetrics.FullTextLine.StatusFlags.None)
				{
					throw new ObjectDisposedException(SR.Get("TextLineHasBeenDisposed"));
				}
				MatrixTransform matrixTransform = TextFormatterImp.CreateAntiInversionTransform(inversion, this._metrics._formatter.IdealToReal((double)this._paragraphWidth, base.PixelsPerDip), this._metrics._formatter.IdealToReal((double)this._metrics._height, base.PixelsPerDip));
				if (matrixTransform == null)
				{
					this.DrawTextLine(drawingContext, origin, null);
					return;
				}
				drawingContext.PushTransform(matrixTransform);
				try
				{
					this.DrawTextLine(drawingContext, origin, matrixTransform);
				}
				finally
				{
					drawingContext.Pop();
				}
			}

			// Token: 0x06001883 RID: 6275 RVA: 0x000CDEEC File Offset: 0x000CC4EC
			private void DrawTextLine(DrawingContext drawingContext, Point origin, MatrixTransform antiInversion)
			{
				Rect boundingBox = Rect.Empty;
				if (this._ploline.Value != IntPtr.Zero)
				{
					LsErr lsErr = LsErr.None;
					LSRECT lsrect = new LSRECT(0, 0, this._metrics._textWidthAtTrailing, this._metrics._height);
					TextFormatterContext textFormatterContext;
					using (DrawingState drawingState = new DrawingState(drawingContext, origin, antiInversion, this))
					{
						textFormatterContext = this._metrics._formatter.AcquireContext(drawingState, this._ploc.Value);
						textFormatterContext.EmptyBoundingBox();
						LSPOINT lspoint = new LSPOINT(0, this._metrics._baselineOffset);
						lsErr = UnsafeNativeMethods.LoDisplayLine(this._ploline.Value, ref lspoint, 1U, ref lsrect);
					}
					boundingBox = textFormatterContext.BoundingBox;
					Exception callbackException = textFormatterContext.CallbackException;
					textFormatterContext.Release();
					if (lsErr != LsErr.None)
					{
						if (callbackException != null)
						{
							throw callbackException;
						}
						TextFormatterContext.ThrowExceptionFromLsError(SR.Get("CreateLineFailure", new object[]
						{
							lsErr
						}), lsErr);
					}
					GC.KeepAlive(textFormatterContext);
				}
				if (this._collapsingSymbol != null)
				{
					Point vectorToLineOrigin = default(Point);
					if (antiInversion != null)
					{
						vectorToLineOrigin = origin;
						origin.X = (origin.Y = 0.0);
					}
					boundingBox.Union(this.DrawCollapsingSymbol(drawingContext, origin, vectorToLineOrigin));
				}
				this.BuildOverhang(origin, boundingBox);
				this._statusFlags |= TextMetrics.FullTextLine.StatusFlags.BoundingBoxComputed;
			}

			// Token: 0x06001884 RID: 6276 RVA: 0x000CE050 File Offset: 0x000CC650
			private Rect DrawCollapsingSymbol(DrawingContext drawingContext, Point lineOrigin, Point vectorToLineOrigin)
			{
				int num = TextFormatterImp.RealToIdeal(this._collapsingSymbol.Width);
				Point currentOrigin = LSRun.UVToXY(lineOrigin, vectorToLineOrigin, this.LSLineUToParagraphU(this._metrics._textStart + this._metrics._textWidthAtTrailing - num), this._metrics._baselineOffset, this);
				return this._collapsingSymbol.Draw(drawingContext, currentOrigin);
			}

			// Token: 0x06001885 RID: 6277 RVA: 0x000CE0AE File Offset: 0x000CC6AE
			private void CheckBoundingBox()
			{
				if ((this._statusFlags & TextMetrics.FullTextLine.StatusFlags.BoundingBoxComputed) == TextMetrics.FullTextLine.StatusFlags.None)
				{
					this.DrawTextLine(null, new Point(0.0, 0.0), null);
				}
			}

			// Token: 0x06001886 RID: 6278 RVA: 0x000CE0DC File Offset: 0x000CC6DC
			public override TextLine Collapse(params TextCollapsingProperties[] collapsingPropertiesList)
			{
				if ((this._statusFlags & TextMetrics.FullTextLine.StatusFlags.IsDisposed) != TextMetrics.FullTextLine.StatusFlags.None)
				{
					throw new ObjectDisposedException(SR.Get("TextLineHasBeenDisposed"));
				}
				if (!this.HasOverflowed && (this._statusFlags & TextMetrics.FullTextLine.StatusFlags.KeepState) == TextMetrics.FullTextLine.StatusFlags.None)
				{
					return this;
				}
				if (collapsingPropertiesList == null || collapsingPropertiesList.Length == 0)
				{
					throw new ArgumentNullException("collapsingPropertiesList");
				}
				TextCollapsingProperties textCollapsingProperties = collapsingPropertiesList[0];
				double num = textCollapsingProperties.Width;
				if (TextFormatterImp.CompareReal(num, this.Width, base.PixelsPerDip, this._textFormattingMode) > 0)
				{
					return this;
				}
				FormattedTextSymbols formattedTextSymbols = null;
				if (textCollapsingProperties.Symbol != null)
				{
					formattedTextSymbols = new FormattedTextSymbols(this._metrics._formatter.GlyphingCache, textCollapsingProperties.Symbol, this.RightToLeft, TextFormatterImp.ToIdeal, (float)base.PixelsPerDip, this._textFormattingMode, false);
					num -= formattedTextSymbols.Width;
				}
				TextMetrics.FullTextLine fullTextLine = new TextMetrics.FullTextLine(this._textFormattingMode, this.IsJustified, base.PixelsPerDip);
				fullTextLine._metrics._formatter = this._metrics._formatter;
				fullTextLine._metrics._height = this._metrics._height;
				fullTextLine._metrics._baselineOffset = this._metrics._baselineOffset;
				if (num > 0.0)
				{
					int finiteFormatWidth = this._fullText.TextStore.Settings.GetFiniteFormatWidth(TextFormatterImp.RealToIdeal(num));
					bool forceWrap = this._fullText.ForceWrap;
					this._fullText.ForceWrap = true;
					if ((this._statusFlags & TextMetrics.FullTextLine.StatusFlags.KeepState) != TextMetrics.FullTextLine.StatusFlags.None)
					{
						fullTextLine._statusFlags |= TextMetrics.FullTextLine.StatusFlags.KeepState;
					}
					fullTextLine.FormatLine(this._fullText, this._cpFirst, 0, finiteFormatWidth, finiteFormatWidth, this._paragraphWidth, (textCollapsingProperties.Style == TextCollapsingStyle.TrailingCharacter) ? LineFlags.BreakAlways : LineFlags.None, formattedTextSymbols);
					this._fullText.ForceWrap = forceWrap;
					fullTextLine._metrics._cchDepend = 0;
				}
				else if (formattedTextSymbols != null)
				{
					fullTextLine.AppendCollapsingSymbol(formattedTextSymbols);
				}
				if (fullTextLine._metrics._cchLength < this.Length)
				{
					fullTextLine._collapsedRange = new TextCollapsedRange(this._cpFirst + fullTextLine._metrics._cchLength, this.Length - fullTextLine._metrics._cchLength, this.Width - fullTextLine.Width);
					fullTextLine._metrics._cchLength = this.Length;
				}
				fullTextLine._statusFlags |= TextMetrics.FullTextLine.StatusFlags.HasCollapsed;
				fullTextLine._statusFlags &= ~TextMetrics.FullTextLine.StatusFlags.HasOverflowed;
				return fullTextLine;
			}

			// Token: 0x06001887 RID: 6279 RVA: 0x000CE321 File Offset: 0x000CC921
			public override IList<TextCollapsedRange> GetTextCollapsedRanges()
			{
				if ((this._statusFlags & TextMetrics.FullTextLine.StatusFlags.IsDisposed) != TextMetrics.FullTextLine.StatusFlags.None)
				{
					throw new ObjectDisposedException(SR.Get("TextLineHasBeenDisposed"));
				}
				if (this._collapsedRange == null)
				{
					return null;
				}
				return new TextCollapsedRange[]
				{
					this._collapsedRange
				};
			}

			// Token: 0x06001888 RID: 6280 RVA: 0x000CE356 File Offset: 0x000CC956
			public override CharacterHit GetCharacterHitFromDistance(double distance)
			{
				if ((this._statusFlags & TextMetrics.FullTextLine.StatusFlags.IsDisposed) != TextMetrics.FullTextLine.StatusFlags.None)
				{
					throw new ObjectDisposedException(SR.Get("TextLineHasBeenDisposed"));
				}
				return this.CharacterHitFromDistance(this.ParagraphUToLSLineU(TextFormatterImp.RealToIdeal(distance)));
			}

			// Token: 0x06001889 RID: 6281 RVA: 0x000CE384 File Offset: 0x000CC984
			private CharacterHit CharacterHitFromDistance(int hitTestDistance)
			{
				CharacterHit result = new CharacterHit(this._cpFirst, 0);
				if (this._ploline.Value == IntPtr.Zero)
				{
					return result;
				}
				if (this.HasCollapsed && this._collapsedRange != null && this._collapsingSymbol != null)
				{
					int num = this._metrics._textStart + this._metrics._textWidthAtTrailing;
					int num2 = TextFormatterImp.RealToIdeal(this._collapsingSymbol.Width);
					if (hitTestDistance >= num - num2)
					{
						if (num - hitTestDistance < num2 / 2)
						{
							return new CharacterHit(this._collapsedRange.TextSourceCharacterIndex, this._collapsedRange.Length);
						}
						return new CharacterHit(this._collapsedRange.TextSourceCharacterIndex, 0);
					}
				}
				LsQSubInfo[] array = new LsQSubInfo[this._depthQueryMax];
				int num3;
				LsTextCell lsTextCell;
				this.QueryLinePointPcp(new Point((double)hitTestDistance, 0.0), array, out num3, out lsTextCell);
				if (num3 > 0 && lsTextCell.dupCell > 0)
				{
					LSRun run = this.GetRun((Plsrun)((int)array[num3 - 1].plsrun));
					int num4 = lsTextCell.lscpEndCell + 1 - lsTextCell.lscpStartCell;
					int trailingLength = run.IsHitTestable ? 1 : run.Length;
					if (run.IsHitTestable && (run.HasExtendedCharacter || run.NeedsCaretInfo))
					{
						trailingLength = num4;
						num4 = 1;
					}
					int num5 = (array[num3 - 1].lstflowSubLine == array[0].lstflowSubLine) ? 1 : -1;
					hitTestDistance = (hitTestDistance - lsTextCell.pointUvStartCell.x) * num5;
					Invariant.Assert(num4 > 0);
					int num6 = lsTextCell.dupCell / num4;
					int num7 = lsTextCell.dupCell % num4;
					int i = 0;
					while (i < num4)
					{
						int num8 = num6;
						if (num7 > 0)
						{
							num8++;
							num7--;
						}
						if (hitTestDistance <= num8)
						{
							if (hitTestDistance > num8 / 2)
							{
								return new CharacterHit(this.GetExternalCp(lsTextCell.lscpStartCell) + i, trailingLength);
							}
							return new CharacterHit(this.GetExternalCp(lsTextCell.lscpStartCell) + i, 0);
						}
						else
						{
							hitTestDistance -= num8;
							i++;
						}
					}
					return new CharacterHit(this.GetExternalCp(lsTextCell.lscpStartCell) + num4 - 1, trailingLength);
				}
				return result;
			}

			// Token: 0x0600188A RID: 6282 RVA: 0x000CE5AC File Offset: 0x000CCBAC
			public override double GetDistanceFromCharacterHit(CharacterHit characterHit)
			{
				if ((this._statusFlags & TextMetrics.FullTextLine.StatusFlags.IsDisposed) != TextMetrics.FullTextLine.StatusFlags.None)
				{
					throw new ObjectDisposedException(SR.Get("TextLineHasBeenDisposed"));
				}
				TextFormatterImp.VerifyCaretCharacterHit(characterHit, this._cpFirst, this._metrics._cchLength);
				return this._metrics._formatter.IdealToReal((double)this.LSLineUToParagraphU(this.DistanceFromCharacterHit(characterHit)), base.PixelsPerDip);
			}

			// Token: 0x0600188B RID: 6283 RVA: 0x000CE610 File Offset: 0x000CCC10
			private int DistanceFromCharacterHit(CharacterHit characterHit)
			{
				int result = 0;
				if (this._ploline.Value == IntPtr.Zero)
				{
					return result;
				}
				if (characterHit.FirstCharacterIndex >= this._cpFirst + this._metrics._cchLength)
				{
					return this._metrics._textStart + this._metrics._textWidthAtTrailing;
				}
				if (this.HasCollapsed && this._collapsedRange != null && characterHit.FirstCharacterIndex >= this._collapsedRange.TextSourceCharacterIndex)
				{
					int num = this._metrics._textStart + this._metrics._textWidthAtTrailing;
					if (characterHit.FirstCharacterIndex >= this._collapsedRange.TextSourceCharacterIndex + this._collapsedRange.Length || characterHit.TrailingLength != 0 || this._collapsingSymbol == null)
					{
						return num;
					}
					return num - TextFormatterImp.RealToIdeal(this._collapsingSymbol.Width);
				}
				else
				{
					LsQSubInfo[] array = new LsQSubInfo[this._depthQueryMax];
					int internalCp = this.GetInternalCp(characterHit.FirstCharacterIndex);
					int num2;
					LsTextCell lsTextCell;
					this.QueryLineCpPpoint(internalCp, array, out num2, out lsTextCell);
					if (num2 > 0)
					{
						return lsTextCell.pointUvStartCell.x + this.GetDistanceInsideTextCell(internalCp, characterHit.TrailingLength != 0, array, num2, ref lsTextCell);
					}
					return result;
				}
			}

			// Token: 0x0600188C RID: 6284 RVA: 0x000CE740 File Offset: 0x000CCD40
			private int GetDistanceInsideTextCell(int lscpCurrent, bool isTrailing, LsQSubInfo[] sublineInfo, int actualSublineCount, ref LsTextCell lsTextCell)
			{
				int num = 0;
				int num2 = (sublineInfo[actualSublineCount - 1].lstflowSubLine == sublineInfo[0].lstflowSubLine) ? 1 : -1;
				int num3 = lsTextCell.lscpEndCell + 1 - lsTextCell.lscpStartCell;
				int num4 = lscpCurrent - lsTextCell.lscpStartCell;
				LSRun run = this.GetRun((Plsrun)((int)sublineInfo[actualSublineCount - 1].plsrun));
				if (run.IsHitTestable && (run.HasExtendedCharacter || run.NeedsCaretInfo))
				{
					num3 = 1;
				}
				Invariant.Assert(num3 > 0);
				int num5 = lsTextCell.dupCell / num3;
				int num6 = lsTextCell.dupCell % num3;
				int i = 1;
				while (i <= num3)
				{
					int num7 = num5;
					if (num6 > 0)
					{
						num7++;
						num6--;
					}
					if (num4 < i)
					{
						if (isTrailing)
						{
							return (num + num7) * num2;
						}
						return num * num2;
					}
					else
					{
						num += num7;
						i++;
					}
				}
				return num * num2;
			}

			// Token: 0x0600188D RID: 6285 RVA: 0x000CE828 File Offset: 0x000CCE28
			public override CharacterHit GetNextCaretCharacterHit(CharacterHit characterHit)
			{
				if ((this._statusFlags & TextMetrics.FullTextLine.StatusFlags.IsDisposed) != TextMetrics.FullTextLine.StatusFlags.None)
				{
					throw new ObjectDisposedException(SR.Get("TextLineHasBeenDisposed"));
				}
				TextFormatterImp.VerifyCaretCharacterHit(characterHit, this._cpFirst, this._metrics._cchLength);
				if (this._ploline.Value == IntPtr.Zero)
				{
					return characterHit;
				}
				int num;
				int num2;
				if (!this.GetNextOrPreviousCaretStop(characterHit.FirstCharacterIndex, TextMetrics.FullTextLine.CaretDirection.Forward, out num, out num2))
				{
					return characterHit;
				}
				if (num > characterHit.FirstCharacterIndex || characterHit.TrailingLength == 0)
				{
					return new CharacterHit(num, num2);
				}
				if (!this.GetNextOrPreviousCaretStop(num + num2, TextMetrics.FullTextLine.CaretDirection.Forward, out num, out num2))
				{
					return characterHit;
				}
				return new CharacterHit(num, num2);
			}

			// Token: 0x0600188E RID: 6286 RVA: 0x000CE8C9 File Offset: 0x000CCEC9
			public override CharacterHit GetPreviousCaretCharacterHit(CharacterHit characterHit)
			{
				return this.GetPreviousCaretCharacterHitByBehavior(characterHit, TextMetrics.FullTextLine.CaretDirection.Backward);
			}

			// Token: 0x0600188F RID: 6287 RVA: 0x000CE8D3 File Offset: 0x000CCED3
			public override CharacterHit GetBackspaceCaretCharacterHit(CharacterHit characterHit)
			{
				return this.GetPreviousCaretCharacterHitByBehavior(characterHit, TextMetrics.FullTextLine.CaretDirection.Backspace);
			}

			// Token: 0x06001890 RID: 6288 RVA: 0x000CE8E0 File Offset: 0x000CCEE0
			private CharacterHit GetPreviousCaretCharacterHitByBehavior(CharacterHit characterHit, TextMetrics.FullTextLine.CaretDirection direction)
			{
				if ((this._statusFlags & TextMetrics.FullTextLine.StatusFlags.IsDisposed) != TextMetrics.FullTextLine.StatusFlags.None)
				{
					throw new ObjectDisposedException(SR.Get("TextLineHasBeenDisposed"));
				}
				TextFormatterImp.VerifyCaretCharacterHit(characterHit, this._cpFirst, this._metrics._cchLength);
				if (this._ploline.Value == IntPtr.Zero)
				{
					return characterHit;
				}
				if (characterHit.FirstCharacterIndex == this._cpFirst && characterHit.TrailingLength == 0)
				{
					return characterHit;
				}
				int num;
				int num2;
				if (!this.GetNextOrPreviousCaretStop(characterHit.FirstCharacterIndex, direction, out num, out num2))
				{
					return characterHit;
				}
				if (num2 != 0 && characterHit.TrailingLength == 0 && num != this._cpFirst && num >= characterHit.FirstCharacterIndex && !this.GetNextOrPreviousCaretStop(num - 1, direction, out num, out num2))
				{
					return characterHit;
				}
				return new CharacterHit(num, 0);
			}

			// Token: 0x06001891 RID: 6289 RVA: 0x000CE9A0 File Offset: 0x000CCFA0
			private bool GetNextOrPreviousCaretStop(int currentIndex, TextMetrics.FullTextLine.CaretDirection direction, out int caretStopIndex, out int offsetToNextCaretStopIndex)
			{
				caretStopIndex = currentIndex;
				offsetToNextCaretStopIndex = 0;
				if (this.HasCollapsed && this._collapsedRange != null && currentIndex >= this._collapsedRange.TextSourceCharacterIndex)
				{
					caretStopIndex = this._collapsedRange.TextSourceCharacterIndex;
					if (currentIndex < this._collapsedRange.TextSourceCharacterIndex + this._collapsedRange.Length)
					{
						offsetToNextCaretStopIndex = this._collapsedRange.Length;
					}
					return true;
				}
				LsQSubInfo[] array = new LsQSubInfo[this._depthQueryMax];
				LsTextCell lsTextCell = default(LsTextCell);
				int internalCp = this.GetInternalCp(currentIndex);
				if (!this.FindNextOrPreviousVisibleCp(internalCp, direction, out internalCp))
				{
					return false;
				}
				int num;
				this.QueryLineCpPpoint(internalCp, array, out num, out lsTextCell);
				caretStopIndex = this.GetExternalCp(lsTextCell.lscpStartCell);
				if (num > 0 && internalCp >= lsTextCell.lscpStartCell && internalCp <= lsTextCell.lscpEndCell)
				{
					LSRun run = this.GetRun((Plsrun)((int)array[num - 1].plsrun));
					if (run.IsHitTestable)
					{
						if (run.HasExtendedCharacter || (direction != TextMetrics.FullTextLine.CaretDirection.Backspace && run.NeedsCaretInfo))
						{
							offsetToNextCaretStopIndex = lsTextCell.lscpEndCell + 1 - lsTextCell.lscpStartCell;
						}
						else
						{
							caretStopIndex = this.GetExternalCp(internalCp);
							offsetToNextCaretStopIndex = 1;
						}
					}
					else
					{
						offsetToNextCaretStopIndex = Math.Min(this.Length, run.Length - caretStopIndex + run.OffsetToFirstCp + this._cpFirst);
					}
				}
				return true;
			}

			// Token: 0x06001892 RID: 6290 RVA: 0x000CEAF4 File Offset: 0x000CD0F4
			private bool FindNextOrPreviousVisibleCp(int lscp, TextMetrics.FullTextLine.CaretDirection direction, out int lscpVisisble)
			{
				lscpVisisble = lscp;
				SpanRider spanRider = new SpanRider(this._plsrunVector);
				if (direction == TextMetrics.FullTextLine.CaretDirection.Forward)
				{
					while (lscpVisisble < this._metrics._lscpLim)
					{
						spanRider.At(lscpVisisble - this._cpFirst);
						if (this.GetRun((Plsrun)spanRider.CurrentElement).IsVisible)
						{
							return true;
						}
						lscpVisisble += spanRider.Length;
					}
				}
				else
				{
					for (lscpVisisble = Math.Min(lscpVisisble, this._metrics._lscpLim - 1); lscpVisisble >= this._cpFirst; lscpVisisble = this._cpFirst + spanRider.CurrentSpanStart - 1)
					{
						spanRider.At(lscpVisisble - this._cpFirst);
						LSRun run = this.GetRun((Plsrun)spanRider.CurrentElement);
						if (run.IsVisible)
						{
							return true;
						}
						if (run.IsNewline)
						{
							lscpVisisble = this._cpFirst + spanRider.CurrentSpanStart;
							return true;
						}
					}
				}
				lscpVisisble = lscp;
				return false;
			}

			// Token: 0x06001893 RID: 6291 RVA: 0x000CEBE0 File Offset: 0x000CD1E0
			private TextBounds[] CreateDegenerateBounds()
			{
				return new TextBounds[]
				{
					new TextBounds(new Rect(0.0, 0.0, 0.0, this.Height), this.RightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight, null)
				};
			}

			// Token: 0x06001894 RID: 6292 RVA: 0x000CEC30 File Offset: 0x000CD230
			private TextBounds CreateCollapsingSymbolBounds()
			{
				return new TextBounds(new Rect(this.Start + this.Width - this._collapsingSymbol.Width, 0.0, this._collapsingSymbol.Width, this.Height), this.RightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight, null);
			}

			// Token: 0x06001895 RID: 6293 RVA: 0x000CEC88 File Offset: 0x000CD288
			public override IList<TextBounds> GetTextBounds(int firstTextSourceCharacterIndex, int textLength)
			{
				if ((this._statusFlags & TextMetrics.FullTextLine.StatusFlags.IsDisposed) != TextMetrics.FullTextLine.StatusFlags.None)
				{
					throw new ObjectDisposedException(SR.Get("TextLineHasBeenDisposed"));
				}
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
				if (firstTextSourceCharacterIndex > this._cpFirst + this._metrics._cchLength - textLength)
				{
					textLength = this._cpFirst + this._metrics._cchLength - firstTextSourceCharacterIndex;
				}
				if (this._ploline.Value == IntPtr.Zero)
				{
					return this.CreateDegenerateBounds();
				}
				Point origin = new Point(0.0, 0.0);
				LsQSubInfo[] array = new LsQSubInfo[this._depthQueryMax];
				int internalCp = this.GetInternalCp(firstTextSourceCharacterIndex);
				int num;
				LsTextCell lsTextCell;
				this.QueryLineCpPpoint(internalCp, array, out num, out lsTextCell);
				if (num <= 0)
				{
					return this.CreateDegenerateBounds();
				}
				LsQSubInfo[] array2 = new LsQSubInfo[this._depthQueryMax];
				int internalCp2 = this.GetInternalCp(firstTextSourceCharacterIndex + textLength - 1);
				int num2;
				LsTextCell lsTextCell2;
				this.QueryLineCpPpoint(internalCp2, array2, out num2, out lsTextCell2);
				if (num2 <= 0)
				{
					return this.CreateDegenerateBounds();
				}
				bool flag = this._collapsingSymbol != null && this._collapsedRange != null && firstTextSourceCharacterIndex < this._collapsedRange.TextSourceCharacterIndex && firstTextSourceCharacterIndex + textLength - this._collapsedRange.TextSourceCharacterIndex > this._collapsedRange.Length / 2;
				TextBounds[] array3 = null;
				ArrayList arrayList = null;
				bool isTrailing = false;
				bool isTrailing2 = true;
				if (internalCp > lsTextCell.lscpEndCell)
				{
					isTrailing = true;
				}
				if (internalCp2 < lsTextCell2.lscpStartCell)
				{
					isTrailing2 = false;
				}
				if (num == num2 && array[num - 1].lscpFirstSubLine == array2[num2 - 1].lscpFirstSubLine)
				{
					int num3 = flag ? 2 : 1;
					array3 = new TextBounds[num3];
					array3[0] = new TextBounds(LSRun.RectUV(origin, new LSPOINT(this.LSLineUToParagraphU(this.GetDistanceInsideTextCell(internalCp, isTrailing, array, num, ref lsTextCell) + lsTextCell.pointUvStartCell.x), 0), new LSPOINT(this.LSLineUToParagraphU(this.GetDistanceInsideTextCell(internalCp2, isTrailing2, array2, num2, ref lsTextCell2) + lsTextCell2.pointUvStartCell.x), this._metrics._height), this), Convert.LsTFlowToFlowDirection(array[num - 1].lstflowSubLine), this.CalculateTextRunBounds(internalCp, internalCp2 + 1));
					if (num3 > 1)
					{
						array3[1] = this.CreateCollapsingSymbolBounds();
					}
				}
				else
				{
					arrayList = new ArrayList(2);
					int lscpFirst = internalCp;
					int lscpEnd = Math.Min(internalCp2, array2[num2 - 1].lscpFirstSubLine + array2[num2 - 1].lsdcpSubLine - 1);
					int u = this.GetDistanceInsideTextCell(internalCp, isTrailing, array, num, ref lsTextCell) + lsTextCell.pointUvStartCell.x;
					int num4;
					this.CollectTextBoundsToBaseLevel(arrayList, ref lscpFirst, ref u, array, num, lscpEnd, out num4);
					if (num4 < num2)
					{
						this.CollectTextBoundsFromBaseLevel(arrayList, ref lscpFirst, ref u, array2, num2, num4);
					}
					this.AddValidTextBounds(arrayList, new TextBounds(LSRun.RectUV(origin, new LSPOINT(this.LSLineUToParagraphU(u), 0), new LSPOINT(this.LSLineUToParagraphU(this.GetDistanceInsideTextCell(internalCp2, isTrailing2, array2, num2, ref lsTextCell2) + lsTextCell2.pointUvStartCell.x), this._metrics._height), this), Convert.LsTFlowToFlowDirection(array2[num2 - 1].lstflowSubLine), this.CalculateTextRunBounds(lscpFirst, internalCp2 + 1)));
				}
				if (array3 == null)
				{
					if (arrayList.Count > 0)
					{
						if (flag)
						{
							this.AddValidTextBounds(arrayList, this.CreateCollapsingSymbolBounds());
						}
						array3 = new TextBounds[arrayList.Count];
						for (int i = 0; i < arrayList.Count; i++)
						{
							array3[i] = (TextBounds)arrayList[i];
						}
					}
					else
					{
						int horizontalPosition = this.LSLineUToParagraphU(this.GetDistanceInsideTextCell(internalCp, isTrailing, array, num, ref lsTextCell) + lsTextCell.pointUvStartCell.x);
						array3 = new TextBounds[]
						{
							new TextBounds(LSRun.RectUV(origin, new LSPOINT(horizontalPosition, 0), new LSPOINT(horizontalPosition, this._metrics._height), this), Convert.LsTFlowToFlowDirection(array[num - 1].lstflowSubLine), null)
						};
					}
				}
				return array3;
			}

			// Token: 0x06001896 RID: 6294 RVA: 0x000CF0B0 File Offset: 0x000CD6B0
			private void CollectTextBoundsToBaseLevel(ArrayList boundsList, ref int lscpCurrent, ref int currentDistance, LsQSubInfo[] sublines, int sublineDepth, int lscpEnd, out int baseLevelDepth)
			{
				baseLevelDepth = sublineDepth;
				if (lscpEnd < sublines[sublineDepth - 1].lscpFirstSubLine + sublines[sublineDepth - 1].lsdcpSubLine)
				{
					return;
				}
				this.AddValidTextBounds(boundsList, new TextBounds(LSRun.RectUV(new Point(0.0, 0.0), new LSPOINT(this.LSLineUToParagraphU(currentDistance), 0), new LSPOINT(this.LSLineUToParagraphU(this.GetEndOfSublineDistance(sublines, sublineDepth - 1)), this._metrics._height), this), Convert.LsTFlowToFlowDirection(sublines[sublineDepth - 1].lstflowSubLine), this.CalculateTextRunBounds(lscpCurrent, sublines[sublineDepth - 1].lscpFirstSubLine + sublines[sublineDepth - 1].lsdcpSubLine)));
				baseLevelDepth = sublineDepth - 1;
				while (baseLevelDepth > 0 && lscpEnd >= sublines[baseLevelDepth - 1].lscpFirstSubLine + sublines[baseLevelDepth - 1].lsdcpSubLine)
				{
					int num = baseLevelDepth - 1;
					this.AddValidTextBounds(boundsList, new TextBounds(LSRun.RectUV(new Point(0.0, 0.0), new LSPOINT(this.LSLineUToParagraphU(this.GetEndOfRunDistance(sublines, num)), 0), new LSPOINT(this.LSLineUToParagraphU(this.GetEndOfSublineDistance(sublines, num)), this._metrics._height), this), Convert.LsTFlowToFlowDirection(sublines[num].lstflowSubLine), this.CalculateTextRunBounds(sublines[num].lscpFirstRun + sublines[num].lsdcpRun, sublines[num].lscpFirstSubLine + sublines[num].lsdcpSubLine)));
					baseLevelDepth--;
				}
				Invariant.Assert(baseLevelDepth >= 1);
				lscpCurrent = sublines[baseLevelDepth - 1].lscpFirstRun + sublines[baseLevelDepth - 1].lsdcpRun;
				currentDistance = this.GetEndOfRunDistance(sublines, baseLevelDepth - 1);
			}

			// Token: 0x06001897 RID: 6295 RVA: 0x000CF2B8 File Offset: 0x000CD8B8
			private void CollectTextBoundsFromBaseLevel(ArrayList boundsList, ref int lscpCurrent, ref int currentDistance, LsQSubInfo[] sublines, int sublineDepth, int baseLevelDepth)
			{
				Invariant.Assert(lscpCurrent <= sublines[baseLevelDepth - 1].lscpFirstRun);
				this.AddValidTextBounds(boundsList, new TextBounds(LSRun.RectUV(new Point(0.0, 0.0), new LSPOINT(this.LSLineUToParagraphU(currentDistance), 0), new LSPOINT(this.LSLineUToParagraphU(sublines[baseLevelDepth - 1].pointUvStartRun.x), this._metrics._height), this), Convert.LsTFlowToFlowDirection(sublines[baseLevelDepth - 1].lstflowSubLine), this.CalculateTextRunBounds(lscpCurrent, sublines[baseLevelDepth - 1].lscpFirstRun)));
				for (int i = baseLevelDepth; i < sublineDepth - 1; i++)
				{
					this.AddValidTextBounds(boundsList, new TextBounds(LSRun.RectUV(new Point(0.0, 0.0), new LSPOINT(this.LSLineUToParagraphU(sublines[i].pointUvStartSubLine.x), 0), new LSPOINT(this.LSLineUToParagraphU(sublines[i].pointUvStartRun.x), this._metrics._height), this), Convert.LsTFlowToFlowDirection(sublines[i].lstflowSubLine), this.CalculateTextRunBounds(sublines[i].lscpFirstSubLine, sublines[i].lscpFirstRun)));
				}
				lscpCurrent = sublines[sublineDepth - 1].lscpFirstSubLine;
				currentDistance = sublines[sublineDepth - 1].pointUvStartSubLine.x;
			}

			// Token: 0x06001898 RID: 6296 RVA: 0x000CF450 File Offset: 0x000CDA50
			private int GetEndOfSublineDistance(LsQSubInfo[] sublines, int index)
			{
				return sublines[index].pointUvStartSubLine.x + ((sublines[index].lstflowSubLine == sublines[0].lstflowSubLine) ? sublines[index].dupSubLine : (-sublines[index].dupSubLine));
			}

			// Token: 0x06001899 RID: 6297 RVA: 0x000CF4A4 File Offset: 0x000CDAA4
			private int GetEndOfRunDistance(LsQSubInfo[] sublines, int index)
			{
				return sublines[index].pointUvStartRun.x + ((sublines[index].lstflowSubLine == sublines[0].lstflowSubLine) ? sublines[index].dupRun : (-sublines[index].dupRun));
			}

			// Token: 0x0600189A RID: 6298 RVA: 0x000CF4F8 File Offset: 0x000CDAF8
			private void AddValidTextBounds(ArrayList boundsList, TextBounds bounds)
			{
				if (bounds.Rectangle.Width != 0.0 && bounds.Rectangle.Height != 0.0)
				{
					boundsList.Add(bounds);
				}
			}

			// Token: 0x0600189B RID: 6299 RVA: 0x000CF540 File Offset: 0x000CDB40
			private IList<TextRunBounds> CalculateTextRunBounds(int lscpFirst, int lscpEnd)
			{
				if (lscpEnd <= lscpFirst)
				{
					return null;
				}
				int num = lscpFirst;
				int i = lscpEnd - lscpFirst;
				SpanRider spanRider = new SpanRider(this._plsrunVector);
				Point origin = new Point(0.0, 0.0);
				IList<TextRunBounds> list = new List<TextRunBounds>(2);
				while (i > 0)
				{
					spanRider.At(num - this._cpFirst);
					Plsrun plsrun = (Plsrun)spanRider.CurrentElement;
					int num2 = Math.Min(spanRider.Length, i);
					if (TextStore.IsContent(plsrun))
					{
						LSRun run = this.GetRun(plsrun);
						if (run.Type == Plsrun.Text || run.Type == Plsrun.InlineObject)
						{
							int externalCp = this.GetExternalCp(num);
							int num3 = num2;
							if (this.HasCollapsed && this._collapsedRange != null && externalCp <= this._collapsedRange.TextSourceCharacterIndex && externalCp + num3 >= this._collapsedRange.TextSourceCharacterIndex && externalCp + num3 < this._collapsedRange.TextSourceCharacterIndex + this._collapsedRange.Length)
							{
								num3 = this._collapsedRange.TextSourceCharacterIndex - externalCp;
							}
							if (num3 > 0)
							{
								TextRunBounds item = new TextRunBounds(LSRun.RectUV(origin, new LSPOINT(this.LSLineUToParagraphU(this.DistanceFromCharacterHit(new CharacterHit(externalCp, 0))), this._metrics._baselineOffset - run.BaselineOffset + run.BaselineMoveOffset), new LSPOINT(this.LSLineUToParagraphU(this.DistanceFromCharacterHit(new CharacterHit(externalCp + num3 - 1, 1))), this._metrics._baselineOffset - run.BaselineOffset + run.BaselineMoveOffset + run.Height), this), externalCp, externalCp + num3, run.TextRun);
								list.Add(item);
							}
						}
					}
					i -= num2;
					num += num2;
				}
				if (list.Count <= 0)
				{
					return null;
				}
				return list;
			}

			// Token: 0x0600189C RID: 6300 RVA: 0x000CF714 File Offset: 0x000CDD14
			public override IList<TextSpan<TextRun>> GetTextRunSpans()
			{
				if ((this._statusFlags & TextMetrics.FullTextLine.StatusFlags.IsDisposed) != TextMetrics.FullTextLine.StatusFlags.None)
				{
					throw new ObjectDisposedException(SR.Get("TextLineHasBeenDisposed"));
				}
				if (this._plsrunVector == null)
				{
					return Array.Empty<TextSpan<TextRun>>();
				}
				IList<TextSpan<TextRun>> list = new List<TextSpan<TextRun>>(2);
				TextRun textRun = null;
				int num = 0;
				int num2 = this._metrics._cchLength;
				int num3 = 0;
				while (num3 < this._plsrunVector.Count && num2 > 0)
				{
					Span span = this._plsrunVector[num3];
					int num4 = this.CpCount(span);
					num4 = Math.Min(num4, num2);
					if (num4 > 0)
					{
						TextRun textRun2 = this.GetRun((Plsrun)span.element).TextRun;
						if (textRun != null && textRun2 != textRun)
						{
							list.Add(new TextSpan<TextRun>(num, textRun));
							num = 0;
						}
						textRun = textRun2;
						num += num4;
						num2 -= num4;
					}
					num3++;
				}
				if (textRun != null)
				{
					list.Add(new TextSpan<TextRun>(num, textRun));
				}
				return list;
			}

			// Token: 0x0600189D RID: 6301 RVA: 0x000CF7F4 File Offset: 0x000CDDF4
			public override IEnumerable<IndexedGlyphRun> GetIndexedGlyphRuns()
			{
				if ((this._statusFlags & TextMetrics.FullTextLine.StatusFlags.IsDisposed) != TextMetrics.FullTextLine.StatusFlags.None)
				{
					throw new ObjectDisposedException(SR.Get("TextLineHasBeenDisposed"));
				}
				IEnumerable<IndexedGlyphRun> result = null;
				if (this._ploline.Value != IntPtr.Zero)
				{
					TextFormatterContext textFormatterContext = this._metrics._formatter.AcquireContext(new DrawingState(null, new Point(0.0, 0.0), null, this), this._ploc.Value);
					LSPOINT lspoint = new LSPOINT(0, 0);
					LsErr lsErr = UnsafeNativeMethods.LoEnumLine(this._ploline.Value, false, false, ref lspoint);
					result = textFormatterContext.IndexedGlyphRuns;
					Exception callbackException = textFormatterContext.CallbackException;
					textFormatterContext.ClearIndexedGlyphRuns();
					textFormatterContext.Release();
					if (lsErr != LsErr.None)
					{
						if (callbackException != null)
						{
							throw callbackException;
						}
						TextFormatterContext.ThrowExceptionFromLsError(SR.Get("EnumLineFailure", new object[]
						{
							lsErr
						}), lsErr);
					}
				}
				return result;
			}

			// Token: 0x0600189E RID: 6302 RVA: 0x000CF8D2 File Offset: 0x000CDED2
			public override TextLineBreak GetTextLineBreak()
			{
				if ((this._statusFlags & TextMetrics.FullTextLine.StatusFlags.IsDisposed) != TextMetrics.FullTextLine.StatusFlags.None)
				{
					throw new ObjectDisposedException(SR.Get("TextLineHasBeenDisposed"));
				}
				if ((this._statusFlags & TextMetrics.FullTextLine.StatusFlags.HasCollapsed) != TextMetrics.FullTextLine.StatusFlags.None)
				{
					return null;
				}
				return this._metrics.GetTextLineBreak(IntPtr.Zero);
			}

			// Token: 0x17000405 RID: 1029
			// (get) Token: 0x0600189F RID: 6303 RVA: 0x000CF90C File Offset: 0x000CDF0C
			public override int TrailingWhitespaceLength
			{
				get
				{
					if (this._metrics._textWidth == this._metrics._textWidthAtTrailing)
					{
						return this._metrics._cchNewline;
					}
					CharacterHit characterHit = this.CharacterHitFromDistance(this._metrics._textWidthAtTrailing + this._metrics._textStart);
					return this._cpFirst + this._metrics._cchLength - characterHit.FirstCharacterIndex - characterHit.TrailingLength;
				}
			}

			// Token: 0x17000406 RID: 1030
			// (get) Token: 0x060018A0 RID: 6304 RVA: 0x000CF97D File Offset: 0x000CDF7D
			public override int Length
			{
				get
				{
					return this._metrics.Length;
				}
			}

			// Token: 0x17000407 RID: 1031
			// (get) Token: 0x060018A1 RID: 6305 RVA: 0x000CF98A File Offset: 0x000CDF8A
			public override int DependentLength
			{
				get
				{
					return this._metrics.DependentLength;
				}
			}

			// Token: 0x17000408 RID: 1032
			// (get) Token: 0x060018A2 RID: 6306 RVA: 0x000CF997 File Offset: 0x000CDF97
			public override int NewlineLength
			{
				get
				{
					return this._metrics.NewlineLength;
				}
			}

			// Token: 0x17000409 RID: 1033
			// (get) Token: 0x060018A3 RID: 6307 RVA: 0x000CF9A4 File Offset: 0x000CDFA4
			public override double Start
			{
				get
				{
					return this._metrics.Start;
				}
			}

			// Token: 0x1700040A RID: 1034
			// (get) Token: 0x060018A4 RID: 6308 RVA: 0x000CF9B1 File Offset: 0x000CDFB1
			public override double Width
			{
				get
				{
					return this._metrics.Width;
				}
			}

			// Token: 0x1700040B RID: 1035
			// (get) Token: 0x060018A5 RID: 6309 RVA: 0x000CF9BE File Offset: 0x000CDFBE
			public override double WidthIncludingTrailingWhitespace
			{
				get
				{
					return this._metrics.WidthIncludingTrailingWhitespace;
				}
			}

			// Token: 0x1700040C RID: 1036
			// (get) Token: 0x060018A6 RID: 6310 RVA: 0x000CF9CB File Offset: 0x000CDFCB
			public override double Height
			{
				get
				{
					return this._metrics.Height;
				}
			}

			// Token: 0x1700040D RID: 1037
			// (get) Token: 0x060018A7 RID: 6311 RVA: 0x000CF9D8 File Offset: 0x000CDFD8
			public override double TextHeight
			{
				get
				{
					return this._metrics.TextHeight;
				}
			}

			// Token: 0x1700040E RID: 1038
			// (get) Token: 0x060018A8 RID: 6312 RVA: 0x000CF9E5 File Offset: 0x000CDFE5
			public override double Baseline
			{
				get
				{
					return this._metrics.Baseline;
				}
			}

			// Token: 0x1700040F RID: 1039
			// (get) Token: 0x060018A9 RID: 6313 RVA: 0x000CF9F2 File Offset: 0x000CDFF2
			public override double TextBaseline
			{
				get
				{
					return this._metrics.TextBaseline;
				}
			}

			// Token: 0x17000410 RID: 1040
			// (get) Token: 0x060018AA RID: 6314 RVA: 0x000CF9FF File Offset: 0x000CDFFF
			public override double MarkerBaseline
			{
				get
				{
					return this._metrics.MarkerBaseline;
				}
			}

			// Token: 0x17000411 RID: 1041
			// (get) Token: 0x060018AB RID: 6315 RVA: 0x000CFA0C File Offset: 0x000CE00C
			public override double MarkerHeight
			{
				get
				{
					return this._metrics.MarkerHeight;
				}
			}

			// Token: 0x17000412 RID: 1042
			// (get) Token: 0x060018AC RID: 6316 RVA: 0x000CFA19 File Offset: 0x000CE019
			public override double Extent
			{
				get
				{
					this.CheckBoundingBox();
					return this._overhang.Extent;
				}
			}

			// Token: 0x17000413 RID: 1043
			// (get) Token: 0x060018AD RID: 6317 RVA: 0x000CFA2C File Offset: 0x000CE02C
			public override double OverhangLeading
			{
				get
				{
					this.CheckBoundingBox();
					return this._overhang.Leading;
				}
			}

			// Token: 0x17000414 RID: 1044
			// (get) Token: 0x060018AE RID: 6318 RVA: 0x000CFA3F File Offset: 0x000CE03F
			public override double OverhangTrailing
			{
				get
				{
					this.CheckBoundingBox();
					return this._overhang.Trailing;
				}
			}

			// Token: 0x17000415 RID: 1045
			// (get) Token: 0x060018AF RID: 6319 RVA: 0x000CFA52 File Offset: 0x000CE052
			public override double OverhangAfter
			{
				get
				{
					this.CheckBoundingBox();
					return this._overhang.Extent - this.Height - this._overhang.Before;
				}
			}

			// Token: 0x17000416 RID: 1046
			// (get) Token: 0x060018B0 RID: 6320 RVA: 0x000CFA78 File Offset: 0x000CE078
			public override bool HasOverflowed
			{
				get
				{
					return (this._statusFlags & TextMetrics.FullTextLine.StatusFlags.HasOverflowed) > TextMetrics.FullTextLine.StatusFlags.None;
				}
			}

			// Token: 0x17000417 RID: 1047
			// (get) Token: 0x060018B1 RID: 6321 RVA: 0x000CFA85 File Offset: 0x000CE085
			public override bool HasCollapsed
			{
				get
				{
					return (this._statusFlags & TextMetrics.FullTextLine.StatusFlags.HasCollapsed) > TextMetrics.FullTextLine.StatusFlags.None;
				}
			}

			// Token: 0x17000418 RID: 1048
			// (get) Token: 0x060018B2 RID: 6322 RVA: 0x000CFA93 File Offset: 0x000CE093
			public override bool IsTruncated
			{
				get
				{
					return (this._statusFlags & TextMetrics.FullTextLine.StatusFlags.IsTruncated) > TextMetrics.FullTextLine.StatusFlags.None;
				}
			}

			// Token: 0x17000419 RID: 1049
			// (get) Token: 0x060018B3 RID: 6323 RVA: 0x000CFAA1 File Offset: 0x000CE0A1
			public int CpFirst
			{
				get
				{
					return this._cpFirst;
				}
			}

			// Token: 0x1700041A RID: 1050
			// (get) Token: 0x060018B4 RID: 6324 RVA: 0x000CFAA9 File Offset: 0x000CE0A9
			public TextSource TextSource
			{
				get
				{
					return this._textSource;
				}
			}

			// Token: 0x060018B5 RID: 6325 RVA: 0x000CFAB4 File Offset: 0x000CE0B4
			private unsafe void QueryLinePointPcp(Point ptQuery, LsQSubInfo[] subLineInfo, out int actualDepthQuery, out LsTextCell lsTextCell)
			{
				lsTextCell = default(LsTextCell);
				LsErr lsErr;
				fixed (LsQSubInfo[] array = subLineInfo)
				{
					LsQSubInfo* value;
					if (subLineInfo == null || array.Length == 0)
					{
						value = null;
					}
					else
					{
						value = &array[0];
					}
					LSPOINT lspoint = new LSPOINT((int)ptQuery.X, (int)ptQuery.Y);
					lsErr = UnsafeNativeMethods.LoQueryLinePointPcp(this._ploline.Value, ref lspoint, subLineInfo.Length, (IntPtr)((void*)value), out actualDepthQuery, out lsTextCell);
				}
				if (lsErr != LsErr.None)
				{
					TextFormatterContext.ThrowExceptionFromLsError(SR.Get("QueryLineFailure", new object[]
					{
						lsErr
					}), lsErr);
				}
				if (lsTextCell.lscpEndCell < lsTextCell.lscpStartCell)
				{
					lsTextCell.lscpEndCell = lsTextCell.lscpStartCell;
				}
			}

			// Token: 0x060018B6 RID: 6326 RVA: 0x000CFB5C File Offset: 0x000CE15C
			private unsafe void QueryLineCpPpoint(int lscpQuery, LsQSubInfo[] subLineInfo, out int actualDepthQuery, out LsTextCell lsTextCell)
			{
				lsTextCell = default(LsTextCell);
				int lscpQuery2 = (lscpQuery < this._metrics._lscpLim) ? lscpQuery : (this._metrics._lscpLim - 1);
				LsErr lsErr;
				fixed (LsQSubInfo[] array = subLineInfo)
				{
					LsQSubInfo* value;
					if (subLineInfo == null || array.Length == 0)
					{
						value = null;
					}
					else
					{
						value = &array[0];
					}
					lsErr = UnsafeNativeMethods.LoQueryLineCpPpoint(this._ploline.Value, lscpQuery2, subLineInfo.Length, (IntPtr)((void*)value), out actualDepthQuery, out lsTextCell);
				}
				if (lsErr != LsErr.None)
				{
					TextFormatterContext.ThrowExceptionFromLsError(SR.Get("QueryLineFailure", new object[]
					{
						lsErr
					}), lsErr);
				}
				if (lsTextCell.lscpEndCell < lsTextCell.lscpStartCell)
				{
					lsTextCell.lscpEndCell = lsTextCell.lscpStartCell;
				}
			}

			// Token: 0x060018B7 RID: 6327 RVA: 0x000CFC0A File Offset: 0x000CE20A
			internal int LSLineUToParagraphU(int u)
			{
				return u + this._metrics._paragraphToText - this._metrics._textStart;
			}

			// Token: 0x060018B8 RID: 6328 RVA: 0x000CFC25 File Offset: 0x000CE225
			internal int ParagraphUToLSLineU(int u)
			{
				return u - this._metrics._paragraphToText + this._metrics._textStart;
			}

			// Token: 0x1700041B RID: 1051
			// (get) Token: 0x060018B9 RID: 6329 RVA: 0x000CFC40 File Offset: 0x000CE240
			internal int BaselineOffset
			{
				get
				{
					return this._metrics._baselineOffset;
				}
			}

			// Token: 0x1700041C RID: 1052
			// (get) Token: 0x060018BA RID: 6330 RVA: 0x000CFC4D File Offset: 0x000CE24D
			internal int ParagraphWidth
			{
				get
				{
					return this._paragraphWidth;
				}
			}

			// Token: 0x1700041D RID: 1053
			// (get) Token: 0x060018BB RID: 6331 RVA: 0x000CFC55 File Offset: 0x000CE255
			internal double MinWidth
			{
				get
				{
					return this._metrics._formatter.IdealToReal((double)(this._textMinWidthAtTrailing + this._metrics._textStart), base.PixelsPerDip);
				}
			}

			// Token: 0x1700041E RID: 1054
			// (get) Token: 0x060018BC RID: 6332 RVA: 0x000CFC80 File Offset: 0x000CE280
			internal bool RightToLeft
			{
				get
				{
					return (this._statusFlags & TextMetrics.FullTextLine.StatusFlags.RightToLeft) > TextMetrics.FullTextLine.StatusFlags.None;
				}
			}

			// Token: 0x1700041F RID: 1055
			// (get) Token: 0x060018BD RID: 6333 RVA: 0x000CFC8D File Offset: 0x000CE28D
			internal TextFormatterImp Formatter
			{
				get
				{
					return this._metrics._formatter;
				}
			}

			// Token: 0x17000420 RID: 1056
			// (get) Token: 0x060018BE RID: 6334 RVA: 0x000CFC9A File Offset: 0x000CE29A
			internal bool IsJustified
			{
				get
				{
					return (this._statusFlags & TextMetrics.FullTextLine.StatusFlags.IsJustified) > TextMetrics.FullTextLine.StatusFlags.None;
				}
			}

			// Token: 0x17000421 RID: 1057
			// (get) Token: 0x060018BF RID: 6335 RVA: 0x000CFCAB File Offset: 0x000CE2AB
			internal TextDecorationCollection TextDecorations
			{
				get
				{
					return this._paragraphTextDecorations;
				}
			}

			// Token: 0x17000422 RID: 1058
			// (get) Token: 0x060018C0 RID: 6336 RVA: 0x000CFCB3 File Offset: 0x000CE2B3
			internal Brush DefaultTextDecorationsBrush
			{
				get
				{
					return this._defaultTextDecorationsBrush;
				}
			}

			// Token: 0x060018C1 RID: 6337 RVA: 0x000CFCBC File Offset: 0x000CE2BC
			private void BuildOverhang(Point origin, Rect boundingBox)
			{
				if (boundingBox.IsEmpty)
				{
					this._overhang.Leading = (this._overhang.Trailing = 0.0);
					this._overhang.Before = 0.0;
					this._overhang.Extent = 0.0;
					return;
				}
				boundingBox.X -= origin.X;
				boundingBox.Y -= origin.Y;
				if (this.RightToLeft)
				{
					double num = this._metrics._formatter.IdealToReal((double)this._paragraphWidth, base.PixelsPerDip);
					this._overhang.Leading = num - this.Start - boundingBox.Right;
					this._overhang.Trailing = boundingBox.Left - (num - this.Start - this.Width);
				}
				else
				{
					this._overhang.Leading = boundingBox.Left - this.Start;
					this._overhang.Trailing = this.Start + this.Width - boundingBox.Right;
				}
				this._overhang.Extent = boundingBox.Bottom - boundingBox.Top;
				this._overhang.Before = -boundingBox.Top;
			}

			// Token: 0x060018C2 RID: 6338 RVA: 0x000CFE14 File Offset: 0x000CE414
			internal int GetInternalCp(int cp)
			{
				int num = this._cpFirst;
				int num2 = cp;
				cp = num;
				foreach (object obj in this._plsrunVector)
				{
					Span span = (Span)obj;
					int num3 = this.CpCount(span);
					if (num3 > 0)
					{
						if (cp + num3 > num2)
						{
							num += ((num3 == span.length) ? (num2 - cp) : 0);
							break;
						}
						cp += num3;
					}
					num += span.length;
				}
				return num;
			}

			// Token: 0x060018C3 RID: 6339 RVA: 0x000CFEB0 File Offset: 0x000CE4B0
			internal int GetExternalCp(int lscp)
			{
				if (lscp < this._metrics._lscpLim)
				{
					SpanRider spanRider = new SpanRider(this._plsrunVector);
					int offsetToFirstCp;
					do
					{
						spanRider.At(lscp - this._cpFirst);
						offsetToFirstCp = this.GetRun((Plsrun)spanRider.CurrentElement).OffsetToFirstCp;
					}
					while (offsetToFirstCp < 0 && ++lscp < this._metrics._lscpLim);
					return offsetToFirstCp + lscp - spanRider.CurrentSpanStart;
				}
				if (this._collapsedRange != null)
				{
					return this._collapsedRange.TextSourceCharacterIndex;
				}
				return this._cpFirst + this._metrics._cchLength;
			}

			// Token: 0x060018C4 RID: 6340 RVA: 0x000CFF4C File Offset: 0x000CE54C
			internal int CpCount(Span plsrunSpan)
			{
				Plsrun plsrun = (Plsrun)plsrunSpan.element;
				plsrun = TextStore.ToIndex(plsrun);
				if (plsrun >= Plsrun.FormatAnchor)
				{
					return this.GetRun(plsrun).Length;
				}
				return 0;
			}

			// Token: 0x060018C5 RID: 6341 RVA: 0x000CFF80 File Offset: 0x000CE580
			internal LSRun GetRun(Plsrun plsrun)
			{
				ArrayList arrayList = this._lsrunsMainText;
				if (TextStore.IsMarker(plsrun))
				{
					arrayList = this._lsrunsMarkerText;
				}
				plsrun = TextStore.ToIndex(plsrun);
				return (LSRun)(TextStore.IsContent(plsrun) ? arrayList[(int)(plsrun - Plsrun.FormatAnchor)] : TextStore.ControlRuns[(int)plsrun]);
			}

			// Token: 0x04000F66 RID: 3942
			private TextMetrics _metrics;

			// Token: 0x04000F67 RID: 3943
			private int _cpFirst;

			// Token: 0x04000F68 RID: 3944
			private int _depthQueryMax;

			// Token: 0x04000F69 RID: 3945
			private int _paragraphWidth;

			// Token: 0x04000F6A RID: 3946
			private int _textMinWidthAtTrailing;

			// Token: 0x04000F6B RID: 3947
			private SecurityCriticalDataForSet<IntPtr> _ploline;

			// Token: 0x04000F6C RID: 3948
			private SecurityCriticalDataForSet<IntPtr> _ploc;

			// Token: 0x04000F6D RID: 3949
			private TextMetrics.FullTextLine.Overhang _overhang;

			// Token: 0x04000F6E RID: 3950
			private TextMetrics.FullTextLine.StatusFlags _statusFlags;

			// Token: 0x04000F6F RID: 3951
			private SpanVector _plsrunVector;

			// Token: 0x04000F70 RID: 3952
			private ArrayList _lsrunsMainText;

			// Token: 0x04000F71 RID: 3953
			private ArrayList _lsrunsMarkerText;

			// Token: 0x04000F72 RID: 3954
			private FullTextState _fullText;

			// Token: 0x04000F73 RID: 3955
			private FormattedTextSymbols _collapsingSymbol;

			// Token: 0x04000F74 RID: 3956
			private TextCollapsedRange _collapsedRange;

			// Token: 0x04000F75 RID: 3957
			private TextSource _textSource;

			// Token: 0x04000F76 RID: 3958
			private TextDecorationCollection _paragraphTextDecorations;

			// Token: 0x04000F77 RID: 3959
			private Brush _defaultTextDecorationsBrush;

			// Token: 0x04000F78 RID: 3960
			private TextFormattingMode _textFormattingMode;

			// Token: 0x02000222 RID: 546
			[Flags]
			private enum StatusFlags
			{
				// Token: 0x04001085 RID: 4229
				None = 0,
				// Token: 0x04001086 RID: 4230
				IsDisposed = 1,
				// Token: 0x04001087 RID: 4231
				HasOverflowed = 2,
				// Token: 0x04001088 RID: 4232
				BoundingBoxComputed = 4,
				// Token: 0x04001089 RID: 4233
				RightToLeft = 8,
				// Token: 0x0400108A RID: 4234
				HasCollapsed = 16,
				// Token: 0x0400108B RID: 4235
				KeepState = 32,
				// Token: 0x0400108C RID: 4236
				IsTruncated = 64,
				// Token: 0x0400108D RID: 4237
				IsJustified = 128
			}

			// Token: 0x02000223 RID: 547
			private enum CaretDirection
			{
				// Token: 0x0400108F RID: 4239
				Forward,
				// Token: 0x04001090 RID: 4240
				Backward,
				// Token: 0x04001091 RID: 4241
				Backspace
			}

			// Token: 0x02000224 RID: 548
			private struct Overhang
			{
				// Token: 0x04001092 RID: 4242
				internal double Leading;

				// Token: 0x04001093 RID: 4243
				internal double Trailing;

				// Token: 0x04001094 RID: 4244
				internal double Extent;

				// Token: 0x04001095 RID: 4245
				internal double Before;
			}
		}
	}
}
