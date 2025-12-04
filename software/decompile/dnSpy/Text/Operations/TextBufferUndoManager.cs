using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Text.Operations
{
	// Token: 0x0200007E RID: 126
	internal sealed class TextBufferUndoManager : ITextBufferUndoManager
	{
		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x0001881C File Offset: 0x00016A1C
		public ITextBuffer TextBuffer { get; }

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x00018824 File Offset: 0x00016A24
		public ITextUndoHistory TextBufferUndoHistory
		{
			get
			{
				return this.textBufferUndoHistory = this.textUndoHistoryRegistry.RegisterHistory(this.TextBuffer);
			}
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x0001884C File Offset: 0x00016A4C
		public TextBufferUndoManager(ITextBuffer textBuffer, ITextUndoHistoryRegistry textUndoHistoryRegistry)
		{
			this.changes = new List<ChangeInfo>();
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			this.TextBuffer = textBuffer;
			if (textUndoHistoryRegistry == null)
			{
				throw new ArgumentNullException("textUndoHistoryRegistry");
			}
			this.textUndoHistoryRegistry = textUndoHistoryRegistry;
			this.textBufferUndoHistory = textUndoHistoryRegistry.RegisterHistory(this.TextBuffer);
			this.TextBuffer.Changed += this.TextBuffer_Changed;
			this.TextBuffer.PostChanged += this.TextBuffer_PostChanged;
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x000188D8 File Offset: 0x00016AD8
		private void TextBuffer_Changed(object sender, TextContentChangedEventArgs e)
		{
			if (e.EditTag != TextBufferUndoManager.undoRedoEditTag && e.Changes.Count > 0)
			{
				this.changes.Add(new ChangeInfo(e.Changes, e.BeforeVersion.VersionNumber, e.AfterVersion.VersionNumber));
			}
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0001892C File Offset: 0x00016B2C
		private void TextBuffer_PostChanged(object sender, EventArgs e)
		{
			if (this.changes.Count > 0)
			{
				using (ITextUndoTransaction transaction = this.TextBufferUndoHistory.CreateTransaction("Text Buffer Change"))
				{
					foreach (ChangeInfo info in this.changes)
					{
						transaction.AddUndo(new TextUndoPrimitive(this.TextBuffer, info, TextBufferUndoManager.undoRedoEditTag));
					}
					transaction.Complete();
				}
				this.changes.Clear();
			}
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x000189D8 File Offset: 0x00016BD8
		public void UnregisterUndoHistory()
		{
			this.textUndoHistoryRegistry.RemoveHistory(this.textBufferUndoHistory);
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x000189EB File Offset: 0x00016BEB
		public void Dispose()
		{
			this.UnregisterUndoHistory();
			this.TextBuffer.Changed -= this.TextBuffer_Changed;
			this.TextBuffer.PostChanged -= this.TextBuffer_PostChanged;
		}

		// Token: 0x04000189 RID: 393
		private ITextUndoHistory textBufferUndoHistory;

		// Token: 0x0400018A RID: 394
		private static readonly object undoRedoEditTag = new object();

		// Token: 0x0400018B RID: 395
		private readonly ITextUndoHistoryRegistry textUndoHistoryRegistry;

		// Token: 0x0400018C RID: 396
		private readonly List<ChangeInfo> changes;
	}
}
