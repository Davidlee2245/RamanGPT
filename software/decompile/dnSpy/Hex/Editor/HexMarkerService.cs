using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Contracts.Hex.Tagging;
using dnSpy.Text.WPF;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200043F RID: 1087
	internal sealed class HexMarkerService
	{
		// Token: 0x0600245B RID: 9307 RVA: 0x00097F60 File Offset: 0x00096160
		public HexMarkerService(WpfHexView wpfHexView, HexTagAggregator<HexMarkerTag> tagAggregator, IEditorFormatMap editorFormatMap)
		{
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			this.wpfHexView = wpfHexView;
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
			this.textMarkerAdornmentLayer = wpfHexView.GetAdornmentLayer("hex-TextMarker");
			this.negativeTextMarkerAdornmentLayer = wpfHexView.GetAdornmentLayer("hex-NegativeTextMarker");
			this.markerElements = new List<HexMarkerService.MarkerElement>();
			this.useReducedOpacityForHighContrast = wpfHexView.Options.GetOptionValue<bool>(DefaultWpfHexViewOptions.UseReducedOpacityForHighContrastOptionId);
			this.isInContrastMode = wpfHexView.Options.IsInContrastMode();
			this.onRemovedDelegate = new AdornmentRemovedCallback(this.OnRemoved);
			wpfHexView.Closed += this.WpfHexView_Closed;
			wpfHexView.LayoutChanged += this.WpfHexView_LayoutChanged;
			wpfHexView.Options.OptionChanged += this.Options_OptionChanged;
			tagAggregator.BatchedTagsChanged += this.TagAggregator_BatchedTagsChanged;
			editorFormatMap.FormatMappingChanged += this.EditorFormatMap_FormatMappingChanged;
		}

		// Token: 0x0600245C RID: 9308 RVA: 0x0009807C File Offset: 0x0009627C
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "WpfHexView/UseReducedOpacityForHighContrast")
			{
				bool shouldUseHighContrastOpacity = this.ShouldUseHighContrastOpacity;
				this.useReducedOpacityForHighContrast = this.wpfHexView.Options.GetOptionValue<bool>(DefaultWpfHexViewOptions.UseReducedOpacityForHighContrastOptionId);
				if (shouldUseHighContrastOpacity != this.ShouldUseHighContrastOpacity)
				{
					this.RefreshExistingMarkers();
					return;
				}
			}
			else if (e.OptionId == "HexViewHost/IsInContrastMode")
			{
				bool shouldUseHighContrastOpacity2 = this.ShouldUseHighContrastOpacity;
				this.isInContrastMode = this.wpfHexView.Options.IsInContrastMode();
				if (shouldUseHighContrastOpacity2 != this.ShouldUseHighContrastOpacity)
				{
					this.RefreshExistingMarkers();
				}
			}
		}

		// Token: 0x0600245D RID: 9309 RVA: 0x00098108 File Offset: 0x00096308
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
				foreach (HexMarkerService.MarkerElement elem in this.markerElements)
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

		// Token: 0x0600245E RID: 9310 RVA: 0x000981E8 File Offset: 0x000963E8
		private void RefreshExistingMarkers()
		{
			foreach (HexMarkerService.MarkerElement markerElement in this.markerElements)
			{
				ResourceDictionary props = this.editorFormatMap.GetProperties(markerElement.Type);
				markerElement.BackgroundBrush = this.GetBackgroundBrush(props);
				markerElement.Pen = this.GetPen(props);
				int zIndex = (props["MarkerFormatDefinition/ZOrderId"] as int?).GetValueOrDefault();
				if (markerElement.ZIndex != zIndex)
				{
					this.UpdateRange(new NormalizedHexBufferSpanCollection(this.wpfHexView.HexViewLines.FormattedSpan));
					break;
				}
			}
		}

		// Token: 0x0600245F RID: 9311 RVA: 0x000982A8 File Offset: 0x000964A8
		private void TagAggregator_BatchedTagsChanged(object sender, HexBatchedTagsChangedEventArgs e)
		{
			if (this.wpfHexView.IsClosed)
			{
				return;
			}
			this.wpfHexView.VisualElement.Dispatcher.VerifyAccess();
			List<HexBufferSpan> intersectionSpans = null;
			foreach (HexBufferSpan span in e.Spans)
			{
				HexBufferSpan? intersection = this.wpfHexView.HexViewLines.FormattedSpan.Intersection(span);
				if (intersection != null)
				{
					if (intersectionSpans == null)
					{
						intersectionSpans = new List<HexBufferSpan>();
					}
					intersectionSpans.Add(intersection.Value);
				}
			}
			if (intersectionSpans != null)
			{
				this.UpdateRange(new NormalizedHexBufferSpanCollection(intersectionSpans));
			}
		}

		// Token: 0x06002460 RID: 9312 RVA: 0x0009835C File Offset: 0x0009655C
		private void RemoveMarkerElements(NormalizedHexBufferSpanCollection spans)
		{
			if (spans.Count == 0)
			{
				return;
			}
			for (int i = this.markerElements.Count - 1; i >= 0; i--)
			{
				HexMarkerService.MarkerElement markerElement = this.markerElements[i];
				if (spans.IntersectsWithButDoesNotStartAtItsEnd(markerElement.Span))
				{
					((markerElement.ZIndex < 0) ? this.negativeTextMarkerAdornmentLayer : this.textMarkerAdornmentLayer).RemoveAdornment(markerElement);
				}
			}
		}

		// Token: 0x06002461 RID: 9313 RVA: 0x000983C4 File Offset: 0x000965C4
		private void AddMarkerElements(NormalizedHexBufferSpanCollection spans)
		{
			foreach (IHexTagSpan<HexMarkerTag> tag in this.tagAggregator.GetTags(spans))
			{
				HexMarkerTag tag3 = tag.Tag;
				if (((tag3 != null) ? tag3.Type : null) != null && tag.Span.IntersectsWith(this.wpfHexView.HexViewLines.FormattedSpan))
				{
					HexMarkerService.MarkerElement markerElement = this.TryCreateMarkerElement(tag.Span, tag.Flags, tag.Tag);
					if (markerElement != null && ((markerElement.ZIndex < 0) ? this.negativeTextMarkerAdornmentLayer : this.textMarkerAdornmentLayer).AddAdornment(AdornmentPositioningBehavior.TextRelative, new HexBufferSpan?(markerElement.Span), null, markerElement, this.onRemovedDelegate))
					{
						this.markerElements.Add(markerElement);
					}
				}
			}
			HexBufferPoint formattedEnd = this.wpfHexView.HexViewLines.FormattedSpan.End;
			foreach (HexBufferSpan span in spans)
			{
				HexBufferSpan? overlap = this.wpfHexView.HexViewLines.FormattedSpan.Overlap(span);
				if (overlap != null)
				{
					HexBufferPoint pos = overlap.Value.Start;
					do
					{
						WpfHexViewLine line = this.wpfHexView.WpfHexViewLines.GetWpfHexViewLineContainingBufferPosition(pos);
						if (line != null)
						{
							HexTaggerContext taggerContext = new HexTaggerContext(line.BufferLine, line.BufferLine.TextSpan);
							foreach (IHexTextTagSpan<HexMarkerTag> tag2 in this.tagAggregator.GetLineTags(taggerContext))
							{
								HexMarkerTag tag4 = tag2.Tag;
								if (((tag4 != null) ? tag4.Type : null) != null)
								{
									HexMarkerService.MarkerElement markerElement2 = this.TryCreateMarkerElement(line, tag2.Span, tag2.Tag);
									if (markerElement2 != null && ((markerElement2.ZIndex < 0) ? this.negativeTextMarkerAdornmentLayer : this.textMarkerAdornmentLayer).AddAdornment(AdornmentPositioningBehavior.TextRelative, new HexBufferSpan?(markerElement2.Span), null, markerElement2, this.onRemovedDelegate))
									{
										this.markerElements.Add(markerElement2);
									}
								}
							}
						}
						pos = line.BufferEnd;
					}
					while (!(pos > overlap.Value.End) && !(pos >= formattedEnd));
				}
			}
		}

		// Token: 0x06002462 RID: 9314 RVA: 0x00098678 File Offset: 0x00096878
		private void OnRemoved(object tag, UIElement element)
		{
			this.markerElements.Remove((HexMarkerService.MarkerElement)element);
		}

		// Token: 0x06002463 RID: 9315 RVA: 0x0009868C File Offset: 0x0009688C
		private void UpdateRange(NormalizedHexBufferSpanCollection spans)
		{
			if (spans.Count == 1 && spans[0].Start <= this.wpfHexView.BufferLines.BufferStart && spans[0].End >= this.wpfHexView.BufferLines.BufferEnd)
			{
				this.RemoveAllMarkerElements();
			}
			else
			{
				this.RemoveMarkerElements(spans);
			}
			this.AddMarkerElements(spans);
		}

		// Token: 0x06002464 RID: 9316 RVA: 0x00098704 File Offset: 0x00096904
		private void RemoveAllMarkerElements()
		{
			this.markerElements.Clear();
			this.negativeTextMarkerAdornmentLayer.RemoveAllAdornments();
			this.textMarkerAdornmentLayer.RemoveAllAdornments();
		}

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x06002465 RID: 9317 RVA: 0x00098727 File Offset: 0x00096927
		private bool ShouldUseHighContrastOpacity
		{
			get
			{
				return this.useReducedOpacityForHighContrast && this.isInContrastMode;
			}
		}

		// Token: 0x06002466 RID: 9318 RVA: 0x0009873C File Offset: 0x0009693C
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

		// Token: 0x06002467 RID: 9319 RVA: 0x00098834 File Offset: 0x00096A34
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

		// Token: 0x06002468 RID: 9320 RVA: 0x000988DC File Offset: 0x00096ADC
		private HexMarkerService.MarkerElement TryCreateMarkerElement(HexBufferSpan span, HexSpanSelectionFlags flags, HexMarkerTag tag)
		{
			HexBufferSpan? overlap = this.wpfHexView.WpfHexViewLines.FormattedSpan.Overlap(span);
			if (overlap == null)
			{
				return null;
			}
			return this.TryCreateMarkerElementCore(this.wpfHexView.WpfHexViewLines.GetMarkerGeometry(overlap.Value, flags), overlap.Value, tag);
		}

		// Token: 0x06002469 RID: 9321 RVA: 0x00098934 File Offset: 0x00096B34
		private HexMarkerService.MarkerElement TryCreateMarkerElement(WpfHexViewLine line, Span span, HexMarkerTag tag)
		{
			return this.TryCreateMarkerElementCore(this.wpfHexView.WpfHexViewLines.GetLineMarkerGeometry(line, span), line.BufferSpan, tag);
		}

		// Token: 0x0600246A RID: 9322 RVA: 0x00098958 File Offset: 0x00096B58
		private HexMarkerService.MarkerElement TryCreateMarkerElementCore(Geometry geo, HexBufferSpan span, HexMarkerTag tag)
		{
			if (geo == null)
			{
				return null;
			}
			string type = tag.Type ?? string.Empty;
			ResourceDictionary props = this.editorFormatMap.GetProperties(type);
			int zIndex = (props["MarkerFormatDefinition/ZOrderId"] as int?).GetValueOrDefault();
			return new HexMarkerService.MarkerElement(span, type, zIndex, geo)
			{
				BackgroundBrush = this.GetBackgroundBrush(props),
				Pen = this.GetPen(props)
			};
		}

		// Token: 0x0600246B RID: 9323 RVA: 0x000989C8 File Offset: 0x00096BC8
		private void WpfHexView_LayoutChanged(object sender, HexViewLayoutChangedEventArgs e)
		{
			this.UpdateLines(e.NewOrReformattedLines);
		}

		// Token: 0x0600246C RID: 9324 RVA: 0x000989D8 File Offset: 0x00096BD8
		private void UpdateLines(IList<HexViewLine> newOrReformattedLines)
		{
			if (newOrReformattedLines.Count == this.wpfHexView.HexViewLines.Count)
			{
				this.RemoveAllMarkerElements();
			}
			List<HexBufferSpan> lineSpans = new List<HexBufferSpan>();
			foreach (HexViewLine line in newOrReformattedLines)
			{
				lineSpans.Add(line.BufferSpan);
			}
			NormalizedHexBufferSpanCollection spans = new NormalizedHexBufferSpanCollection(lineSpans);
			this.UpdateRange(spans);
		}

		// Token: 0x0600246D RID: 9325 RVA: 0x00098A58 File Offset: 0x00096C58
		private void WpfHexView_Closed(object sender, EventArgs e)
		{
			this.RemoveAllMarkerElements();
			this.wpfHexView.Closed -= this.WpfHexView_Closed;
			this.wpfHexView.LayoutChanged -= this.WpfHexView_LayoutChanged;
			this.wpfHexView.Options.OptionChanged -= this.Options_OptionChanged;
			this.tagAggregator.BatchedTagsChanged -= this.TagAggregator_BatchedTagsChanged;
			this.editorFormatMap.FormatMappingChanged -= this.EditorFormatMap_FormatMappingChanged;
		}

		// Token: 0x04000E25 RID: 3621
		[Export(typeof(HexAdornmentLayerDefinition))]
		[Name("hex-NegativeTextMarker")]
		[Order(After = "hex-BottomLayer", Before = "hex-TopLayer")]
		[Order(Before = "hex-GlyphTextMarker", After = "hex-Outlining")]
		[Order(Before = "hex-TextMarker")]
		[Order(Before = "hex-CurrentLineHighlighter")]
		private static HexAdornmentLayerDefinition negativeTextMarkerAdornmentLayerDefinition;

		// Token: 0x04000E26 RID: 3622
		[Export(typeof(HexAdornmentLayerDefinition))]
		[Name("hex-TextMarker")]
		[Order(After = "hex-BottomLayer", Before = "hex-TopLayer")]
		[Order(Before = "hex-Selection", After = "hex-Outlining")]
		private static HexAdornmentLayerDefinition textMarkerAdornmentLayerDefinition;

		// Token: 0x04000E27 RID: 3623
		private readonly WpfHexView wpfHexView;

		// Token: 0x04000E28 RID: 3624
		private readonly HexTagAggregator<HexMarkerTag> tagAggregator;

		// Token: 0x04000E29 RID: 3625
		private readonly IEditorFormatMap editorFormatMap;

		// Token: 0x04000E2A RID: 3626
		private readonly HexAdornmentLayer textMarkerAdornmentLayer;

		// Token: 0x04000E2B RID: 3627
		private readonly HexAdornmentLayer negativeTextMarkerAdornmentLayer;

		// Token: 0x04000E2C RID: 3628
		private readonly List<HexMarkerService.MarkerElement> markerElements;

		// Token: 0x04000E2D RID: 3629
		private bool useReducedOpacityForHighContrast;

		// Token: 0x04000E2E RID: 3630
		private bool isInContrastMode;

		// Token: 0x04000E2F RID: 3631
		private readonly AdornmentRemovedCallback onRemovedDelegate;

		// Token: 0x02000A9E RID: 2718
		private sealed class MarkerElement : UIElement
		{
			// Token: 0x170011D2 RID: 4562
			// (get) Token: 0x0600440F RID: 17423 RVA: 0x000FD816 File Offset: 0x000FBA16
			// (set) Token: 0x06004410 RID: 17424 RVA: 0x000FD81E File Offset: 0x000FBA1E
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

			// Token: 0x170011D3 RID: 4563
			// (get) Token: 0x06004411 RID: 17425 RVA: 0x000FD849 File Offset: 0x000FBA49
			// (set) Token: 0x06004412 RID: 17426 RVA: 0x000FD851 File Offset: 0x000FBA51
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

			// Token: 0x170011D4 RID: 4564
			// (get) Token: 0x06004413 RID: 17427 RVA: 0x000FD869 File Offset: 0x000FBA69
			public HexBufferSpan Span { get; }

			// Token: 0x170011D5 RID: 4565
			// (get) Token: 0x06004414 RID: 17428 RVA: 0x000FD871 File Offset: 0x000FBA71
			public string Type { get; }

			// Token: 0x170011D6 RID: 4566
			// (get) Token: 0x06004415 RID: 17429 RVA: 0x000FD879 File Offset: 0x000FBA79
			public int ZIndex { get; }

			// Token: 0x06004416 RID: 17430 RVA: 0x000FD884 File Offset: 0x000FBA84
			public MarkerElement(HexBufferSpan span, string type, int zIndex, Geometry geometry)
			{
				if (span.IsDefault)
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

			// Token: 0x06004417 RID: 17431 RVA: 0x000FD8E8 File Offset: 0x000FBAE8
			protected override void OnRender(DrawingContext drawingContext)
			{
				base.OnRender(drawingContext);
				drawingContext.DrawGeometry(this.BackgroundBrush, this.Pen, this.geometry);
			}

			// Token: 0x04001E07 RID: 7687
			private readonly Geometry geometry;

			// Token: 0x04001E08 RID: 7688
			private Brush backgroundBrush;

			// Token: 0x04001E09 RID: 7689
			private Pen pen;
		}
	}
}
