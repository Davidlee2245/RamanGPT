using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Contracts.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000C1 RID: 193
	internal sealed class BlockStructureService : IBlockStructureService
	{
		// Token: 0x06000710 RID: 1808 RVA: 0x000204F8 File Offset: 0x0001E6F8
		public BlockStructureService(IWpfTextView wpfTextView, IEditorFormatMapService editorFormatMapService)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			this.wpfTextView = wpfTextView;
			if (editorFormatMapService == null)
			{
				throw new ArgumentNullException("editorFormatMapService");
			}
			this.editorFormatMapService = editorFormatMapService;
			this.blockStructureServiceDataProvider = BlockStructureService.NullBlockStructureServiceDataProvider.Instance;
			this.onRemovedDelegate = new AdornmentRemovedCallback(this.OnRemoved);
			this.lineElements = new List<BlockStructureService.LineElement>();
			this.xPosCache = new BlockStructureService.XPosCache(wpfTextView);
			this.lineColorInfos = new BlockStructureService.LineColorInfo[]
			{
				new BlockStructureService.LineColorInfo("BlockStructureNamespace"),
				new BlockStructureService.LineColorInfo("BlockStructureType"),
				new BlockStructureService.LineColorInfo("BlockStructureModule"),
				new BlockStructureService.LineColorInfo("BlockStructureValueType"),
				new BlockStructureService.LineColorInfo("BlockStructureInterface"),
				new BlockStructureService.LineColorInfo("BlockStructureMethod"),
				new BlockStructureService.LineColorInfo("BlockStructureAccessor"),
				new BlockStructureService.LineColorInfo("BlockStructureAnonymousMethod"),
				new BlockStructureService.LineColorInfo("BlockStructureConstructor"),
				new BlockStructureService.LineColorInfo("BlockStructureDestructor"),
				new BlockStructureService.LineColorInfo("BlockStructureOperator"),
				new BlockStructureService.LineColorInfo("BlockStructureConditional"),
				new BlockStructureService.LineColorInfo("BlockStructureLoop"),
				new BlockStructureService.LineColorInfo("BlockStructureProperty"),
				new BlockStructureService.LineColorInfo("BlockStructureEvent"),
				new BlockStructureService.LineColorInfo("BlockStructureTry"),
				new BlockStructureService.LineColorInfo("BlockStructureCatch"),
				new BlockStructureService.LineColorInfo("BlockStructureFilter"),
				new BlockStructureService.LineColorInfo("BlockStructureFinally"),
				new BlockStructureService.LineColorInfo("BlockStructureFault"),
				new BlockStructureService.LineColorInfo("BlockStructureLock"),
				new BlockStructureService.LineColorInfo("BlockStructureUsing"),
				new BlockStructureService.LineColorInfo("BlockStructureFixed"),
				new BlockStructureService.LineColorInfo("BlockStructureSwitch"),
				new BlockStructureService.LineColorInfo("BlockStructureCase"),
				new BlockStructureService.LineColorInfo("BlockStructureLocalFunction"),
				new BlockStructureService.LineColorInfo("BlockStructureOther"),
				new BlockStructureService.LineColorInfo("BlockStructureXml"),
				new BlockStructureService.LineColorInfo("BlockStructureXaml")
			};
			wpfTextView.Closed += this.WpfTextView_Closed;
			wpfTextView.Options.OptionChanged += this.Options_OptionChanged;
			this.UpdateEnabled();
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x00020734 File Offset: 0x0001E934
		private void EditorFormatMap_FormatMappingChanged(object sender, FormatItemsEventArgs e)
		{
			if (this.wpfTextView.IsClosed)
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
				foreach (BlockStructureService.LineColorInfo info in this.lineColorInfos)
				{
					hash.Add(info.Type);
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
				this.RefreshLinesAndColorInfos();
			}
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x000207F0 File Offset: 0x0001E9F0
		private void RefreshLinesAndColorInfos()
		{
			this.UpdateColorInfos();
			this.RepaintAllLines();
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00020800 File Offset: 0x0001EA00
		private void UpdateColorInfos()
		{
			BlockStructureLineKind lineKind = this.wpfTextView.Options.GetBlockStructureLineKind();
			foreach (BlockStructureService.LineColorInfo info in this.lineColorInfos)
			{
				ResourceDictionary props = this.editorFormatMap.GetProperties(info.Type);
				info.Pen = BlockStructureService.GetPen(props, lineKind);
			}
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x00020858 File Offset: 0x0001EA58
		private static Pen GetPen(ResourceDictionary props, BlockStructureLineKind lineKind)
		{
			object obj = props["ForegroundColor"];
			Pen newPen;
			if (obj is Color)
			{
				Color color = (Color)obj;
				SolidColorBrush solidColorBrush = new SolidColorBrush(color);
				solidColorBrush.Freeze();
				newPen = BlockStructureService.InitializePen(new Pen(solidColorBrush, 1.0), lineKind);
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
					newPen = BlockStructureService.InitializePen(new Pen(scBrush, 1.0), lineKind);
					newPen.Freeze();
				}
				else if ((newPen = (props["MarkerFormatDefinition/BorderId"] as Pen)) != null && newPen.CanFreeze)
				{
					newPen.Freeze();
				}
			}
			return newPen;
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x0002090C File Offset: 0x0001EB0C
		private static Pen InitializePen(Pen pen, BlockStructureLineKind lineKind)
		{
			switch (lineKind)
			{
			case BlockStructureLineKind.Dashed_1_1:
				pen.DashStyle = new DashStyle(BlockStructureService.dashed_1_1_DashStyle, 1.0);
				pen.DashCap = PenLineCap.Flat;
				break;
			case BlockStructureLineKind.Dashed_2_2:
				pen.DashStyle = new DashStyle(BlockStructureService.dashed_2_2_DashStyle, 1.0);
				pen.DashCap = PenLineCap.Flat;
				break;
			case BlockStructureLineKind.Dashed_3_3:
				pen.DashStyle = new DashStyle(BlockStructureService.dashed_3_3_DashStyle, 1.0);
				pen.DashCap = PenLineCap.Flat;
				break;
			case BlockStructureLineKind.Dashed_4_4:
				pen.DashStyle = new DashStyle(BlockStructureService.dashed_4_4_DashStyle, 1.0);
				pen.DashCap = PenLineCap.Flat;
				break;
			}
			return pen;
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x000209C0 File Offset: 0x0001EBC0
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (this.wpfTextView.IsClosed)
			{
				return;
			}
			if (e.OptionId == "TextView/ShowBlockStructure")
			{
				this.UpdateEnabled();
				return;
			}
			if (this.enabled && e.OptionId == "ITextView/BlockStructureLineKind")
			{
				this.RefreshLinesAndColorInfos();
			}
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00020A14 File Offset: 0x0001EC14
		private void UpdateEnabled()
		{
			bool newValue = this.wpfTextView.Options.GetOptionValue<bool>(DefaultTextViewOptions.ShowBlockStructureId);
			if (newValue == this.enabled)
			{
				return;
			}
			this.enabled = newValue;
			if (this.enabled)
			{
				if (this.layer == null)
				{
					this.layer = this.wpfTextView.GetAdornmentLayer("BlockStructure");
				}
				if (this.editorFormatMap == null)
				{
					this.editorFormatMap = this.editorFormatMapService.GetEditorFormatMap(this.wpfTextView);
				}
				this.RegisterEvents();
				this.RefreshLinesAndColorInfos();
				return;
			}
			this.UnregisterEvents();
			this.RemoveAllLineElements();
			this.ClearXPosCache();
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00020AAC File Offset: 0x0001ECAC
		public void SetDataProvider(IBlockStructureServiceDataProvider dataProvider)
		{
			if (this.wpfTextView.IsClosed)
			{
				return;
			}
			this.blockStructureServiceDataProvider = (dataProvider ?? BlockStructureService.NullBlockStructureServiceDataProvider.Instance);
			if (this.enabled)
			{
				this.ClearXPosCache();
				this.RepaintAllLines();
			}
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00020AE0 File Offset: 0x0001ECE0
		private void RepaintAllLines()
		{
			this.RemoveAllLineElements();
			this.UpdateRange(new NormalizedSnapshotSpanCollection(this.wpfTextView.TextViewLines.FormattedSpan));
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00020B04 File Offset: 0x0001ED04
		private void AddLineElements(NormalizedSnapshotSpanCollection spans)
		{
			if (spans.Count == 0)
			{
				return;
			}
			List<BlockStructureData> list = new List<BlockStructureData>();
			HashSet<BlockStructureData> updated = new HashSet<BlockStructureData>(BlockStructureService.BlockStructureDataComparer.Instance);
			foreach (SnapshotSpan span in spans)
			{
				list.Clear();
				this.blockStructureServiceDataProvider.GetData(BlockStructureService.GetLineExtent(span), list);
				foreach (BlockStructureData info in list)
				{
					if (!updated.Contains(info))
					{
						updated.Add(info);
						BlockStructureService.LineElement lineElement = this.FindLineElement(info);
						if (lineElement != null)
						{
							this.layer.RemoveAdornment(lineElement);
						}
						if (lineElement == null)
						{
							lineElement = new BlockStructureService.LineElement(info);
						}
						Collection<ITextViewLine> lines = this.wpfTextView.TextViewLines.GetTextViewLinesIntersectingSpan(lineElement.Span);
						if (lines.Count != 0)
						{
							int lineStartIndex = 0;
							int lineEndIndex = lines.Count - 1;
							if (BlockStructureService.LineContainsSpan(info.Top, lines[lineStartIndex]))
							{
								lineStartIndex++;
							}
							if (BlockStructureService.LineContainsSpan(info.Bottom, lines[lineEndIndex]))
							{
								lineEndIndex--;
							}
							if (lineStartIndex <= lineEndIndex)
							{
								double top = lines[lineStartIndex].Top;
								double bottom = lines[lineEndIndex].Bottom;
								if (bottom - top >= 0.5)
								{
									double x = this.GetLineXPosition(info);
									Pen pen = this.GetPen(info.BlockKind);
									lineElement.Update(x, bottom, top, pen);
									if (this.layer.AddAdornment(AdornmentPositioningBehavior.TextRelative, new SnapshotSpan?(lineElement.Span), null, lineElement, this.onRemovedDelegate))
									{
										this.lineElements.Add(lineElement);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00020D10 File Offset: 0x0001EF10
		private static bool LineContainsSpan(SnapshotSpan point, ITextViewLine line)
		{
			SnapshotSpan span;
			if (line.IsFirstTextViewLineForSnapshotLine && line.IsLastTextViewLineForSnapshotLine)
			{
				span = line.ExtentIncludingLineBreak;
			}
			else
			{
				span = line.Start.GetContainingLine().ExtentIncludingLineBreak;
			}
			return span.Start <= point.Start && (point.End < span.End || (point.End == span.End && line.IsLastDocumentLine()));
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00020D9C File Offset: 0x0001EF9C
		private BlockStructureService.LineElement FindLineElement(BlockStructureData info)
		{
			foreach (BlockStructureService.LineElement lineElement in this.lineElements)
			{
				if (BlockStructureService.BlockStructureDataComparer.Instance.Equals(lineElement.BlockStructureData, info))
				{
					return lineElement;
				}
			}
			return null;
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00020E04 File Offset: 0x0001F004
		private static SnapshotSpan GetLineExtent(SnapshotSpan span)
		{
			if (span.Length == 0)
			{
				return span.Start.GetContainingLine().ExtentIncludingLineBreak;
			}
			ITextSnapshotLine startLine = span.Start.GetContainingLine();
			ITextSnapshotLine endLine = span.End.GetContainingLine();
			if (endLine.Start == span.End)
			{
				return new SnapshotSpan(startLine.Start, span.End);
			}
			return new SnapshotSpan(startLine.Start, endLine.EndIncludingLineBreak);
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00020E87 File Offset: 0x0001F087
		private void OnRemoved(object tag, UIElement element)
		{
			this.lineElements.Remove((BlockStructureService.LineElement)element);
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x00020E9B File Offset: 0x0001F09B
		private void UpdateRange(NormalizedSnapshotSpanCollection spans)
		{
			this.AddLineElements(spans);
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x00020EA4 File Offset: 0x0001F0A4
		private void RemoveAllLineElements()
		{
			this.lineElements.Clear();
			IAdornmentLayer adornmentLayer = this.layer;
			if (adornmentLayer == null)
			{
				return;
			}
			adornmentLayer.RemoveAllAdornments();
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x00020EC1 File Offset: 0x0001F0C1
		private Pen GetPen(BlockStructureKind blockKind)
		{
			return this.GetLineColorInfo(this.GetColorInfoType(blockKind)).Pen;
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00020ED8 File Offset: 0x0001F0D8
		private BlockStructureService.LineColorInfo GetLineColorInfo(string type)
		{
			foreach (BlockStructureService.LineColorInfo info in this.lineColorInfos)
			{
				if (info.Type == type)
				{
					return info;
				}
			}
			return this.lineColorInfos[0];
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x00020F18 File Offset: 0x0001F118
		private string GetColorInfoType(BlockStructureKind blockKind)
		{
			switch (blockKind)
			{
			case BlockStructureKind.Namespace:
				return "BlockStructureNamespace";
			case BlockStructureKind.Type:
				return "BlockStructureType";
			case BlockStructureKind.Module:
				return "BlockStructureModule";
			case BlockStructureKind.ValueType:
				return "BlockStructureValueType";
			case BlockStructureKind.Interface:
				return "BlockStructureInterface";
			case BlockStructureKind.Method:
				return "BlockStructureMethod";
			case BlockStructureKind.Accessor:
				return "BlockStructureAccessor";
			case BlockStructureKind.AnonymousMethod:
				return "BlockStructureAnonymousMethod";
			case BlockStructureKind.Constructor:
				return "BlockStructureConstructor";
			case BlockStructureKind.Destructor:
				return "BlockStructureDestructor";
			case BlockStructureKind.Operator:
				return "BlockStructureOperator";
			case BlockStructureKind.Conditional:
				return "BlockStructureConditional";
			case BlockStructureKind.Loop:
				return "BlockStructureLoop";
			case BlockStructureKind.Property:
				return "BlockStructureProperty";
			case BlockStructureKind.Event:
				return "BlockStructureEvent";
			case BlockStructureKind.Try:
				return "BlockStructureTry";
			case BlockStructureKind.Catch:
				return "BlockStructureCatch";
			case BlockStructureKind.Filter:
				return "BlockStructureFilter";
			case BlockStructureKind.Finally:
				return "BlockStructureFinally";
			case BlockStructureKind.Fault:
				return "BlockStructureFault";
			case BlockStructureKind.Lock:
				return "BlockStructureLock";
			case BlockStructureKind.Using:
				return "BlockStructureUsing";
			case BlockStructureKind.Fixed:
				return "BlockStructureFixed";
			case BlockStructureKind.Switch:
				return "BlockStructureSwitch";
			case BlockStructureKind.Case:
				return "BlockStructureCase";
			case BlockStructureKind.LocalFunction:
				return "BlockStructureLocalFunction";
			case BlockStructureKind.Other:
				return "BlockStructureOther";
			case BlockStructureKind.Xml:
				return "BlockStructureXml";
			case BlockStructureKind.Xaml:
				return "BlockStructureXaml";
			default:
				return "BlockStructureOther";
			}
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x00021059 File Offset: 0x0001F259
		private double GetLineXPosition(BlockStructureData data)
		{
			return this.xPosCache.GetXPosition(data);
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x00021067 File Offset: 0x0001F267
		private void ClearXPosCache()
		{
			this.xPosCache.Clear();
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x00021074 File Offset: 0x0001F274
		private void WpfTextView_LayoutChanged(object sender, TextViewLayoutChangedEventArgs e)
		{
			if (this.xPosCache.TryUpdateState())
			{
				this.RepaintAllLines();
				return;
			}
			this.UpdateLines(e.NewOrReformattedLines);
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00021098 File Offset: 0x0001F298
		private void UpdateLines(IList<ITextViewLine> newOrReformattedLines)
		{
			if (newOrReformattedLines.Count == this.wpfTextView.TextViewLines.Count)
			{
				this.RemoveAllLineElements();
			}
			List<SnapshotSpan> lineSpans = new List<SnapshotSpan>();
			foreach (ITextViewLine line in newOrReformattedLines)
			{
				lineSpans.Add(line.ExtentIncludingLineBreak);
			}
			NormalizedSnapshotSpanCollection spans = new NormalizedSnapshotSpanCollection(lineSpans);
			this.UpdateRange(spans);
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x00021118 File Offset: 0x0001F318
		private void RegisterEvents()
		{
			this.wpfTextView.LayoutChanged += this.WpfTextView_LayoutChanged;
			this.editorFormatMap.FormatMappingChanged += this.EditorFormatMap_FormatMappingChanged;
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x00021148 File Offset: 0x0001F348
		private void UnregisterEvents()
		{
			this.wpfTextView.LayoutChanged -= this.WpfTextView_LayoutChanged;
			if (this.editorFormatMap != null)
			{
				this.editorFormatMap.FormatMappingChanged -= this.EditorFormatMap_FormatMappingChanged;
			}
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x00021180 File Offset: 0x0001F380
		private void WpfTextView_Closed(object sender, EventArgs e)
		{
			this.UnregisterEvents();
			this.RemoveAllLineElements();
			this.ClearXPosCache();
			this.blockStructureServiceDataProvider = BlockStructureService.NullBlockStructureServiceDataProvider.Instance;
			this.wpfTextView.Closed -= this.WpfTextView_Closed;
			this.wpfTextView.Options.OptionChanged -= this.Options_OptionChanged;
		}

		// Token: 0x04000251 RID: 593
		[Export(typeof(AdornmentLayerDefinition))]
		[Name("BlockStructure")]
		[Order(After = "dnSpy-BottomLayer", Before = "dnSpy-TopLayer")]
		[Order(After = "SelectionAndProvisionHighlight", Before = "Text")]
		[Order(After = "TextMarker")]
		private static AdornmentLayerDefinition adornmentLayerDefinition;

		// Token: 0x04000252 RID: 594
		private readonly IWpfTextView wpfTextView;

		// Token: 0x04000253 RID: 595
		private readonly IEditorFormatMapService editorFormatMapService;

		// Token: 0x04000254 RID: 596
		private readonly List<BlockStructureService.LineElement> lineElements;

		// Token: 0x04000255 RID: 597
		private readonly BlockStructureService.LineColorInfo[] lineColorInfos;

		// Token: 0x04000256 RID: 598
		private IAdornmentLayer layer;

		// Token: 0x04000257 RID: 599
		private IEditorFormatMap editorFormatMap;

		// Token: 0x04000258 RID: 600
		private IBlockStructureServiceDataProvider blockStructureServiceDataProvider;

		// Token: 0x04000259 RID: 601
		private bool enabled;

		// Token: 0x0400025A RID: 602
		private const double PEN_THICKNESS = 1.0;

		// Token: 0x0400025B RID: 603
		private static readonly IEnumerable<double> dashed_1_1_DashStyle = new ReadOnlyCollection<double>(new double[]
		{
			1.0,
			1.0
		});

		// Token: 0x0400025C RID: 604
		private static readonly IEnumerable<double> dashed_2_2_DashStyle = new ReadOnlyCollection<double>(new double[]
		{
			2.0,
			2.0
		});

		// Token: 0x0400025D RID: 605
		private static readonly IEnumerable<double> dashed_3_3_DashStyle = new ReadOnlyCollection<double>(new double[]
		{
			3.0,
			3.0
		});

		// Token: 0x0400025E RID: 606
		private static readonly IEnumerable<double> dashed_4_4_DashStyle = new ReadOnlyCollection<double>(new double[]
		{
			4.0,
			4.0
		});

		// Token: 0x0400025F RID: 607
		private readonly AdornmentRemovedCallback onRemovedDelegate;

		// Token: 0x04000260 RID: 608
		private readonly BlockStructureService.XPosCache xPosCache;

		// Token: 0x020007BE RID: 1982
		private sealed class NullBlockStructureServiceDataProvider : IBlockStructureServiceDataProvider
		{
			// Token: 0x06003B29 RID: 15145 RVA: 0x000E4D80 File Offset: 0x000E2F80
			public void GetData(SnapshotSpan lineExtent, List<BlockStructureData> list)
			{
			}

			// Token: 0x040017E8 RID: 6120
			public static readonly BlockStructureService.NullBlockStructureServiceDataProvider Instance = new BlockStructureService.NullBlockStructureServiceDataProvider();
		}

		// Token: 0x020007BF RID: 1983
		private sealed class LineColorInfo
		{
			// Token: 0x1700101F RID: 4127
			// (get) Token: 0x06003B2C RID: 15148 RVA: 0x000E4D96 File Offset: 0x000E2F96
			public string Type { get; }

			// Token: 0x17001020 RID: 4128
			// (get) Token: 0x06003B2D RID: 15149 RVA: 0x000E4D9E File Offset: 0x000E2F9E
			// (set) Token: 0x06003B2E RID: 15150 RVA: 0x000E4DA6 File Offset: 0x000E2FA6
			public Pen Pen { get; set; }

			// Token: 0x06003B2F RID: 15151 RVA: 0x000E4DAF File Offset: 0x000E2FAF
			public LineColorInfo(string type)
			{
				this.Type = type;
			}
		}

		// Token: 0x020007C0 RID: 1984
		private sealed class BlockStructureDataComparer : IEqualityComparer<BlockStructureData>
		{
			// Token: 0x06003B30 RID: 15152 RVA: 0x000E4DBE File Offset: 0x000E2FBE
			public bool Equals([AllowNull] BlockStructureData x, [AllowNull] BlockStructureData y)
			{
				return x.BlockKind == y.BlockKind && x.Top == y.Top && x.Bottom == y.Bottom;
			}

			// Token: 0x06003B31 RID: 15153 RVA: 0x000E4DFC File Offset: 0x000E2FFC
			public int GetHashCode([DisallowNull] BlockStructureData obj)
			{
				return obj.Top.GetHashCode() ^ obj.Bottom.GetHashCode() ^ (int)obj.BlockKind;
			}

			// Token: 0x040017EB RID: 6123
			public static readonly BlockStructureService.BlockStructureDataComparer Instance = new BlockStructureService.BlockStructureDataComparer();
		}

		// Token: 0x020007C1 RID: 1985
		private sealed class XPosCache
		{
			// Token: 0x06003B34 RID: 15156 RVA: 0x000E4E50 File Offset: 0x000E3050
			public XPosCache(IWpfTextView wpfTextView)
			{
				this.wpfTextView = wpfTextView;
				this.toXPosDict = new Dictionary<int, double>();
			}

			// Token: 0x06003B35 RID: 15157 RVA: 0x000E4E78 File Offset: 0x000E3078
			public double GetXPosition(BlockStructureData data)
			{
				this.TryUpdateState();
				SnapshotPoint topPoint = data.Top.Start.TranslateTo(this.toXPosDictSnapshot, PointTrackingMode.Negative);
				double x;
				if (this.toXPosDict.TryGetValue(topPoint.Position, out x))
				{
					return x;
				}
				SnapshotPoint point = this.GetBlockStartPoint(topPoint, data.Bottom.Start.TranslateTo(this.toXPosDictSnapshot, PointTrackingMode.Negative));
				TextBounds bounds = this.wpfTextView.GetTextViewLineContainingBufferPosition(point).GetExtendedCharacterBounds(point);
				x = Math.Round(bounds.Left + bounds.Width / 2.0 - 0.5) + 0.5;
				this.toXPosDict[topPoint.Position] = x;
				return x;
			}

			// Token: 0x06003B36 RID: 15158 RVA: 0x000E4F48 File Offset: 0x000E3148
			private SnapshotPoint GetBlockStartPoint(SnapshotPoint top, SnapshotPoint bottom)
			{
				int topColumn;
				SnapshotPoint topPoint = this.GetPositionOfNonWhitespace(top, out topColumn);
				int bottomColumn;
				SnapshotPoint bottomPoint = this.GetPositionOfNonWhitespace(bottom, out bottomColumn);
				if (topColumn > bottomColumn)
				{
					return bottomPoint;
				}
				return topPoint;
			}

			// Token: 0x06003B37 RID: 15159 RVA: 0x000E4F70 File Offset: 0x000E3170
			private SnapshotPoint GetPositionOfNonWhitespace(SnapshotPoint point, out int column)
			{
				ITextSnapshotLine line = point.GetContainingLine();
				ITextSnapshot snapshot = line.Snapshot;
				int pos = line.Start.Position;
				int end = line.End.Position;
				int colRes = 0;
				while (pos < end)
				{
					int len = end - pos;
					if (len > this.readBuffer.Length)
					{
						len = this.readBuffer.Length;
					}
					snapshot.CopyTo(pos, this.readBuffer, 0, len);
					for (int i = 0; i < len; i++)
					{
						if (!char.IsWhiteSpace(this.readBuffer[i]))
						{
							goto IL_8F;
						}
						colRes++;
					}
					pos += len;
				}
				IL_8F:
				column = colRes;
				return line.Start + colRes;
			}

			// Token: 0x06003B38 RID: 15160 RVA: 0x000E5020 File Offset: 0x000E3220
			public bool TryUpdateState()
			{
				if (this.toXPosDictSnapshot != this.wpfTextView.TextSnapshot || this.formattedLineSource != this.wpfTextView.FormattedLineSource)
				{
					this.Clear();
					this.toXPosDictSnapshot = this.wpfTextView.TextSnapshot;
					this.formattedLineSource = this.wpfTextView.FormattedLineSource;
					return true;
				}
				return false;
			}

			// Token: 0x06003B39 RID: 15161 RVA: 0x000E507E File Offset: 0x000E327E
			public void Clear()
			{
				this.toXPosDict.Clear();
				this.toXPosDictSnapshot = null;
				this.formattedLineSource = null;
			}

			// Token: 0x040017EC RID: 6124
			private readonly IWpfTextView wpfTextView;

			// Token: 0x040017ED RID: 6125
			private readonly Dictionary<int, double> toXPosDict;

			// Token: 0x040017EE RID: 6126
			private ITextSnapshot toXPosDictSnapshot;

			// Token: 0x040017EF RID: 6127
			private IFormattedLineSource formattedLineSource;

			// Token: 0x040017F0 RID: 6128
			private readonly char[] readBuffer = new char[32];
		}

		// Token: 0x020007C2 RID: 1986
		private sealed class LineElement : UIElement
		{
			// Token: 0x17001021 RID: 4129
			// (get) Token: 0x06003B3A RID: 15162 RVA: 0x000E5099 File Offset: 0x000E3299
			public BlockStructureData BlockStructureData { get; }

			// Token: 0x17001022 RID: 4130
			// (get) Token: 0x06003B3B RID: 15163 RVA: 0x000E50A4 File Offset: 0x000E32A4
			public SnapshotSpan Span
			{
				get
				{
					return new SnapshotSpan(this.BlockStructureData.Top.Start, this.BlockStructureData.Bottom.End);
				}
			}

			// Token: 0x06003B3C RID: 15164 RVA: 0x000E50E2 File Offset: 0x000E32E2
			public LineElement(BlockStructureData info)
			{
				this.BlockStructureData = info;
			}

			// Token: 0x06003B3D RID: 15165 RVA: 0x000E50F4 File Offset: 0x000E32F4
			protected override void OnRender(DrawingContext drawingContext)
			{
				base.OnRender(drawingContext);
				drawingContext.DrawLine(this.pen, new Point(this.x, 0.0), new Point(this.x, this.bottom - this.top));
			}

			// Token: 0x06003B3E RID: 15166 RVA: 0x000E5140 File Offset: 0x000E3340
			public void Update(double x, double bottom, double top, Pen pen)
			{
				Canvas.SetTop(this, top);
				this.x = x;
				this.bottom = bottom;
				this.top = top;
				this.pen = pen;
			}

			// Token: 0x040017F2 RID: 6130
			private double x;

			// Token: 0x040017F3 RID: 6131
			private double top;

			// Token: 0x040017F4 RID: 6132
			private double bottom;

			// Token: 0x040017F5 RID: 6133
			private Pen pen;
		}
	}
}
