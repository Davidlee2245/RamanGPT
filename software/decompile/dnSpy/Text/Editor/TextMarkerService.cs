using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using dnSpy.Text.WPF;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200015D RID: 349
	internal sealed class TextMarkerService
	{
		// Token: 0x06000B85 RID: 2949 RVA: 0x00035454 File Offset: 0x00033654
		public TextMarkerService(IWpfTextView wpfTextView, ITagAggregator<ITextMarkerTag> tagAggregator, IEditorFormatMap editorFormatMap)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			this.wpfTextView = wpfTextView;
			if (tagAggregator == null)
			{
				throw new ArgumentNullException("tagAggregator");
			}
			this.tagAggregator = tagAggregator;
			if (editorFormatMap == null)
			{
				throw new ArgumentNullException("editorFormatMap");
			}
			this.editorFormatMap = editorFormatMap;
			this.textMarkerAdornmentLayer = wpfTextView.GetAdornmentLayer("TextMarker");
			this.negativeTextMarkerAdornmentLayer = wpfTextView.GetAdornmentLayer("negativetextmarkerlayer");
			this.markerElements = new List<TextMarkerService.MarkerElement>();
			this.useReducedOpacityForHighContrast = wpfTextView.Options.GetOptionValue<bool>(DefaultWpfViewOptions.UseReducedOpacityForHighContrastOptionId);
			this.isInContrastMode = wpfTextView.Options.IsInContrastMode();
			this.onRemovedDelegate = new AdornmentRemovedCallback(this.OnRemoved);
			wpfTextView.Closed += this.WpfTextView_Closed;
			wpfTextView.LayoutChanged += this.WpfTextView_LayoutChanged;
			wpfTextView.Options.OptionChanged += this.Options_OptionChanged;
			tagAggregator.BatchedTagsChanged += this.TagAggregator_BatchedTagsChanged;
			editorFormatMap.FormatMappingChanged += this.EditorFormatMap_FormatMappingChanged;
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x00035570 File Offset: 0x00033770
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "UseReducedOpacityForHighContrast")
			{
				bool shouldUseHighContrastOpacity = this.ShouldUseHighContrastOpacity;
				this.useReducedOpacityForHighContrast = this.wpfTextView.Options.GetOptionValue<bool>(DefaultWpfViewOptions.UseReducedOpacityForHighContrastOptionId);
				if (shouldUseHighContrastOpacity != this.ShouldUseHighContrastOpacity)
				{
					this.RefreshExistingMarkers();
					return;
				}
			}
			else if (e.OptionId == "TextViewHost/IsInContrastMode")
			{
				bool shouldUseHighContrastOpacity2 = this.ShouldUseHighContrastOpacity;
				this.isInContrastMode = this.wpfTextView.Options.IsInContrastMode();
				if (shouldUseHighContrastOpacity2 != this.ShouldUseHighContrastOpacity)
				{
					this.RefreshExistingMarkers();
				}
			}
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x000355FC File Offset: 0x000337FC
		private void EditorFormatMap_FormatMappingChanged(object sender, FormatItemsEventArgs e)
		{
			if (this.markerElements.Count == 0)
			{
				return;
			}
			bool refresh = false;
			if (e.ChangedItems.Count > 50)
			{
				refresh = true;
			}
			if (!refresh)
			{
				HashSet<string> hash = new HashSet<string>(StringComparer.Ordinal);
				foreach (TextMarkerService.MarkerElement elem in this.markerElements)
				{
					hash.Add(elem.Type);
				}
				foreach (string s in e.ChangedItems)
				{
					if (hash.Contains(s))
					{
						refresh = true;
						break;
					}
				}
			}
			if (refresh)
			{
				this.RefreshExistingMarkers();
			}
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x000356DC File Offset: 0x000338DC
		private void RefreshExistingMarkers()
		{
			foreach (TextMarkerService.MarkerElement markerElement in this.markerElements)
			{
				ResourceDictionary props = this.editorFormatMap.GetProperties(markerElement.Type);
				markerElement.BackgroundBrush = this.GetBackgroundBrush(props);
				markerElement.Pen = this.GetPen(props);
				int zIndex = (props["MarkerFormatDefinition/ZOrderId"] as int?).GetValueOrDefault();
				if (markerElement.ZIndex != zIndex)
				{
					this.UpdateRange(new NormalizedSnapshotSpanCollection(this.wpfTextView.TextViewLines.FormattedSpan));
					break;
				}
			}
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x0003579C File Offset: 0x0003399C
		private void TagAggregator_BatchedTagsChanged(object sender, BatchedTagsChangedEventArgs e)
		{
			if (this.wpfTextView.IsClosed)
			{
				return;
			}
			this.wpfTextView.VisualElement.Dispatcher.VerifyAccess();
			List<SnapshotSpan> intersectionSpans = null;
			foreach (IMappingSpan mappingSpan in e.Spans)
			{
				foreach (SnapshotSpan span in mappingSpan.GetSpans(this.wpfTextView.TextSnapshot))
				{
					SnapshotSpan? intersection = this.wpfTextView.TextViewLines.FormattedSpan.Intersection(span);
					if (intersection != null)
					{
						if (intersectionSpans == null)
						{
							intersectionSpans = new List<SnapshotSpan>();
						}
						intersectionSpans.Add(intersection.Value);
					}
				}
			}
			if (intersectionSpans != null)
			{
				this.UpdateRange(new NormalizedSnapshotSpanCollection(intersectionSpans));
			}
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x00035890 File Offset: 0x00033A90
		private void RemoveMarkerElements(NormalizedSnapshotSpanCollection spans)
		{
			if (spans.Count == 0)
			{
				return;
			}
			for (int i = this.markerElements.Count - 1; i >= 0; i--)
			{
				TextMarkerService.MarkerElement markerElement = this.markerElements[i];
				if (spans.IntersectsWith(markerElement.Span))
				{
					((markerElement.ZIndex < 0) ? this.negativeTextMarkerAdornmentLayer : this.textMarkerAdornmentLayer).RemoveAdornment(markerElement);
				}
			}
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x000358F8 File Offset: 0x00033AF8
		private void AddMarkerElements(NormalizedSnapshotSpanCollection spans)
		{
			foreach (IMappingTagSpan<ITextMarkerTag> tag in this.tagAggregator.GetTags(spans))
			{
				ITextMarkerTag tag2 = tag.Tag;
				if (((tag2 != null) ? tag2.Type : null) != null)
				{
					foreach (SnapshotSpan span in tag.Span.GetSpans(this.wpfTextView.TextSnapshot))
					{
						if (span.IntersectsWith(this.wpfTextView.TextViewLines.FormattedSpan))
						{
							TextMarkerService.MarkerElement markerElement = this.TryCreateMarkerElement(span, tag.Tag);
							if (markerElement != null && ((markerElement.ZIndex < 0) ? this.negativeTextMarkerAdornmentLayer : this.textMarkerAdornmentLayer).AddAdornment(AdornmentPositioningBehavior.TextRelative, new SnapshotSpan?(markerElement.Span), null, markerElement, this.onRemovedDelegate))
							{
								this.markerElements.Add(markerElement);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x00035A14 File Offset: 0x00033C14
		private void OnRemoved(object tag, UIElement element)
		{
			this.markerElements.Remove((TextMarkerService.MarkerElement)element);
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x00035A28 File Offset: 0x00033C28
		private void UpdateRange(NormalizedSnapshotSpanCollection spans)
		{
			if (spans.Count == 1 && spans[0].Start.Position == 0 && spans[0].Length == spans[0].Snapshot.Length)
			{
				this.RemoveAllMarkerElements();
			}
			else
			{
				this.RemoveMarkerElements(spans);
			}
			this.AddMarkerElements(spans);
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x00035A92 File Offset: 0x00033C92
		private void RemoveAllMarkerElements()
		{
			this.markerElements.Clear();
			this.negativeTextMarkerAdornmentLayer.RemoveAllAdornments();
			this.textMarkerAdornmentLayer.RemoveAllAdornments();
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000B8F RID: 2959 RVA: 0x00035AB5 File Offset: 0x00033CB5
		private bool ShouldUseHighContrastOpacity
		{
			get
			{
				return this.useReducedOpacityForHighContrast && this.isInContrastMode;
			}
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x00035AC8 File Offset: 0x00033CC8
		private Brush GetBackgroundBrush(ResourceDictionary props)
		{
			object obj = props["BackgroundColor"];
			Brush newBrush;
			if (obj is Color)
			{
				Color color = (Color)obj;
				newBrush = new SolidColorBrush(color);
				newBrush.Opacity = 0.8;
				newBrush.Freeze();
			}
			else
			{
				SolidColorBrush scBrush = props["Background"] as SolidColorBrush;
				if (scBrush != null)
				{
					newBrush = new SolidColorBrush(scBrush.Color);
					newBrush.Opacity = 0.8;
					newBrush.Freeze();
				}
				else
				{
					Brush fillBrush = props["MarkerFormatDefinition/FillId"] as Brush;
					if (fillBrush != null)
					{
						newBrush = fillBrush;
						if (newBrush.CanFreeze)
						{
							newBrush.Freeze();
						}
					}
					else
					{
						newBrush = new SolidColorBrush(Colors.DarkGray);
						newBrush.Opacity = 0.8;
						newBrush.Freeze();
					}
				}
			}
			if (this.ShouldUseHighContrastOpacity)
			{
				newBrush = newBrush.Clone();
				newBrush.Opacity = 0.5;
				if (newBrush.CanFreeze)
				{
					newBrush.Freeze();
				}
			}
			return newBrush;
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x00035BC0 File Offset: 0x00033DC0
		private Pen GetPen(ResourceDictionary props)
		{
			object obj = props["ForegroundColor"];
			Pen newPen;
			if (obj is Color)
			{
				Color color = (Color)obj;
				SolidColorBrush solidColorBrush = new SolidColorBrush(color);
				solidColorBrush.Freeze();
				newPen = new Pen(solidColorBrush, 0.5);
				newPen.Freeze();
			}
			else
			{
				SolidColorBrush scBrush = props["Foreground"] as SolidColorBrush;
				if (scBrush != null)
				{
					if (scBrush.CanFreeze)
					{
						scBrush.Freeze();
					}
					newPen = new Pen(scBrush, 0.5);
					newPen.Freeze();
				}
				else if ((newPen = (props["MarkerFormatDefinition/BorderId"] as Pen)) != null && newPen.CanFreeze)
				{
					newPen.Freeze();
				}
			}
			return newPen;
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x00035C68 File Offset: 0x00033E68
		private TextMarkerService.MarkerElement TryCreateMarkerElement(SnapshotSpan span, ITextMarkerTag tag)
		{
			Geometry geo = this.wpfTextView.TextViewLines.GetMarkerGeometry(span);
			if (geo == null)
			{
				return null;
			}
			string type = tag.Type ?? string.Empty;
			ResourceDictionary props = this.editorFormatMap.GetProperties(type);
			int zIndex = (props["MarkerFormatDefinition/ZOrderId"] as int?).GetValueOrDefault();
			return new TextMarkerService.MarkerElement(span, type, zIndex, geo)
			{
				BackgroundBrush = this.GetBackgroundBrush(props),
				Pen = this.GetPen(props)
			};
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x00035CEB File Offset: 0x00033EEB
		private void WpfTextView_LayoutChanged(object sender, TextViewLayoutChangedEventArgs e)
		{
			this.UpdateLines(e.NewOrReformattedLines, e.OldSnapshot, e.NewSnapshot);
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x00035D08 File Offset: 0x00033F08
		private void UpdateLines(IList<ITextViewLine> newOrReformattedLines, ITextSnapshot oldSnapshot, ITextSnapshot newSnapshot)
		{
			if (newOrReformattedLines.Count == this.wpfTextView.TextViewLines.Count)
			{
				this.RemoveAllMarkerElements();
			}
			if (oldSnapshot != newSnapshot)
			{
				foreach (TextMarkerService.MarkerElement markerElement in this.markerElements)
				{
					markerElement.AdvanceSnapshot(newSnapshot);
				}
			}
			List<SnapshotSpan> lineSpans = new List<SnapshotSpan>();
			foreach (ITextViewLine line in newOrReformattedLines)
			{
				lineSpans.Add(line.ExtentIncludingLineBreak);
			}
			NormalizedSnapshotSpanCollection spans = new NormalizedSnapshotSpanCollection(lineSpans);
			this.UpdateRange(spans);
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x00035DD0 File Offset: 0x00033FD0
		private void WpfTextView_Closed(object sender, EventArgs e)
		{
			this.RemoveAllMarkerElements();
			this.wpfTextView.Closed -= this.WpfTextView_Closed;
			this.wpfTextView.LayoutChanged -= this.WpfTextView_LayoutChanged;
			this.wpfTextView.Options.OptionChanged -= this.Options_OptionChanged;
			this.tagAggregator.BatchedTagsChanged -= this.TagAggregator_BatchedTagsChanged;
			this.editorFormatMap.FormatMappingChanged -= this.EditorFormatMap_FormatMappingChanged;
		}

		// Token: 0x040003FC RID: 1020
		[Export(typeof(AdornmentLayerDefinition))]
		[Name("negativetextmarkerlayer")]
		[Order(After = "dnSpy-BottomLayer", Before = "dnSpy-TopLayer")]
		[Order(Before = "dnSpy-GlyphTextMarker", After = "Outlining")]
		[Order(Before = "TextMarker")]
		[Order(Before = "CurrentLineHighlighter")]
		private static AdornmentLayerDefinition negativeTextMarkerAdornmentLayerDefinition;

		// Token: 0x040003FD RID: 1021
		[Export(typeof(AdornmentLayerDefinition))]
		[Name("TextMarker")]
		[Order(After = "dnSpy-BottomLayer", Before = "dnSpy-TopLayer")]
		[Order(Before = "SelectionAndProvisionHighlight", After = "Outlining")]
		private static AdornmentLayerDefinition textMarkerAdornmentLayerDefinition;

		// Token: 0x040003FE RID: 1022
		private readonly IWpfTextView wpfTextView;

		// Token: 0x040003FF RID: 1023
		private readonly ITagAggregator<ITextMarkerTag> tagAggregator;

		// Token: 0x04000400 RID: 1024
		private readonly IEditorFormatMap editorFormatMap;

		// Token: 0x04000401 RID: 1025
		private readonly IAdornmentLayer textMarkerAdornmentLayer;

		// Token: 0x04000402 RID: 1026
		private readonly IAdornmentLayer negativeTextMarkerAdornmentLayer;

		// Token: 0x04000403 RID: 1027
		private readonly List<TextMarkerService.MarkerElement> markerElements;

		// Token: 0x04000404 RID: 1028
		private bool useReducedOpacityForHighContrast;

		// Token: 0x04000405 RID: 1029
		private bool isInContrastMode;

		// Token: 0x04000406 RID: 1030
		private readonly AdornmentRemovedCallback onRemovedDelegate;

		// Token: 0x02000811 RID: 2065
		private sealed class MarkerElement : UIElement
		{
			// Token: 0x17001089 RID: 4233
			// (get) Token: 0x06003CC1 RID: 15553 RVA: 0x000EA06B File Offset: 0x000E826B
			// (set) Token: 0x06003CC2 RID: 15554 RVA: 0x000EA073 File Offset: 0x000E8273
			public Brush BackgroundBrush
			{
				get
				{
					return this.backgroundBrush;
				}
				set
				{
					if (value == null)
					{
						throw new ArgumentNullException("value");
					}
					if (!BrushComparer.Equals(value, this.backgroundBrush))
					{
						this.backgroundBrush = value;
						base.InvalidateVisual();
					}
				}
			}

			// Token: 0x1700108A RID: 4234
			// (get) Token: 0x06003CC3 RID: 15555 RVA: 0x000EA09E File Offset: 0x000E829E
			// (set) Token: 0x06003CC4 RID: 15556 RVA: 0x000EA0A6 File Offset: 0x000E82A6
			public Pen Pen
			{
				get
				{
					return this.pen;
				}
				set
				{
					if (this.pen != value)
					{
						this.pen = value;
						base.InvalidateVisual();
					}
				}
			}

			// Token: 0x1700108B RID: 4235
			// (get) Token: 0x06003CC5 RID: 15557 RVA: 0x000EA0BE File Offset: 0x000E82BE
			// (set) Token: 0x06003CC6 RID: 15558 RVA: 0x000EA0C6 File Offset: 0x000E82C6
			public SnapshotSpan Span { get; private set; }

			// Token: 0x1700108C RID: 4236
			// (get) Token: 0x06003CC7 RID: 15559 RVA: 0x000EA0CF File Offset: 0x000E82CF
			public string Type { get; }

			// Token: 0x1700108D RID: 4237
			// (get) Token: 0x06003CC8 RID: 15560 RVA: 0x000EA0D7 File Offset: 0x000E82D7
			public int ZIndex { get; }

			// Token: 0x06003CC9 RID: 15561 RVA: 0x000EA0E0 File Offset: 0x000E82E0
			public MarkerElement(SnapshotSpan span, string type, int zIndex, Geometry geometry)
			{
				if (span.Snapshot == null)
				{
					throw new ArgumentException();
				}
				this.Span = span;
				if (type == null)
				{
					throw new ArgumentNullException("type");
				}
				this.Type = type;
				this.ZIndex = zIndex;
				if (geometry == null)
				{
					throw new ArgumentNullException("geometry");
				}
				this.geometry = geometry;
				Panel.SetZIndex(this, zIndex);
			}

			// Token: 0x06003CCA RID: 15562 RVA: 0x000EA144 File Offset: 0x000E8344
			public void AdvanceSnapshot(ITextSnapshot snapshot)
			{
				this.Span = this.Span.TranslateTo(snapshot, SpanTrackingMode.EdgeExclusive);
			}

			// Token: 0x06003CCB RID: 15563 RVA: 0x000EA167 File Offset: 0x000E8367
			protected override void OnRender(DrawingContext drawingContext)
			{
				base.OnRender(drawingContext);
				drawingContext.DrawGeometry(this.BackgroundBrush, this.Pen, this.geometry);
			}

			// Token: 0x04001932 RID: 6450
			private readonly Geometry geometry;

			// Token: 0x04001933 RID: 6451
			private Brush backgroundBrush;

			// Token: 0x04001934 RID: 6452
			private Pen pen;
		}
	}
}
