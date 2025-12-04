using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using dnSpy.Text.WPF;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000161 RID: 353
	internal sealed class TextSelectionLayer
	{
		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000BB9 RID: 3001 RVA: 0x000366FC File Offset: 0x000348FC
		// (set) Token: 0x06000BBA RID: 3002 RVA: 0x00036704 File Offset: 0x00034904
		public bool IsActive
		{
			get
			{
				return this.isActive;
			}
			set
			{
				if (this.isActive != value)
				{
					this.isActive = value;
					this.UpdateBackgroundBrush();
				}
			}
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x0003671C File Offset: 0x0003491C
		public TextSelectionLayer(TextSelection textSelection, IAdornmentLayer layer, IEditorFormatMap editorFormatMap)
		{
			this.markerElementRemovedCallBack = delegate(object tag, UIElement element)
			{
				this.OnMarkerElementRemoved();
			};
			if (textSelection == null)
			{
				throw new ArgumentNullException("textSelection");
			}
			this.textSelection = textSelection;
			if (layer == null)
			{
				throw new ArgumentNullException("layer");
			}
			this.layer = layer;
			if (editorFormatMap == null)
			{
				throw new ArgumentNullException("editorFormatMap");
			}
			this.editorFormatMap = editorFormatMap;
			textSelection.TextView.Options.OptionChanged += this.Options_OptionChanged;
			textSelection.SelectionChanged += this.TextSelection_SelectionChanged;
			textSelection.TextView.LayoutChanged += this.TextView_LayoutChanged;
			editorFormatMap.FormatMappingChanged += this.EditorFormatMap_FormatMappingChanged;
			this.UpdateBackgroundBrush();
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x000367E0 File Offset: 0x000349E0
		private void UpdateBackgroundBrush()
		{
			this.UpdateIsInContrastModeOption();
			Brush newBackgroundBrush = this.GetBackgroundBrush();
			if (BrushComparer.Equals(newBackgroundBrush, this.backgroundBrush))
			{
				return;
			}
			this.backgroundBrush = newBackgroundBrush;
			if (this.markerElement != null)
			{
				this.markerElement.BackgroundBrush = this.backgroundBrush;
			}
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x00036829 File Offset: 0x00034A29
		private Brush GetBackgroundBrush()
		{
			return ResourceDictionaryUtilities.GetBackgroundBrush(this.editorFormatMap.GetProperties(this.IsActive ? "Selected Text" : "Inactive Selected Text"), this.IsActive ? SystemColors.HighlightBrush : SystemColors.GrayTextBrush);
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x00036863 File Offset: 0x00034A63
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "TextViewHost/IsInContrastMode")
			{
				this.UpdateIsInContrastModeOption();
			}
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x00036880 File Offset: 0x00034A80
		private void UpdateIsInContrastModeOption()
		{
			double newValue = this.textSelection.TextView.Options.IsInContrastMode() ? 1.0 : 0.4;
			if (this.layer.Opacity != newValue)
			{
				this.layer.Opacity = newValue;
			}
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x000368D3 File Offset: 0x00034AD3
		private void EditorFormatMap_FormatMappingChanged(object sender, FormatItemsEventArgs e)
		{
			if ((this.IsActive && e.ChangedItems.Contains("Selected Text")) || (!this.IsActive && e.ChangedItems.Contains("Inactive Selected Text")))
			{
				this.UpdateBackgroundBrush();
			}
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x00036910 File Offset: 0x00034B10
		private void TextView_LayoutChanged(object sender, TextViewLayoutChangedEventArgs e)
		{
			if (e.OldSnapshot != e.NewSnapshot)
			{
				this.SetNewSelection();
				return;
			}
			if (e.NewOrReformattedLines.Count > 0 || e.TranslatedLines.Count > 0 || e.VerticalTranslation)
			{
				this.SetNewSelection();
			}
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x0003695C File Offset: 0x00034B5C
		private void SetNewSelection()
		{
			if (this.setNewSelectionCounter > 0)
			{
				return;
			}
			try
			{
				this.setNewSelectionCounter++;
				this.SetNewSelectionCore();
			}
			finally
			{
				this.setNewSelectionCounter--;
			}
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x000369AC File Offset: 0x00034BAC
		private void SetNewSelectionCore()
		{
			this.RemoveAllAdornments();
			if (this.textSelection.IsEmpty)
			{
				return;
			}
			if (this.textSelection.Mode == TextSelectionMode.Stream)
			{
				ValueTuple<SnapshotSpan, Geometry>? info = this.CreateStreamSelection();
				if (info == null)
				{
					return;
				}
				this.CreateMarkerElement(info.Value.Item1, info.Value.Item2);
				return;
			}
			else
			{
				ValueTuple<SnapshotSpan, Geometry>? info2 = this.CreateBoxSelection();
				if (info2 == null)
				{
					return;
				}
				this.CreateMarkerElement(info2.Value.Item1, info2.Value.Item2);
				return;
			}
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x00036A3C File Offset: 0x00034C3C
		private void CreateMarkerElement(SnapshotSpan fullSpan, Geometry geo)
		{
			this.RemoveAllAdornments();
			this.markerElement = new TextSelectionLayer.MarkerElement(geo);
			this.markerElement.BackgroundBrush = this.backgroundBrush;
			if (!this.layer.AddAdornment(AdornmentPositioningBehavior.TextRelative, new SnapshotSpan?(fullSpan), null, this.markerElement, this.markerElementRemovedCallBack))
			{
				this.OnMarkerElementRemoved();
			}
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x00036A93 File Offset: 0x00034C93
		private void OnMarkerElementRemoved()
		{
			this.markerElement = null;
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x00036A9C File Offset: 0x00034C9C
		[return: TupleElementNames(new string[]
		{
			"span",
			"geometry"
		})]
		private ValueTuple<SnapshotSpan, Geometry>? CreateStreamSelection()
		{
			bool isMultiLine = MarkerHelper.IsMultiLineSpan(this.textSelection.TextView, this.textSelection.StreamSelectionSpan.SnapshotSpan);
			VirtualSnapshotSpan? span = this.textSelection.StreamSelectionSpan.Overlap(new VirtualSnapshotSpan(this.textSelection.TextView.TextViewLines.FormattedSpan));
			if (span == null)
			{
				return null;
			}
			Geometry geo = MarkerHelper.CreateGeometry(this.textSelection.TextView, span.Value, false, isMultiLine);
			if (geo == null)
			{
				return null;
			}
			return new ValueTuple<SnapshotSpan, Geometry>?(new ValueTuple<SnapshotSpan, Geometry>(span.Value.SnapshotSpan, geo));
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x00036B54 File Offset: 0x00034D54
		[return: TupleElementNames(new string[]
		{
			"span",
			"geometry"
		})]
		private ValueTuple<SnapshotSpan, Geometry>? CreateBoxSelection()
		{
			ReadOnlyCollection<VirtualSnapshotSpan> allSpans = this.textSelection.VirtualSelectedSpans;
			List<VirtualSnapshotSpan> spans = this.GetVisibleBoxSpans(allSpans);
			if (spans.Count == 0)
			{
				return null;
			}
			Geometry geo = MarkerHelper.CreateBoxGeometry(this.textSelection.TextView, spans, allSpans.Count > 1, false);
			if (geo == null)
			{
				return null;
			}
			return new ValueTuple<SnapshotSpan, Geometry>?(new ValueTuple<SnapshotSpan, Geometry>(new SnapshotSpan(spans[0].SnapshotSpan.Start, spans[spans.Count - 1].SnapshotSpan.End), geo));
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x00036BFC File Offset: 0x00034DFC
		private List<VirtualSnapshotSpan> GetVisibleBoxSpans(IList<VirtualSnapshotSpan> allSpans)
		{
			List<VirtualSnapshotSpan> list = new List<VirtualSnapshotSpan>(allSpans.Count);
			SnapshotSpan visibleSpan = this.textSelection.TextView.TextViewLines.FormattedSpan;
			foreach (VirtualSnapshotSpan span in allSpans)
			{
				if (visibleSpan.Contains(span.SnapshotSpan))
				{
					list.Add(span);
				}
			}
			return list;
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x00036C78 File Offset: 0x00034E78
		public void OnModeUpdated()
		{
			this.SetNewSelection();
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x00036C80 File Offset: 0x00034E80
		private void TextSelection_SelectionChanged(object sender, EventArgs e)
		{
			this.SetNewSelection();
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x00036C88 File Offset: 0x00034E88
		private void RemoveAllAdornments()
		{
			this.layer.RemoveAllAdornments();
			this.markerElement = null;
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x00036C9C File Offset: 0x00034E9C
		internal void Dispose()
		{
			this.RemoveAllAdornments();
			this.textSelection.TextView.Options.OptionChanged -= this.Options_OptionChanged;
			this.textSelection.SelectionChanged -= this.TextSelection_SelectionChanged;
			this.textSelection.TextView.LayoutChanged -= this.TextView_LayoutChanged;
			this.editorFormatMap.FormatMappingChanged -= this.EditorFormatMap_FormatMappingChanged;
		}

		// Token: 0x0400040E RID: 1038
		private bool isActive;

		// Token: 0x0400040F RID: 1039
		private readonly TextSelection textSelection;

		// Token: 0x04000410 RID: 1040
		private readonly IAdornmentLayer layer;

		// Token: 0x04000411 RID: 1041
		private readonly IEditorFormatMap editorFormatMap;

		// Token: 0x04000412 RID: 1042
		private Brush backgroundBrush;

		// Token: 0x04000413 RID: 1043
		private TextSelectionLayer.MarkerElement markerElement;

		// Token: 0x04000414 RID: 1044
		private int setNewSelectionCounter;

		// Token: 0x04000415 RID: 1045
		private readonly AdornmentRemovedCallback markerElementRemovedCallBack;

		// Token: 0x02000814 RID: 2068
		private sealed class MarkerElement : UIElement
		{
			// Token: 0x17001090 RID: 4240
			// (get) Token: 0x06003CD7 RID: 15575 RVA: 0x000EA364 File Offset: 0x000E8564
			// (set) Token: 0x06003CD8 RID: 15576 RVA: 0x000EA36C File Offset: 0x000E856C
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

			// Token: 0x17001091 RID: 4241
			// (get) Token: 0x06003CD9 RID: 15577 RVA: 0x000EA397 File Offset: 0x000E8597
			// (set) Token: 0x06003CDA RID: 15578 RVA: 0x000EA39F File Offset: 0x000E859F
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

			// Token: 0x06003CDB RID: 15579 RVA: 0x000EA3B7 File Offset: 0x000E85B7
			public MarkerElement(Geometry geometry)
			{
				if (geometry == null)
				{
					throw new ArgumentNullException("geometry");
				}
				this.geometry = geometry;
			}

			// Token: 0x06003CDC RID: 15580 RVA: 0x000EA3D5 File Offset: 0x000E85D5
			protected override void OnRender(DrawingContext drawingContext)
			{
				base.OnRender(drawingContext);
				drawingContext.DrawGeometry(this.BackgroundBrush, this.Pen, this.geometry);
			}

			// Token: 0x0400193F RID: 6463
			private readonly Geometry geometry;

			// Token: 0x04001940 RID: 6464
			private Brush backgroundBrush;

			// Token: 0x04001941 RID: 6465
			private Pen pen;
		}
	}
}
