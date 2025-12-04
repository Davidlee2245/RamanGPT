using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Text.Operations
{
	// Token: 0x0200007F RID: 127
	[Export(typeof(ITextBufferUndoManagerProvider))]
	internal sealed class TextBufferUndoManagerProvider : ITextBufferUndoManagerProvider
	{
		// Token: 0x06000561 RID: 1377 RVA: 0x00018A2D File Offset: 0x00016C2D
		[ImportingConstructor]
		private TextBufferUndoManagerProvider(ITextUndoHistoryRegistry textUndoHistoryRegistry)
		{
			this.textUndoHistoryRegistry = textUndoHistoryRegistry;
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x00018A3C File Offset: 0x00016C3C
		public ITextBufferUndoManager GetTextBufferUndoManager(ITextBuffer textBuffer)
		{
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			return textBuffer.Properties.GetOrCreateSingletonProperty<TextBufferUndoManager>(TextBufferUndoManagerProvider.textBufferUndoManagerKey, () => new TextBufferUndoManager(textBuffer, this.textUndoHistoryRegistry));
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x00018A94 File Offset: 0x00016C94
		public void RemoveTextBufferUndoManager(ITextBuffer textBuffer)
		{
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			TextBufferUndoManager manager;
			if (!textBuffer.Properties.TryGetProperty<TextBufferUndoManager>(TextBufferUndoManagerProvider.textBufferUndoManagerKey, out manager))
			{
				return;
			}
			textBuffer.Properties.RemoveProperty(TextBufferUndoManagerProvider.textBufferUndoManagerKey);
			manager.Dispose();
		}

		// Token: 0x0400018D RID: 397
		private static readonly object textBufferUndoManagerKey = typeof(ITextBufferUndoManager);

		// Token: 0x0400018E RID: 398
		private readonly ITextUndoHistoryRegistry textUndoHistoryRegistry;
	}
}
