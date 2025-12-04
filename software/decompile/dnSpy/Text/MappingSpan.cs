using System;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Projection;

namespace dnSpy.Text
{
	// Token: 0x02000038 RID: 56
	internal sealed class MappingSpan : IMappingSpan
	{
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001AC RID: 428 RVA: 0x0000D79F File Offset: 0x0000B99F
		public ITextBuffer AnchorBuffer
		{
			get
			{
				return this.snapshotSpan.Snapshot.TextBuffer;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001AD RID: 429 RVA: 0x0000D7B1 File Offset: 0x0000B9B1
		public IBufferGraph BufferGraph { get; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001AE RID: 430 RVA: 0x0000D7BC File Offset: 0x0000B9BC
		public IMappingPoint Start
		{
			get
			{
				IMappingPoint result;
				if ((result = this.start) == null)
				{
					result = (this.start = new MappingPoint(this.BufferGraph, this.snapshotSpan.Start, this.PointTrackingMode));
				}
				return result;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001AF RID: 431 RVA: 0x0000D7F8 File Offset: 0x0000B9F8
		public IMappingPoint End
		{
			get
			{
				IMappingPoint result;
				if ((result = this.end) == null)
				{
					result = (this.end = new MappingPoint(this.BufferGraph, this.snapshotSpan.End, this.PointTrackingMode));
				}
				return result;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x0000D834 File Offset: 0x0000BA34
		private PointTrackingMode PointTrackingMode
		{
			get
			{
				if (this.spanTrackingMode != SpanTrackingMode.EdgeExclusive && this.spanTrackingMode != SpanTrackingMode.EdgeNegative)
				{
					return PointTrackingMode.Positive;
				}
				return PointTrackingMode.Negative;
			}
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000D84A File Offset: 0x0000BA4A
		public MappingSpan(IBufferGraph bufferGraph, SnapshotSpan snapshotSpan, SpanTrackingMode trackingMode)
		{
			if (snapshotSpan.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (bufferGraph == null)
			{
				throw new ArgumentNullException("bufferGraph");
			}
			this.BufferGraph = bufferGraph;
			this.snapshotSpan = snapshotSpan;
			this.spanTrackingMode = trackingMode;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000D885 File Offset: 0x0000BA85
		public NormalizedSnapshotSpanCollection GetSpans(Predicate<ITextBuffer> match)
		{
			if (match == null)
			{
				throw new ArgumentNullException("match");
			}
			if (match(this.AnchorBuffer))
			{
				return this.GetSpans(this.AnchorBuffer.CurrentSnapshot);
			}
			return NormalizedSnapshotSpanCollection.Empty;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000D8BA File Offset: 0x0000BABA
		public NormalizedSnapshotSpanCollection GetSpans(ITextSnapshot targetSnapshot)
		{
			if (targetSnapshot == null)
			{
				throw new ArgumentNullException("targetSnapshot");
			}
			return new NormalizedSnapshotSpanCollection(this.snapshotSpan.TranslateTo(targetSnapshot, this.spanTrackingMode));
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000D8E1 File Offset: 0x0000BAE1
		public NormalizedSnapshotSpanCollection GetSpans(ITextBuffer targetBuffer)
		{
			if (targetBuffer == null)
			{
				throw new ArgumentNullException("targetBuffer");
			}
			return this.GetSpans(targetBuffer.CurrentSnapshot);
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000D8FD File Offset: 0x0000BAFD
		public override string ToString()
		{
			return "IMappingSpan@" + this.snapshotSpan.ToString();
		}

		// Token: 0x040000A0 RID: 160
		private SnapshotSpan snapshotSpan;

		// Token: 0x040000A1 RID: 161
		private readonly SpanTrackingMode spanTrackingMode;

		// Token: 0x040000A2 RID: 162
		private IMappingPoint start;

		// Token: 0x040000A3 RID: 163
		private IMappingPoint end;
	}
}
