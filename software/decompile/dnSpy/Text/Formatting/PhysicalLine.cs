using System;
using System.Collections.ObjectModel;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Formatting
{
	// Token: 0x020000B1 RID: 177
	internal sealed class PhysicalLine
	{
		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x0001D3D0 File Offset: 0x0001B5D0
		public Collection<IFormattedLine> Lines { get; }

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x0001D3D8 File Offset: 0x0001B5D8
		// (set) Token: 0x06000673 RID: 1651 RVA: 0x0001D3E0 File Offset: 0x0001B5E0
		public SnapshotSpan BufferSpan { get; private set; }

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x0001D3E9 File Offset: 0x0001B5E9
		// (set) Token: 0x06000675 RID: 1653 RVA: 0x0001D3F1 File Offset: 0x0001B5F1
		public bool IsLastLine { get; private set; }

		// Token: 0x06000676 RID: 1654 RVA: 0x0001D3FC File Offset: 0x0001B5FC
		public PhysicalLine(ITextSnapshotLine snapshotLine, Collection<IFormattedLine> lines)
		{
			if (lines == null)
			{
				throw new ArgumentNullException("lines");
			}
			if (lines.Count == 0)
			{
				throw new ArgumentException();
			}
			if (snapshotLine.Snapshot != lines[0].Snapshot)
			{
				throw new ArgumentException();
			}
			this.Lines = lines;
			this.BufferSpan = snapshotLine.ExtentIncludingLineBreak;
			this.IsLastLine = (snapshotLine.LineNumber + 1 == snapshotLine.Snapshot.LineCount);
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0001D474 File Offset: 0x0001B674
		public bool Contains(SnapshotPoint point)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException("PhysicalLine");
			}
			if (point.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (point.Snapshot != this.BufferSpan.Snapshot)
			{
				return false;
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

		// Token: 0x06000678 RID: 1656 RVA: 0x0001D510 File Offset: 0x0001B710
		public IFormattedLine FindFormattedLineByBufferPosition(SnapshotPoint point)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException("PhysicalLine");
			}
			if (point.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (point.Snapshot != this.BufferSpan.Snapshot)
			{
				return null;
			}
			if (!this.Contains(point))
			{
				return null;
			}
			foreach (IFormattedLine line in this.Lines)
			{
				if (point <= line.Start || line.ContainsBufferPosition(point))
				{
					return line;
				}
			}
			return this.Lines[this.Lines.Count - 1];
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x0001D5D8 File Offset: 0x0001B7D8
		public bool OverlapsWith(NormalizedSnapshotSpanCollection regions)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException("PhysicalLine");
			}
			if (regions.Count == 0)
			{
				return false;
			}
			if (this.BufferSpan.Snapshot != regions[0].Snapshot)
			{
				throw new ArgumentException();
			}
			foreach (SnapshotSpan r in regions)
			{
				if (r.OverlapsWith(this.BufferSpan))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x0001D674 File Offset: 0x0001B874
		public void Dispose()
		{
			if (this.disposed)
			{
				return;
			}
			this.disposed = true;
			foreach (IFormattedLine formattedLine in this.Lines)
			{
				formattedLine.Dispose();
			}
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x0001D6D0 File Offset: 0x0001B8D0
		public void UpdateIsLastLine()
		{
			ITextSnapshotLine snapshotLine = this.BufferSpan.Start.GetContainingLine();
			this.IsLastLine = (snapshotLine.LineNumber + 1 == snapshotLine.Snapshot.LineCount);
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x0001D710 File Offset: 0x0001B910
		public bool TranslateTo(ITextSnapshot visualSnapshot, ITextSnapshot editSnapshot)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException("PhysicalLine");
			}
			SnapshotSpan newSpan = this.BufferSpan.TranslateTo(editSnapshot, SpanTrackingMode.EdgeExclusive);
			bool result = this.HasChanges(this.BufferSpan.Snapshot, newSpan.Snapshot);
			this.BufferSpan = newSpan;
			return result;
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x0001D764 File Offset: 0x0001B964
		private bool HasChanges(ITextSnapshot oldSnapshot, ITextSnapshot newSnapshot)
		{
			if (oldSnapshot == newSnapshot)
			{
				return false;
			}
			Span span = this.BufferSpan.Span;
			ITextVersion oldVer = oldSnapshot.Version;
			ITextVersion newVer = newSnapshot.Version;
			while (oldVer != newVer)
			{
				foreach (ITextChange c in oldVer.Changes)
				{
					if (span.IntersectsWith(c.OldSpan))
					{
						return true;
					}
				}
				span = Tracking.TrackSpanForwardInTime(SpanTrackingMode.EdgePositive, span, oldVer, oldVer.Next);
				oldVer = oldVer.Next;
			}
			return false;
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x0001D808 File Offset: 0x0001BA08
		public void TranslateLinesTo(ITextSnapshot visualSnapshot, ITextSnapshot editSnapshot)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException("PhysicalLine");
			}
			if (editSnapshot != this.BufferSpan.Snapshot)
			{
				throw new ArgumentException();
			}
			foreach (IFormattedLine formattedLine in this.Lines)
			{
				formattedLine.SetSnapshot(visualSnapshot, editSnapshot);
			}
		}

		// Token: 0x0400020E RID: 526
		private bool disposed;
	}
}
