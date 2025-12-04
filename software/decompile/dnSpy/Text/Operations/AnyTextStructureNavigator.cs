using System;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Operations;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Operations
{
	// Token: 0x02000077 RID: 119
	internal sealed class AnyTextStructureNavigator : ITextStructureNavigator
	{
		// Token: 0x17000163 RID: 355
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x00013407 File Offset: 0x00011607
		public IContentType ContentType { get; }

		// Token: 0x0600042B RID: 1067 RVA: 0x0001340F File Offset: 0x0001160F
		public AnyTextStructureNavigator(ITextBuffer textBuffer, IContentType contentType)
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

		// Token: 0x0600042C RID: 1068 RVA: 0x00013444 File Offset: 0x00011644
		public TextExtent GetExtentOfWord(SnapshotPoint currentPosition)
		{
			ITextSnapshot snapshot = currentPosition.Snapshot;
			if (((snapshot != null) ? snapshot.TextBuffer : null) != this.textBuffer)
			{
				throw new ArgumentException();
			}
			WordParser.WordKind kind;
			return new TextExtent(WordParser.GetWordSpan(currentPosition, out kind), kind != WordParser.WordKind.Whitespace);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00013486 File Offset: 0x00011686
		public SnapshotSpan GetSpanOfEnclosing(SnapshotSpan activeSpan)
		{
			ITextSnapshot snapshot = activeSpan.Snapshot;
			if (((snapshot != null) ? snapshot.TextBuffer : null) != this.textBuffer)
			{
				throw new ArgumentException();
			}
			throw new NotImplementedException();
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x000134AE File Offset: 0x000116AE
		public SnapshotSpan GetSpanOfFirstChild(SnapshotSpan activeSpan)
		{
			ITextSnapshot snapshot = activeSpan.Snapshot;
			if (((snapshot != null) ? snapshot.TextBuffer : null) != this.textBuffer)
			{
				throw new ArgumentException();
			}
			throw new NotImplementedException();
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x000134D6 File Offset: 0x000116D6
		public SnapshotSpan GetSpanOfNextSibling(SnapshotSpan activeSpan)
		{
			ITextSnapshot snapshot = activeSpan.Snapshot;
			if (((snapshot != null) ? snapshot.TextBuffer : null) != this.textBuffer)
			{
				throw new ArgumentException();
			}
			throw new NotImplementedException();
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x000134FE File Offset: 0x000116FE
		public SnapshotSpan GetSpanOfPreviousSibling(SnapshotSpan activeSpan)
		{
			ITextSnapshot snapshot = activeSpan.Snapshot;
			if (((snapshot != null) ? snapshot.TextBuffer : null) != this.textBuffer)
			{
				throw new ArgumentException();
			}
			throw new NotImplementedException();
		}

		// Token: 0x04000176 RID: 374
		private readonly ITextBuffer textBuffer;
	}
}
