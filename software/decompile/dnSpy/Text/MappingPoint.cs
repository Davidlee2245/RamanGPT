using System;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Projection;

namespace dnSpy.Text
{
	// Token: 0x02000037 RID: 55
	internal sealed class MappingPoint : IMappingPoint
	{
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x0000D68D File Offset: 0x0000B88D
		public ITextBuffer AnchorBuffer
		{
			get
			{
				return this.snapshotPoint.Snapshot.TextBuffer;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x0000D69F File Offset: 0x0000B89F
		public IBufferGraph BufferGraph { get; }

		// Token: 0x060001A6 RID: 422 RVA: 0x0000D6A7 File Offset: 0x0000B8A7
		public MappingPoint(IBufferGraph bufferGraph, SnapshotPoint snapshotPoint, PointTrackingMode trackingMode)
		{
			if (snapshotPoint.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (bufferGraph == null)
			{
				throw new ArgumentNullException("bufferGraph");
			}
			this.BufferGraph = bufferGraph;
			this.snapshotPoint = snapshotPoint;
			this.trackingMode = trackingMode;
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000D6E4 File Offset: 0x0000B8E4
		public SnapshotPoint? GetPoint(Predicate<ITextBuffer> match, PositionAffinity affinity)
		{
			if (match == null)
			{
				throw new ArgumentNullException("match");
			}
			if (match(this.AnchorBuffer))
			{
				return this.GetPoint(this.AnchorBuffer.CurrentSnapshot, affinity);
			}
			return null;
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0000D729 File Offset: 0x0000B929
		public SnapshotPoint? GetPoint(ITextSnapshot targetSnapshot, PositionAffinity affinity)
		{
			if (targetSnapshot == null)
			{
				throw new ArgumentNullException("targetSnapshot");
			}
			return new SnapshotPoint?(this.snapshotPoint.TranslateTo(targetSnapshot, this.trackingMode));
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0000D750 File Offset: 0x0000B950
		public SnapshotPoint? GetPoint(ITextBuffer targetBuffer, PositionAffinity affinity)
		{
			if (targetBuffer == null)
			{
				throw new ArgumentNullException("targetBuffer");
			}
			return this.GetPoint(targetBuffer.CurrentSnapshot, affinity);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000D770 File Offset: 0x0000B970
		public SnapshotPoint? GetInsertionPoint(Predicate<ITextBuffer> match)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000D782 File Offset: 0x0000B982
		public override string ToString()
		{
			return "IMappingPoint@" + this.snapshotPoint.ToString();
		}

		// Token: 0x0400009E RID: 158
		private SnapshotPoint snapshotPoint;

		// Token: 0x0400009F RID: 159
		private readonly PointTrackingMode trackingMode;
	}
}
