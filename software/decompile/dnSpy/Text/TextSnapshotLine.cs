using System;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text
{
	// Token: 0x02000047 RID: 71
	internal sealed class TextSnapshotLine : ITextSnapshotLine
	{
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000F7CB File Offset: 0x0000D9CB
		public SnapshotPoint Start
		{
			get
			{
				return new SnapshotPoint(this.Snapshot, this.position);
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000283 RID: 643 RVA: 0x0000F7DE File Offset: 0x0000D9DE
		public SnapshotPoint End
		{
			get
			{
				return new SnapshotPoint(this.Snapshot, this.position + this.Length);
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0000F7F8 File Offset: 0x0000D9F8
		public SnapshotPoint EndIncludingLineBreak
		{
			get
			{
				return new SnapshotPoint(this.Snapshot, this.position + this.LengthIncludingLineBreak);
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000285 RID: 645 RVA: 0x0000F812 File Offset: 0x0000DA12
		public SnapshotSpan Extent
		{
			get
			{
				return new SnapshotSpan(this.Snapshot, this.position, this.Length);
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000286 RID: 646 RVA: 0x0000F82B File Offset: 0x0000DA2B
		public SnapshotSpan ExtentIncludingLineBreak
		{
			get
			{
				return new SnapshotSpan(this.Snapshot, this.position, this.LengthIncludingLineBreak);
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000287 RID: 647 RVA: 0x0000F844 File Offset: 0x0000DA44
		public int Length { get; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000288 RID: 648 RVA: 0x0000F84C File Offset: 0x0000DA4C
		public int LengthIncludingLineBreak
		{
			get
			{
				return this.Length + this.LineBreakLength;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000289 RID: 649 RVA: 0x0000F85B File Offset: 0x0000DA5B
		public int LineBreakLength { get; }

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600028A RID: 650 RVA: 0x0000F863 File Offset: 0x0000DA63
		public int LineNumber { get; }

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600028B RID: 651 RVA: 0x0000F86B File Offset: 0x0000DA6B
		public ITextSnapshot Snapshot { get; }

		// Token: 0x0600028C RID: 652 RVA: 0x0000F873 File Offset: 0x0000DA73
		public TextSnapshotLine(ITextSnapshot snapshot, int lineNumber, int position, int length, int lineBreakLength)
		{
			this.Snapshot = snapshot;
			this.LineNumber = lineNumber;
			this.Length = length;
			this.LineBreakLength = lineBreakLength;
			this.position = position;
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000F8A0 File Offset: 0x0000DAA0
		public string GetLineBreakText()
		{
			return this.Snapshot.GetText(this.position + this.Length, this.LineBreakLength);
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000F8C0 File Offset: 0x0000DAC0
		public string GetText()
		{
			return this.Snapshot.GetText(this.position, this.Length);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000F8D9 File Offset: 0x0000DAD9
		public string GetTextIncludingLineBreak()
		{
			return this.Snapshot.GetText(this.position, this.LengthIncludingLineBreak);
		}

		// Token: 0x040000E3 RID: 227
		private readonly int position;
	}
}
