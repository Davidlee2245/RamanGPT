using System;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Contracts.Text.Editor.Operations;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Text.Editor.Operations
{
	// Token: 0x02000196 RID: 406
	internal sealed class TextViewUndoManager : ITextViewUndoManager
	{
		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000DFC RID: 3580 RVA: 0x0003F8EC File Offset: 0x0003DAEC
		public IDsWpfTextView TextView { get; }

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000DFD RID: 3581 RVA: 0x0003F8F4 File Offset: 0x0003DAF4
		public ITextUndoHistory TextViewUndoHistory
		{
			get
			{
				return this.textBufferUndoManager.TextBufferUndoHistory;
			}
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x0003F904 File Offset: 0x0003DB04
		public TextViewUndoManager(IDsWpfTextView textView, ITextViewUndoManagerProvider textViewUndoManagerProvider, ITextBufferUndoManagerProvider textBufferUndoManagerProvider)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.TextView = textView;
			if (textViewUndoManagerProvider == null)
			{
				throw new ArgumentNullException("textViewUndoManagerProvider");
			}
			this.textViewUndoManagerProvider = textViewUndoManagerProvider;
			if (textBufferUndoManagerProvider == null)
			{
				throw new ArgumentNullException("textBufferUndoManagerProvider");
			}
			this.textBufferUndoManagerProvider = textBufferUndoManagerProvider;
			this.textBufferUndoManager = textBufferUndoManagerProvider.GetTextBufferUndoManager(this.TextView.TextBuffer);
			this.undoRedoCommandTargetFilter = new UndoRedoCommandTargetFilter(this);
			this.TextView.CommandTarget.AddFilter(this.undoRedoCommandTargetFilter, 49999.0);
			this.TextView.Closed += this.TextView_Closed;
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x0003F9B2 File Offset: 0x0003DBB2
		private void TextView_Closed(object sender, EventArgs e)
		{
			this.textViewUndoManagerProvider.RemoveTextViewUndoManager(this.TextView);
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x0003F9C5 File Offset: 0x0003DBC5
		public void ClearUndoHistory()
		{
			this.textBufferUndoManager.UnregisterUndoHistory();
			ITextUndoHistory textBufferUndoHistory = this.textBufferUndoManager.TextBufferUndoHistory;
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x0003F9E0 File Offset: 0x0003DBE0
		public void Dispose()
		{
			this.TextView.Closed -= this.TextView_Closed;
			this.textBufferUndoManagerProvider.RemoveTextBufferUndoManager(this.TextView.TextBuffer);
			this.TextView.CommandTarget.RemoveFilter(this.undoRedoCommandTargetFilter);
		}

		// Token: 0x040004D6 RID: 1238
		private readonly ITextViewUndoManagerProvider textViewUndoManagerProvider;

		// Token: 0x040004D7 RID: 1239
		private readonly ITextBufferUndoManagerProvider textBufferUndoManagerProvider;

		// Token: 0x040004D8 RID: 1240
		private readonly ITextBufferUndoManager textBufferUndoManager;

		// Token: 0x040004D9 RID: 1241
		private readonly UndoRedoCommandTargetFilter undoRedoCommandTargetFilter;
	}
}
