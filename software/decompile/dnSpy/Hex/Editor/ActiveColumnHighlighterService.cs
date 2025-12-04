using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Classification;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Text.WPF;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200040F RID: 1039
	internal sealed class ActiveColumnHighlighterService
	{
		// Token: 0x0600229A RID: 8858 RVA: 0x0008E8BC File Offset: 0x0008CABC
		public ActiveColumnHighlighterService(WpfHexView wpfHexView, HexEditorFormatMapService editorFormatMapService)
		{
			if (editorFormatMapService == null)
			{
				throw new ArgumentNullException("editorFormatMapService");
			}
			this.rectangleElements = new List<ActiveColumnHighlighterService.RectangleElement>();
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			this.wpfHexView = wpfHexView;
			this.editorFormatMap = editorFormatMapService.GetEditorFormatMap(wpfHexView);
			wpfHexView.Closed += this.WpfHexView_Closed;
			wpfHexView.Options.OptionChanged += this.Options_OptionChanged;
			this.UpdateEnabled();
		}

		// Token: 0x0600229B RID: 8859 RVA: 0x0008E93C File Offset: 0x0008CB3C
		private void UpdateEnabled()
		{
			bool newEnabled = this.wpfHexView.Options.HighlightActiveColumn();
			if (newEnabled == this.enabled)
			{
				return;
			}
			this.enabled = newEnabled;
			if (this.enabled)
			{
				if (this.adornmentLayer == null)
				{
					this.adornmentLayer = this.wpfHexView.GetAdornmentLayer("hex-ActiveColumnHighlighter");
				}
				this.HookEnabledEvents();
			}
			else
			{
				this.UnhookEnabledEvents();
			}
			this.DelayRecreateRectangles();
		}

		// Token: 0x0600229C RID: 8860 RVA: 0x0008E9A8 File Offset: 0x0008CBA8
		private void HookEnabledEvents()
		{
			this.wpfHexView.LayoutChanged += this.WpfHexView_LayoutChanged;
			this.editorFormatMap.FormatMappingChanged += this.EditorFormatMap_FormatMappingChanged;
			this.wpfHexView.Caret.PositionChanged += this.Caret_PositionChanged;
		}

		// Token: 0x0600229D RID: 8861 RVA: 0x0008EA00 File Offset: 0x0008CC00
		private void UnhookEnabledEvents()
		{
			this.wpfHexView.LayoutChanged -= this.WpfHexView_LayoutChanged;
			this.editorFormatMap.FormatMappingChanged -= this.EditorFormatMap_FormatMappingChanged;
			this.wpfHexView.Caret.PositionChanged -= this.Caret_PositionChanged;
		}

		// Token: 0x0600229E RID: 8862 RVA: 0x0008EA58 File Offset: 0x0008CC58
		private void Caret_PositionChanged(object sender, HexCaretPositionChangedEventArgs e)
		{
			if (e.OldPosition.Position.ActiveColumn != e.NewPosition.Position.ActiveColumn)
			{
				this.RecreateRectangles();
			}
		}

		// Token: 0x0600229F RID: 8863 RVA: 0x0008EA99 File Offset: 0x0008CC99
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "HexView/HighlightActiveColumn")
			{
				this.UpdateEnabled();
			}
		}

		// Token: 0x060022A0 RID: 8864 RVA: 0x0008EAB4 File Offset: 0x0008CCB4
		private void WpfHexView_LayoutChanged(object sender, HexViewLayoutChangedEventArgs e)
		{
			bool recreate = false;
			if (this.latestBufferLines != this.wpfHexView.BufferLines)
			{
				recreate = true;
			}
			else if (e.OldViewState.ViewportHeight != e.NewViewState.ViewportHeight)
			{
				recreate = true;
			}
			if (recreate)
			{
				this.RecreateRectangles();
				return;
			}
			this.UpdateRectanglesPositions(e);
		}

		// Token: 0x060022A1 RID: 8865 RVA: 0x0008EB08 File Offset: 0x0008CD08
		private void UpdateRectanglesPositions(HexViewLayoutChangedEventArgs e)
		{
			double d = e.NewViewState.ViewportTop - e.OldViewState.ViewportTop;
			if (Math.Abs(d) <= 0.001)
			{
				return;
			}
			foreach (ActiveColumnHighlighterService.RectangleElement rectElem in this.rectangleElements)
			{
				Canvas.SetTop(rectElem, Canvas.GetTop(rectElem) + d);
			}
		}

		// Token: 0x060022A2 RID: 8866 RVA: 0x0008EB8C File Offset: 0x0008CD8C
		private void EditorFormatMap_FormatMappingChanged(object sender, FormatItemsEventArgs e)
		{
			if (this.wpfHexView.IsClosed)
			{
				return;
			}
			if (e.ChangedItems.Contains("HexHighlightedValuesColumn") || e.ChangedItems.Contains("HexHighlightedAsciiColumn"))
			{
				this.DelayRecreateRectangles();
			}
		}

		// Token: 0x060022A3 RID: 8867 RVA: 0x0008EBC9 File Offset: 0x0008CDC9
		private void DelayRecreateRectangles()
		{
			if (this.delayRecreateRectanglesCalled)
			{
				return;
			}
			this.wpfHexView.VisualElement.Dispatcher.BeginInvoke(DispatcherPriority.Send, new Action(this.RecreateRectangles));
		}

		// Token: 0x060022A4 RID: 8868 RVA: 0x0008EBF8 File Offset: 0x0008CDF8
		private void RecreateRectangles()
		{
			this.delayRecreateRectanglesCalled = false;
			if (this.wpfHexView.IsClosed)
			{
				return;
			}
			this.RemoveAllRectangles();
			if (!this.enabled)
			{
				return;
			}
			if (this.wpfHexView.ViewportHeight == 0.0)
			{
				return;
			}
			HexViewLine line = this.wpfHexView.HexViewLines.FirstVisibleLine;
			double viewportTop = this.wpfHexView.ViewportTop;
			double viewportBottom = this.wpfHexView.ViewportBottom;
			foreach (ValueTuple<HexColumnType, Rect> info in this.GetRectanglePositions(line))
			{
				ResourceDictionary props = this.editorFormatMap.GetProperties(ActiveColumnHighlighterService.GetClassificationTypeName(info.Item1));
				Brush bgBrush = this.GetBackgroundBrush(props);
				if (bgBrush != null && !BrushComparer.Equals(bgBrush, Brushes.Transparent))
				{
					ActiveColumnHighlighterService.RectangleElement lineElem = new ActiveColumnHighlighterService.RectangleElement(info.Item1, info.Item2, bgBrush, null);
					if (this.adornmentLayer.AddAdornment(AdornmentPositioningBehavior.OwnerControlled, null, null, lineElem, null))
					{
						this.rectangleElements.Add(lineElem);
					}
				}
			}
			this.latestBufferLines = this.wpfHexView.BufferLines;
		}

		// Token: 0x060022A5 RID: 8869 RVA: 0x0008ED28 File Offset: 0x0008CF28
		private static string GetClassificationTypeName(HexColumnType column)
		{
			switch (column)
			{
			case HexColumnType.Values:
				return "HexHighlightedValuesColumn";
			case HexColumnType.Ascii:
				return "HexHighlightedAsciiColumn";
			}
			throw new ArgumentOutOfRangeException("column");
		}

		// Token: 0x060022A6 RID: 8870 RVA: 0x0008ED54 File Offset: 0x0008CF54
		private Brush GetBackgroundBrush(ResourceDictionary props)
		{
			object obj = props["BackgroundColor"];
			Brush newBrush;
			if (obj is Color)
			{
				Color color = (Color)obj;
				newBrush = new SolidColorBrush(color);
				newBrush.Opacity = 0.4;
				newBrush.Freeze();
			}
			else
			{
				SolidColorBrush scBrush = props["Background"] as SolidColorBrush;
				if (scBrush != null)
				{
					newBrush = new SolidColorBrush(scBrush.Color);
					newBrush.Opacity = 0.4;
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
			return newBrush;
		}

		// Token: 0x060022A7 RID: 8871 RVA: 0x0008EE00 File Offset: 0x0008D000
		private static Rect? GetBounds(IList<TextBounds> boundsColl)
		{
			double left = double.PositiveInfinity;
			double right = double.NegativeInfinity;
			double top = double.PositiveInfinity;
			double bottom = double.NegativeInfinity;
			foreach (TextBounds bounds in boundsColl)
			{
				left = Math.Min(left, bounds.Left);
				right = Math.Max(right, bounds.Right);
				top = Math.Min(top, bounds.TextTop);
				bottom = Math.Max(bottom, bounds.TextBottom);
			}
			if (left == double.PositiveInfinity || right == double.NegativeInfinity || top == double.PositiveInfinity || bottom == double.NegativeInfinity)
			{
				return null;
			}
			if (left > right)
			{
				right = left;
			}
			if (top > bottom)
			{
				bottom = top;
			}
			return new Rect?(new Rect(left, top, right - left, bottom - top));
		}

		// Token: 0x060022A8 RID: 8872 RVA: 0x0008EF08 File Offset: 0x0008D108
		[return: TupleElementNames(new string[]
		{
			"type",
			"rect"
		})]
		private IEnumerable<ValueTuple<HexColumnType, Rect>> GetRectanglePositions(HexViewLine line)
		{
			HexColumnType column = this.wpfHexView.Caret.Position.Position.ActiveColumn;
			if (!line.BufferLine.IsColumnPresent(column))
			{
				yield break;
			}
			Span span = line.BufferLine.GetSpan(column, false);
			Rect? rect = ActiveColumnHighlighterService.GetBounds(line.GetNormalizedTextBounds(span));
			if (rect == null || rect.Value.Width <= 0.0)
			{
				yield break;
			}
			yield return new ValueTuple<HexColumnType, Rect>(column, new Rect(rect.Value.X, this.wpfHexView.ViewportTop, rect.Value.Width, this.wpfHexView.ViewportHeight));
			yield break;
		}

		// Token: 0x060022A9 RID: 8873 RVA: 0x0008EF1F File Offset: 0x0008D11F
		private void RemoveAllRectangles()
		{
			HexAdornmentLayer hexAdornmentLayer = this.adornmentLayer;
			if (hexAdornmentLayer != null)
			{
				hexAdornmentLayer.RemoveAllAdornments();
			}
			this.rectangleElements.Clear();
		}

		// Token: 0x060022AA RID: 8874 RVA: 0x0008EF40 File Offset: 0x0008D140
		private void WpfHexView_Closed(object sender, EventArgs e)
		{
			this.RemoveAllRectangles();
			this.latestBufferLines = null;
			this.wpfHexView.Closed -= this.WpfHexView_Closed;
			this.wpfHexView.Options.OptionChanged -= this.Options_OptionChanged;
			this.UnhookEnabledEvents();
		}

		// Token: 0x04000D6E RID: 3438
		private readonly WpfHexView wpfHexView;

		// Token: 0x04000D6F RID: 3439
		private readonly IEditorFormatMap editorFormatMap;

		// Token: 0x04000D70 RID: 3440
		private HexAdornmentLayer adornmentLayer;

		// Token: 0x04000D71 RID: 3441
		private bool enabled;

		// Token: 0x04000D72 RID: 3442
		private readonly List<ActiveColumnHighlighterService.RectangleElement> rectangleElements;

		// Token: 0x04000D73 RID: 3443
		[Export(typeof(HexAdornmentLayerDefinition))]
		[Name("hex-ActiveColumnHighlighter")]
		[Order(Before = "hex-BottomLayer")]
		[Order(Before = "hex-TopLayer")]
		private static HexAdornmentLayerDefinition theAdornmentLayerDefinition;

		// Token: 0x04000D74 RID: 3444
		private HexBufferLineFormatter latestBufferLines;

		// Token: 0x04000D75 RID: 3445
		private bool delayRecreateRectanglesCalled;

		// Token: 0x02000A75 RID: 2677
		private sealed class RectangleElement : UIElement
		{
			// Token: 0x170011A9 RID: 4521
			// (get) Token: 0x06004351 RID: 17233 RVA: 0x000FAA10 File Offset: 0x000F8C10
			public HexColumnType Column { get; }

			// Token: 0x06004352 RID: 17234 RVA: 0x000FAA18 File Offset: 0x000F8C18
			public RectangleElement(HexColumnType column, Rect rect, Brush brush, Pen pen)
			{
				Canvas.SetTop(this, 0.0);
				this.Column = column;
				this.rect = rect;
				this.brush = brush;
				this.pen = pen;
			}

			// Token: 0x06004353 RID: 17235 RVA: 0x000FAA4C File Offset: 0x000F8C4C
			protected override void OnRender(DrawingContext drawingContext)
			{
				base.OnRender(drawingContext);
				drawingContext.DrawRectangle(this.brush, this.pen, this.rect);
			}

			// Token: 0x04001D6B RID: 7531
			private readonly Rect rect;

			// Token: 0x04001D6C RID: 7532
			private readonly Brush brush;

			// Token: 0x04001D6D RID: 7533
			private readonly Pen pen;
		}
	}
}
