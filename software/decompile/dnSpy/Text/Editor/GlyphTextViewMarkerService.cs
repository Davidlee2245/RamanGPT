using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Text.WPF;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000100 RID: 256
	internal sealed class GlyphTextViewMarkerService : IGlyphTextViewMarkerService
	{
		// Token: 0x1700025E RID: 606
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x00027091 File Offset: 0x00025291
		public IWpfTextView TextView { get; }

		// Token: 0x0600088D RID: 2189 RVA: 0x0002709C File Offset: 0x0002529C
		private GlyphTextViewMarkerService(IGlyphTextMarkerServiceImpl glyphTextMarkerServiceImpl, IWpfTextView wpfTextView)
		{
			this.onRemovedDelegate = new AdornmentRemovedCallback(this.OnRemoved);
			if (glyphTextMarkerServiceImpl == null)
			{
				throw new ArgumentNullException("glyphTextMarkerServiceImpl");
			}
			this.glyphTextMarkerServiceImpl = glyphTextMarkerServiceImpl;
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			this.TextView = wpfTextView;
			this.markerLayer = wpfTextView.GetAdornmentLayer("dnSpy-GlyphTextMarker");
			this.markerAndSpanCollection = new GlyphTextViewMarkerService.MarkerAndSpanCollection(this);
			this.markerElements = new List<GlyphTextViewMarkerService.MarkerElement>();
			this.editorFormatMap = glyphTextMarkerServiceImpl.EditorFormatMapService.GetEditorFormatMap(wpfTextView);
			this.glyphTextViewMarkerGlyphTagTagger = GlyphTextViewMarkerGlyphTagger.GetOrCreate(this);
			this.glyphTextViewMarkerGlyphTextMarkerTagTagger = GlyphTextViewMarkerGlyphTextMarkerTagger.GetOrCreate(this);
			this.glyphTextViewMarkerClassificationTagTagger = GlyphTextViewMarkerClassificationTagger.GetOrCreate(this);
			this.useReducedOpacityForHighContrast = wpfTextView.Options.GetOptionValue<bool>(DefaultWpfViewOptions.UseReducedOpacityForHighContrastOptionId);
			this.isInContrastMode = wpfTextView.Options.IsInContrastMode();
			wpfTextView.Closed += this.WpfTextView_Closed;
			wpfTextView.LayoutChanged += this.WpfTextView_LayoutChanged;
			wpfTextView.Options.OptionChanged += this.Options_OptionChanged;
			glyphTextMarkerServiceImpl.MarkerAdded += this.GlyphTextMarkerServiceImpl_MarkerAdded;
			glyphTextMarkerServiceImpl.MarkerRemoved += this.GlyphTextMarkerServiceImpl_MarkerRemoved;
			glyphTextMarkerServiceImpl.MarkersRemoved += this.GlyphTextMarkerServiceImpl_MarkersRemoved;
			glyphTextMarkerServiceImpl.GetGlyphTextMarkerAndSpan += this.GlyphTextMarkerServiceImpl_GetGlyphTextMarkerAndSpan;
			this.editorFormatMap.FormatMappingChanged += this.EditorFormatMap_FormatMappingChanged;
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x0002720C File Offset: 0x0002540C
		private void SelectedMarkersInDocumentCountChanged()
		{
			if (this.TextView.IsClosed)
			{
				return;
			}
			if (this.TextView.Caret == null)
			{
				this.TextView.VisualElement.Dispatcher.BeginInvoke(DispatcherPriority.Send, new Action(this.SelectedMarkersInDocumentCountChanged));
				return;
			}
			this.SelectedMarkersInDocumentCountChangedCore();
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x00027260 File Offset: 0x00025460
		private void SelectedMarkersInDocumentCountChangedCore()
		{
			if (this.TextView.IsClosed)
			{
				return;
			}
			if (this.markerAndSpanCollection.SelectedMarkersInDocumentCount > 0)
			{
				if (!this.hasHookedCaretPositionChanged)
				{
					this.hasHookedCaretPositionChanged = true;
					this.TextView.Caret.PositionChanged += this.Caret_PositionChanged;
					return;
				}
			}
			else if (this.hasHookedCaretPositionChanged)
			{
				this.hasHookedCaretPositionChanged = false;
				this.TextView.Caret.PositionChanged -= this.Caret_PositionChanged;
			}
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x000272E0 File Offset: 0x000254E0
		private void Caret_PositionChanged(object sender, CaretPositionChangedEventArgs e)
		{
			List<IGlyphTextMarkerImpl> oldMarkers = this.GetMarkers(e.OldPosition.VirtualBufferPosition);
			List<IGlyphTextMarkerImpl> newMarkers = this.GetMarkers(e.NewPosition.VirtualBufferPosition);
			if (oldMarkers != null)
			{
				foreach (IGlyphTextMarkerImpl marker in oldMarkers)
				{
					if (!this.ExistsIn(newMarkers, marker))
					{
						this.Refresh(marker);
					}
				}
			}
			if (newMarkers != null)
			{
				foreach (IGlyphTextMarkerImpl marker2 in newMarkers)
				{
					if (!this.ExistsIn(oldMarkers, marker2))
					{
						this.Refresh(marker2);
					}
				}
			}
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x000273B8 File Offset: 0x000255B8
		private bool ExistsIn(List<IGlyphTextMarkerImpl> list, IGlyphTextMarkerImpl marker)
		{
			if (list == null)
			{
				return false;
			}
			using (List<IGlyphTextMarkerImpl>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == marker)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x00027410 File Offset: 0x00025610
		private List<IGlyphTextMarkerImpl> GetMarkers(VirtualSnapshotPoint virtualBufferPosition)
		{
			if (virtualBufferPosition.VirtualSpaces > 0)
			{
				return null;
			}
			NormalizedSnapshotSpanCollection spans = new NormalizedSnapshotSpanCollection(new SnapshotSpan(virtualBufferPosition.Position.TranslateTo(this.TextView.TextSnapshot, PointTrackingMode.Negative), 0));
			List<IGlyphTextMarkerImpl> list = null;
			foreach (GlyphTextViewMarkerService.MarkerAndSpan info in this.GetMarkers(spans, false))
			{
				if (list == null)
				{
					list = new List<IGlyphTextMarkerImpl>();
				}
				list.Add(info.Marker);
			}
			return list;
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x000274A8 File Offset: 0x000256A8
		private void Initialize()
		{
			this.glyphTextMarkerTagAggregator = this.glyphTextMarkerServiceImpl.ViewTagAggregatorFactoryService.CreateTagAggregator<IGlyphTextMarkerTag>(this.TextView);
			this.glyphTextMarkerTagAggregator.BatchedTagsChanged += this.GlyphTextMarkerTagAggregator_BatchedTagsChanged;
			foreach (IGlyphTextMarkerImpl marker in this.glyphTextMarkerServiceImpl.AllMarkers)
			{
				if (marker.TextViewFilter(this.TextView))
				{
					this.markerAndSpanCollection.Add(marker, null);
				}
			}
			if (this.glyphTextMarkerTagAggregatorWasNull)
			{
				this.InvalidateEverything();
			}
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x0002755C File Offset: 0x0002575C
		internal void AddGlyphTextMarkerListener(IGlyphTextMarkerListener listener)
		{
			if (this.glyphTextMarkerListener != null)
			{
				throw new InvalidOperationException("Only one instance is supported");
			}
			if (listener == null)
			{
				throw new ArgumentNullException("listener");
			}
			this.glyphTextMarkerListener = listener;
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x00027587 File Offset: 0x00025787
		internal void RemoveGlyphTextMarkerListener(IGlyphTextMarkerListener listener)
		{
			if (listener == null)
			{
				throw new ArgumentNullException("listener");
			}
			if (this.glyphTextMarkerListener != listener)
			{
				throw new ArgumentException();
			}
			this.glyphTextMarkerListener = null;
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x000275B0 File Offset: 0x000257B0
		private void EditorFormatMap_FormatMappingChanged(object sender, FormatItemsEventArgs e)
		{
			if (this.TextView.IsClosed)
			{
				return;
			}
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
				foreach (GlyphTextViewMarkerService.MarkerElement elem in this.markerElements)
				{
					hash.Add(elem.Type);
					if (elem.SelectedType != null)
					{
						hash.Add(elem.SelectedType);
					}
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

		// Token: 0x06000897 RID: 2199 RVA: 0x000276B0 File Offset: 0x000258B0
		private void RefreshExistingMarkers()
		{
			foreach (GlyphTextViewMarkerService.MarkerElement markerElement in this.markerElements)
			{
				ResourceDictionary props = this.editorFormatMap.GetProperties(markerElement.FormatType);
				markerElement.BackgroundBrush = this.GetBackgroundBrush(props);
				markerElement.Pen = this.GetPen(props);
			}
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x00027728 File Offset: 0x00025928
		private void GlyphTextMarkerTagAggregator_BatchedTagsChanged(object sender, BatchedTagsChangedEventArgs e)
		{
			this.TextView.VisualElement.Dispatcher.VerifyAccess();
			if (this.TextView.IsClosed)
			{
				return;
			}
			List<SnapshotSpan> intersectionSpans = null;
			foreach (IMappingSpan mappingSpan in e.Spans)
			{
				foreach (SnapshotSpan span in mappingSpan.GetSpans(this.TextView.TextSnapshot))
				{
					SnapshotSpan? intersection = this.TextView.TextViewLines.FormattedSpan.Intersection(span);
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

		// Token: 0x06000899 RID: 2201 RVA: 0x0002781C File Offset: 0x00025A1C
		private void RemoveMarkerElements(NormalizedSnapshotSpanCollection spans)
		{
			for (int i = this.markerElements.Count - 1; i >= 0; i--)
			{
				GlyphTextViewMarkerService.MarkerElement markerElement = this.markerElements[i];
				if (spans.IntersectsWith(markerElement.Span))
				{
					this.markerLayer.RemoveAdornment(markerElement);
				}
			}
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x00027868 File Offset: 0x00025A68
		private void AddMarkerElements(NormalizedSnapshotSpanCollection spans)
		{
			if (this.glyphTextMarkerTagAggregator == null)
			{
				this.glyphTextMarkerTagAggregatorWasNull = true;
				return;
			}
			foreach (IMappingTagSpan<IGlyphTextMarkerTag> tag in this.glyphTextMarkerTagAggregator.GetTags(spans))
			{
				IGlyphTextMarkerTag tag2 = tag.Tag;
				if (((tag2 != null) ? tag2.MarkerTypeName : null) != null)
				{
					foreach (SnapshotSpan span in tag.Span.GetSpans(this.TextView.TextSnapshot))
					{
						if (span.IntersectsWith(this.TextView.TextViewLines.FormattedSpan))
						{
							GlyphTextViewMarkerService.MarkerElement markerElement = this.TryCreateMarkerElement(span, tag.Tag);
							if (markerElement != null && this.markerLayer.AddAdornment(AdornmentPositioningBehavior.TextRelative, new SnapshotSpan?(markerElement.Span), null, markerElement, this.onRemovedDelegate))
							{
								this.markerElements.Add(markerElement);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x00027984 File Offset: 0x00025B84
		private void OnRemoved(object tag, UIElement element)
		{
			this.markerElements.Remove((GlyphTextViewMarkerService.MarkerElement)element);
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x00027998 File Offset: 0x00025B98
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

		// Token: 0x0600089D RID: 2205 RVA: 0x00027A02 File Offset: 0x00025C02
		private void RemoveAllMarkerElements()
		{
			this.markerElements.Clear();
			this.markerLayer.RemoveAllAdornments();
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x0600089E RID: 2206 RVA: 0x00027A1A File Offset: 0x00025C1A
		private bool ShouldUseHighContrastOpacity
		{
			get
			{
				return this.useReducedOpacityForHighContrast && this.isInContrastMode;
			}
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x00027A2C File Offset: 0x00025C2C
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
					if (fillBrush == null)
					{
						return null;
					}
					newBrush = fillBrush;
					if (newBrush.CanFreeze)
					{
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

		// Token: 0x060008A0 RID: 2208 RVA: 0x00027B04 File Offset: 0x00025D04
		private Pen GetPen(ResourceDictionary props)
		{
			object obj = props["ForegroundColor"];
			Pen newPen;
			if (obj is Color)
			{
				Color color = (Color)obj;
				SolidColorBrush solidColorBrush = new SolidColorBrush(color);
				solidColorBrush.Freeze();
				newPen = new Pen(solidColorBrush, 1.0);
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
					newPen = new Pen(scBrush, 1.0);
					newPen.Freeze();
				}
				else if ((newPen = (props["MarkerFormatDefinition/BorderId"] as Pen)) != null && newPen.CanFreeze)
				{
					newPen.Freeze();
				}
			}
			return newPen;
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x00027BAC File Offset: 0x00025DAC
		private GlyphTextViewMarkerService.MarkerElement TryCreateMarkerElement(SnapshotSpan span, IGlyphTextMarkerTag tag)
		{
			Geometry geo = this.TextView.TextViewLines.GetMarkerGeometry(span);
			if (geo == null)
			{
				return null;
			}
			string type = tag.MarkerTypeName ?? string.Empty;
			string selectedType = tag.SelectedMarkerTypeName;
			string propName = ((selectedType != null && this.IsSelected(span)) ? selectedType : type) ?? type;
			ResourceDictionary props = this.editorFormatMap.GetProperties(propName);
			return new GlyphTextViewMarkerService.MarkerElement(span, propName, type, selectedType, tag.ZIndex, geo)
			{
				BackgroundBrush = this.GetBackgroundBrush(props),
				Pen = this.GetPen(props)
			};
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x00027C38 File Offset: 0x00025E38
		private bool IsSelected(SnapshotSpan span)
		{
			VirtualSnapshotPoint pos = this.TextView.Caret.Position.VirtualBufferPosition;
			return pos.VirtualSpaces <= 0 && span.Start <= pos.Position && pos.Position <= span.End;
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x00027CA3 File Offset: 0x00025EA3
		private void WpfTextView_LayoutChanged(object sender, TextViewLayoutChangedEventArgs e)
		{
			this.UpdateLines(e.NewOrReformattedLines);
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x00027CB4 File Offset: 0x00025EB4
		private void UpdateLines(IList<ITextViewLine> newOrReformattedLines)
		{
			if (newOrReformattedLines.Count == this.TextView.TextViewLines.Count)
			{
				this.RemoveAllMarkerElements();
			}
			List<SnapshotSpan> lineSpans = new List<SnapshotSpan>();
			foreach (ITextViewLine line in newOrReformattedLines)
			{
				lineSpans.Add(line.ExtentIncludingLineBreak);
			}
			NormalizedSnapshotSpanCollection spans = new NormalizedSnapshotSpanCollection(lineSpans);
			this.UpdateRange(spans);
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x00027D34 File Offset: 0x00025F34
		public static GlyphTextViewMarkerService GetOrCreate(IGlyphTextMarkerServiceImpl glyphTextMarkerServiceImpl, IWpfTextView wpfTextView)
		{
			if (glyphTextMarkerServiceImpl == null)
			{
				throw new ArgumentNullException("glyphTextMarkerServiceImpl");
			}
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			GlyphTextViewMarkerService service;
			if (wpfTextView.TextBuffer.Properties.TryGetProperty<GlyphTextViewMarkerService>(typeof(GlyphTextViewMarkerService), out service))
			{
				return service;
			}
			service = new GlyphTextViewMarkerService(glyphTextMarkerServiceImpl, wpfTextView);
			wpfTextView.TextBuffer.Properties.AddProperty(typeof(GlyphTextViewMarkerService), service);
			service.Initialize();
			return service;
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x00027DA8 File Offset: 0x00025FA8
		public static IGlyphTextViewMarkerService TryGet(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			GlyphTextViewMarkerService service;
			textView.TextBuffer.Properties.TryGetProperty<GlyphTextViewMarkerService>(typeof(GlyphTextViewMarkerService), out service);
			return service;
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x00027DE1 File Offset: 0x00025FE1
		void IGlyphTextViewMarkerService.SetDotNetSpanMap(IDotNetSpanMap map)
		{
			if (this.dotNetSpanMap == map)
			{
				return;
			}
			this.dotNetSpanMap = map;
			if (this.markerAndSpanCollection.Count != 0)
			{
				this.markerAndSpanCollection.UpdateSpans(this.dotNetSpanMap);
				this.InvalidateEverything();
			}
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x00027E18 File Offset: 0x00026018
		private void InvalidateEverything()
		{
			ITextSnapshot snapshot = this.TextView.TextSnapshot;
			SnapshotSpan span = new SnapshotSpan(snapshot, 0, snapshot.Length);
			this.glyphTextViewMarkerGlyphTagTagger.RaiseTagsChanged(span);
			this.glyphTextViewMarkerClassificationTagTagger.RaiseTagsChanged(span);
			this.glyphTextViewMarkerGlyphTextMarkerTagTagger.RaiseTagsChanged(span);
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x00027E64 File Offset: 0x00026064
		private void Refresh(IGlyphTextMarkerImpl marker)
		{
			if (!marker.TextViewFilter(this.TextView))
			{
				return;
			}
			SnapshotSpan? span = this.GetSnapshotSpan(marker);
			if (span == null)
			{
				return;
			}
			this.Refresh(marker, span.Value);
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x00027EA8 File Offset: 0x000260A8
		private void Refresh(IGlyphTextMarker marker, SnapshotSpan span)
		{
			bool flag = this.TextView.TextViewLines.FormattedSpan.IntersectsWith(span);
			if (flag && marker.GlyphImageReference != null)
			{
				this.glyphTextViewMarkerGlyphTagTagger.RaiseTagsChanged(span);
			}
			if (marker.ClassificationType != null)
			{
				this.glyphTextViewMarkerClassificationTagTagger.RaiseTagsChanged(span);
			}
			if (flag && marker.MarkerTypeName != null)
			{
				this.glyphTextViewMarkerGlyphTextMarkerTagTagger.RaiseTagsChanged(span);
			}
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00027F18 File Offset: 0x00026118
		private SnapshotSpan? GetSnapshotSpan(IGlyphTextMarker marker)
		{
			IGlyphTextMethodMarker methodMarker = marker as IGlyphTextMethodMarker;
			Span? span;
			if (methodMarker != null)
			{
				IDotNetSpanMap dotNetSpanMap = this.dotNetSpanMap;
				span = ((dotNetSpanMap != null) ? dotNetSpanMap.ToSpan(methodMarker.Method.Module, methodMarker.Method.Token, methodMarker.ILOffset) : null);
			}
			else
			{
				IGlyphTextDotNetTokenMarker tokenMarker = marker as IGlyphTextDotNetTokenMarker;
				if (tokenMarker == null)
				{
					return null;
				}
				IDotNetSpanMap dotNetSpanMap2 = this.dotNetSpanMap;
				span = ((dotNetSpanMap2 != null) ? dotNetSpanMap2.ToSpan(tokenMarker.Module, tokenMarker.Token) : null);
			}
			if (span == null)
			{
				return null;
			}
			ITextSnapshot snapshot = this.TextView.TextSnapshot;
			if (span.Value.End > snapshot.Length)
			{
				return null;
			}
			return new SnapshotSpan?(new SnapshotSpan(snapshot, span.Value));
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x00028008 File Offset: 0x00026208
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "UseReducedOpacityForHighContrast")
			{
				bool shouldUseHighContrastOpacity = this.ShouldUseHighContrastOpacity;
				this.useReducedOpacityForHighContrast = this.TextView.Options.GetOptionValue<bool>(DefaultWpfViewOptions.UseReducedOpacityForHighContrastOptionId);
				if (shouldUseHighContrastOpacity != this.ShouldUseHighContrastOpacity)
				{
					this.RefreshExistingMarkers();
					return;
				}
			}
			else if (e.OptionId == "TextViewHost/IsInContrastMode")
			{
				bool shouldUseHighContrastOpacity2 = this.ShouldUseHighContrastOpacity;
				this.isInContrastMode = this.TextView.Options.IsInContrastMode();
				if (shouldUseHighContrastOpacity2 != this.ShouldUseHighContrastOpacity)
				{
					this.RefreshExistingMarkers();
				}
			}
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x00028094 File Offset: 0x00026294
		private void GlyphTextMarkerServiceImpl_MarkerAdded(object sender, GlyphTextMarkerAddedEventArgs e)
		{
			if (this.TextView.IsClosed)
			{
				return;
			}
			if (!e.Marker.TextViewFilter(this.TextView))
			{
				return;
			}
			SnapshotSpan? snapshotSpan;
			this.markerAndSpanCollection.Add(e.Marker, (this.GetSnapshotSpan(e.Marker) != null) ? new Span?(snapshotSpan.GetValueOrDefault().Span) : null);
			IGlyphTextMarkerListener glyphTextMarkerListener = this.glyphTextMarkerListener;
			if (glyphTextMarkerListener != null)
			{
				glyphTextMarkerListener.OnAdded(new IGlyphTextMarkerImpl[]
				{
					e.Marker
				});
			}
			this.Refresh(e.Marker);
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0002813C File Offset: 0x0002633C
		private void GlyphTextMarkerServiceImpl_MarkerRemoved(object sender, GlyphTextMarkerRemovedEventArgs e)
		{
			if (this.TextView.IsClosed)
			{
				return;
			}
			if (this.markerAndSpanCollection.Remove(e.Marker))
			{
				this.Refresh(e.Marker);
				IGlyphTextMarkerListener glyphTextMarkerListener = this.glyphTextMarkerListener;
				if (glyphTextMarkerListener == null)
				{
					return;
				}
				glyphTextMarkerListener.OnRemoved(new IGlyphTextMarkerImpl[]
				{
					e.Marker
				});
			}
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x00028198 File Offset: 0x00026398
		private void GlyphTextMarkerServiceImpl_MarkersRemoved(object sender, GlyphTextMarkersRemovedEventArgs e)
		{
			if (this.TextView.IsClosed)
			{
				return;
			}
			if (!this.markerAndSpanCollection.Remove(e.Markers))
			{
				return;
			}
			IGlyphTextMarkerListener glyphTextMarkerListener = this.glyphTextMarkerListener;
			if (glyphTextMarkerListener != null)
			{
				glyphTextMarkerListener.OnRemoved(e.Markers);
			}
			if (e.Markers.Count > 10)
			{
				this.InvalidateEverything();
				return;
			}
			foreach (IGlyphTextMarkerImpl marker in e.Markers)
			{
				this.Refresh(marker);
			}
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x0002823C File Offset: 0x0002643C
		private void GlyphTextMarkerServiceImpl_GetGlyphTextMarkerAndSpan(object sender, GetGlyphTextMarkerAndSpanEventArgs e)
		{
			if (e.TextView != this.TextView)
			{
				return;
			}
			e.Result = this.GetGlyphTextMarkerAndSpan(e.Span);
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x00028260 File Offset: 0x00026460
		private GlyphTextMarkerAndSpan[] GetGlyphTextMarkerAndSpan(SnapshotSpan span)
		{
			List<GlyphTextMarkerAndSpan> result = null;
			foreach (GlyphTextViewMarkerService.MarkerAndSpan info in this.GetMarkers(new NormalizedSnapshotSpanCollection(span), false))
			{
				if (result == null)
				{
					result = new List<GlyphTextMarkerAndSpan>();
				}
				result.Add(new GlyphTextMarkerAndSpan(info.Marker, info.Span));
			}
			if (result == null)
			{
				return Array.Empty<GlyphTextMarkerAndSpan>();
			}
			result.Sort(delegate(GlyphTextMarkerAndSpan a, GlyphTextMarkerAndSpan b)
			{
				int c = a.Span.Start.Position - b.Span.Start.Position;
				if (c != 0)
				{
					return c;
				}
				return a.Span.Span.Length - b.Span.Span.Length;
			});
			return result.ToArray();
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x00028308 File Offset: 0x00026508
		public UIElement GenerateGlyph(IWpfTextViewLine line, GlyphTextMarkerGlyphTag glyphTag)
		{
			if (line == null)
			{
				throw new ArgumentNullException("line");
			}
			if (glyphTag == null)
			{
				throw new ArgumentNullException("glyphTag");
			}
			if (glyphTag.ImageReference.IsDefault)
			{
				return null;
			}
			double imageLength = Math.Min(16.0, line.Height + 2.0);
			DsImage dsImage = new DsImage();
			dsImage.Width = imageLength;
			dsImage.Height = imageLength;
			dsImage.ImageReference = glyphTag.ImageReference;
			Panel.SetZIndex(dsImage, glyphTag.ZIndex);
			return dsImage;
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x0002838D File Offset: 0x0002658D
		private IEnumerable<GlyphTextViewMarkerService.MarkerAndSpan> GetMarkers(NormalizedSnapshotSpanCollection spans, bool startOfSpanOnly)
		{
			if (this.TextView.IsClosed)
			{
				yield break;
			}
			if (this.markerAndSpanCollection.CountInDocument == 0)
			{
				yield break;
			}
			if (spans.Count == 0)
			{
				yield break;
			}
			ITextSnapshot snapshot = spans[0].Snapshot;
			foreach (SnapshotSpan span in spans)
			{
				if (startOfSpanOnly)
				{
					foreach (GlyphTextViewMarkerService.MarkerAndSpan info in this.markerAndSpanCollection.GetMarkerAndSpans(snapshot, span.Span))
					{
						if (info.Span.Start >= span.Start && info.Span.Start < span.End)
						{
							yield return info;
						}
					}
					IEnumerator<GlyphTextViewMarkerService.MarkerAndSpan> enumerator2 = null;
				}
				else
				{
					foreach (GlyphTextViewMarkerService.MarkerAndSpan info2 in this.markerAndSpanCollection.GetMarkerAndSpans(snapshot, span.Span))
					{
						yield return info2;
					}
					IEnumerator<GlyphTextViewMarkerService.MarkerAndSpan> enumerator2 = null;
				}
				span = default(SnapshotSpan);
			}
			IEnumerator<SnapshotSpan> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x000283AB File Offset: 0x000265AB
		public IEnumerable<ITagSpan<IClassificationTag>> GetClassificationTags(NormalizedSnapshotSpanCollection spans)
		{
			foreach (GlyphTextViewMarkerService.MarkerAndSpan info in this.GetMarkers(spans, false))
			{
				IClassificationType ct = info.Marker.ClassificationType;
				if (ct != null)
				{
					yield return new TagSpan<IClassificationTag>(info.Span, new ClassificationTag(ct));
				}
			}
			IEnumerator<GlyphTextViewMarkerService.MarkerAndSpan> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x000283C2 File Offset: 0x000265C2
		public IEnumerable<ITagSpan<GlyphTextMarkerGlyphTag>> GetGlyphTextMarkerGlyphTags(NormalizedSnapshotSpanCollection spans)
		{
			foreach (GlyphTextViewMarkerService.MarkerAndSpan info in this.GetMarkers(spans, true))
			{
				ImageReference? imgRef = info.Marker.GlyphImageReference;
				if (imgRef != null)
				{
					yield return new TagSpan<GlyphTextMarkerGlyphTag>(info.Span, new GlyphTextMarkerGlyphTag(imgRef.Value, info.Marker.ZIndex));
				}
			}
			IEnumerator<GlyphTextViewMarkerService.MarkerAndSpan> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x000283D9 File Offset: 0x000265D9
		public IEnumerable<ITagSpan<IGlyphTextMarkerTag>> GetGlyphTextMarkerTags(NormalizedSnapshotSpanCollection spans)
		{
			foreach (GlyphTextViewMarkerService.MarkerAndSpan info in this.GetMarkers(spans, false))
			{
				string markerTypeName = info.Marker.MarkerTypeName;
				if (markerTypeName != null)
				{
					yield return new TagSpan<GlyphTextMarkerTag>(info.Span, new GlyphTextMarkerTag(markerTypeName, info.Marker.SelectedMarkerTypeName, info.Marker.ZIndex));
				}
			}
			IEnumerator<GlyphTextViewMarkerService.MarkerAndSpan> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x000283F0 File Offset: 0x000265F0
		internal IGlyphTextMarkerImpl[] GetSortedGlyphTextMarkers(IWpfTextViewLine line)
		{
			List<IGlyphTextMarkerImpl> markers = null;
			if (this.markerAndSpanCollection.CountInDocument != 0)
			{
				NormalizedSnapshotSpanCollection spans = new NormalizedSnapshotSpanCollection(line.Extent);
				foreach (GlyphTextViewMarkerService.MarkerAndSpan info in this.GetMarkers(spans, true))
				{
					if (markers == null)
					{
						markers = new List<IGlyphTextMarkerImpl>();
					}
					markers.Add(info.Marker);
				}
			}
			if (markers == null)
			{
				return Array.Empty<IGlyphTextMarkerImpl>();
			}
			if (markers.Count == 1)
			{
				return new IGlyphTextMarkerImpl[]
				{
					markers[0]
				};
			}
			return (from a in markers
			orderby a.ZIndex descending
			select a).ToArray<IGlyphTextMarkerImpl>();
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x000284B8 File Offset: 0x000266B8
		internal SnapshotSpan GetSpan(IGlyphTextMarker marker)
		{
			if (marker == null)
			{
				throw new ArgumentNullException("marker");
			}
			IGlyphTextMarkerImpl impl = marker as IGlyphTextMarkerImpl;
			if (impl == null)
			{
				throw new ArgumentException();
			}
			Span span = this.markerAndSpanCollection.GetSpan(impl) ?? new Span(0, 0);
			ITextSnapshot snapshot = this.TextView.TextSnapshot;
			if (span.End <= snapshot.Length)
			{
				return new SnapshotSpan(snapshot, span);
			}
			return new SnapshotSpan(snapshot, 0, 0);
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x00028538 File Offset: 0x00026738
		internal IWpfTextViewLine GetVisibleLine(IGlyphTextMarkerImpl marker)
		{
			if (marker == null)
			{
				throw new ArgumentNullException("marker");
			}
			SnapshotSpan? span = this.GetSnapshotSpan(marker);
			if (span == null)
			{
				return null;
			}
			IWpfTextViewLine wpfLine = this.TextView.TextViewLines.GetTextViewLineContainingBufferPosition(span.Value.Start);
			if (wpfLine == null || !wpfLine.IsVisible())
			{
				return null;
			}
			return wpfLine;
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x00028594 File Offset: 0x00026794
		private void WpfTextView_Closed(object sender, EventArgs e)
		{
			this.TextView.Closed -= this.WpfTextView_Closed;
			this.TextView.LayoutChanged -= this.WpfTextView_LayoutChanged;
			this.TextView.Options.OptionChanged -= this.Options_OptionChanged;
			this.TextView.Caret.PositionChanged -= this.Caret_PositionChanged;
			this.glyphTextMarkerServiceImpl.MarkerAdded -= this.GlyphTextMarkerServiceImpl_MarkerAdded;
			this.glyphTextMarkerServiceImpl.MarkerRemoved -= this.GlyphTextMarkerServiceImpl_MarkerRemoved;
			this.glyphTextMarkerServiceImpl.MarkersRemoved -= this.GlyphTextMarkerServiceImpl_MarkersRemoved;
			this.glyphTextMarkerServiceImpl.GetGlyphTextMarkerAndSpan -= this.GlyphTextMarkerServiceImpl_GetGlyphTextMarkerAndSpan;
			this.editorFormatMap.FormatMappingChanged -= this.EditorFormatMap_FormatMappingChanged;
			if (this.glyphTextMarkerTagAggregator != null)
			{
				this.glyphTextMarkerTagAggregator.BatchedTagsChanged -= this.GlyphTextMarkerTagAggregator_BatchedTagsChanged;
				this.glyphTextMarkerTagAggregator.Dispose();
			}
			this.RemoveAllMarkerElements();
			this.markerAndSpanCollection.Dispose();
			this.markerLayer.RemoveAllAdornments();
		}

		// Token: 0x040002D6 RID: 726
		private readonly IGlyphTextMarkerServiceImpl glyphTextMarkerServiceImpl;

		// Token: 0x040002D7 RID: 727
		private readonly IAdornmentLayer markerLayer;

		// Token: 0x040002D8 RID: 728
		private ITagAggregator<IGlyphTextMarkerTag> glyphTextMarkerTagAggregator;

		// Token: 0x040002D9 RID: 729
		private readonly GlyphTextViewMarkerGlyphTagger glyphTextViewMarkerGlyphTagTagger;

		// Token: 0x040002DA RID: 730
		private readonly GlyphTextViewMarkerGlyphTextMarkerTagger glyphTextViewMarkerGlyphTextMarkerTagTagger;

		// Token: 0x040002DB RID: 731
		private readonly GlyphTextViewMarkerClassificationTagger glyphTextViewMarkerClassificationTagTagger;

		// Token: 0x040002DC RID: 732
		private IDotNetSpanMap dotNetSpanMap;

		// Token: 0x040002DD RID: 733
		private readonly GlyphTextViewMarkerService.MarkerAndSpanCollection markerAndSpanCollection;

		// Token: 0x040002DE RID: 734
		private readonly IEditorFormatMap editorFormatMap;

		// Token: 0x040002DF RID: 735
		private readonly List<GlyphTextViewMarkerService.MarkerElement> markerElements;

		// Token: 0x040002E0 RID: 736
		private bool useReducedOpacityForHighContrast;

		// Token: 0x040002E1 RID: 737
		private bool isInContrastMode;

		// Token: 0x040002E2 RID: 738
		private IGlyphTextMarkerListener glyphTextMarkerListener;

		// Token: 0x040002E3 RID: 739
		private bool hasHookedCaretPositionChanged;

		// Token: 0x040002E4 RID: 740
		private bool glyphTextMarkerTagAggregatorWasNull;

		// Token: 0x040002E5 RID: 741
		private readonly AdornmentRemovedCallback onRemovedDelegate;

		// Token: 0x020007DD RID: 2013
		private sealed class MarkerAndSpanCollection
		{
			// Token: 0x17001058 RID: 4184
			// (get) Token: 0x06003BC5 RID: 15301 RVA: 0x000E7122 File Offset: 0x000E5322
			public int Count
			{
				get
				{
					return this.allMarkers.Count;
				}
			}

			// Token: 0x17001059 RID: 4185
			// (get) Token: 0x06003BC6 RID: 15302 RVA: 0x000E712F File Offset: 0x000E532F
			public int CountInDocument
			{
				get
				{
					return this.inDocMarkers.Count;
				}
			}

			// Token: 0x1700105A RID: 4186
			// (get) Token: 0x06003BC7 RID: 15303 RVA: 0x000E713C File Offset: 0x000E533C
			// (set) Token: 0x06003BC8 RID: 15304 RVA: 0x000E7144 File Offset: 0x000E5344
			public int SelectedMarkersInDocumentCount
			{
				get
				{
					return this.selectedMarkersInDocumentCount;
				}
				set
				{
					if (this.selectedMarkersInDocumentCount == value)
					{
						return;
					}
					int num = this.selectedMarkersInDocumentCount;
					this.selectedMarkersInDocumentCount = value;
					if (num == 0 != (this.selectedMarkersInDocumentCount == 0))
					{
						this.owner.SelectedMarkersInDocumentCountChanged();
					}
				}
			}

			// Token: 0x06003BC9 RID: 15305 RVA: 0x000E7176 File Offset: 0x000E5376
			public MarkerAndSpanCollection(GlyphTextViewMarkerService owner)
			{
				this.allMarkers = new List<IGlyphTextMarkerImpl>();
				this.inDocMarkers = new Dictionary<IGlyphTextMarkerImpl, Span>();
				this.owner = owner;
			}

			// Token: 0x06003BCA RID: 15306 RVA: 0x000E719C File Offset: 0x000E539C
			public void UpdateSpans(IDotNetSpanMap map)
			{
				this.inDocMarkers.Clear();
				this.SelectedMarkersInDocumentCount = 0;
				if (map != null)
				{
					List<IGlyphTextMarkerImpl> allMarkers = this.allMarkers;
					for (int i = 0; i < allMarkers.Count; i++)
					{
						IGlyphTextMarkerImpl glyphTextMarkerImpl = allMarkers[i];
						IGlyphTextMethodMarkerImpl methodMarker = glyphTextMarkerImpl as IGlyphTextMethodMarkerImpl;
						if (methodMarker == null)
						{
							IGlyphTextDotNetTokenMarkerImpl tokenMarker = glyphTextMarkerImpl as IGlyphTextDotNetTokenMarkerImpl;
							if (tokenMarker != null)
							{
								Span? span = map.ToSpan(tokenMarker.Module, tokenMarker.Token);
								if (span != null)
								{
									this.inDocMarkers.Add(tokenMarker, span.Value);
									if (tokenMarker.SelectedMarkerTypeName != null)
									{
										int num = this.SelectedMarkersInDocumentCount;
										this.SelectedMarkersInDocumentCount = num + 1;
									}
								}
							}
						}
						else
						{
							Span? span = map.ToSpan(methodMarker.Method.Module, methodMarker.Method.Token, methodMarker.ILOffset);
							if (span != null)
							{
								this.inDocMarkers.Add(methodMarker, span.Value);
								if (methodMarker.SelectedMarkerTypeName != null)
								{
									int num = this.SelectedMarkersInDocumentCount;
									this.SelectedMarkersInDocumentCount = num + 1;
								}
							}
						}
					}
				}
			}

			// Token: 0x06003BCB RID: 15307 RVA: 0x000E72B5 File Offset: 0x000E54B5
			public IEnumerable<GlyphTextViewMarkerService.MarkerAndSpan> GetMarkerAndSpans(ITextSnapshot snapshot, Span span)
			{
				foreach (KeyValuePair<IGlyphTextMarkerImpl, Span> kv in this.inDocMarkers)
				{
					if (kv.Value.IntersectsWith(span) && kv.Value.End <= snapshot.Length)
					{
						yield return new GlyphTextViewMarkerService.MarkerAndSpan(new SnapshotSpan(snapshot, kv.Value), kv.Key);
					}
				}
				Dictionary<IGlyphTextMarkerImpl, Span>.Enumerator enumerator = default(Dictionary<IGlyphTextMarkerImpl, Span>.Enumerator);
				yield break;
				yield break;
			}

			// Token: 0x06003BCC RID: 15308 RVA: 0x000E72D4 File Offset: 0x000E54D4
			public void Add(IGlyphTextMarkerImpl marker, Span? span)
			{
				this.allMarkers.Add(marker);
				if (span != null)
				{
					this.inDocMarkers.Add(marker, span.Value);
					if (marker.SelectedMarkerTypeName != null)
					{
						int num = this.SelectedMarkersInDocumentCount;
						this.SelectedMarkersInDocumentCount = num + 1;
					}
				}
			}

			// Token: 0x06003BCD RID: 15309 RVA: 0x000E7324 File Offset: 0x000E5524
			public bool Remove(IGlyphTextMarkerImpl marker)
			{
				for (int i = 0; i < this.allMarkers.Count; i++)
				{
					if (this.allMarkers[i] == marker)
					{
						this.allMarkers.RemoveAt(i);
						if (this.inDocMarkers.Remove(marker) && marker.SelectedMarkerTypeName != null)
						{
							int num = this.SelectedMarkersInDocumentCount;
							this.SelectedMarkersInDocumentCount = num - 1;
						}
						return true;
					}
				}
				return false;
			}

			// Token: 0x06003BCE RID: 15310 RVA: 0x000E738C File Offset: 0x000E558C
			public bool Remove(HashSet<IGlyphTextMarkerImpl> markers)
			{
				int removed = 0;
				for (int i = this.allMarkers.Count - 1; i >= 0; i--)
				{
					IGlyphTextMarkerImpl marker = this.allMarkers[i];
					if (markers.Contains(marker))
					{
						this.allMarkers.RemoveAt(i);
						if (this.inDocMarkers.Remove(marker) && marker.SelectedMarkerTypeName != null)
						{
							int num = this.SelectedMarkersInDocumentCount;
							this.SelectedMarkersInDocumentCount = num - 1;
						}
						removed++;
						if (removed >= markers.Count)
						{
							break;
						}
					}
				}
				return removed > 0;
			}

			// Token: 0x06003BCF RID: 15311 RVA: 0x000E740C File Offset: 0x000E560C
			public Span? GetSpan(IGlyphTextMarkerImpl marker)
			{
				Span span;
				if (this.inDocMarkers.TryGetValue(marker, out span))
				{
					return new Span?(span);
				}
				return null;
			}

			// Token: 0x06003BD0 RID: 15312 RVA: 0x000E7439 File Offset: 0x000E5639
			public void Dispose()
			{
				this.allMarkers.Clear();
				this.inDocMarkers.Clear();
			}

			// Token: 0x0400185E RID: 6238
			private readonly List<IGlyphTextMarkerImpl> allMarkers;

			// Token: 0x0400185F RID: 6239
			private readonly Dictionary<IGlyphTextMarkerImpl, Span> inDocMarkers;

			// Token: 0x04001860 RID: 6240
			private readonly GlyphTextViewMarkerService owner;

			// Token: 0x04001861 RID: 6241
			private int selectedMarkersInDocumentCount;
		}

		// Token: 0x020007DE RID: 2014
		private sealed class MarkerElement : UIElement
		{
			// Token: 0x1700105B RID: 4187
			// (get) Token: 0x06003BD1 RID: 15313 RVA: 0x000E7451 File Offset: 0x000E5651
			// (set) Token: 0x06003BD2 RID: 15314 RVA: 0x000E7459 File Offset: 0x000E5659
			public Brush BackgroundBrush
			{
				get
				{
					return this.backgroundBrush;
				}
				set
				{
					if (!BrushComparer.Equals(value, this.backgroundBrush))
					{
						this.backgroundBrush = value;
						base.InvalidateVisual();
					}
				}
			}

			// Token: 0x1700105C RID: 4188
			// (get) Token: 0x06003BD3 RID: 15315 RVA: 0x000E7476 File Offset: 0x000E5676
			// (set) Token: 0x06003BD4 RID: 15316 RVA: 0x000E747E File Offset: 0x000E567E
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

			// Token: 0x1700105D RID: 4189
			// (get) Token: 0x06003BD5 RID: 15317 RVA: 0x000E7496 File Offset: 0x000E5696
			public SnapshotSpan Span { get; }

			// Token: 0x1700105E RID: 4190
			// (get) Token: 0x06003BD6 RID: 15318 RVA: 0x000E749E File Offset: 0x000E569E
			public string FormatType { get; }

			// Token: 0x1700105F RID: 4191
			// (get) Token: 0x06003BD7 RID: 15319 RVA: 0x000E74A6 File Offset: 0x000E56A6
			public string Type { get; }

			// Token: 0x17001060 RID: 4192
			// (get) Token: 0x06003BD8 RID: 15320 RVA: 0x000E74AE File Offset: 0x000E56AE
			public string SelectedType { get; }

			// Token: 0x17001061 RID: 4193
			// (get) Token: 0x06003BD9 RID: 15321 RVA: 0x000E74B6 File Offset: 0x000E56B6
			public int ZIndex { get; }

			// Token: 0x06003BDA RID: 15322 RVA: 0x000E74C0 File Offset: 0x000E56C0
			public MarkerElement(SnapshotSpan span, string formatType, string type, string selectedType, int zIndex, Geometry geometry)
			{
				if (span.Snapshot == null)
				{
					throw new ArgumentException();
				}
				this.Span = span;
				this.FormatType = formatType;
				if (type == null)
				{
					throw new ArgumentNullException("type");
				}
				this.Type = type;
				this.SelectedType = selectedType;
				this.ZIndex = zIndex;
				if (geometry == null)
				{
					throw new ArgumentNullException("geometry");
				}
				this.geometry = geometry;
				Panel.SetZIndex(this, zIndex);
			}

			// Token: 0x06003BDB RID: 15323 RVA: 0x000E7535 File Offset: 0x000E5735
			protected override void OnRender(DrawingContext drawingContext)
			{
				base.OnRender(drawingContext);
				drawingContext.DrawGeometry(this.BackgroundBrush, this.Pen, this.geometry);
			}

			// Token: 0x04001862 RID: 6242
			private readonly Geometry geometry;

			// Token: 0x04001863 RID: 6243
			private Brush backgroundBrush;

			// Token: 0x04001864 RID: 6244
			private Pen pen;
		}

		// Token: 0x020007DF RID: 2015
		private struct MarkerAndSpan
		{
			// Token: 0x17001062 RID: 4194
			// (get) Token: 0x06003BDC RID: 15324 RVA: 0x000E7556 File Offset: 0x000E5756
			public readonly SnapshotSpan Span { get; }

			// Token: 0x17001063 RID: 4195
			// (get) Token: 0x06003BDD RID: 15325 RVA: 0x000E755E File Offset: 0x000E575E
			public readonly IGlyphTextMarkerImpl Marker { get; }

			// Token: 0x06003BDE RID: 15326 RVA: 0x000E7566 File Offset: 0x000E5766
			public MarkerAndSpan(SnapshotSpan span, IGlyphTextMarkerImpl marker)
			{
				this.Span = span;
				this.Marker = marker;
			}
		}
	}
}
