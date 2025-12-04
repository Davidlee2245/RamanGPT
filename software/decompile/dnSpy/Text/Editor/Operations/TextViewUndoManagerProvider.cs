using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Contracts.Text.Editor.Operations;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Text.Editor.Operations
{
	// Token: 0x02000197 RID: 407
	[Export(typeof(ITextViewUndoManagerProvider))]
	internal sealed class TextViewUndoManagerProvider : ITextViewUndoManagerProvider
	{
		// Token: 0x06000E02 RID: 3586 RVA: 0x0003FA30 File Offset: 0x0003DC30
		[ImportingConstructor]
		private TextViewUndoManagerProvider(ITextBufferUndoManagerProvider textBufferUndoManagerProvider)
		{
			this.textBufferUndoManagerProvider = textBufferUndoManagerProvider;
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x0003FA40 File Offset: 0x0003DC40
		public ITextViewUndoManager GetTextViewUndoManager(IDsWpfTextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			return textView.Properties.GetOrCreateSingletonProperty<TextViewUndoManager>(TextViewUndoManagerProvider.textViewUndoManagerKey, () => new TextViewUndoManager(textView, this, this.textBufferUndoManagerProvider));
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x0003FA95 File Offset: 0x0003DC95
		public bool TryGetTextViewUndoManager(IDsWpfTextView textView, [NotNullWhen(true)] out ITextViewUndoManager manager)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			return textView.Properties.TryGetProperty<ITextViewUndoManager>(TextViewUndoManagerProvider.textViewUndoManagerKey, out manager);
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x0003FAB8 File Offset: 0x0003DCB8
		public void RemoveTextViewUndoManager(IDsWpfTextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			TextViewUndoManager manager;
			if (!textView.Properties.TryGetProperty<TextViewUndoManager>(TextViewUndoManagerProvider.textViewUndoManagerKey, out manager))
			{
				return;
			}
			textView.Properties.RemoveProperty(TextViewUndoManagerProvider.textViewUndoManagerKey);
			manager.Dispose();
		}

		// Token: 0x040004DA RID: 1242
		private static readonly object textViewUndoManagerKey = new object();

		// Token: 0x040004DB RID: 1243
		private readonly ITextBufferUndoManagerProvider textBufferUndoManagerProvider;
	}
}
