using System;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Operations;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Operations
{
	// Token: 0x02000083 RID: 131
	internal sealed class TextStructureNavigator : ITextStructureNavigator
	{
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x00019BA4 File Offset: 0x00017DA4
		public IContentType ContentType { get; }

		// Token: 0x06000591 RID: 1425 RVA: 0x00019BAC File Offset: 0x00017DAC
		public TextStructureNavigator(ITextBuffer textBuffer, IContentType contentType)
		{
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			this.textBuffer = textBuffer;
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			this.ContentType = contentType;
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x00019BE0 File Offset: 0x00017DE0
		public TextExtent GetExtentOfWord(SnapshotPoint currentPosition)
		{
			ITextSnapshot snapshot = currentPosition.Snapshot;
			if (((snapshot != null) ? snapshot.TextBuffer : null) != this.textBuffer)
			{
				throw new ArgumentException();
			}
			if (currentPosition.Position >= currentPosition.Snapshot.Length)
			{
				return new TextExtent(new SnapshotSpan(currentPosition, currentPosition), true);
			}
			return new TextExtent(new SnapshotSpan(currentPosition, currentPosition + 1), true);
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x00019C44 File Offset: 0x00017E44
		public SnapshotSpan GetSpanOfEnclosing(SnapshotSpan activeSpan)
		{
			ITextSnapshot snapshot = activeSpan.Snapshot;
			if (((snapshot != null) ? snapshot.TextBuffer : null) != this.textBuffer)
			{
				throw new ArgumentException();
			}
			return new SnapshotSpan(activeSpan.Snapshot, 0, activeSpan.Snapshot.Length);
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x00019C80 File Offset: 0x00017E80
		public SnapshotSpan GetSpanOfFirstChild(SnapshotSpan activeSpan)
		{
			ITextSnapshot snapshot = activeSpan.Snapshot;
			if (((snapshot != null) ? snapshot.TextBuffer : null) != this.textBuffer)
			{
				throw new ArgumentException();
			}
			if (activeSpan.IsEmpty || activeSpan.Length != 1)
			{
				return this.GetSpanOfEnclosing(activeSpan);
			}
			return new SnapshotSpan(activeSpan.Snapshot, 0, (activeSpan.Snapshot.Length == 0) ? 0 : 1);
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00019CE8 File Offset: 0x00017EE8
		public SnapshotSpan GetSpanOfNextSibling(SnapshotSpan activeSpan)
		{
			ITextSnapshot snapshot = activeSpan.Snapshot;
			if (((snapshot != null) ? snapshot.TextBuffer : null) != this.textBuffer)
			{
				throw new ArgumentException();
			}
			if (activeSpan.IsEmpty || activeSpan.Length != 1)
			{
				return this.GetSpanOfEnclosing(activeSpan);
			}
			if (activeSpan.Start.Position + 1 >= activeSpan.Snapshot.Length)
			{
				return this.GetSpanOfEnclosing(activeSpan);
			}
			return new SnapshotSpan(activeSpan.Start + 1, activeSpan.Start + 2);
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x00019D78 File Offset: 0x00017F78
		public SnapshotSpan GetSpanOfPreviousSibling(SnapshotSpan activeSpan)
		{
			ITextSnapshot snapshot = activeSpan.Snapshot;
			if (((snapshot != null) ? snapshot.TextBuffer : null) != this.textBuffer)
			{
				throw new ArgumentException();
			}
			if (activeSpan.IsEmpty || activeSpan.Length != 1)
			{
				return this.GetSpanOfEnclosing(activeSpan);
			}
			if (activeSpan.Start.Position == 0)
			{
				return this.GetSpanOfEnclosing(activeSpan);
			}
			return new SnapshotSpan(activeSpan.Start - 1, activeSpan.Start);
		}

		// Token: 0x0400019D RID: 413
		private readonly ITextBuffer textBuffer;
	}
}
