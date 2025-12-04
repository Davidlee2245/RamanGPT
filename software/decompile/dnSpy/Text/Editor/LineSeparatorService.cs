using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Contracts.Text.Editor.OptionsExtensionMethods;
using dnSpy.Text.WPF;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000128 RID: 296
	internal sealed class LineSeparatorService
	{
		// Token: 0x0600097E RID: 2430 RVA: 0x0002B138 File Offset: 0x00029338
		public LineSeparatorService(IWpfTextView wpfTextView, IViewTagAggregatorFactoryService viewTagAggregatorFactoryService, IEditorFormatMapService editorFormatMapService)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			this.wpfTextView = wpfTextView;
			if (viewTagAggregatorFactoryService == null)
			{
				throw new ArgumentNullException("viewTagAggregatorFactoryService");
			}
			this.viewTagAggregatorFactoryService = viewTagAggregatorFactoryService;
			if (editorFormatMapService == null)
			{
				throw new ArgumentNullException("editorFormatMapService");
			}
			this.editorFormatMapService = editorFormatMapService;
			this.lineSeparatorElements = new List<LineSeparatorService.LineSeparatorElement>();
			this.usedLines = new HashSet<object>();
			this.onRemovedDelegate = new AdornmentRemovedCallback(this.OnRemoved);
			wpfTextView.Closed += this.WpfTextView_Closed;
			wpfTextView.Options.OptionChanged += this.Options_OptionChanged;
			this.UpdateLineSeparator();
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x0002B1E4 File Offset: 0x000293E4
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "ITextView/LineSeparators")
			{
				this.UpdateLineSeparator();
			}
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x0002B200 File Offset: 0x00029400
		private void UpdateLineSeparator()
		{
			if (!this.wpfTextView.Options.IsLineSeparatorEnabled())
			{
				this.DisposeTagAggregator();
				this.wpfTextView.LayoutChanged -= this.WpfTextView_LayoutChanged;
				if (this.editorFormatMap != null)
				{
					this.editorFormatMap.FormatMappingChanged -= this.EditorFormatMap_FormatMappingChanged;
				}
				this.RemoveAllLineSeparatorElements();
				return;
			}
			if (this.tagAggregator != null)
			{
				throw new InvalidOperationException();
			}
			if (this.adornmentLayer == null)
			{
				this.adornmentLayer = this.wpfTextView.GetAdornmentLayer("dnSpy-LineSeparator");
			}
			if (this.editorFormatMap == null)
			{
				this.editorFormatMap = this.editorFormatMapService.GetEditorFormatMap(this.wpfTextView);
			}
			this.tagAggregator = this.viewTagAggregatorFactoryService.CreateTagAggregator<ILineSeparatorTag>(this.wpfTextView);
			this.tagAggregator.BatchedTagsChanged += this.TagAggregator_BatchedTagsChanged;
			this.wpfTextView.LayoutChanged += this.WpfTextView_LayoutChanged;
			this.editorFormatMap.FormatMappingChanged += this.EditorFormatMap_FormatMappingChanged;
			this.UpdateLineSeparatorBrush();
			this.UpdateRange(new NormalizedSnapshotSpanCollection(this.wpfTextView.TextViewLines.FormattedSpan));
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x0002B32D File Offset: 0x0002952D
		private void EditorFormatMap_FormatMappingChanged(object sender, FormatItemsEventArgs e)
		{
			if (e.ChangedItems.Contains("LineSeparator"))
			{
				this.UpdateLineSeparatorBrush();
			}
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x0002B348 File Offset: 0x00029548
		private void UpdateLineSeparatorBrush()
		{
			if (this.editorFormatMap == null)
			{
				return;
			}
			Brush brush = ResourceDictionaryUtilities.GetForegroundBrush(this.editorFormatMap.GetProperties("LineSeparator"), null);
			if (brush == null)
			{
				brush = new SolidColorBrush(Color.FromRgb(165, 165, 165));
			}
			if (brush.CanFreeze)
			{
				brush.Freeze();
			}
			if (!BrushComparer.Equals(this.lineSeparatorBrush, brush))
			{
				this.lineSeparatorBrush = brush;
				this.UpdateLineSeparatorElementsForeground();
			}
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x0002B3BC File Offset: 0x000295BC
		private void UpdateLineSeparatorElementsForeground()
		{
			foreach (LineSeparatorService.LineSeparatorElement lineSeparatorElement in this.lineSeparatorElements)
			{
				lineSeparatorElement.Brush = this.lineSeparatorBrush;
			}
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x0002B414 File Offset: 0x00029614
		private void TagAggregator_BatchedTagsChanged(object sender, BatchedTagsChangedEventArgs e)
		{
			this.wpfTextView.VisualElement.Dispatcher.VerifyAccess();
			if (this.wpfTextView.IsClosed || this.tagAggregator != sender)
			{
				return;
			}
			List<SnapshotSpan> intersectionSpans = null;
			IWpfTextViewLineCollection textViewLines = this.wpfTextView.TextViewLines;
			foreach (IMappingSpan mappingSpan in e.Spans)
			{
				foreach (SnapshotSpan span in mappingSpan.GetSpans(this.wpfTextView.TextSnapshot))
				{
					SnapshotSpan? intersection = textViewLines.FormattedSpan.Intersection(span);
					if (intersection != null)
					{
						if (intersectionSpans == null)
						{
							intersectionSpans = new List<SnapshotSpan>();
						}
						ITextSnapshotLine lineStart = intersection.Value.Start.GetContainingLine();
						ITextSnapshotLine lineEnd;
						if (intersection.Value.End <= lineStart.EndIncludingLineBreak)
						{
							lineEnd = lineStart;
						}
						else
						{
							lineEnd = intersection.Value.End.GetContainingLine();
						}
						intersectionSpans.Add(new SnapshotSpan(lineStart.Start, lineEnd.EndIncludingLineBreak));
					}
				}
			}
			if (intersectionSpans != null)
			{
				this.UpdateRange(new NormalizedSnapshotSpanCollection(intersectionSpans));
			}
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x0002B590 File Offset: 0x00029790
		private void UpdateRange(NormalizedSnapshotSpanCollection spans)
		{
			if (spans.Count == 1 && spans[0].Start.Position == 0 && spans[0].Length == spans[0].Snapshot.Length)
			{
				this.RemoveAllLineSeparatorElements();
			}
			else
			{
				this.RemoveLineSeparatorElements(spans);
			}
			this.AddLineSeparatorElements(spans);
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x0002B5FA File Offset: 0x000297FA
		private void RemoveAllLineSeparatorElements()
		{
			this.lineSeparatorElements.Clear();
			this.usedLines.Clear();
			IAdornmentLayer adornmentLayer = this.adornmentLayer;
			if (adornmentLayer == null)
			{
				return;
			}
			adornmentLayer.RemoveAllAdornments();
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x0002B624 File Offset: 0x00029824
		private void RemoveLineSeparatorElements(NormalizedSnapshotSpanCollection spans)
		{
			if (this.adornmentLayer == null)
			{
				return;
			}
			for (int i = this.lineSeparatorElements.Count - 1; i >= 0; i--)
			{
				LineSeparatorService.LineSeparatorElement lineSeparatorElement = this.lineSeparatorElements[i];
				if (spans.IntersectsWith(lineSeparatorElement.Span))
				{
					this.adornmentLayer.RemoveAdornment(lineSeparatorElement);
				}
			}
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x0002B67C File Offset: 0x0002987C
		private void AddLineSeparatorElements(NormalizedSnapshotSpanCollection spans)
		{
			IWpfTextViewLineCollection textViewLines = this.wpfTextView.TextViewLines;
			SnapshotPoint start = textViewLines[0].Start.GetContainingLine().Start;
			SnapshotPoint end = textViewLines[textViewLines.Count - 1].End.GetContainingLine().EndIncludingLineBreak;
			SnapshotSpan fullSpan = new SnapshotSpan(start, end);
			foreach (IMappingTagSpan<ILineSeparatorTag> tag in this.tagAggregator.GetTags(spans))
			{
				if (tag.Tag != null)
				{
					foreach (SnapshotSpan span in tag.Span.GetSpans(this.wpfTextView.TextSnapshot))
					{
						if (span.IntersectsWith(fullSpan))
						{
							LineSeparatorService.LineSeparatorElement lineSeparatorElement = this.TryCreateLineSeparatorElement(span, tag.Tag);
							if (lineSeparatorElement != null && this.adornmentLayer.AddAdornment(AdornmentPositioningBehavior.TextRelative, new SnapshotSpan?(lineSeparatorElement.Span), null, lineSeparatorElement, this.onRemovedDelegate))
							{
								this.lineSeparatorElements.Add(lineSeparatorElement);
								this.usedLines.Add(lineSeparatorElement.LineIdentityTag);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x0002B7DC File Offset: 0x000299DC
		private LineSeparatorService.LineSeparatorElement TryCreateLineSeparatorElement(SnapshotSpan span, ILineSeparatorTag tag)
		{
			if (tag == null)
			{
				return null;
			}
			IWpfTextViewLine line = this.wpfTextView.TextViewLines.GetTextViewLineContainingBufferPosition(span.Start.TranslateTo(this.wpfTextView.TextSnapshot, PointTrackingMode.Negative));
			if (line == null)
			{
				return null;
			}
			if (tag.IsPhysicalLine)
			{
				while (!line.IsLastTextViewLineForSnapshotLine)
				{
					line = this.wpfTextView.TextViewLines.GetTextViewLineContainingBufferPosition(line.GetPointAfterLineBreak());
					if (line == null)
					{
						return null;
					}
				}
			}
			object lineIdentityTag = line.IdentityTag;
			if (this.usedLines.Contains(lineIdentityTag))
			{
				return null;
			}
			double yBottom = line.TextBottom + 1.0;
			LineSeparatorService.LineSeparatorElement elem = new LineSeparatorService.LineSeparatorElement(new SnapshotSpan(line.Extent.Start, 0), yBottom, this.wpfTextView.ViewportWidth, this.lineSeparatorBrush, lineIdentityTag);
			Canvas.SetTop(elem, elem.Y);
			return elem;
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x0002B8B4 File Offset: 0x00029AB4
		private void OnRemoved(object tag, UIElement element)
		{
			LineSeparatorService.LineSeparatorElement lineSepElem = (LineSeparatorService.LineSeparatorElement)element;
			this.lineSeparatorElements.Remove(lineSepElem);
			this.usedLines.Remove(lineSepElem.LineIdentityTag);
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x0002B8E8 File Offset: 0x00029AE8
		private void WpfTextView_LayoutChanged(object sender, TextViewLayoutChangedEventArgs e)
		{
			this.UpdateLines(e.NewOrReformattedLines);
			if (e.HorizontalTranslation)
			{
				foreach (LineSeparatorService.LineSeparatorElement element in this.lineSeparatorElements)
				{
					Canvas.SetLeft(element, e.NewViewState.ViewportLeft);
				}
			}
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x0002B958 File Offset: 0x00029B58
		private void UpdateLines(IList<ITextViewLine> newOrReformattedLines)
		{
			if (newOrReformattedLines.Count == this.wpfTextView.TextViewLines.Count)
			{
				this.RemoveAllLineSeparatorElements();
			}
			List<SnapshotSpan> lineSpans = new List<SnapshotSpan>();
			ITextSnapshotLine snapshotLine = null;
			foreach (ITextViewLine line in newOrReformattedLines)
			{
				if (snapshotLine == null || line.Start < snapshotLine.Start || line.EndIncludingLineBreak > snapshotLine.EndIncludingLineBreak)
				{
					snapshotLine = line.Start.GetContainingLine();
					lineSpans.Add(snapshotLine.Extent);
				}
			}
			NormalizedSnapshotSpanCollection spans = new NormalizedSnapshotSpanCollection(lineSpans);
			this.UpdateRange(spans);
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x0002BA20 File Offset: 0x00029C20
		private void DisposeTagAggregator()
		{
			if (this.tagAggregator != null)
			{
				this.tagAggregator.BatchedTagsChanged -= this.TagAggregator_BatchedTagsChanged;
				this.tagAggregator.Dispose();
				this.tagAggregator = null;
			}
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x0002BA54 File Offset: 0x00029C54
		private void WpfTextView_Closed(object sender, EventArgs e)
		{
			this.RemoveAllLineSeparatorElements();
			this.wpfTextView.Closed -= this.WpfTextView_Closed;
			this.wpfTextView.Options.OptionChanged -= this.Options_OptionChanged;
			this.wpfTextView.LayoutChanged -= this.WpfTextView_LayoutChanged;
			if (this.editorFormatMap != null)
			{
				this.editorFormatMap.FormatMappingChanged -= this.EditorFormatMap_FormatMappingChanged;
			}
			this.DisposeTagAggregator();
		}

		// Token: 0x04000326 RID: 806
		[Export(typeof(AdornmentLayerDefinition))]
		[Name("dnSpy-LineSeparator")]
		[Order(After = "dnSpy-BottomLayer", Before = "dnSpy-TopLayer")]
		[Order(After = "SelectionAndProvisionHighlight", Before = "Squiggle")]
		private static AdornmentLayerDefinition theAdornmentLayerDefinition;

		// Token: 0x04000327 RID: 807
		private readonly IWpfTextView wpfTextView;

		// Token: 0x04000328 RID: 808
		private readonly IViewTagAggregatorFactoryService viewTagAggregatorFactoryService;

		// Token: 0x04000329 RID: 809
		private readonly IEditorFormatMapService editorFormatMapService;

		// Token: 0x0400032A RID: 810
		private readonly List<LineSeparatorService.LineSeparatorElement> lineSeparatorElements;

		// Token: 0x0400032B RID: 811
		private readonly HashSet<object> usedLines;

		// Token: 0x0400032C RID: 812
		private IEditorFormatMap editorFormatMap;

		// Token: 0x0400032D RID: 813
		private IAdornmentLayer adornmentLayer;

		// Token: 0x0400032E RID: 814
		private ITagAggregator<ILineSeparatorTag> tagAggregator;

		// Token: 0x0400032F RID: 815
		private Brush lineSeparatorBrush;

		// Token: 0x04000330 RID: 816
		private readonly AdornmentRemovedCallback onRemovedDelegate;

		// Token: 0x020007F3 RID: 2035
		private sealed class LineSeparatorElement : Border
		{
			// Token: 0x17001070 RID: 4208
			// (get) Token: 0x06003C38 RID: 15416 RVA: 0x000E891F File Offset: 0x000E6B1F
			// (set) Token: 0x06003C39 RID: 15417 RVA: 0x000E8927 File Offset: 0x000E6B27
			public Brush Brush
			{
				get
				{
					return base.BorderBrush;
				}
				set
				{
					base.BorderBrush = value;
				}
			}

			// Token: 0x17001071 RID: 4209
			// (get) Token: 0x06003C3A RID: 15418 RVA: 0x000E8930 File Offset: 0x000E6B30
			public SnapshotSpan Span { get; }

			// Token: 0x17001072 RID: 4210
			// (get) Token: 0x06003C3B RID: 15419 RVA: 0x000E8938 File Offset: 0x000E6B38
			public double Y { get; }

			// Token: 0x17001073 RID: 4211
			// (get) Token: 0x06003C3C RID: 15420 RVA: 0x000E8940 File Offset: 0x000E6B40
			public object LineIdentityTag { get; }

			// Token: 0x06003C3D RID: 15421 RVA: 0x000E8948 File Offset: 0x000E6B48
			public LineSeparatorElement(SnapshotSpan span, double yBottom, double width, Brush brush, object lineIdentityTag)
			{
				if (span.Snapshot == null)
				{
					throw new ArgumentException();
				}
				this.Span = span;
				this.Y = yBottom - 1.0;
				base.BorderThickness = new Thickness(0.0, 0.0, 0.0, 1.0);
				base.Width = width;
				this.Brush = brush;
				this.LineIdentityTag = lineIdentityTag;
			}

			// Token: 0x040018BE RID: 6334
			private const double HEIGHT = 1.0;
		}
	}
}
