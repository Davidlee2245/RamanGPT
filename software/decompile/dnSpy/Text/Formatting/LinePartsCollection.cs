using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text.Formatting
{
	// Token: 0x020000AC RID: 172
	internal sealed class LinePartsCollection
	{
		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x0001CBE3 File Offset: 0x0001ADE3
		public List<LinePart> LineParts { get; }

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x0001CBEB File Offset: 0x0001ADEB
		public int Length { get; }

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x0001CBF3 File Offset: 0x0001ADF3
		// (set) Token: 0x0600065B RID: 1627 RVA: 0x0001CBFB File Offset: 0x0001ADFB
		public SnapshotSpan Span { get; private set; }

		// Token: 0x0600065C RID: 1628 RVA: 0x0001CC04 File Offset: 0x0001AE04
		public LinePartsCollection(List<LinePart> lineParts, SnapshotSpan span)
		{
			if (span.Snapshot == null)
			{
				throw new ArgumentException();
			}
			this.Span = span;
			if (lineParts == null)
			{
				throw new ArgumentNullException("lineParts");
			}
			this.LineParts = lineParts;
			if (lineParts.Count == 0)
			{
				this.Length = 0;
				return;
			}
			LinePart last = lineParts[lineParts.Count - 1];
			this.Length = last.Column + last.ColumnLength;
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x0001CC78 File Offset: 0x0001AE78
		public LinePart? GetLinePartFromColumn(int column)
		{
			int index = 0;
			return this.GetLinePartFromColumn(column, ref index);
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x0001CC90 File Offset: 0x0001AE90
		public LinePart? GetLinePartFromColumn(int column, ref int linePartsIndex)
		{
			if (this.LineParts.Count == 0)
			{
				return null;
			}
			for (int i = 0; i < this.LineParts.Count; i++)
			{
				LinePart part = this.LineParts[linePartsIndex];
				if (part.Column <= column && column < part.Column + part.ColumnLength)
				{
					return new LinePart?(part);
				}
				linePartsIndex++;
				if (linePartsIndex >= this.LineParts.Count)
				{
					linePartsIndex = 0;
				}
			}
			return null;
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x0001CD1C File Offset: 0x0001AF1C
		public LinePart? GetLinePartFromBufferPosition(SnapshotPoint bufferPosition)
		{
			if (bufferPosition.Snapshot != this.Span.Snapshot)
			{
				throw new ArgumentException();
			}
			if (this.LineParts.Count == 0)
			{
				return null;
			}
			int lineIndex = bufferPosition - this.Span.Start;
			for (int i = 0; i < this.LineParts.Count; i++)
			{
				LinePart part = this.LineParts[i];
				if (part.BelongsTo(lineIndex))
				{
					return new LinePart?(part);
				}
			}
			return null;
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x0001CDB4 File Offset: 0x0001AFB4
		public int ConvertBufferPositionToColumn(SnapshotPoint bufferPosition)
		{
			if (bufferPosition.Snapshot != this.Span.Snapshot)
			{
				throw new ArgumentException();
			}
			LinePart? linePart = this.GetLinePartFromBufferPosition(bufferPosition);
			if (linePart == null && bufferPosition == this.Span.End && this.LineParts.Count != 0)
			{
				linePart = new LinePart?(this.LineParts[this.LineParts.Count - 1]);
			}
			if (linePart == null)
			{
				return 0;
			}
			if (linePart.Value.AdornmentElement != null)
			{
				return linePart.Value.Column;
			}
			return linePart.Value.Column + (bufferPosition.Position - this.Span.Span.Start - linePart.Value.Span.Start);
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x0001CE98 File Offset: 0x0001B098
		public SnapshotPoint ConvertColumnToBufferPosition(int column)
		{
			LinePart? linePart = this.GetLinePartFromColumn(column);
			if (linePart == null && column == this.Length && this.LineParts.Count != 0)
			{
				linePart = new LinePart?(this.LineParts[this.LineParts.Count - 1]);
			}
			return this.Span.Start + ((linePart == null) ? 0 : (linePart.Value.Span.Start + (column - linePart.Value.Column)));
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x0001CF30 File Offset: 0x0001B130
		public SnapshotPoint? ConvertColumnToBufferPosition(int column, bool includeHiddenPositions)
		{
			if (includeHiddenPositions)
			{
				return new SnapshotPoint?(this.ConvertColumnToBufferPosition(column));
			}
			LinePart? linePart = this.GetLinePartFromColumn(column);
			if (linePart == null && column == this.Length && this.LineParts.Count != 0)
			{
				linePart = new LinePart?(this.LineParts[this.LineParts.Count - 1]);
			}
			if (linePart == null)
			{
				return null;
			}
			if (linePart.Value.AdornmentElement != null)
			{
				return null;
			}
			return new SnapshotPoint?(this.Span.Start + linePart.Value.Span.Start + (column - linePart.Value.Column));
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x0001D000 File Offset: 0x0001B200
		public void SetSnapshot(ITextSnapshot visualSnapshot, ITextSnapshot editSnapshot)
		{
			int length = this.Span.Length;
			this.Span = this.Span.TranslateTo(editSnapshot, SpanTrackingMode.EdgeExclusive);
			if (length != this.Span.Length)
			{
				throw new InvalidOperationException();
			}
		}
	}
}
