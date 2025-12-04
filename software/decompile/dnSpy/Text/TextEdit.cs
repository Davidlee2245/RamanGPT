using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text
{
	// Token: 0x02000041 RID: 65
	internal sealed class TextEdit : ITextEdit, ITextBufferEdit, IDisposable
	{
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000235 RID: 565 RVA: 0x0000ED49 File Offset: 0x0000CF49
		// (set) Token: 0x06000236 RID: 566 RVA: 0x0000ED51 File Offset: 0x0000CF51
		public bool Canceled { get; private set; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000237 RID: 567 RVA: 0x0000ED5A File Offset: 0x0000CF5A
		ITextSnapshot ITextBufferEdit.Snapshot
		{
			get
			{
				return this.TextSnapshot;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000238 RID: 568 RVA: 0x0000ED62 File Offset: 0x0000CF62
		public TextSnapshot TextSnapshot { get; }

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000239 RID: 569 RVA: 0x0000ED6A File Offset: 0x0000CF6A
		public bool HasEffectiveChanges
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600023A RID: 570 RVA: 0x0000ED71 File Offset: 0x0000CF71
		public bool HasFailedChanges
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000ED78 File Offset: 0x0000CF78
		public TextEdit(TextBuffer textBuffer, EditOptions options, int? reiteratedVersionNumber, object editTag)
		{
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			this.textBuffer = textBuffer;
			this.TextSnapshot = textBuffer.CurrentSnapshot;
			this.changes = new List<ITextChange>();
			this.options = options;
			this.reiteratedVersionNumber = reiteratedVersionNumber;
			this.editTag = editTag;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000EDD0 File Offset: 0x0000CFD0
		public ITextSnapshot Apply()
		{
			if (this.Canceled || this.hasApplied)
			{
				throw new InvalidOperationException();
			}
			this.hasApplied = true;
			this.textBuffer.ApplyChanges(this, this.changes, this.options, this.reiteratedVersionNumber, this.editTag);
			return this.textBuffer.CurrentSnapshot;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000EE29 File Offset: 0x0000D029
		public void Cancel()
		{
			if (this.Canceled)
			{
				return;
			}
			this.Canceled = true;
			this.textBuffer.Cancel(this);
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000EE47 File Offset: 0x0000D047
		public bool Delete(int startPosition, int charsToDelete)
		{
			return this.Delete(new Span(startPosition, charsToDelete));
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000EE56 File Offset: 0x0000D056
		public bool Delete(Span deleteSpan)
		{
			return this.Replace(deleteSpan, string.Empty);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000EE64 File Offset: 0x0000D064
		public bool Insert(int position, char[] characterBuffer, int startIndex, int length)
		{
			return this.Insert(position, new string(characterBuffer, startIndex, length));
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000EE76 File Offset: 0x0000D076
		public bool Insert(int position, string text)
		{
			return this.Replace(new Span(position, 0), text);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000EE86 File Offset: 0x0000D086
		public bool Replace(int startPosition, int charsToReplace, string replaceWith)
		{
			return this.Replace(new Span(startPosition, charsToReplace), replaceWith);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000EE98 File Offset: 0x0000D098
		public bool Replace(Span replaceSpan, string replaceWith)
		{
			if (this.Canceled || this.hasApplied)
			{
				throw new InvalidOperationException();
			}
			if (replaceSpan.End > this.TextSnapshot.Length)
			{
				throw new ArgumentOutOfRangeException("replaceSpan");
			}
			if (replaceSpan.Length == 0 && replaceWith.Length == 0)
			{
				return true;
			}
			this.changes.Add(new TextChange(replaceSpan.Start, this.TextSnapshot.GetText(replaceSpan), replaceWith));
			return true;
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000EF12 File Offset: 0x0000D112
		public void Dispose()
		{
			if (!this.Canceled && !this.hasApplied)
			{
				this.Cancel();
			}
		}

		// Token: 0x040000C9 RID: 201
		private readonly TextBuffer textBuffer;

		// Token: 0x040000CA RID: 202
		private readonly List<ITextChange> changes;

		// Token: 0x040000CB RID: 203
		private readonly EditOptions options;

		// Token: 0x040000CC RID: 204
		private readonly int? reiteratedVersionNumber;

		// Token: 0x040000CD RID: 205
		private readonly object editTag;

		// Token: 0x040000CE RID: 206
		private bool hasApplied;
	}
}
