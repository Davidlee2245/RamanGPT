using System;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Text.Operations
{
	// Token: 0x02000087 RID: 135
	internal sealed class TextUndoPrimitive : ITextUndoPrimitive
	{
		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x0001A5AD File Offset: 0x000187AD
		public bool CanRedo
		{
			get
			{
				return !this.canUndo;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x0001A5B8 File Offset: 0x000187B8
		public bool CanUndo
		{
			get
			{
				return this.canUndo;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x0001A5C0 File Offset: 0x000187C0
		// (set) Token: 0x060005BF RID: 1471 RVA: 0x0001A5C8 File Offset: 0x000187C8
		public ITextUndoTransaction Parent { get; set; }

		// Token: 0x060005C0 RID: 1472 RVA: 0x0001A5D1 File Offset: 0x000187D1
		public TextUndoPrimitive(ITextBuffer textBuffer, ChangeInfo info, object editTag)
		{
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			this.textBuffer = textBuffer;
			this.info = info;
			this.editTag = editTag;
			this.canUndo = true;
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0001A604 File Offset: 0x00018804
		public bool CanMerge(ITextUndoPrimitive older)
		{
			if (older == null)
			{
				throw new ArgumentNullException("older");
			}
			return false;
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0001A615 File Offset: 0x00018815
		public ITextUndoPrimitive Merge(ITextUndoPrimitive older)
		{
			if (older == null)
			{
				throw new ArgumentNullException("older");
			}
			throw new NotSupportedException();
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0001A62C File Offset: 0x0001882C
		public void Do()
		{
			if (!this.CanRedo)
			{
				throw new InvalidOperationException();
			}
			using (ITextEdit ed = this.textBuffer.CreateEdit(EditOptions.None, new int?(this.info.AfterVersionNumber), this.editTag))
			{
				foreach (ITextChange change in this.info.Collection)
				{
					ed.Replace(change.OldSpan, change.NewText);
				}
				ed.Apply();
			}
			this.canUndo = true;
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0001A6E8 File Offset: 0x000188E8
		public void Undo()
		{
			if (!this.CanUndo)
			{
				throw new InvalidOperationException();
			}
			using (ITextEdit ed = this.textBuffer.CreateEdit(EditOptions.None, new int?(this.info.BeforeVersionNumber), this.editTag))
			{
				foreach (ITextChange change in this.info.Collection)
				{
					ed.Replace(change.NewSpan, change.OldText);
				}
				ed.Apply();
			}
			this.canUndo = false;
		}

		// Token: 0x040001AD RID: 429
		private readonly ITextBuffer textBuffer;

		// Token: 0x040001AE RID: 430
		private readonly ChangeInfo info;

		// Token: 0x040001AF RID: 431
		private readonly object editTag;

		// Token: 0x040001B0 RID: 432
		private bool canUndo;
	}
}
