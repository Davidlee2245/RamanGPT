using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Formatting;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000448 RID: 1096
	internal sealed class HexSelectionImpl : HexSelection
	{
		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x060024D0 RID: 9424 RVA: 0x0009B3DB File Offset: 0x000995DB
		public override HexView HexView { get; }

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x060024D1 RID: 9425 RVA: 0x0009B3E3 File Offset: 0x000995E3
		public override HexBufferPoint AnchorPoint
		{
			get
			{
				return this.anchorPoint;
			}
		}

		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x060024D2 RID: 9426 RVA: 0x0009B3EB File Offset: 0x000995EB
		public override HexBufferPoint ActivePoint
		{
			get
			{
				return this.activePoint;
			}
		}

		// Token: 0x140000A6 RID: 166
		// (add) Token: 0x060024D3 RID: 9427 RVA: 0x0009B3F4 File Offset: 0x000995F4
		// (remove) Token: 0x060024D4 RID: 9428 RVA: 0x0009B42C File Offset: 0x0009962C
		public override event EventHandler SelectionChanged;

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x060024D5 RID: 9429 RVA: 0x0009B461 File Offset: 0x00099661
		// (set) Token: 0x060024D6 RID: 9430 RVA: 0x0009B46E File Offset: 0x0009966E
		public override bool IsActive
		{
			get
			{
				return this.hexSelectionLayer.IsActive;
			}
			set
			{
				this.hexSelectionLayer.IsActive = value;
			}
		}

		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x060024D7 RID: 9431 RVA: 0x0009B47C File Offset: 0x0009967C
		// (set) Token: 0x060024D8 RID: 9432 RVA: 0x0009B484 File Offset: 0x00099684
		public override bool ActivationTracksFocus
		{
			get
			{
				return this.activationTracksFocus;
			}
			set
			{
				if (this.activationTracksFocus == value)
				{
					return;
				}
				this.activationTracksFocus = value;
				if (value)
				{
					this.IsActive = this.HexView.HasAggregateFocus;
				}
			}
		}

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x060024D9 RID: 9433 RVA: 0x0009B4AB File Offset: 0x000996AB
		public override NormalizedHexBufferSpanCollection SelectedSpans
		{
			get
			{
				return new NormalizedHexBufferSpanCollection(base.StreamSelectionSpan);
			}
		}

		// Token: 0x060024DA RID: 9434 RVA: 0x0009B4B8 File Offset: 0x000996B8
		public HexSelectionImpl(WpfHexView hexView, HexAdornmentLayer selectionLayer, IEditorFormatMap editorFormatMap)
		{
			if (selectionLayer == null)
			{
				throw new ArgumentNullException("selectionLayer");
			}
			if (editorFormatMap == null)
			{
				throw new ArgumentNullException("editorFormatMap");
			}
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			this.HexView = hexView;
			this.HexView.GotAggregateFocus += this.HexView_GotAggregateFocus;
			this.HexView.LostAggregateFocus += this.HexView_LostAggregateFocus;
			this.hexSelectionLayer = new HexSelectionLayer(this, selectionLayer, editorFormatMap);
			this.ActivationTracksFocus = true;
		}

		// Token: 0x060024DB RID: 9435 RVA: 0x0009B540 File Offset: 0x00099740
		internal void Initialize()
		{
			this.activePoint = (this.anchorPoint = this.HexView.BufferLines.BufferStart);
			this.HexView.BufferLinesChanged += this.HexView_BufferLinesChanged;
		}

		// Token: 0x060024DC RID: 9436 RVA: 0x0009B584 File Offset: 0x00099784
		private void HexView_BufferLinesChanged(object sender, BufferLinesChangedEventArgs e)
		{
			HexBufferPoint newActivePoint = this.Filter(this.activePoint);
			HexBufferPoint newAnchorPoint = this.Filter(this.anchorPoint);
			if (newActivePoint != this.activePoint || newAnchorPoint != this.anchorPoint)
			{
				this.Select(newAnchorPoint, newActivePoint, true);
			}
		}

		// Token: 0x060024DD RID: 9437 RVA: 0x0009B5D0 File Offset: 0x000997D0
		private HexBufferPoint Filter(HexBufferPoint position)
		{
			if (position < this.HexView.BufferLines.BufferStart)
			{
				return this.HexView.BufferLines.BufferStart;
			}
			if (position > this.HexView.BufferLines.BufferEnd)
			{
				return this.HexView.BufferLines.BufferEnd;
			}
			return position;
		}

		// Token: 0x060024DE RID: 9438 RVA: 0x0009B630 File Offset: 0x00099830
		private void HexView_GotAggregateFocus(object sender, EventArgs e)
		{
			if (this.ActivationTracksFocus)
			{
				this.IsActive = true;
			}
		}

		// Token: 0x060024DF RID: 9439 RVA: 0x0009B641 File Offset: 0x00099841
		private void HexView_LostAggregateFocus(object sender, EventArgs e)
		{
			if (this.ActivationTracksFocus)
			{
				this.IsActive = false;
			}
		}

		// Token: 0x060024E0 RID: 9440 RVA: 0x0009B652 File Offset: 0x00099852
		public override void Clear()
		{
			bool isEmpty = base.IsEmpty;
			this.ActivationTracksFocus = true;
			this.anchorPoint = this.activePoint;
			if (!isEmpty)
			{
				EventHandler selectionChanged = this.SelectionChanged;
				if (selectionChanged == null)
				{
					return;
				}
				selectionChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x060024E1 RID: 9441 RVA: 0x0009B685 File Offset: 0x00099885
		public override IEnumerable<Span> GetSelectionOnHexViewLine(HexViewLine line)
		{
			if (line == null)
			{
				throw new ArgumentNullException("line");
			}
			if (line.BufferLine.LineProvider != this.HexView.BufferLines)
			{
				throw new ArgumentException();
			}
			foreach (TextAndHexSpan info in line.BufferLine.GetSpans(base.StreamSelectionSpan, HexSpanSelectionFlags.Selection))
			{
				if (info.TextSpan.Length != 0)
				{
					yield return info.TextSpan;
				}
			}
			IEnumerator<TextAndHexSpan> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060024E2 RID: 9442 RVA: 0x0009B69C File Offset: 0x0009989C
		public override void Select(HexBufferSpan selectionSpan, bool isReversed, bool alignPoints)
		{
			if (isReversed)
			{
				this.Select(selectionSpan.End, selectionSpan.Start, alignPoints);
				return;
			}
			this.Select(selectionSpan.Start, selectionSpan.End, alignPoints);
		}

		// Token: 0x060024E3 RID: 9443 RVA: 0x0009B6CC File Offset: 0x000998CC
		public override void Select(HexBufferPoint anchorPoint, HexBufferPoint activePoint, bool alignPoints)
		{
			if (anchorPoint.Buffer != activePoint.Buffer)
			{
				throw new ArgumentException();
			}
			if (anchorPoint.Buffer != this.HexView.Buffer)
			{
				throw new ArgumentException();
			}
			if (anchorPoint == activePoint)
			{
				this.Clear();
				return;
			}
			this.ActivationTracksFocus = true;
			if (alignPoints && this.HexView.Caret.Position.Position.ActiveColumn == HexColumnType.Values)
			{
				HexBufferLineFormatter bufferLines = this.HexView.BufferLines;
				if (bufferLines.BytesPerValue != 1)
				{
					if (anchorPoint < activePoint)
					{
						HexCell anchorCell = HexSelectionImpl.GetCell(bufferLines, anchorPoint);
						HexCell activeCell = HexSelectionImpl.GetCell(bufferLines, activePoint - 1);
						if (anchorCell != null && activeCell != null)
						{
							anchorPoint = anchorCell.BufferStart;
							activePoint = activeCell.BufferEnd;
						}
					}
					else
					{
						HexCell activeCell2 = HexSelectionImpl.GetCell(bufferLines, activePoint);
						HexCell anchorCell2 = HexSelectionImpl.GetCell(bufferLines, anchorPoint - 1);
						if (anchorCell2 != null && activeCell2 != null)
						{
							activePoint = activeCell2.BufferStart;
							anchorPoint = anchorCell2.BufferEnd;
						}
					}
				}
			}
			if (!(this.anchorPoint == anchorPoint) || !(this.activePoint == activePoint))
			{
				this.anchorPoint = anchorPoint;
				this.activePoint = activePoint;
				EventHandler selectionChanged = this.SelectionChanged;
				if (selectionChanged == null)
				{
					return;
				}
				selectionChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x060024E4 RID: 9444 RVA: 0x0009B81C File Offset: 0x00099A1C
		private static HexCell GetCell(HexBufferLineFormatter bufferLines, HexBufferPoint position)
		{
			HexBufferLine line = bufferLines.GetLineFromPosition(position);
			HexCell cell = line.ValueCells.GetCell(position);
			if (cell == null && position == line.BufferEnd && position > line.BufferStart)
			{
				cell = line.ValueCells.GetCell(position - 1);
			}
			return cell;
		}

		// Token: 0x060024E5 RID: 9445 RVA: 0x0009B87C File Offset: 0x00099A7C
		internal void Dispose()
		{
			this.HexView.GotAggregateFocus -= this.HexView_GotAggregateFocus;
			this.HexView.LostAggregateFocus -= this.HexView_LostAggregateFocus;
			this.HexView.BufferLinesChanged -= this.HexView_BufferLinesChanged;
			this.hexSelectionLayer.Dispose();
		}

		// Token: 0x04000E4A RID: 3658
		internal const HexSpanSelectionFlags SelectionFlags = HexSpanSelectionFlags.Selection;

		// Token: 0x04000E4D RID: 3661
		private bool activationTracksFocus;

		// Token: 0x04000E4E RID: 3662
		private readonly HexSelectionLayer hexSelectionLayer;

		// Token: 0x04000E4F RID: 3663
		private HexBufferPoint anchorPoint;

		// Token: 0x04000E50 RID: 3664
		private HexBufferPoint activePoint;
	}
}
