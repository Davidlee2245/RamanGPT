using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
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
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000416 RID: 1046
	internal sealed class ColumnLineSeparatorService
	{
		// Token: 0x060022BD RID: 8893 RVA: 0x0008F15C File Offset: 0x0008D35C
		public ColumnLineSeparatorService(WpfHexView wpfHexView, HexEditorFormatMapService editorFormatMapService)
		{
			if (editorFormatMapService == null)
			{
				throw new ArgumentNullException("editorFormatMapService");
			}
			this.lineElements = new List<ColumnLineSeparatorService.LineElement>();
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

		// Token: 0x060022BE RID: 8894 RVA: 0x0008F1DC File Offset: 0x0008D3DC
		private void UpdateEnabled()
		{
			bool newEnabled = this.wpfHexView.Options.ShowColumnLines();
			if (newEnabled == this.enabled)
			{
				return;
			}
			this.enabled = newEnabled;
			if (this.enabled)
			{
				if (this.adornmentLayer == null)
				{
					this.adornmentLayer = this.wpfHexView.GetAdornmentLayer("hex-ColumnLineSeparator");
				}
				this.HookEnabledEvents();
			}
			else
			{
				this.UnhookEnabledEvents();
			}
			this.DelayRecreateColumnLines();
		}

		// Token: 0x060022BF RID: 8895 RVA: 0x0008F245 File Offset: 0x0008D445
		private void HookEnabledEvents()
		{
			this.wpfHexView.LayoutChanged += this.WpfHexView_LayoutChanged;
			this.editorFormatMap.FormatMappingChanged += this.EditorFormatMap_FormatMappingChanged;
		}

		// Token: 0x060022C0 RID: 8896 RVA: 0x0008F275 File Offset: 0x0008D475
		private void UnhookEnabledEvents()
		{
			this.wpfHexView.LayoutChanged -= this.WpfHexView_LayoutChanged;
			this.editorFormatMap.FormatMappingChanged -= this.EditorFormatMap_FormatMappingChanged;
		}

		// Token: 0x060022C1 RID: 8897 RVA: 0x0008F2A8 File Offset: 0x0008D4A8
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			string optionId = e.OptionId;
			if (optionId == "HexView/ShowColumnLines")
			{
				this.UpdateEnabled();
				return;
			}
			if (!(optionId == "HexView/ColumnLine0") && !(optionId == "HexView/ColumnLine1") && !(optionId == "HexView/ColumnGroupLine0") && !(optionId == "HexView/ColumnGroupLine1"))
			{
				return;
			}
			this.DelayRecreateColumnLines();
		}

		// Token: 0x060022C2 RID: 8898 RVA: 0x0008F30C File Offset: 0x0008D50C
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
				this.RecreateColumnLines();
				return;
			}
			this.UpdateLineElementPositions(e);
		}

		// Token: 0x060022C3 RID: 8899 RVA: 0x0008F360 File Offset: 0x0008D560
		private void UpdateLineElementPositions(HexViewLayoutChangedEventArgs e)
		{
			double d = e.NewViewState.ViewportTop - e.OldViewState.ViewportTop;
			if (Math.Abs(d) <= 0.001)
			{
				return;
			}
			foreach (ColumnLineSeparatorService.LineElement lineElement in this.lineElements)
			{
				Canvas.SetTop(lineElement, Canvas.GetTop(lineElement) + d);
			}
		}

		// Token: 0x060022C4 RID: 8900 RVA: 0x0008F3E4 File Offset: 0x0008D5E4
		private void EditorFormatMap_FormatMappingChanged(object sender, FormatItemsEventArgs e)
		{
			if (this.wpfHexView.IsClosed)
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
				foreach (string name in ColumnLineSeparatorService.classificationTypeNames)
				{
					hash.Add(name);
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
				this.DelayRecreateColumnLines();
			}
		}

		// Token: 0x060022C5 RID: 8901 RVA: 0x0008F498 File Offset: 0x0008D698
		private void DelayRecreateColumnLines()
		{
			if (this.delayRecreateColumnLinesCalled)
			{
				return;
			}
			this.wpfHexView.VisualElement.Dispatcher.BeginInvoke(DispatcherPriority.Send, new Action(this.RecreateColumnLines));
		}

		// Token: 0x060022C6 RID: 8902 RVA: 0x0008F4C8 File Offset: 0x0008D6C8
		private void RecreateColumnLines()
		{
			this.delayRecreateColumnLinesCalled = false;
			if (this.wpfHexView.IsClosed)
			{
				return;
			}
			this.RemoveAllLines();
			if (!this.enabled)
			{
				return;
			}
			if (this.wpfHexView.ViewportHeight == 0.0)
			{
				return;
			}
			HexViewLine line = this.wpfHexView.HexViewLines.FirstVisibleLine;
			double top = this.wpfHexView.ViewportTop;
			double bottom = this.wpfHexView.ViewportBottom;
			foreach (ValueTuple<ColumnLineSeparatorService.LineElementKind, int> info in this.GetColumnPositions(line.BufferLine))
			{
				HexColumnLineKind lineKind = this.GetColumnLineKind(info.Item1);
				if (lineKind != HexColumnLineKind.None)
				{
					Pen pen = ColumnLineSeparatorService.GetPen(this.editorFormatMap.GetProperties(ColumnLineSeparatorService.classificationTypeNames[(int)info.Item1]), lineKind);
					TextBounds bounds = line.GetCharacterBounds(info.Item2);
					double x = Math.Round(bounds.Left + bounds.Width / 2.0 - 0.5) + 0.5;
					ColumnLineSeparatorService.LineElement lineElem = new ColumnLineSeparatorService.LineElement(info.Item1, x, top, bottom, pen);
					if (this.adornmentLayer.AddAdornment(AdornmentPositioningBehavior.OwnerControlled, null, null, lineElem, null))
					{
						this.lineElements.Add(lineElem);
					}
				}
			}
			this.latestBufferLines = this.wpfHexView.BufferLines;
		}

		// Token: 0x060022C7 RID: 8903 RVA: 0x0008F648 File Offset: 0x0008D848
		private HexColumnLineKind GetColumnLineKind(ColumnLineSeparatorService.LineElementKind lineElemKind)
		{
			switch (lineElemKind)
			{
			case ColumnLineSeparatorService.LineElementKind.Column0:
				return this.wpfHexView.Options.GetColumnLine0Kind();
			case ColumnLineSeparatorService.LineElementKind.Column1:
				return this.wpfHexView.Options.GetColumnLine1Kind();
			case ColumnLineSeparatorService.LineElementKind.Group0:
				return this.wpfHexView.Options.GetColumnGroupLine0Kind();
			case ColumnLineSeparatorService.LineElementKind.Group1:
				return this.wpfHexView.Options.GetColumnGroupLine1Kind();
			default:
				throw new ArgumentOutOfRangeException("lineElemKind");
			}
		}

		// Token: 0x060022C8 RID: 8904 RVA: 0x0008F6BC File Offset: 0x0008D8BC
		private static Pen GetPen(ResourceDictionary props, HexColumnLineKind lineKind)
		{
			object obj = props["ForegroundColor"];
			Pen newPen;
			if (obj is Color)
			{
				Color color = (Color)obj;
				SolidColorBrush solidColorBrush = new SolidColorBrush(color);
				solidColorBrush.Freeze();
				newPen = ColumnLineSeparatorService.InitializePen(new Pen(solidColorBrush, 1.0), lineKind);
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
					newPen = ColumnLineSeparatorService.InitializePen(new Pen(scBrush, 1.0), lineKind);
					newPen.Freeze();
				}
				else if ((newPen = (props["MarkerFormatDefinition/BorderId"] as Pen)) != null && newPen.CanFreeze)
				{
					newPen.Freeze();
				}
			}
			return newPen;
		}

		// Token: 0x060022C9 RID: 8905 RVA: 0x0008F770 File Offset: 0x0008D970
		private static Pen InitializePen(Pen pen, HexColumnLineKind lineKind)
		{
			switch (lineKind)
			{
			case HexColumnLineKind.Dashed_1_1:
				pen.DashStyle = new DashStyle(ColumnLineSeparatorService.dashed_1_1_DashStyle, 1.0);
				pen.DashCap = PenLineCap.Flat;
				break;
			case HexColumnLineKind.Dashed_2_2:
				pen.DashStyle = new DashStyle(ColumnLineSeparatorService.dashed_2_2_DashStyle, 1.0);
				pen.DashCap = PenLineCap.Flat;
				break;
			case HexColumnLineKind.Dashed_3_3:
				pen.DashStyle = new DashStyle(ColumnLineSeparatorService.dashed_3_3_DashStyle, 1.0);
				pen.DashCap = PenLineCap.Flat;
				break;
			case HexColumnLineKind.Dashed_4_4:
				pen.DashStyle = new DashStyle(ColumnLineSeparatorService.dashed_4_4_DashStyle, 1.0);
				pen.DashCap = PenLineCap.Flat;
				break;
			}
			return pen;
		}

		// Token: 0x060022CA RID: 8906 RVA: 0x0008F827 File Offset: 0x0008DA27
		[return: TupleElementNames(new string[]
		{
			"kind",
			"linePosition"
		})]
		private IEnumerable<ValueTuple<ColumnLineSeparatorService.LineElementKind, int>> GetColumnPositions(HexBufferLine line)
		{
			HexColumnType[] columns = (from a in line.ColumnOrder
			where line.IsColumnPresent(a)
			select a).ToArray<HexColumnType>();
			int i = 1;
			while (i < columns.Length && i < 3)
			{
				Span colSpan = line.LineProvider.GetColumnSpan(columns[i - 1]);
				line.LineProvider.GetColumnSpan(columns[i]);
				ColumnLineSeparatorService.LineElementKind kind = (i == 1) ? ColumnLineSeparatorService.LineElementKind.Column0 : ColumnLineSeparatorService.LineElementKind.Column1;
				yield return new ValueTuple<ColumnLineSeparatorService.LineElementKind, int>(kind, colSpan.End);
				int num = i;
				i = num + 1;
			}
			if (line.IsValuesColumnPresent)
			{
				TextAndHexSpan[] spanInfos = line.GetValuesSpans(line.BufferSpan, HexSpanSelectionFlags.Group0 | HexSpanSelectionFlags.Group1).ToArray<TextAndHexSpan>();
				int num;
				for (i = 1; i < spanInfos.Length; i = num + 1)
				{
					int linePosition = spanInfos[i - 1].TextSpan.End - 1;
					ColumnLineSeparatorService.LineElementKind kind2 = (i % 2 == 1) ? ColumnLineSeparatorService.LineElementKind.Group0 : ColumnLineSeparatorService.LineElementKind.Group1;
					yield return new ValueTuple<ColumnLineSeparatorService.LineElementKind, int>(kind2, linePosition);
					num = i;
				}
				spanInfos = null;
			}
			yield break;
		}

		// Token: 0x060022CB RID: 8907 RVA: 0x0008F837 File Offset: 0x0008DA37
		private void RemoveAllLines()
		{
			HexAdornmentLayer hexAdornmentLayer = this.adornmentLayer;
			if (hexAdornmentLayer != null)
			{
				hexAdornmentLayer.RemoveAllAdornments();
			}
			this.lineElements.Clear();
		}

		// Token: 0x060022CC RID: 8908 RVA: 0x0008F858 File Offset: 0x0008DA58
		private void WpfHexView_Closed(object sender, EventArgs e)
		{
			this.RemoveAllLines();
			this.latestBufferLines = null;
			this.wpfHexView.Closed -= this.WpfHexView_Closed;
			this.wpfHexView.Options.OptionChanged -= this.Options_OptionChanged;
			this.UnhookEnabledEvents();
		}

		// Token: 0x04000D7C RID: 3452
		private readonly WpfHexView wpfHexView;

		// Token: 0x04000D7D RID: 3453
		private readonly IEditorFormatMap editorFormatMap;

		// Token: 0x04000D7E RID: 3454
		private HexAdornmentLayer adornmentLayer;

		// Token: 0x04000D7F RID: 3455
		private bool enabled;

		// Token: 0x04000D80 RID: 3456
		private readonly List<ColumnLineSeparatorService.LineElement> lineElements;

		// Token: 0x04000D81 RID: 3457
		private static readonly string[] classificationTypeNames = new string[]
		{
			"HexColumnLine0",
			"HexColumnLine1",
			"HexColumnLineGroup0",
			"HexColumnLineGroup1"
		};

		// Token: 0x04000D82 RID: 3458
		[Export(typeof(HexAdornmentLayerDefinition))]
		[Name("hex-ColumnLineSeparator")]
		[Order(After = "hex-BottomLayer", Before = "hex-TopLayer")]
		[Order(After = "hex-Selection", Before = "hex-Text")]
		[Order(After = "hex-TextMarker")]
		private static HexAdornmentLayerDefinition theAdornmentLayerDefinition;

		// Token: 0x04000D83 RID: 3459
		private HexBufferLineFormatter latestBufferLines;

		// Token: 0x04000D84 RID: 3460
		private bool delayRecreateColumnLinesCalled;

		// Token: 0x04000D85 RID: 3461
		private const double PEN_THICKNESS = 1.0;

		// Token: 0x04000D86 RID: 3462
		private static readonly IEnumerable<double> dashed_1_1_DashStyle = new ReadOnlyCollection<double>(new double[]
		{
			1.0,
			1.0
		});

		// Token: 0x04000D87 RID: 3463
		private static readonly IEnumerable<double> dashed_2_2_DashStyle = new ReadOnlyCollection<double>(new double[]
		{
			2.0,
			2.0
		});

		// Token: 0x04000D88 RID: 3464
		private static readonly IEnumerable<double> dashed_3_3_DashStyle = new ReadOnlyCollection<double>(new double[]
		{
			3.0,
			3.0
		});

		// Token: 0x04000D89 RID: 3465
		private static readonly IEnumerable<double> dashed_4_4_DashStyle = new ReadOnlyCollection<double>(new double[]
		{
			4.0,
			4.0
		});

		// Token: 0x02000A78 RID: 2680
		private enum LineElementKind
		{
			// Token: 0x04001D77 RID: 7543
			Column0,
			// Token: 0x04001D78 RID: 7544
			Column1,
			// Token: 0x04001D79 RID: 7545
			Group0,
			// Token: 0x04001D7A RID: 7546
			Group1,
			// Token: 0x04001D7B RID: 7547
			Last
		}

		// Token: 0x02000A79 RID: 2681
		private sealed class LineElement : UIElement
		{
			// Token: 0x170011AC RID: 4524
			// (get) Token: 0x0600435E RID: 17246 RVA: 0x000FAC2B File Offset: 0x000F8E2B
			public ColumnLineSeparatorService.LineElementKind Kind { get; }

			// Token: 0x0600435F RID: 17247 RVA: 0x000FAC33 File Offset: 0x000F8E33
			public LineElement(ColumnLineSeparatorService.LineElementKind kind, double x, double top, double bottom, Pen pen)
			{
				Canvas.SetTop(this, top);
				this.Kind = kind;
				this.x = x;
				this.top = top;
				this.bottom = bottom;
				this.pen = pen;
			}

			// Token: 0x06004360 RID: 17248 RVA: 0x000FAC68 File Offset: 0x000F8E68
			protected override void OnRender(DrawingContext drawingContext)
			{
				base.OnRender(drawingContext);
				drawingContext.DrawLine(this.pen, new Point(this.x, 0.0), new Point(this.x, this.bottom - this.top));
			}

			// Token: 0x04001D7D RID: 7549
			private readonly double x;

			// Token: 0x04001D7E RID: 7550
			private readonly double top;

			// Token: 0x04001D7F RID: 7551
			private readonly double bottom;

			// Token: 0x04001D80 RID: 7552
			private readonly Pen pen;
		}
	}
}
