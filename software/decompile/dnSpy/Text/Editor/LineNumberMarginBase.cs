using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;
using dnSpy.Contracts.Text.Editor.OptionsExtensionMethods;
using dnSpy.Text.Formatting;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000124 RID: 292
	internal abstract class LineNumberMarginBase : Canvas, IWpfTextViewMargin, ITextViewMargin, IDisposable
	{
		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x0002A782 File Offset: 0x00028982
		public bool Enabled
		{
			get
			{
				return this.wpfTextViewHost.TextView.Options.IsLineNumberMarginEnabled();
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000958 RID: 2392 RVA: 0x0002A799 File Offset: 0x00028999
		public double MarginSize
		{
			get
			{
				return base.ActualWidth;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000959 RID: 2393 RVA: 0x0002A7A1 File Offset: 0x000289A1
		public FrameworkElement VisualElement
		{
			get
			{
				return this;
			}
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x0002A7A4 File Offset: 0x000289A4
		protected LineNumberMarginBase(string marginName, IWpfTextViewHost wpfTextViewHost, IClassificationFormatMapService classificationFormatMapService, ITextFormatterProvider textFormatterProvider)
		{
			if (classificationFormatMapService == null)
			{
				throw new ArgumentNullException("classificationFormatMapService");
			}
			this.identityTagToLine = new Dictionary<object, LineNumberMarginBase.Line>();
			if (marginName == null)
			{
				throw new ArgumentNullException("marginName");
			}
			this.marginName = marginName;
			if (wpfTextViewHost == null)
			{
				throw new ArgumentNullException("wpfTextViewHost");
			}
			this.wpfTextViewHost = wpfTextViewHost;
			this.classificationFormatMap = classificationFormatMapService.GetClassificationFormatMap(wpfTextViewHost.TextView);
			this.textLayer = new LineNumberMarginBase.Layer();
			if (textFormatterProvider == null)
			{
				throw new ArgumentNullException("textFormatterProvider");
			}
			this.textFormatterProvider = textFormatterProvider;
			base.Children.Add(this.textLayer);
			wpfTextViewHost.TextView.Options.OptionChanged += this.Options_OptionChanged;
			base.IsVisibleChanged += this.LineNumberMargin_IsVisibleChanged;
			base.ClipToBounds = true;
			base.IsHitTestVisible = false;
			this.UpdateVisibility();
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x0002A884 File Offset: 0x00028A84
		private void UpdateVisibility()
		{
			base.Visibility = (this.Enabled ? Visibility.Visible : Visibility.Collapsed);
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x0002A898 File Offset: 0x00028A98
		public ITextViewMargin GetTextViewMargin(string marginName)
		{
			if (!StringComparer.OrdinalIgnoreCase.Equals(marginName, this.marginName))
			{
				return null;
			}
			return this;
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x0002A8B0 File Offset: 0x00028AB0
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "TextViewHost/LineNumberMargin")
			{
				this.UpdateVisibility();
				return;
			}
			if (this.Enabled && e.OptionId == "IWpfTextView/ForceClearTypeIfNeeded")
			{
				this.UpdateForceClearTypeIfNeeded();
				this.OnTextPropertiesChanged();
			}
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x0002A8FC File Offset: 0x00028AFC
		private void UpdateForceClearTypeIfNeeded()
		{
			TextFormattingUtilities.UpdateForceClearTypeIfNeeded(this, this.wpfTextViewHost.TextView.Options.IsForceClearTypeIfNeededEnabled(), this.classificationFormatMap);
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x0002A920 File Offset: 0x00028B20
		private void LineNumberMargin_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			if (base.Visibility == Visibility.Visible)
			{
				if (!this.hasRegisteredEvents)
				{
					this.RegisterEvents();
					Canvas.SetTop(this.textLayer, -this.wpfTextViewHost.TextView.ViewportTop);
					this.UpdateMaxLineDigits();
					this.UpdateLineNumberLayerSize();
					this.UpdateForceClearTypeIfNeeded();
					this.OnTextPropertiesChanged();
					this.UpdateLines(Array.Empty<ITextViewLine>(), Array.Empty<ITextViewLine>());
					return;
				}
			}
			else
			{
				if (this.hasRegisteredEvents)
				{
					this.UnregisterEvents();
				}
				this.ClearLines();
				this.defaultTextParagraphProperties = null;
				this.textFormatter = null;
			}
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x0002A9AA File Offset: 0x00028BAA
		protected void RefreshMargin()
		{
			if (base.Visibility == Visibility.Visible)
			{
				this.OnTextPropertiesChanged();
				this.UpdateLines(Array.Empty<ITextViewLine>(), Array.Empty<ITextViewLine>());
			}
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x0002A9CA File Offset: 0x00028BCA
		private void TextBuffer_ChangedLowPriority(object sender, TextContentChangedEventArgs e)
		{
			this.UpdateMaxLineDigits();
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x0002A9D4 File Offset: 0x00028BD4
		protected virtual int? GetMaxLineDigitsCore()
		{
			return null;
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x0002A9EA File Offset: 0x00028BEA
		private int DefaultGetMaxLineDigits()
		{
			return (int)Math.Log10((double)this.wpfTextViewHost.TextView.TextSnapshot.LineCount) + 1;
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x0002AA0C File Offset: 0x00028C0C
		private int GetMaxLineDigits()
		{
			int maxDigits = this.GetMaxLineDigitsCore() ?? this.DefaultGetMaxLineDigits();
			return Math.Max(4, maxDigits);
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x0002AA40 File Offset: 0x00028C40
		private void UpdateMaxLineDigits()
		{
			if (this.currentMaxLineDigits != this.GetMaxLineDigits())
			{
				this.OnTextPropertiesChanged();
			}
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x0002AA56 File Offset: 0x00028C56
		private void ClassificationFormatMap_ClassificationFormatMappingChanged(object sender, EventArgs e)
		{
			this.UpdateForceClearTypeIfNeeded();
			this.OnTextPropertiesChanged();
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x0002AA64 File Offset: 0x00028C64
		private void TextView_LayoutChanged(object sender, TextViewLayoutChangedEventArgs e)
		{
			if (this.useDisplayMode != this.wpfTextViewHost.TextView.FormattedLineSource.UseDisplayMode)
			{
				this.OnTextPropertiesChanged();
			}
			if (e.VerticalTranslation)
			{
				Canvas.SetTop(this.textLayer, -e.NewViewState.ViewportTop);
			}
			if (e.OldViewState.ViewportHeight != e.NewViewState.ViewportHeight)
			{
				this.UpdateLineNumberLayerSize();
			}
			this.UpdateLines(e.NewOrReformattedLines, e.TranslatedLines);
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0002AAE4 File Offset: 0x00028CE4
		private void UpdateLines(IList<ITextViewLine> newOrReformattedLines, IList<ITextViewLine> translatedLines)
		{
			if (this.wpfTextViewHost.IsClosed)
			{
				return;
			}
			IWpfTextViewLineCollection textViewLines = this.wpfTextViewHost.TextView.TextViewLines;
			if (textViewLines == null)
			{
				return;
			}
			foreach (ITextViewLine viewLine in newOrReformattedLines)
			{
				LineNumberMarginBase.Line line;
				if (this.identityTagToLine.TryGetValue(viewLine.IdentityTag, out line))
				{
					this.identityTagToLine.Remove(viewLine.IdentityTag);
					line.Dispose();
				}
			}
			foreach (ITextViewLine viewLine2 in translatedLines)
			{
				LineNumberMarginBase.Line line2;
				if (this.identityTagToLine.TryGetValue(viewLine2.IdentityTag, out line2))
				{
					this.identityTagToLine.Remove(viewLine2.IdentityTag);
					line2.Dispose();
				}
			}
			Dictionary<object, LineNumberMarginBase.Line> newDict = new Dictionary<object, LineNumberMarginBase.Line>();
			LineNumberMarginBase.LineNumberState lineNumberState = null;
			foreach (ITextViewLine viewLine3 in textViewLines)
			{
				int? lineNumber = this.GetLineNumber(viewLine3, ref lineNumberState);
				if (lineNumber != null)
				{
					LineNumberMarginBase.Line line3;
					if (!this.identityTagToLine.TryGetValue(viewLine3.IdentityTag, out line3))
					{
						goto IL_132;
					}
					int number = line3.Number;
					int? num = lineNumber;
					if (!(number == num.GetValueOrDefault() & num != null))
					{
						goto IL_132;
					}
					this.identityTagToLine.Remove(viewLine3.IdentityTag);
					IL_159:
					newDict[viewLine3.IdentityTag] = line3;
					continue;
					IL_132:
					line3 = this.CreateLine(viewLine3, lineNumberState, lineNumber.Value);
					goto IL_159;
				}
			}
			foreach (LineNumberMarginBase.Line line4 in this.identityTagToLine.Values)
			{
				line4.Dispose();
			}
			this.identityTagToLine = newDict;
			this.textLayer.UpdateLines(this.identityTagToLine.Values.ToArray<LineNumberMarginBase.Line>());
		}

		// Token: 0x06000969 RID: 2409
		protected abstract int? GetLineNumber(ITextViewLine viewLine, ref LineNumberMarginBase.LineNumberState state);

		// Token: 0x0600096A RID: 2410 RVA: 0x0002AD00 File Offset: 0x00028F00
		private string GetLineNumberString(int lineNumber)
		{
			return lineNumber.ToString(CultureInfo.CurrentUICulture.NumberFormat);
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x0002AD14 File Offset: 0x00028F14
		private LineNumberMarginBase.Line CreateLine(ITextViewLine viewLine, LineNumberMarginBase.LineNumberState lineNumberState, int lineNumber)
		{
			LineNumberMarginBase.LineNumberSource lineNumberSource = new LineNumberMarginBase.LineNumberSource(this.GetLineNumberString(lineNumber), this.GetLineNumberTextFormattingRunProperties(viewLine, lineNumberState, lineNumber));
			TextLine textLine = this.textFormatter.FormatLine(lineNumberSource, 0, 0.0, this.defaultTextParagraphProperties, null);
			return new LineNumberMarginBase.Line(lineNumber, textLine, this.lineNumberTextRight, viewLine.TextTop + viewLine.Baseline - textLine.TextBaseline);
		}

		// Token: 0x0600096C RID: 2412
		protected abstract TextFormattingRunProperties GetLineNumberTextFormattingRunProperties(ITextViewLine viewLine, LineNumberMarginBase.LineNumberState state, int lineNumber);

		// Token: 0x0600096D RID: 2413
		protected abstract TextFormattingRunProperties GetDefaultTextFormattingRunProperties();

		// Token: 0x0600096E RID: 2414 RVA: 0x0002AD76 File Offset: 0x00028F76
		protected virtual void OnTextPropertiesChangedCore()
		{
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x0002AD78 File Offset: 0x00028F78
		private void OnTextPropertiesChanged()
		{
			this.OnTextPropertiesChangedCore();
			this.useDisplayMode = this.wpfTextViewHost.TextView.FormattedLineSource.UseDisplayMode;
			TextFormattingMode textFormattingMode = this.useDisplayMode ? TextFormattingMode.Display : TextFormattingMode.Ideal;
			TextFormattingRunProperties defaultProps = this.GetDefaultTextFormattingRunProperties();
			if (defaultProps == null)
			{
				return;
			}
			Brush brush = defaultProps.BackgroundBrush ?? Brushes.Transparent;
			if (brush.CanFreeze)
			{
				brush.Freeze();
			}
			base.Background = brush;
			FormattedText ft = new FormattedText("8", defaultProps.CultureInfo, FlowDirection.LeftToRight, defaultProps.Typeface, defaultProps.FontRenderingEmSize, defaultProps.ForegroundBrush, null, textFormattingMode);
			this.currentMaxLineDigits = this.GetMaxLineDigits();
			int maxLineNumberValue = Math.Min(int.MaxValue, (int)(Math.Pow(10.0, (double)this.currentMaxLineDigits) - 1.0));
			string lineNumberString = this.GetLineNumberString(maxLineNumberValue);
			double width2 = ft.Width;
			double rightMarginWidth = ft.Width;
			double width = width2 + rightMarginWidth + ft.Width * (double)lineNumberString.Length;
			this.lineNumberTextRight = width - rightMarginWidth;
			base.Width = width;
			this.ClearLines();
			this.defaultTextParagraphProperties = new TextFormattingParagraphProperties(defaultProps);
			this.textFormatter = this.textFormatterProvider.Create(this.useDisplayMode);
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x0002AEAA File Offset: 0x000290AA
		protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
		{
			base.OnRenderSizeChanged(sizeInfo);
			if (this.Enabled)
			{
				this.UpdateLineNumberLayerSize();
			}
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x0002AEC1 File Offset: 0x000290C1
		private void UpdateLineNumberLayerSize()
		{
			this.textLayer.OnSizeChanged(base.ActualWidth, this.wpfTextViewHost.TextView.ViewportHeight);
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x0002AEE4 File Offset: 0x000290E4
		private void ClearLines()
		{
			foreach (LineNumberMarginBase.Line line in this.identityTagToLine.Values)
			{
				line.Dispose();
			}
			this.identityTagToLine.Clear();
			this.textLayer.Clear();
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x0002AF50 File Offset: 0x00029150
		protected virtual void RegisterEventsCore()
		{
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x0002AF52 File Offset: 0x00029152
		protected virtual void UnregisterEventsCore()
		{
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x0002AF54 File Offset: 0x00029154
		private void RegisterEvents()
		{
			if (this.hasRegisteredEvents)
			{
				return;
			}
			if (this.wpfTextViewHost.IsClosed)
			{
				return;
			}
			this.hasRegisteredEvents = true;
			this.RegisterEventsCore();
			this.classificationFormatMap.ClassificationFormatMappingChanged += this.ClassificationFormatMap_ClassificationFormatMappingChanged;
			this.wpfTextViewHost.TextView.TextBuffer.ChangedLowPriority += this.TextBuffer_ChangedLowPriority;
			this.wpfTextViewHost.TextView.LayoutChanged += this.TextView_LayoutChanged;
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x0002AFDC File Offset: 0x000291DC
		private void UnregisterEvents()
		{
			this.hasRegisteredEvents = false;
			this.UnregisterEventsCore();
			this.classificationFormatMap.ClassificationFormatMappingChanged -= this.ClassificationFormatMap_ClassificationFormatMappingChanged;
			this.wpfTextViewHost.TextView.TextBuffer.ChangedLowPriority -= this.TextBuffer_ChangedLowPriority;
			this.wpfTextViewHost.TextView.LayoutChanged -= this.TextView_LayoutChanged;
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x0002B04A File Offset: 0x0002924A
		protected virtual void DisposeCore()
		{
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x0002B04C File Offset: 0x0002924C
		public void Dispose()
		{
			this.DisposeCore();
			this.wpfTextViewHost.TextView.Options.OptionChanged -= this.Options_OptionChanged;
			base.IsVisibleChanged -= this.LineNumberMargin_IsVisibleChanged;
			this.UnregisterEvents();
			this.ClearLines();
			this.textLayer.Dispose();
		}

		// Token: 0x04000317 RID: 791
		private readonly string marginName;

		// Token: 0x04000318 RID: 792
		protected readonly IWpfTextViewHost wpfTextViewHost;

		// Token: 0x04000319 RID: 793
		private readonly ITextFormatterProvider textFormatterProvider;

		// Token: 0x0400031A RID: 794
		protected readonly IClassificationFormatMap classificationFormatMap;

		// Token: 0x0400031B RID: 795
		private readonly LineNumberMarginBase.Layer textLayer;

		// Token: 0x0400031C RID: 796
		private Dictionary<object, LineNumberMarginBase.Line> identityTagToLine;

		// Token: 0x0400031D RID: 797
		private TextParagraphProperties defaultTextParagraphProperties;

		// Token: 0x0400031E RID: 798
		private TextFormatter textFormatter;

		// Token: 0x0400031F RID: 799
		private bool useDisplayMode;

		// Token: 0x04000320 RID: 800
		private int currentMaxLineDigits;

		// Token: 0x04000321 RID: 801
		private double lineNumberTextRight;

		// Token: 0x04000322 RID: 802
		private bool hasRegisteredEvents;

		// Token: 0x020007ED RID: 2029
		protected class LineNumberState
		{
			// Token: 0x040018AE RID: 6318
			public ITextSnapshotLine SnapshotLine;
		}

		// Token: 0x020007EE RID: 2030
		private sealed class Line
		{
			// Token: 0x1700106E RID: 4206
			// (get) Token: 0x06003C24 RID: 15396 RVA: 0x000E8573 File Offset: 0x000E6773
			public int Number { get; }

			// Token: 0x06003C25 RID: 15397 RVA: 0x000E857C File Offset: 0x000E677C
			public Line(int number, TextLine textLine, double right, double top)
			{
				if (number <= 0)
				{
					throw new ArgumentOutOfRangeException("number");
				}
				this.Number = number;
				if (textLine == null)
				{
					throw new ArgumentNullException("textLine");
				}
				this.textLine = textLine;
				this.right = right;
				this.top = top;
			}

			// Token: 0x06003C26 RID: 15398 RVA: 0x000E85CC File Offset: 0x000E67CC
			public Visual GetOrCreateVisual()
			{
				if (this.drawingVisual == null)
				{
					this.drawingVisual = new DrawingVisual();
					DrawingContext dc = this.drawingVisual.RenderOpen();
					this.textLine.Draw(dc, new Point(this.right - this.textLine.Width, this.top), InvertAxes.None);
					dc.Close();
				}
				return this.drawingVisual;
			}

			// Token: 0x06003C27 RID: 15399 RVA: 0x000E862E File Offset: 0x000E682E
			public void Dispose()
			{
				this.drawingVisual = null;
				this.textLine.Dispose();
			}

			// Token: 0x040018B0 RID: 6320
			private readonly TextLine textLine;

			// Token: 0x040018B1 RID: 6321
			private readonly double right;

			// Token: 0x040018B2 RID: 6322
			private readonly double top;

			// Token: 0x040018B3 RID: 6323
			private DrawingVisual drawingVisual;
		}

		// Token: 0x020007EF RID: 2031
		private sealed class LineCollection : UIElement
		{
			// Token: 0x06003C28 RID: 15400 RVA: 0x000E8642 File Offset: 0x000E6842
			public LineCollection()
			{
				this.lines = new List<LineNumberMarginBase.LineCollection.LineInfo>();
			}

			// Token: 0x1700106F RID: 4207
			// (get) Token: 0x06003C29 RID: 15401 RVA: 0x000E8655 File Offset: 0x000E6855
			protected override int VisualChildrenCount
			{
				get
				{
					return this.lines.Count;
				}
			}

			// Token: 0x06003C2A RID: 15402 RVA: 0x000E8664 File Offset: 0x000E6864
			protected override Visual GetVisualChild(int index)
			{
				return this.lines[index].Visual;
			}

			// Token: 0x06003C2B RID: 15403 RVA: 0x000E8688 File Offset: 0x000E6888
			public void AddVisibleLines(LineNumberMarginBase.Line[] allVisibleLines)
			{
				HashSet<LineNumberMarginBase.Line> currentLinesHash = new HashSet<LineNumberMarginBase.Line>();
				foreach (LineNumberMarginBase.LineCollection.LineInfo info in this.lines)
				{
					currentLinesHash.Add(info.Line);
				}
				HashSet<LineNumberMarginBase.Line> newLinesHash = new HashSet<LineNumberMarginBase.Line>(allVisibleLines);
				foreach (LineNumberMarginBase.LineCollection.LineInfo info2 in this.lines)
				{
					if (!newLinesHash.Contains(info2.Line))
					{
						base.RemoveVisualChild(info2.Visual);
					}
				}
				this.lines.Clear();
				foreach (LineNumberMarginBase.Line line in allVisibleLines)
				{
					this.lines.Add(new LineNumberMarginBase.LineCollection.LineInfo(line));
					if (!currentLinesHash.Contains(line))
					{
						base.AddVisualChild(line.GetOrCreateVisual());
					}
				}
			}

			// Token: 0x040018B4 RID: 6324
			private readonly List<LineNumberMarginBase.LineCollection.LineInfo> lines;

			// Token: 0x02000C6F RID: 3183
			private readonly struct LineInfo
			{
				// Token: 0x17001349 RID: 4937
				// (get) Token: 0x06004CC4 RID: 19652 RVA: 0x0011473F File Offset: 0x0011293F
				public LineNumberMarginBase.Line Line { get; }

				// Token: 0x1700134A RID: 4938
				// (get) Token: 0x06004CC5 RID: 19653 RVA: 0x00114747 File Offset: 0x00112947
				public Visual Visual { get; }

				// Token: 0x06004CC6 RID: 19654 RVA: 0x0011474F File Offset: 0x0011294F
				public LineInfo(LineNumberMarginBase.Line line)
				{
					this.Line = line;
					this.Visual = line.GetOrCreateVisual();
				}
			}
		}

		// Token: 0x020007F0 RID: 2032
		private sealed class Layer : Canvas
		{
			// Token: 0x06003C2C RID: 15404 RVA: 0x000E8798 File Offset: 0x000E6998
			public Layer()
			{
				this.lineCollection = new LineNumberMarginBase.LineCollection();
				base.Children.Add(this.lineCollection);
			}

			// Token: 0x06003C2D RID: 15405 RVA: 0x000E87C0 File Offset: 0x000E69C0
			public void OnSizeChanged(double width, double height)
			{
				if (base.Width != width || base.Height != height)
				{
					base.Width = width;
					base.Height = height;
					base.VisualScrollableAreaClip = new Rect?(new Rect(0.0, 0.0, base.Width, base.Height));
				}
			}

			// Token: 0x06003C2E RID: 15406 RVA: 0x000E881B File Offset: 0x000E6A1B
			public void Clear()
			{
				this.lineCollection.AddVisibleLines(Array.Empty<LineNumberMarginBase.Line>());
			}

			// Token: 0x06003C2F RID: 15407 RVA: 0x000E882D File Offset: 0x000E6A2D
			public void UpdateLines(LineNumberMarginBase.Line[] lines)
			{
				this.lineCollection.AddVisibleLines(lines);
			}

			// Token: 0x06003C30 RID: 15408 RVA: 0x000E883B File Offset: 0x000E6A3B
			public void Dispose()
			{
				this.Clear();
			}

			// Token: 0x040018B5 RID: 6325
			private readonly LineNumberMarginBase.LineCollection lineCollection;
		}

		// Token: 0x020007F1 RID: 2033
		private sealed class LineNumberSource : TextSource
		{
			// Token: 0x06003C31 RID: 15409 RVA: 0x000E8843 File Offset: 0x000E6A43
			public LineNumberSource(string text, TextRunProperties textRunProperties)
			{
				if (text == null)
				{
					throw new ArgumentNullException("text");
				}
				this.text = text;
				if (textRunProperties == null)
				{
					throw new ArgumentNullException("textRunProperties");
				}
				this.textRunProperties = textRunProperties;
			}

			// Token: 0x06003C32 RID: 15410 RVA: 0x000E8877 File Offset: 0x000E6A77
			public override TextSpan<CultureSpecificCharacterBufferRange> GetPrecedingText(int textSourceCharacterIndexLimit)
			{
				return new TextSpan<CultureSpecificCharacterBufferRange>(0, new CultureSpecificCharacterBufferRange(CultureInfo.CurrentUICulture, new CharacterBufferRange(string.Empty, 0, 0)));
			}

			// Token: 0x06003C33 RID: 15411 RVA: 0x000E8895 File Offset: 0x000E6A95
			public override int GetTextEffectCharacterIndexFromTextSourceCharacterIndex(int textSourceCharacterIndex)
			{
				return textSourceCharacterIndex;
			}

			// Token: 0x06003C34 RID: 15412 RVA: 0x000E8898 File Offset: 0x000E6A98
			public override TextRun GetTextRun(int textSourceCharacterIndex)
			{
				if (textSourceCharacterIndex < 0)
				{
					throw new ArgumentOutOfRangeException("textSourceCharacterIndex");
				}
				if (textSourceCharacterIndex >= this.text.Length)
				{
					return LineNumberMarginBase.LineNumberSource.endOfLine;
				}
				return new TextCharacters(this.text, textSourceCharacterIndex, this.text.Length - textSourceCharacterIndex, this.textRunProperties);
			}

			// Token: 0x040018B6 RID: 6326
			private readonly string text;

			// Token: 0x040018B7 RID: 6327
			private readonly TextRunProperties textRunProperties;

			// Token: 0x040018B8 RID: 6328
			private static readonly TextEndOfLine endOfLine = new TextEndOfLine(1);
		}
	}
}
