using System;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;
using MS.Internal.FontCache;
using MS.Internal.PresentationCore;
using MS.Internal.Shaping;
using MS.Internal.Text.TextInterface;
using MS.Utility;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000206 RID: 518
	internal sealed class TextFormatterImp : TextFormatter
	{
		// Token: 0x0600191A RID: 6426 RVA: 0x000D02B6 File Offset: 0x000CE8B6
		internal TextFormatterImp(TextFormattingMode textFormattingMode) : this(null, textFormattingMode)
		{
		}

		// Token: 0x0600191B RID: 6427 RVA: 0x000D02C0 File Offset: 0x000CE8C0
		internal TextFormatterImp() : this(null, TextFormattingMode.Ideal)
		{
		}

		// Token: 0x0600191C RID: 6428 RVA: 0x000D02CA File Offset: 0x000CE8CA
		internal TextFormatterImp(TextFormatterContext soleContext, TextFormattingMode textFormattingMode)
		{
			this._textFormattingMode = textFormattingMode;
			if (soleContext != null)
			{
				this._contextList.Add(soleContext);
			}
			this._multipleContextProhibited = (this._contextList.Count != 0);
		}

		// Token: 0x0600191D RID: 6429 RVA: 0x000D0300 File Offset: 0x000CE900
		~TextFormatterImp()
		{
			this.CleanupInternal();
		}

		// Token: 0x0600191E RID: 6430 RVA: 0x000D032C File Offset: 0x000CE92C
		public override void Dispose()
		{
			this.CleanupInternal();
			base.Dispose();
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600191F RID: 6431 RVA: 0x000D0340 File Offset: 0x000CE940
		private void CleanupInternal()
		{
			for (int i = 0; i < this._contextList.Count; i++)
			{
				this._contextList[i].Destroy();
			}
			this._contextList.Clear();
		}

		// Token: 0x06001920 RID: 6432 RVA: 0x000D037F File Offset: 0x000CE97F
		public override TextLine FormatLine(TextSource textSource, int firstCharIndex, double paragraphWidth, TextParagraphProperties paragraphProperties, TextLineBreak previousLineBreak)
		{
			return this.FormatLineInternal(textSource, firstCharIndex, 0, paragraphWidth, paragraphProperties, previousLineBreak, new TextRunCache());
		}

		// Token: 0x06001921 RID: 6433 RVA: 0x000D0394 File Offset: 0x000CE994
		public override TextLine FormatLine(TextSource textSource, int firstCharIndex, double paragraphWidth, TextParagraphProperties paragraphProperties, TextLineBreak previousLineBreak, TextRunCache textRunCache)
		{
			return this.FormatLineInternal(textSource, firstCharIndex, 0, paragraphWidth, paragraphProperties, previousLineBreak, textRunCache);
		}

		// Token: 0x06001922 RID: 6434 RVA: 0x000D03A6 File Offset: 0x000CE9A6
		internal override TextLine RecreateLine(TextSource textSource, int firstCharIndex, int lineLength, double paragraphWidth, TextParagraphProperties paragraphProperties, TextLineBreak previousLineBreak, TextRunCache textRunCache)
		{
			return this.FormatLineInternal(textSource, firstCharIndex, lineLength, paragraphWidth, paragraphProperties, previousLineBreak, textRunCache);
		}

		// Token: 0x06001923 RID: 6435 RVA: 0x000D03BC File Offset: 0x000CE9BC
		private TextLine FormatLineInternal(TextSource textSource, int firstCharIndex, int lineLength, double paragraphWidth, TextParagraphProperties paragraphProperties, TextLineBreak previousLineBreak, TextRunCache textRunCache)
		{
			EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordText, EventTrace.Level.Verbose, EventTrace.Event.WClientStringBegin, "TextFormatterImp.FormatLineInternal Start");
			FormatSettings formatSettings = this.PrepareFormatSettings(textSource, firstCharIndex, paragraphWidth, paragraphProperties, previousLineBreak, textRunCache, lineLength != 0, true, this._textFormattingMode);
			TextLine textLine = null;
			if (!formatSettings.Pap.AlwaysCollapsible && previousLineBreak == null && lineLength <= 0)
			{
				textLine = SimpleTextLine.Create(formatSettings, firstCharIndex, TextFormatterImp.RealToIdealFloor(paragraphWidth), textSource.PixelsPerDip);
			}
			if (textLine == null)
			{
				textLine = new TextMetrics.FullTextLine(formatSettings, firstCharIndex, lineLength, TextFormatterImp.RealToIdealFloor(paragraphWidth), LineFlags.None);
			}
			EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordText, EventTrace.Level.Verbose, EventTrace.Event.WClientStringEnd, "TextFormatterImp.FormatLineInternal End");
			return textLine;
		}

		// Token: 0x06001924 RID: 6436 RVA: 0x000D0440 File Offset: 0x000CEA40
		public override MinMaxParagraphWidth FormatMinMaxParagraphWidth(TextSource textSource, int firstCharIndex, TextParagraphProperties paragraphProperties)
		{
			return this.FormatMinMaxParagraphWidth(textSource, firstCharIndex, paragraphProperties, new TextRunCache());
		}

		// Token: 0x06001925 RID: 6437 RVA: 0x000D0450 File Offset: 0x000CEA50
		public override MinMaxParagraphWidth FormatMinMaxParagraphWidth(TextSource textSource, int firstCharIndex, TextParagraphProperties paragraphProperties, TextRunCache textRunCache)
		{
			TextMetrics.FullTextLine fullTextLine = new TextMetrics.FullTextLine(this.PrepareFormatSettings(textSource, firstCharIndex, 0.0, paragraphProperties, null, textRunCache, false, true, this._textFormattingMode), firstCharIndex, 0, 0, LineFlags.MinMax | LineFlags.KeepState);
			MinMaxParagraphWidth result = new MinMaxParagraphWidth(fullTextLine.MinWidth, fullTextLine.Width);
			fullTextLine.Dispose();
			return result;
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06001926 RID: 6438 RVA: 0x000D049C File Offset: 0x000CEA9C
		internal TextFormattingMode TextFormattingMode
		{
			get
			{
				return this._textFormattingMode;
			}
		}

		// Token: 0x06001927 RID: 6439 RVA: 0x000D04A4 File Offset: 0x000CEAA4
		internal override TextParagraphCache CreateParagraphCache(TextSource textSource, int firstCharIndex, double paragraphWidth, TextParagraphProperties paragraphProperties, TextLineBreak previousLineBreak, TextRunCache textRunCache)
		{
			FormatSettings formatSettings = this.PrepareFormatSettings(textSource, firstCharIndex, paragraphWidth, paragraphProperties, previousLineBreak, textRunCache, true, false, this._textFormattingMode);
			if (!formatSettings.Pap.Wrap && formatSettings.Pap.OptimalBreak)
			{
				throw new ArgumentException(SR.Get("OptimalParagraphMustWrap"));
			}
			return new TextParagraphCache(formatSettings, firstCharIndex, TextFormatterImp.RealToIdeal(paragraphWidth));
		}

		// Token: 0x06001928 RID: 6440 RVA: 0x000D0500 File Offset: 0x000CEB00
		private FormatSettings PrepareFormatSettings(TextSource textSource, int firstCharIndex, double paragraphWidth, TextParagraphProperties paragraphProperties, TextLineBreak previousLineBreak, TextRunCache textRunCache, bool useOptimalBreak, bool isSingleLineFormatting, TextFormattingMode textFormattingMode)
		{
			this.VerifyTextFormattingArguments(textSource, firstCharIndex, paragraphWidth, paragraphProperties, textRunCache);
			if (textRunCache.Imp == null)
			{
				textRunCache.Imp = new TextRunCacheImp();
			}
			return new FormatSettings(this, textSource, textRunCache.Imp, new ParaProp(this, paragraphProperties, useOptimalBreak), previousLineBreak, isSingleLineFormatting, textFormattingMode, false);
		}

		// Token: 0x06001929 RID: 6441 RVA: 0x000D0550 File Offset: 0x000CEB50
		private void VerifyTextFormattingArguments(TextSource textSource, int firstCharIndex, double paragraphWidth, TextParagraphProperties paragraphProperties, TextRunCache textRunCache)
		{
			if (textSource == null)
			{
				throw new ArgumentNullException("textSource");
			}
			if (textRunCache == null)
			{
				throw new ArgumentNullException("textRunCache");
			}
			if (paragraphProperties == null)
			{
				throw new ArgumentNullException("paragraphProperties");
			}
			if (paragraphProperties.DefaultTextRunProperties == null)
			{
				throw new ArgumentNullException("paragraphProperties.DefaultTextRunProperties");
			}
			if (paragraphProperties.DefaultTextRunProperties.Typeface == null)
			{
				throw new ArgumentNullException("paragraphProperties.DefaultTextRunProperties.Typeface");
			}
			if (DoubleUtil.IsNaN(paragraphWidth))
			{
				throw new ArgumentOutOfRangeException("paragraphWidth", SR.Get("ParameterValueCannotBeNaN"));
			}
			if (double.IsInfinity(paragraphWidth))
			{
				throw new ArgumentOutOfRangeException("paragraphWidth", SR.Get("ParameterValueCannotBeInfinity"));
			}
			if (paragraphWidth < 0.0 || paragraphWidth > 3579139.4066666667)
			{
				throw new ArgumentOutOfRangeException("paragraphWidth", SR.Get("ParameterMustBeBetween", new object[]
				{
					0,
					3579139.4066666667
				}));
			}
			double num = 35791.39406666667;
			if (paragraphProperties.DefaultTextRunProperties.FontRenderingEmSize < 0.0 || paragraphProperties.DefaultTextRunProperties.FontRenderingEmSize > num)
			{
				throw new ArgumentOutOfRangeException("paragraphProperties.DefaultTextRunProperties.FontRenderingEmSize", SR.Get("ParameterMustBeBetween", new object[]
				{
					0,
					num
				}));
			}
			if (paragraphProperties.Indent > 3579139.4066666667)
			{
				throw new ArgumentOutOfRangeException("paragraphProperties.Indent", SR.Get("ParameterCannotBeGreaterThan", new object[]
				{
					3579139.4066666667
				}));
			}
			if (paragraphProperties.LineHeight > 3579139.4066666667)
			{
				throw new ArgumentOutOfRangeException("paragraphProperties.LineHeight", SR.Get("ParameterCannotBeGreaterThan", new object[]
				{
					3579139.4066666667
				}));
			}
			if (paragraphProperties.DefaultIncrementalTab < 0.0 || paragraphProperties.DefaultIncrementalTab > 3579139.4066666667)
			{
				throw new ArgumentOutOfRangeException("paragraphProperties.DefaultIncrementalTab", SR.Get("ParameterMustBeBetween", new object[]
				{
					0,
					3579139.4066666667
				}));
			}
		}

		// Token: 0x0600192A RID: 6442 RVA: 0x000D0770 File Offset: 0x000CED70
		internal static void VerifyCaretCharacterHit(CharacterHit characterHit, int cpFirst, int cchLength)
		{
			if (characterHit.FirstCharacterIndex < cpFirst || characterHit.FirstCharacterIndex > cpFirst + cchLength)
			{
				throw new ArgumentOutOfRangeException("cpFirst", SR.Get("ParameterMustBeBetween", new object[]
				{
					cpFirst,
					cpFirst + cchLength
				}));
			}
			if (characterHit.TrailingLength < 0)
			{
				throw new ArgumentOutOfRangeException("cchLength", SR.Get("ParameterCannotBeNegative"));
			}
		}

		// Token: 0x0600192B RID: 6443 RVA: 0x000D07E4 File Offset: 0x000CEDE4
		internal TextFormatterContext AcquireContext(object owner, IntPtr ploc)
		{
			Invariant.Assert(owner != null);
			TextFormatterContext textFormatterContext = null;
			int count = this._contextList.Count;
			int i;
			for (i = 0; i < count; i++)
			{
				textFormatterContext = this._contextList[i];
				if (ploc == IntPtr.Zero)
				{
					if (textFormatterContext.Owner == null)
					{
						break;
					}
				}
				else if (ploc == textFormatterContext.Ploc.Value)
				{
					break;
				}
			}
			if (i == count)
			{
				if (count != 0 && this._multipleContextProhibited)
				{
					throw new InvalidOperationException(SR.Get("TextFormatterReentranceProhibited"));
				}
				textFormatterContext = new TextFormatterContext();
				this._contextList.Add(textFormatterContext);
			}
			textFormatterContext.Owner = owner;
			return textFormatterContext;
		}

		// Token: 0x0600192C RID: 6444 RVA: 0x000D088C File Offset: 0x000CEE8C
		internal static MatrixTransform CreateAntiInversionTransform(InvertAxes inversion, double paragraphWidth, double lineHeight)
		{
			if (inversion == InvertAxes.None)
			{
				return null;
			}
			double num = 1.0;
			double num2 = 1.0;
			double offsetX = 0.0;
			double offsetY = 0.0;
			if ((inversion & InvertAxes.Horizontal) != InvertAxes.None)
			{
				num = -num;
				offsetX = paragraphWidth;
			}
			if ((inversion & InvertAxes.Vertical) != InvertAxes.None)
			{
				num2 = -num2;
				offsetY = lineHeight;
			}
			return new MatrixTransform(num, 0.0, 0.0, num2, offsetX, offsetY);
		}

		// Token: 0x0600192D RID: 6445 RVA: 0x000D08F8 File Offset: 0x000CEEF8
		internal static int CompareReal(double x, double y, double pixelsPerDip, TextFormattingMode mode)
		{
			double num = x;
			double num2 = y;
			if (mode == TextFormattingMode.Display)
			{
				num = TextFormatterImp.RoundDipForDisplayMode(x, pixelsPerDip);
				num2 = TextFormatterImp.RoundDipForDisplayMode(y, pixelsPerDip);
			}
			if (num > num2)
			{
				return 1;
			}
			if (num < num2)
			{
				return -1;
			}
			return 0;
		}

		// Token: 0x0600192E RID: 6446 RVA: 0x000D092A File Offset: 0x000CEF2A
		internal static double RoundDip(double value, double pixelsPerDip, TextFormattingMode textFormattingMode)
		{
			if (TextFormattingMode.Display == textFormattingMode)
			{
				return TextFormatterImp.RoundDipForDisplayMode(value, pixelsPerDip);
			}
			return value;
		}

		// Token: 0x0600192F RID: 6447 RVA: 0x000D0939 File Offset: 0x000CEF39
		internal static double RoundDipForDisplayMode(double value, double pixelsPerDip)
		{
			return TextFormatterImp.RoundDipForDisplayMode(value, pixelsPerDip, MidpointRounding.ToEven);
		}

		// Token: 0x06001930 RID: 6448 RVA: 0x000D0943 File Offset: 0x000CEF43
		private static double RoundDipForDisplayMode(double value, double pixelsPerDip, MidpointRounding midpointRounding)
		{
			return Math.Round(value * pixelsPerDip, midpointRounding) / pixelsPerDip;
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x000D0950 File Offset: 0x000CEF50
		internal static double RoundDipForDisplayModeJustifiedText(double value, double pixelsPerDip)
		{
			return TextFormatterImp.RoundDipForDisplayMode(value, pixelsPerDip, MidpointRounding.AwayFromZero);
		}

		// Token: 0x06001932 RID: 6450 RVA: 0x000D095A File Offset: 0x000CEF5A
		internal static double IdealToRealWithNoRounding(double i)
		{
			return i * 0.0033333333333333335;
		}

		// Token: 0x06001933 RID: 6451 RVA: 0x000D0968 File Offset: 0x000CEF68
		internal double IdealToReal(double i, double pixelsPerDip)
		{
			double num = TextFormatterImp.IdealToRealWithNoRounding(i);
			if (this._textFormattingMode == TextFormattingMode.Display)
			{
				num = TextFormatterImp.RoundDipForDisplayMode(num, pixelsPerDip);
			}
			if (i > 0.0)
			{
				num = Math.Max(num, 0.0033333333333333335);
			}
			return num;
		}

		// Token: 0x06001934 RID: 6452 RVA: 0x000D09AC File Offset: 0x000CEFAC
		internal static int RealToIdeal(double i)
		{
			int num = (int)Math.Round(i * TextFormatterImp.ToIdeal);
			if (i > 0.0)
			{
				num = Math.Max(num, 1);
			}
			return num;
		}

		// Token: 0x06001935 RID: 6453 RVA: 0x000D09DC File Offset: 0x000CEFDC
		internal static int RealToIdealFloor(double i)
		{
			int num = (int)Math.Floor(i * TextFormatterImp.ToIdeal);
			if (i > 0.0)
			{
				num = Math.Max(num, 1);
			}
			return num;
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06001936 RID: 6454 RVA: 0x000D0A0C File Offset: 0x000CF00C
		internal static double ToIdeal
		{
			get
			{
				return 300.0;
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06001937 RID: 6455 RVA: 0x000D0A17 File Offset: 0x000CF017
		internal GlyphingCache GlyphingCache
		{
			get
			{
				if (this._glyphingCache == null)
				{
					this._glyphingCache = new GlyphingCache(16);
				}
				return this._glyphingCache;
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06001938 RID: 6456 RVA: 0x000D0A34 File Offset: 0x000CF034
		internal TextAnalyzer TextAnalyzer
		{
			get
			{
				if (this._textAnalyzer == null)
				{
					this._textAnalyzer = DWriteFactory.Instance.CreateTextAnalyzer();
				}
				return this._textAnalyzer;
			}
		}

		// Token: 0x04000F84 RID: 3972
		private FrugalStructList<TextFormatterContext> _contextList;

		// Token: 0x04000F85 RID: 3973
		private bool _multipleContextProhibited;

		// Token: 0x04000F86 RID: 3974
		private GlyphingCache _glyphingCache;

		// Token: 0x04000F87 RID: 3975
		private TextFormattingMode _textFormattingMode;

		// Token: 0x04000F88 RID: 3976
		private TextAnalyzer _textAnalyzer;

		// Token: 0x04000F89 RID: 3977
		private const int MaxGlyphingCacheCapacity = 16;
	}
}
