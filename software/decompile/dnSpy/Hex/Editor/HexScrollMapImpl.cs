using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000446 RID: 1094
	internal sealed class HexScrollMapImpl : HexScrollMap, IDisposable
	{
		// Token: 0x140000A5 RID: 165
		// (add) Token: 0x060024BF RID: 9407 RVA: 0x0009AF20 File Offset: 0x00099120
		// (remove) Token: 0x060024C0 RID: 9408 RVA: 0x0009AF58 File Offset: 0x00099158
		public override event EventHandler MappingChanged;

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x060024C1 RID: 9409 RVA: 0x0009AF8D File Offset: 0x0009918D
		public override HexView HexView { get; }

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x060024C2 RID: 9410 RVA: 0x0009AF95 File Offset: 0x00099195
		public override double Start
		{
			get
			{
				return 0.0;
			}
		}

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x060024C3 RID: 9411 RVA: 0x0009AFA0 File Offset: 0x000991A0
		public override double End
		{
			get
			{
				return this.end;
			}
		}

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x060024C4 RID: 9412 RVA: 0x0009AFA8 File Offset: 0x000991A8
		public override double ThumbSize
		{
			get
			{
				return this.thumbSize;
			}
		}

		// Token: 0x060024C5 RID: 9413 RVA: 0x0009AFB0 File Offset: 0x000991B0
		public HexScrollMapImpl(HexView hexView)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			this.HexView = hexView;
			this.HexView.BufferLinesChanged += this.HexView_BufferLinesChanged;
			this.HexView.LayoutChanged += this.HexView_LayoutChanged;
			this.HexView.Closed += this.HexView_Closed;
		}

		// Token: 0x060024C6 RID: 9414 RVA: 0x0009B01E File Offset: 0x0009921E
		private void HexView_LayoutChanged(object sender, HexViewLayoutChangedEventArgs e)
		{
			if (e.OldViewState.ViewportHeight != e.NewViewState.ViewportHeight)
			{
				this.UpdateCachedState();
			}
		}

		// Token: 0x060024C7 RID: 9415 RVA: 0x0009B03E File Offset: 0x0009923E
		private void HexView_Closed(object sender, EventArgs e)
		{
			this.Dispose();
		}

		// Token: 0x060024C8 RID: 9416 RVA: 0x0009B046 File Offset: 0x00099246
		private void HexView_BufferLinesChanged(object sender, BufferLinesChangedEventArgs e)
		{
			this.UpdateCachedState();
		}

		// Token: 0x060024C9 RID: 9417 RVA: 0x0009B050 File Offset: 0x00099250
		private void UpdateCachedState()
		{
			HexPosition lineCount = this.HexView.BufferLines.LineCount;
			this.end = this.Start + ((lineCount == HexPosition.MaxEndPosition) ? ulong.MaxValue : (lineCount - 1).ToUInt64());
			this.thumbSize = this.HexView.ViewportHeight / this.HexView.LineHeight;
			EventHandler mappingChanged = this.MappingChanged;
			if (mappingChanged == null)
			{
				return;
			}
			mappingChanged(this, EventArgs.Empty);
		}

		// Token: 0x060024CA RID: 9418 RVA: 0x0009B0D8 File Offset: 0x000992D8
		public override HexBufferPoint GetBufferPositionAtCoordinate(double coordinate)
		{
			HexBufferLineFormatter bufferLines = this.HexView.BufferLines;
			if (coordinate >= this.End)
			{
				return bufferLines.GetBufferPositionFromLineNumber(bufferLines.LineCount - 1);
			}
			coordinate -= this.Start;
			if (coordinate < 0.0)
			{
				coordinate = 0.0;
			}
			HexPosition lineNumber = (coordinate >= 1.8446744073709552E+19) ? HexPosition.MaxEndPosition : ((ulong)coordinate);
			if (lineNumber >= bufferLines.LineCount)
			{
				lineNumber = bufferLines.LineCount - 1;
			}
			return bufferLines.GetBufferPositionFromLineNumber(lineNumber);
		}

		// Token: 0x060024CB RID: 9419 RVA: 0x0009B178 File Offset: 0x00099378
		public override double GetCoordinateAtBufferPosition(HexBufferPoint bufferPosition)
		{
			if (bufferPosition.IsDefault)
			{
				throw new ArgumentException();
			}
			if (bufferPosition.Buffer != this.HexView.Buffer)
			{
				throw new ArgumentException();
			}
			if (!this.HexView.BufferLines.IsValidPosition(bufferPosition))
			{
				throw new ArgumentOutOfRangeException("bufferPosition");
			}
			return this.Start + this.HexView.BufferLines.GetLineNumberFromPosition(bufferPosition).ToUInt64();
		}

		// Token: 0x060024CC RID: 9420 RVA: 0x0009B1F0 File Offset: 0x000993F0
		public override HexBufferPoint GetBufferPositionAtFraction(double fraction)
		{
			if (fraction < 0.0 || fraction > 1.0)
			{
				throw new ArgumentOutOfRangeException("fraction");
			}
			double length = this.End - this.Start;
			double coord = this.Start + fraction * length;
			return this.GetBufferPositionAtCoordinate(coord);
		}

		// Token: 0x060024CD RID: 9421 RVA: 0x0009B240 File Offset: 0x00099440
		public override double GetFractionAtBufferPosition(HexBufferPoint bufferPosition)
		{
			if (bufferPosition.IsDefault)
			{
				throw new ArgumentException();
			}
			if (bufferPosition.Buffer != this.HexView.Buffer)
			{
				throw new ArgumentException();
			}
			if (!this.HexView.BufferLines.IsValidPosition(bufferPosition))
			{
				throw new ArgumentOutOfRangeException("bufferPosition");
			}
			double length = this.End - this.Start;
			if (length == 0.0)
			{
				return 0.0;
			}
			if (this.HexView.BufferLines.GetLineNumberFromPosition(bufferPosition) + 1 == this.HexView.BufferLines.LineCount)
			{
				return 1.0;
			}
			double coord = this.GetCoordinateAtBufferPosition(bufferPosition);
			return Math.Min(Math.Max(0.0, (coord - this.Start) / length), 1.0);
		}

		// Token: 0x060024CE RID: 9422 RVA: 0x0009B324 File Offset: 0x00099524
		public void Dispose()
		{
			this.HexView.BufferLinesChanged -= this.HexView_BufferLinesChanged;
			this.HexView.LayoutChanged -= this.HexView_LayoutChanged;
			this.HexView.Closed -= this.HexView_Closed;
		}

		// Token: 0x04000E48 RID: 3656
		private double end;

		// Token: 0x04000E49 RID: 3657
		private double thumbSize;
	}
}
