using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Formatting;

namespace dnSpy.Hex.Formatting
{
	// Token: 0x0200039F RID: 927
	internal sealed class PhysicalLine
	{
		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x06001F86 RID: 8070 RVA: 0x0007B6FA File Offset: 0x000798FA
		public HexFormattedLine[] Lines { get; }

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x06001F87 RID: 8071 RVA: 0x0007B702 File Offset: 0x00079902
		public HexBufferSpan BufferSpan
		{
			get
			{
				return this.Lines[0].BufferLine.BufferSpan;
			}
		}

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x06001F88 RID: 8072 RVA: 0x0007B716 File Offset: 0x00079916
		// (set) Token: 0x06001F89 RID: 8073 RVA: 0x0007B71E File Offset: 0x0007991E
		public bool IsLastLine { get; private set; }

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x06001F8A RID: 8074 RVA: 0x0007B727 File Offset: 0x00079927
		public HexBufferLineFormatter BufferLines
		{
			get
			{
				return this.Lines[0].BufferLine.LineProvider;
			}
		}

		// Token: 0x06001F8B RID: 8075 RVA: 0x0007B73C File Offset: 0x0007993C
		public PhysicalLine(HexFormattedLine[] lines)
		{
			if (lines == null)
			{
				throw new ArgumentNullException("lines");
			}
			if (lines.Length == 0)
			{
				throw new ArgumentException();
			}
			this.Lines = lines;
			this.IsLastLine = (this.Lines[0].BufferLine.LineNumber + 1 == this.Lines[0].BufferLine.LineProvider.LineCount);
		}

		// Token: 0x06001F8C RID: 8076 RVA: 0x0007B7AD File Offset: 0x000799AD
		public int IndexOf(HexFormattedLine line)
		{
			return Array.IndexOf<HexFormattedLine>(this.Lines, line);
		}

		// Token: 0x06001F8D RID: 8077 RVA: 0x0007B7BC File Offset: 0x000799BC
		public bool Contains(HexBufferPoint point)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException("PhysicalLine");
			}
			if (point.Buffer != this.BufferSpan.Buffer)
			{
				throw new ArgumentException();
			}
			if (point < this.BufferSpan.Start)
			{
				return false;
			}
			if (this.IsLastLine)
			{
				return point <= this.BufferSpan.End;
			}
			return point < this.BufferSpan.End;
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x0007B844 File Offset: 0x00079A44
		public HexFormattedLine FindFormattedLineByBufferPosition(HexBufferPoint point)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException("PhysicalLine");
			}
			if (point.Buffer != this.BufferSpan.Buffer)
			{
				throw new ArgumentException();
			}
			if (!this.Contains(point))
			{
				return null;
			}
			foreach (HexFormattedLine line in this.Lines)
			{
				if (point <= line.BufferStart || line.ContainsBufferPosition(point))
				{
					return line;
				}
			}
			return this.Lines[this.Lines.Length - 1];
		}

		// Token: 0x06001F8F RID: 8079 RVA: 0x0007B8D0 File Offset: 0x00079AD0
		public bool OverlapsWith(NormalizedHexBufferSpanCollection regions)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException("PhysicalLine");
			}
			if (regions.Count == 0)
			{
				return false;
			}
			if (this.BufferSpan.Buffer != regions[0].Buffer)
			{
				throw new ArgumentException();
			}
			foreach (HexBufferSpan r in regions)
			{
				if (r.OverlapsWith(this.BufferSpan))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001F90 RID: 8080 RVA: 0x0007B96C File Offset: 0x00079B6C
		public void Dispose()
		{
			if (this.disposed)
			{
				return;
			}
			this.disposed = true;
			HexFormattedLine[] lines = this.Lines;
			for (int i = 0; i < lines.Length; i++)
			{
				lines[i].Dispose();
			}
		}

		// Token: 0x06001F91 RID: 8081 RVA: 0x0007B9A8 File Offset: 0x00079BA8
		public void UpdateIsLastLine()
		{
			this.IsLastLine = (this.Lines[0].BufferLine.LineNumber + 1 == this.Lines[0].BufferLine.LineProvider.LineCount);
		}

		// Token: 0x04000BA7 RID: 2983
		private bool disposed;
	}
}
