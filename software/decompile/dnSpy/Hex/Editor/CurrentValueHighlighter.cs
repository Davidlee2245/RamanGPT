using System;
using System.Collections.Generic;
using System.Windows.Threading;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using dnSpy.Contracts.Hex.Tagging;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200041F RID: 1055
	internal sealed class CurrentValueHighlighter
	{
		// Token: 0x060022F5 RID: 8949 RVA: 0x00090320 File Offset: 0x0008E520
		public CurrentValueHighlighter(WpfHexView wpfHexView)
		{
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			this.wpfHexView = wpfHexView;
			wpfHexView.Closed += this.WpfHexView_Closed;
			wpfHexView.Selection.SelectionChanged += this.Selection_SelectionChanged;
			wpfHexView.Options.OptionChanged += this.Options_OptionChanged;
			this.UpdateEnabled();
		}

		// Token: 0x060022F6 RID: 8950 RVA: 0x0009038F File Offset: 0x0008E58F
		private void Selection_SelectionChanged(object sender, EventArgs e)
		{
			this.UpdateEnabled();
		}

		// Token: 0x060022F7 RID: 8951 RVA: 0x00090397 File Offset: 0x0008E597
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "HexView/HighlightCurrentValue")
			{
				this.UpdateEnabled();
			}
		}

		// Token: 0x060022F8 RID: 8952 RVA: 0x000903B4 File Offset: 0x0008E5B4
		private void UpdateEnabled()
		{
			bool newEnabled = this.wpfHexView.Options.HighlightCurrentValue() && this.wpfHexView.Selection.IsEmpty;
			if (newEnabled == this.enabled)
			{
				return;
			}
			this.enabled = newEnabled;
			if (this.enabled)
			{
				this.HookEvents();
				this.ReinitializeCurrentValue();
			}
			else
			{
				this.UnhookEvents();
				this.UninitializeCurrentValue();
				this.StopTimer();
			}
			this.RefreshAll();
		}

		// Token: 0x060022F9 RID: 8953 RVA: 0x00090428 File Offset: 0x0008E628
		private void HookEvents()
		{
			this.wpfHexView.Caret.PositionChanged += this.Caret_PositionChanged;
			this.wpfHexView.BufferLinesChanged += this.WpfHexView_BufferLinesChanged;
			this.wpfHexView.Buffer.ChangedLowPriority += this.Buffer_ChangedLowPriority;
			this.wpfHexView.Buffer.BufferSpanInvalidated += this.Buffer_BufferSpanInvalidated;
		}

		// Token: 0x060022FA RID: 8954 RVA: 0x000904A0 File Offset: 0x0008E6A0
		private void UnhookEvents()
		{
			this.wpfHexView.Caret.PositionChanged -= this.Caret_PositionChanged;
			this.wpfHexView.BufferLinesChanged -= this.WpfHexView_BufferLinesChanged;
			this.wpfHexView.Buffer.ChangedLowPriority -= this.Buffer_ChangedLowPriority;
			this.wpfHexView.Buffer.BufferSpanInvalidated -= this.Buffer_BufferSpanInvalidated;
		}

		// Token: 0x060022FB RID: 8955 RVA: 0x00090518 File Offset: 0x0008E718
		private void WpfHexView_BufferLinesChanged(object sender, BufferLinesChangedEventArgs e)
		{
			this.wpfHexView.VisualElement.Dispatcher.BeginInvoke(DispatcherPriority.Send, new Action(this.ReinitializeCurrentValue));
		}

		// Token: 0x060022FC RID: 8956 RVA: 0x00090540 File Offset: 0x0008E740
		private void RefreshAll()
		{
			CurrentValueHighlighterTagger currentValueHighlighterTagger = this.currentValueHighlighterTagger;
			if (currentValueHighlighterTagger == null)
			{
				return;
			}
			currentValueHighlighterTagger.RaiseTagsChanged(new HexBufferSpan(new HexBufferPoint(this.wpfHexView.Buffer, 0), new HexBufferPoint(this.wpfHexView.Buffer, HexPosition.MaxEndPosition)));
		}

		// Token: 0x060022FD RID: 8957 RVA: 0x0009058D File Offset: 0x0008E78D
		private void Caret_PositionChanged(object sender, HexCaretPositionChangedEventArgs e)
		{
			this.DelayUpdateCurrentValue();
		}

		// Token: 0x060022FE RID: 8958 RVA: 0x00090595 File Offset: 0x0008E795
		private void ReinitializeCurrentValue()
		{
			if (this.wpfHexView.IsClosed)
			{
				return;
			}
			if (!this.enabled)
			{
				return;
			}
			this.savedValue = null;
			this.UpdateCurrentValue();
		}

		// Token: 0x060022FF RID: 8959 RVA: 0x000905BB File Offset: 0x0008E7BB
		private void UninitializeCurrentValue()
		{
			this.savedValue = null;
		}

		// Token: 0x06002300 RID: 8960 RVA: 0x000905C4 File Offset: 0x0008E7C4
		private void DelayUpdateCurrentValue()
		{
			int delayMs = this.wpfHexView.Options.GetHighlightCurrentValueDelayMilliSeconds();
			if (delayMs <= 0)
			{
				this.StopTimer();
				this.UpdateCurrentValue();
				return;
			}
			if (this.delayDispatcherTimer == null)
			{
				if (this.savedValue != null && !this.TryUpdateCurrentValue())
				{
					return;
				}
				this.savedValue = null;
				this.RefreshAll();
			}
			this.StopTimer();
			this.delayDispatcherTimer = new DispatcherTimer(DispatcherPriority.Normal, this.wpfHexView.VisualElement.Dispatcher);
			if (delayMs < 20 || delayMs > 2000)
			{
				delayMs = 100;
			}
			this.delayDispatcherTimer.Interval = TimeSpan.FromMilliseconds((double)delayMs);
			this.delayDispatcherTimer.Tick += this.Timer_Tick;
			this.delayDispatcherTimer.Start();
		}

		// Token: 0x06002301 RID: 8961 RVA: 0x00090680 File Offset: 0x0008E880
		private void StopTimer()
		{
			DispatcherTimer timer = this.delayDispatcherTimer;
			this.delayDispatcherTimer = null;
			if (timer != null)
			{
				timer.Stop();
				timer.Tick -= this.Timer_Tick;
			}
		}

		// Token: 0x06002302 RID: 8962 RVA: 0x000906B8 File Offset: 0x0008E8B8
		private void Timer_Tick(object sender, EventArgs e)
		{
			DispatcherTimer timer = (DispatcherTimer)sender;
			timer.Tick -= this.Timer_Tick;
			timer.Stop();
			if (this.delayDispatcherTimer != timer)
			{
				return;
			}
			this.delayDispatcherTimer = null;
			this.UpdateCurrentValue();
		}

		// Token: 0x06002303 RID: 8963 RVA: 0x000906FB File Offset: 0x0008E8FB
		private void UpdateCurrentValue()
		{
			if (this.TryUpdateCurrentValue())
			{
				this.RefreshAll();
			}
		}

		// Token: 0x06002304 RID: 8964 RVA: 0x0009070C File Offset: 0x0008E90C
		private bool TryUpdateCurrentValue()
		{
			if (this.wpfHexView.IsClosed)
			{
				return false;
			}
			if (!this.enabled)
			{
				return false;
			}
			HexBufferLineFormatter bufferLines = this.wpfHexView.BufferLines;
			HexColumnPosition pos = this.wpfHexView.Caret.Position.Position;
			bool isValues = pos.ActiveColumn == HexColumnType.Values;
			HexBufferPoint bufferPos = bufferLines.FilterAndVerify(pos.ActivePosition.BufferPosition);
			HexBufferLine line = this.wpfHexView.Caret.ContainingHexViewLine.BufferLine;
			HexCell cell = isValues ? line.ValueCells.GetCell(bufferPos) : line.AsciiCells.GetCell(bufferPos);
			if (this.savedValue == null || this.savedValue.Column != pos.ActiveColumn || this.savedValue.ValuesFormat != bufferLines.ValuesFormat)
			{
				this.savedValue = new CurrentValueHighlighter.SavedValue(bufferLines.ValuesFormat, isValues ? bufferLines.BytesPerValue : 1, pos.ActivePosition, (cell != null) ? cell.BufferSpan : new HexBufferSpan(bufferLines.BufferSpan.Start, bufferLines.BufferSpan.Start));
			}
			else if (!this.savedValue.TryUpdate(pos.ActivePosition, line, cell))
			{
				return false;
			}
			return true;
		}

		// Token: 0x06002305 RID: 8965 RVA: 0x0009085C File Offset: 0x0008EA5C
		private void Buffer_BufferSpanInvalidated(object sender, HexBufferSpanInvalidatedEventArgs e)
		{
			if (this.savedValue != null && this.savedValue.BufferSpan.Span.OverlapsWith(e.Span) && !this.savedValue.UpdateValue())
			{
				this.RefreshAll();
			}
		}

		// Token: 0x06002306 RID: 8966 RVA: 0x000908A8 File Offset: 0x0008EAA8
		private void Buffer_ChangedLowPriority(object sender, HexContentChangedEventArgs e)
		{
			if (this.savedValue != null)
			{
				foreach (HexChange change in e.Changes)
				{
					if (this.savedValue.BufferSpan.Span.OverlapsWith(change.OldSpan))
					{
						if (!this.savedValue.UpdateValue())
						{
							this.RefreshAll();
							break;
						}
						break;
					}
				}
			}
		}

		// Token: 0x06002307 RID: 8967 RVA: 0x00090930 File Offset: 0x0008EB30
		internal IEnumerable<IHexTextTagSpan<HexMarkerTag>> GetTags(HexTaggerContext context)
		{
			if (this.wpfHexView.IsClosed)
			{
				yield break;
			}
			if (!this.enabled)
			{
				yield break;
			}
			if (this.savedValue == null)
			{
				yield break;
			}
			IEnumerable<HexCell> cells = ((this.savedValue.Column == HexColumnType.Values) ? context.Line.ValueCells : context.Line.AsciiCells).GetVisibleCells();
			HexMarkerTag markerTag = (this.savedValue.Column == HexColumnType.Values) ? CurrentValueHighlighter.valueCellMarkerTag : CurrentValueHighlighter.asciiCellMarkerTag;
			HexCell startCell = null;
			HexCell lastCell = null;
			foreach (HexCell cell in cells)
			{
				if (this.savedValue.HasSameValueAs(context.Line, cell))
				{
					if (startCell == null)
					{
						lastCell = (startCell = cell);
					}
					else if (lastCell.Index + 1 != cell.Index)
					{
						yield return new HexTextTagSpan<HexMarkerTag>(Span.FromBounds(startCell.CellSpan.Start, lastCell.CellSpan.End), markerTag);
						lastCell = (startCell = cell);
					}
					else
					{
						lastCell = cell;
					}
					cell = null;
				}
			}
			IEnumerator<HexCell> enumerator = null;
			if (startCell != null)
			{
				yield return new HexTextTagSpan<HexMarkerTag>(Span.FromBounds(startCell.CellSpan.Start, lastCell.CellSpan.End), markerTag);
			}
			yield break;
			yield break;
		}

		// Token: 0x06002308 RID: 8968 RVA: 0x00090947 File Offset: 0x0008EB47
		internal IEnumerable<IHexTagSpan<HexMarkerTag>> GetTags(NormalizedHexBufferSpanCollection spans)
		{
			yield break;
		}

		// Token: 0x06002309 RID: 8969 RVA: 0x00090950 File Offset: 0x0008EB50
		internal void Register(CurrentValueHighlighterTagger currentValueHighlighterTagger)
		{
			if (this.currentValueHighlighterTagger != null)
			{
				throw new InvalidOperationException();
			}
			if (currentValueHighlighterTagger == null)
			{
				throw new ArgumentNullException("currentValueHighlighterTagger");
			}
			this.currentValueHighlighterTagger = currentValueHighlighterTagger;
		}

		// Token: 0x0600230A RID: 8970 RVA: 0x00090978 File Offset: 0x0008EB78
		private void WpfHexView_Closed(object sender, EventArgs e)
		{
			this.wpfHexView.Closed -= this.WpfHexView_Closed;
			this.wpfHexView.Selection.SelectionChanged -= this.Selection_SelectionChanged;
			this.wpfHexView.Options.OptionChanged -= this.Options_OptionChanged;
			this.UninitializeCurrentValue();
			this.UnhookEvents();
			this.StopTimer();
		}

		// Token: 0x04000D9D RID: 3485
		private readonly WpfHexView wpfHexView;

		// Token: 0x04000D9E RID: 3486
		private bool enabled;

		// Token: 0x04000D9F RID: 3487
		private CurrentValueHighlighter.SavedValue savedValue;

		// Token: 0x04000DA0 RID: 3488
		private DispatcherTimer delayDispatcherTimer;

		// Token: 0x04000DA1 RID: 3489
		private static readonly HexMarkerTag valueCellMarkerTag = new HexMarkerTag("HexCurrentValueCell");

		// Token: 0x04000DA2 RID: 3490
		private static readonly HexMarkerTag asciiCellMarkerTag = new HexMarkerTag("HexCurrentAsciiCell");

		// Token: 0x04000DA3 RID: 3491
		private CurrentValueHighlighterTagger currentValueHighlighterTagger;

		// Token: 0x02000A80 RID: 2688
		private sealed class SavedValue
		{
			// Token: 0x170011AF RID: 4527
			// (get) Token: 0x0600437A RID: 17274 RVA: 0x000FB0A2 File Offset: 0x000F92A2
			public byte[] Data { get; }

			// Token: 0x170011B0 RID: 4528
			// (get) Token: 0x0600437B RID: 17275 RVA: 0x000FB0AA File Offset: 0x000F92AA
			private byte[] TempData { get; }

			// Token: 0x170011B1 RID: 4529
			// (get) Token: 0x0600437C RID: 17276 RVA: 0x000FB0B2 File Offset: 0x000F92B2
			// (set) Token: 0x0600437D RID: 17277 RVA: 0x000FB0BA File Offset: 0x000F92BA
			public HexBufferSpan BufferSpan { get; private set; }

			// Token: 0x170011B2 RID: 4530
			// (get) Token: 0x0600437E RID: 17278 RVA: 0x000FB0C3 File Offset: 0x000F92C3
			public HexColumnType Column { get; }

			// Token: 0x170011B3 RID: 4531
			// (get) Token: 0x0600437F RID: 17279 RVA: 0x000FB0CB File Offset: 0x000F92CB
			public HexValuesDisplayFormat ValuesFormat { get; }

			// Token: 0x06004380 RID: 17280 RVA: 0x000FB0D4 File Offset: 0x000F92D4
			public SavedValue(HexValuesDisplayFormat valuesFormat, int size, HexCellPosition cellPosition, HexBufferSpan cellBufferSpan)
			{
				this.ValuesFormat = valuesFormat;
				this.Data = new byte[size];
				this.TempData = new byte[size];
				this.BufferSpan = cellBufferSpan;
				this.Column = cellPosition.Column;
				this.BufferSpan.Buffer.ReadBytes(this.BufferSpan.Start, this.Data);
			}

			// Token: 0x06004381 RID: 17281 RVA: 0x000FB148 File Offset: 0x000F9348
			public bool TryUpdate(HexCellPosition cellPosition, HexBufferLine line, HexCell cell)
			{
				if (cell == null)
				{
					return false;
				}
				HexBufferSpan bufferSpan = this.BufferSpan;
				this.BufferSpan = cell.BufferSpan;
				bool dataDifferent;
				if (bufferSpan != this.BufferSpan)
				{
					this.BufferSpan.Buffer.ReadBytes(this.BufferSpan.Start, this.TempData);
					dataDifferent = !CurrentValueHighlighter.SavedValue.CompareArrays(this.TempData, this.Data);
					if (dataDifferent)
					{
						Array.Copy(this.TempData, this.Data, this.Data.Length);
					}
				}
				else
				{
					dataDifferent = false;
				}
				return dataDifferent;
			}

			// Token: 0x06004382 RID: 17282 RVA: 0x000FB1DC File Offset: 0x000F93DC
			private static bool CompareArrays(byte[] a, byte[] b)
			{
				if (a.Length != b.Length)
				{
					return false;
				}
				for (int i = 0; i < a.Length; i++)
				{
					if (a[i] != b[i])
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x06004383 RID: 17283 RVA: 0x000FB20C File Offset: 0x000F940C
			public bool UpdateValue()
			{
				Array.Copy(this.Data, this.TempData, this.Data.Length);
				this.BufferSpan.Buffer.ReadBytes(this.BufferSpan.Start, this.Data);
				return CurrentValueHighlighter.SavedValue.CompareArrays(this.Data, this.TempData);
			}

			// Token: 0x06004384 RID: 17284 RVA: 0x000FB270 File Offset: 0x000F9470
			public bool HasSameValueAs(HexBufferLine line, HexCell cell)
			{
				long index = (long)(cell.BufferStart - line.BufferStart).ToUInt64();
				bool? allValid = line.HexBytes.AllValid;
				bool flag = true;
				if (!(allValid.GetValueOrDefault() == flag & allValid != null))
				{
					allValid = line.HexBytes.AllValid;
					flag = false;
					if (allValid.GetValueOrDefault() == flag & allValid != null)
					{
						return false;
					}
					long i = 0L;
					while (i < cell.BufferSpan.Length)
					{
						if (!line.HexBytes.IsValid(index + i))
						{
							return false;
						}
						i += 1L;
					}
				}
				line.HexBytes.ReadBytes(index, this.TempData, 0L, (long)this.TempData.Length);
				return CurrentValueHighlighter.SavedValue.CompareArrays(this.TempData, this.Data);
			}
		}
	}
}
