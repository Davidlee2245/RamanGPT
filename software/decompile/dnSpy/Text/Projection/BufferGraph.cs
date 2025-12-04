using System;
using System.Collections.ObjectModel;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Projection;

namespace dnSpy.Text.Projection
{
	// Token: 0x02000075 RID: 117
	internal sealed class BufferGraph : IBufferGraph
	{
		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x00012C12 File Offset: 0x00010E12
		public ITextBuffer TopBuffer { get; }

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06000412 RID: 1042 RVA: 0x00012C1C File Offset: 0x00010E1C
		// (remove) Token: 0x06000413 RID: 1043 RVA: 0x00012C54 File Offset: 0x00010E54
		public event EventHandler<GraphBufferContentTypeChangedEventArgs> GraphBufferContentTypeChanged;

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06000414 RID: 1044 RVA: 0x00012C8C File Offset: 0x00010E8C
		// (remove) Token: 0x06000415 RID: 1045 RVA: 0x00012CC4 File Offset: 0x00010EC4
		public event EventHandler<GraphBuffersChangedEventArgs> GraphBuffersChanged;

		// Token: 0x06000416 RID: 1046 RVA: 0x00012CFC File Offset: 0x00010EFC
		public BufferGraph(ITextBuffer textBuffer)
		{
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			this.TopBuffer = textBuffer;
			this.TopBuffer.ContentTypeChanged += this.TextBuffer_ContentTypeChanged;
			if (textBuffer is IProjectionBuffer)
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x00012D4C File Offset: 0x00010F4C
		private void TextBuffer_ContentTypeChanged(object sender, ContentTypeChangedEventArgs e)
		{
			ITextBuffer buffer = (ITextBuffer)sender;
			EventHandler<GraphBufferContentTypeChangedEventArgs> graphBufferContentTypeChanged = this.GraphBufferContentTypeChanged;
			if (graphBufferContentTypeChanged == null)
			{
				return;
			}
			graphBufferContentTypeChanged(this, new GraphBufferContentTypeChangedEventArgs(buffer, e.BeforeContentType, e.AfterContentType));
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x00012D83 File Offset: 0x00010F83
		public Collection<ITextBuffer> GetTextBuffers(Predicate<ITextBuffer> match)
		{
			if (match == null)
			{
				throw new ArgumentNullException("match");
			}
			if (match(this.TopBuffer))
			{
				return new Collection<ITextBuffer>
				{
					this.TopBuffer
				};
			}
			return new Collection<ITextBuffer>();
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00012DB8 File Offset: 0x00010FB8
		public IMappingPoint CreateMappingPoint(SnapshotPoint point, PointTrackingMode trackingMode)
		{
			if (point.Snapshot == null)
			{
				throw new ArgumentException();
			}
			return new MappingPoint(this, point, trackingMode);
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00012DD1 File Offset: 0x00010FD1
		public IMappingSpan CreateMappingSpan(SnapshotSpan span, SpanTrackingMode trackingMode)
		{
			if (span.Snapshot == null)
			{
				throw new ArgumentException();
			}
			return new MappingSpan(this, span, trackingMode);
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00012DEC File Offset: 0x00010FEC
		public SnapshotPoint? MapDownToBuffer(SnapshotPoint position, PointTrackingMode trackingMode, ITextBuffer targetBuffer, PositionAffinity affinity)
		{
			if (position.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (targetBuffer == null)
			{
				throw new ArgumentNullException("targetBuffer");
			}
			if (position.Snapshot.TextBuffer != this.TopBuffer)
			{
				return null;
			}
			if (this.TopBuffer != targetBuffer)
			{
				return null;
			}
			return new SnapshotPoint?(position.TranslateTo(targetBuffer.CurrentSnapshot, trackingMode));
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00012E5C File Offset: 0x0001105C
		public SnapshotPoint? MapDownToSnapshot(SnapshotPoint position, PointTrackingMode trackingMode, ITextSnapshot targetSnapshot, PositionAffinity affinity)
		{
			if (position.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (targetSnapshot == null)
			{
				throw new ArgumentNullException("targetSnapshot");
			}
			SnapshotPoint? res = this.MapDownToBuffer(position, trackingMode, targetSnapshot.TextBuffer, affinity);
			if (res == null)
			{
				return null;
			}
			return new SnapshotPoint?(res.Value.TranslateTo(targetSnapshot, trackingMode));
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00012EC0 File Offset: 0x000110C0
		public SnapshotPoint? MapDownToFirstMatch(SnapshotPoint position, PointTrackingMode trackingMode, Predicate<ITextSnapshot> match, PositionAffinity affinity)
		{
			if (position.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (match == null)
			{
				throw new ArgumentNullException("match");
			}
			if (position.Snapshot.TextBuffer != this.TopBuffer)
			{
				return null;
			}
			if (!match(this.TopBuffer.CurrentSnapshot))
			{
				return null;
			}
			return new SnapshotPoint?(position.TranslateTo(this.TopBuffer.CurrentSnapshot, trackingMode));
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00012F40 File Offset: 0x00011140
		public SnapshotPoint? MapDownToInsertionPoint(SnapshotPoint position, PointTrackingMode trackingMode, Predicate<ITextSnapshot> match)
		{
			if (position.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (match == null)
			{
				throw new ArgumentNullException("match");
			}
			if (position.Snapshot.TextBuffer != this.TopBuffer)
			{
				return null;
			}
			if (!match(this.TopBuffer.CurrentSnapshot))
			{
				return null;
			}
			return new SnapshotPoint?(position.TranslateTo(this.TopBuffer.CurrentSnapshot, trackingMode));
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00012FC0 File Offset: 0x000111C0
		public NormalizedSnapshotSpanCollection MapDownToBuffer(SnapshotSpan span, SpanTrackingMode trackingMode, ITextBuffer targetBuffer)
		{
			if (span.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (targetBuffer == null)
			{
				throw new ArgumentNullException("targetBuffer");
			}
			if (span.Snapshot.TextBuffer != this.TopBuffer)
			{
				return NormalizedSnapshotSpanCollection.Empty;
			}
			if (targetBuffer != this.TopBuffer)
			{
				return NormalizedSnapshotSpanCollection.Empty;
			}
			return new NormalizedSnapshotSpanCollection(span.TranslateTo(targetBuffer.CurrentSnapshot, trackingMode));
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00013028 File Offset: 0x00011228
		public NormalizedSnapshotSpanCollection MapDownToSnapshot(SnapshotSpan span, SpanTrackingMode trackingMode, ITextSnapshot targetSnapshot)
		{
			if (span.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (targetSnapshot == null)
			{
				throw new ArgumentNullException("targetSnapshot");
			}
			if (span.Snapshot.TextBuffer != this.TopBuffer)
			{
				return NormalizedSnapshotSpanCollection.Empty;
			}
			if (targetSnapshot.TextBuffer != this.TopBuffer)
			{
				return NormalizedSnapshotSpanCollection.Empty;
			}
			return new NormalizedSnapshotSpanCollection(span.TranslateTo(targetSnapshot, trackingMode));
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x00013090 File Offset: 0x00011290
		public NormalizedSnapshotSpanCollection MapDownToFirstMatch(SnapshotSpan span, SpanTrackingMode trackingMode, Predicate<ITextSnapshot> match)
		{
			if (span.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (match == null)
			{
				throw new ArgumentNullException("match");
			}
			if (span.Snapshot.TextBuffer != this.TopBuffer)
			{
				return NormalizedSnapshotSpanCollection.Empty;
			}
			if (!match(this.TopBuffer.CurrentSnapshot))
			{
				return NormalizedSnapshotSpanCollection.Empty;
			}
			return new NormalizedSnapshotSpanCollection(span.TranslateTo(this.TopBuffer.CurrentSnapshot, trackingMode));
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00013108 File Offset: 0x00011308
		public SnapshotPoint? MapUpToBuffer(SnapshotPoint point, PointTrackingMode trackingMode, PositionAffinity affinity, ITextBuffer targetBuffer)
		{
			if (point.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (targetBuffer == null)
			{
				throw new ArgumentNullException("targetBuffer");
			}
			if (point.Snapshot.TextBuffer != this.TopBuffer)
			{
				return null;
			}
			if (this.TopBuffer != targetBuffer)
			{
				return null;
			}
			return new SnapshotPoint?(point.TranslateTo(targetBuffer.CurrentSnapshot, trackingMode));
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0001317C File Offset: 0x0001137C
		public SnapshotPoint? MapUpToSnapshot(SnapshotPoint point, PointTrackingMode trackingMode, PositionAffinity affinity, ITextSnapshot targetSnapshot)
		{
			if (point.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (targetSnapshot == null)
			{
				throw new ArgumentNullException("targetSnapshot");
			}
			SnapshotPoint? res = this.MapUpToBuffer(point, trackingMode, affinity, targetSnapshot.TextBuffer);
			if (res == null)
			{
				return null;
			}
			return new SnapshotPoint?(res.Value.TranslateTo(targetSnapshot, trackingMode));
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x000131E4 File Offset: 0x000113E4
		public SnapshotPoint? MapUpToFirstMatch(SnapshotPoint point, PointTrackingMode trackingMode, Predicate<ITextSnapshot> match, PositionAffinity affinity)
		{
			if (point.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (match == null)
			{
				throw new ArgumentNullException("match");
			}
			if (point.Snapshot.TextBuffer != this.TopBuffer)
			{
				return null;
			}
			if (!match(this.TopBuffer.CurrentSnapshot))
			{
				return null;
			}
			return new SnapshotPoint?(point.TranslateTo(this.TopBuffer.CurrentSnapshot, trackingMode));
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00013264 File Offset: 0x00011464
		public NormalizedSnapshotSpanCollection MapUpToBuffer(SnapshotSpan span, SpanTrackingMode trackingMode, ITextBuffer targetBuffer)
		{
			if (span.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (targetBuffer == null)
			{
				throw new ArgumentNullException("targetBuffer");
			}
			if (span.Snapshot.TextBuffer != this.TopBuffer)
			{
				return NormalizedSnapshotSpanCollection.Empty;
			}
			if (targetBuffer != this.TopBuffer)
			{
				return NormalizedSnapshotSpanCollection.Empty;
			}
			return new NormalizedSnapshotSpanCollection(span.TranslateTo(targetBuffer.CurrentSnapshot, trackingMode));
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x000132CC File Offset: 0x000114CC
		public NormalizedSnapshotSpanCollection MapUpToSnapshot(SnapshotSpan span, SpanTrackingMode trackingMode, ITextSnapshot targetSnapshot)
		{
			if (span.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (targetSnapshot == null)
			{
				throw new ArgumentNullException("targetSnapshot");
			}
			if (span.Snapshot.TextBuffer != this.TopBuffer)
			{
				return NormalizedSnapshotSpanCollection.Empty;
			}
			if (targetSnapshot.TextBuffer != this.TopBuffer)
			{
				return NormalizedSnapshotSpanCollection.Empty;
			}
			return new NormalizedSnapshotSpanCollection(span.TranslateTo(targetSnapshot, trackingMode));
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00013334 File Offset: 0x00011534
		public NormalizedSnapshotSpanCollection MapUpToFirstMatch(SnapshotSpan span, SpanTrackingMode trackingMode, Predicate<ITextSnapshot> match)
		{
			if (span.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (match == null)
			{
				throw new ArgumentNullException("match");
			}
			if (span.Snapshot.TextBuffer != this.TopBuffer)
			{
				return NormalizedSnapshotSpanCollection.Empty;
			}
			if (!match(this.TopBuffer.CurrentSnapshot))
			{
				return NormalizedSnapshotSpanCollection.Empty;
			}
			return new NormalizedSnapshotSpanCollection(span.TranslateTo(this.TopBuffer.CurrentSnapshot, trackingMode));
		}
	}
}
