using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using dnSpy.Text.Editor;
using dnSpy.Text.WPF;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000449 RID: 1097
	internal sealed class HexSelectionLayer
	{
		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x060024E6 RID: 9446 RVA: 0x0009B8D9 File Offset: 0x00099AD9
		// (set) Token: 0x060024E7 RID: 9447 RVA: 0x0009B8E1 File Offset: 0x00099AE1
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

		// Token: 0x060024E8 RID: 9448 RVA: 0x0009B8FC File Offset: 0x00099AFC
		public HexSelectionLayer(HexSelectionImpl hexSelection, HexAdornmentLayer layer, IEditorFormatMap editorFormatMap)
		{
			this.markerElementRemovedCallBack = delegate(object tag, UIElement element)
			{
				this.OnMarkerElementRemoved();
			};
			if (hexSelection == null)
			{
				throw new ArgumentNullException("hexSelection");
			}
			this.hexSelection = hexSelection;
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
			hexSelection.HexView.Options.OptionChanged += this.Options_OptionChanged;
			hexSelection.SelectionChanged += this.HexSelection_SelectionChanged;
			hexSelection.HexView.LayoutChanged += this.HexView_LayoutChanged;
			editorFormatMap.FormatMappingChanged += this.EditorFormatMap_FormatMappingChanged;
			this.UpdateBackgroundBrush();
		}

		// Token: 0x060024E9 RID: 9449 RVA: 0x0009B9C0 File Offset: 0x00099BC0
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

		// Token: 0x060024EA RID: 9450 RVA: 0x0009BA09 File Offset: 0x00099C09
		private Brush GetBackgroundBrush()
		{
			return ResourceDictionaryUtilities.GetBackgroundBrush(this.editorFormatMap.GetProperties(this.IsActive ? "HexSelection" : "HexInactiveSelectedText"), this.IsActive ? SystemColors.HighlightBrush : SystemColors.GrayTextBrush);
		}

		// Token: 0x060024EB RID: 9451 RVA: 0x0009BA43 File Offset: 0x00099C43
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "HexViewHost/IsInContrastMode")
			{
				this.UpdateIsInContrastModeOption();
			}
		}

		// Token: 0x060024EC RID: 9452 RVA: 0x0009BA60 File Offset: 0x00099C60
		private void UpdateIsInContrastModeOption()
		{
			double newValue = this.hexSelection.HexView.Options.IsInContrastMode() ? 1.0 : 0.4;
			if (this.layer.Opacity != newValue)
			{
				this.layer.Opacity = newValue;
			}
		}

		// Token: 0x060024ED RID: 9453 RVA: 0x0009BAB3 File Offset: 0x00099CB3
		private void EditorFormatMap_FormatMappingChanged(object sender, FormatItemsEventArgs e)
		{
			if ((this.IsActive && e.ChangedItems.Contains("HexSelection")) || (!this.IsActive && e.ChangedItems.Contains("HexInactiveSelectedText")))
			{
				this.UpdateBackgroundBrush();
			}
		}

		// Token: 0x060024EE RID: 9454 RVA: 0x0009BAEF File Offset: 0x00099CEF
		private void HexView_LayoutChanged(object sender, HexViewLayoutChangedEventArgs e)
		{
			if (e.NewOrReformattedLines.Count > 0 || e.TranslatedLines.Count > 0 || e.VerticalTranslation)
			{
				this.SetNewSelection();
			}
		}

		// Token: 0x060024EF RID: 9455 RVA: 0x0009BB1C File Offset: 0x00099D1C
		private void SetNewSelection()
		{
			this.RemoveAllAdornments();
			if (this.hexSelection.IsEmpty)
			{
				return;
			}
			ValueTuple<HexBufferSpan, Geometry>? info = this.CreateStreamSelection();
			if (info == null)
			{
				return;
			}
			this.CreateMarkerElement(info.Value.Item1, info.Value.Item2);
		}

		// Token: 0x060024F0 RID: 9456 RVA: 0x0009BB6C File Offset: 0x00099D6C
		private void CreateMarkerElement(HexBufferSpan fullSpan, Geometry geo)
		{
			this.RemoveAllAdornments();
			this.markerElement = new HexSelectionLayer.MarkerElement(geo);
			this.markerElement.BackgroundBrush = this.backgroundBrush;
			if (!this.layer.AddAdornment(AdornmentPositioningBehavior.TextRelative, new HexBufferSpan?(fullSpan), null, this.markerElement, this.markerElementRemovedCallBack))
			{
				this.OnMarkerElementRemoved();
			}
		}

		// Token: 0x060024F1 RID: 9457 RVA: 0x0009BBC3 File Offset: 0x00099DC3
		private void OnMarkerElementRemoved()
		{
			this.markerElement = null;
		}

		// Token: 0x060024F2 RID: 9458 RVA: 0x0009BBCC File Offset: 0x00099DCC
		[return: TupleElementNames(new string[]
		{
			"span",
			"geometry"
		})]
		private ValueTuple<HexBufferSpan, Geometry>? CreateStreamSelection()
		{
			WpfHexViewLineCollection linesColl = (WpfHexViewLineCollection)this.hexSelection.HexView.HexViewLines;
			HexBufferSpan? span = this.hexSelection.StreamSelectionSpan.Overlap(linesColl.FormattedSpan);
			if (span == null)
			{
				return null;
			}
			Geometry geo = linesColl.GetMarkerGeometry(span.Value, HexSpanSelectionFlags.Selection);
			if (geo == null)
			{
				return null;
			}
			return new ValueTuple<HexBufferSpan, Geometry>?(new ValueTuple<HexBufferSpan, Geometry>(span.Value, geo));
		}

		// Token: 0x060024F3 RID: 9459 RVA: 0x0009BC4D File Offset: 0x00099E4D
		public void OnModeUpdated()
		{
			this.SetNewSelection();
		}

		// Token: 0x060024F4 RID: 9460 RVA: 0x0009BC55 File Offset: 0x00099E55
		private void HexSelection_SelectionChanged(object sender, EventArgs e)
		{
			this.SetNewSelection();
		}

		// Token: 0x060024F5 RID: 9461 RVA: 0x0009BC5D File Offset: 0x00099E5D
		private void RemoveAllAdornments()
		{
			this.layer.RemoveAllAdornments();
			this.markerElement = null;
		}

		// Token: 0x060024F6 RID: 9462 RVA: 0x0009BC74 File Offset: 0x00099E74
		internal void Dispose()
		{
			this.RemoveAllAdornments();
			this.hexSelection.HexView.Options.OptionChanged -= this.Options_OptionChanged;
			this.hexSelection.SelectionChanged -= this.HexSelection_SelectionChanged;
			this.hexSelection.HexView.LayoutChanged -= this.HexView_LayoutChanged;
			this.editorFormatMap.FormatMappingChanged -= this.EditorFormatMap_FormatMappingChanged;
		}

		// Token: 0x04000E51 RID: 3665
		private bool isActive;

		// Token: 0x04000E52 RID: 3666
		private readonly HexSelectionImpl hexSelection;

		// Token: 0x04000E53 RID: 3667
		private readonly HexAdornmentLayer layer;

		// Token: 0x04000E54 RID: 3668
		private readonly IEditorFormatMap editorFormatMap;

		// Token: 0x04000E55 RID: 3669
		private Brush backgroundBrush;

		// Token: 0x04000E56 RID: 3670
		private HexSelectionLayer.MarkerElement markerElement;

		// Token: 0x04000E57 RID: 3671
		private readonly AdornmentRemovedCallback markerElementRemovedCallBack;

		// Token: 0x02000AA3 RID: 2723
		private sealed class MarkerElement : UIElement
		{
			// Token: 0x170011DD RID: 4573
			// (get) Token: 0x06004435 RID: 17461 RVA: 0x000FE0EB File Offset: 0x000FC2EB
			// (set) Token: 0x06004436 RID: 17462 RVA: 0x000FE0F3 File Offset: 0x000FC2F3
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

			// Token: 0x170011DE RID: 4574
			// (get) Token: 0x06004437 RID: 17463 RVA: 0x000FE11E File Offset: 0x000FC31E
			// (set) Token: 0x06004438 RID: 17464 RVA: 0x000FE126 File Offset: 0x000FC326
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

			// Token: 0x06004439 RID: 17465 RVA: 0x000FE13E File Offset: 0x000FC33E
			public MarkerElement(Geometry geometry)
			{
				if (geometry == null)
				{
					throw new ArgumentNullException("geometry");
				}
				this.geometry = geometry;
			}

			// Token: 0x0600443A RID: 17466 RVA: 0x000FE15C File Offset: 0x000FC35C
			protected override void OnRender(DrawingContext drawingContext)
			{
				base.OnRender(drawingContext);
				drawingContext.DrawGeometry(this.BackgroundBrush, this.Pen, this.geometry);
			}

			// Token: 0x04001E34 RID: 7732
			private readonly Geometry geometry;

			// Token: 0x04001E35 RID: 7733
			private Brush backgroundBrush;

			// Token: 0x04001E36 RID: 7734
			private Pen pen;
		}
	}
}
