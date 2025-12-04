using System;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text
{
	// Token: 0x0200003F RID: 63
	internal sealed class TextChange : ITextChange3, ITextChange2, ITextChange
	{
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600021A RID: 538 RVA: 0x0000E9D6 File Offset: 0x0000CBD6
		public int LineCountDelta
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600021B RID: 539 RVA: 0x0000E9DD File Offset: 0x0000CBDD
		public bool IsOpaque
		{
			get
			{
				return this.oldText.Length > 0 && this.newText.Length > 0;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600021C RID: 540 RVA: 0x0000E9FD File Offset: 0x0000CBFD
		public int Delta
		{
			get
			{
				return this.newText.Length - this.oldText.Length;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600021D RID: 541 RVA: 0x0000EA16 File Offset: 0x0000CC16
		public int NewEnd
		{
			get
			{
				return this.newOffset + this.newText.Length;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600021E RID: 542 RVA: 0x0000EA2A File Offset: 0x0000CC2A
		public int NewLength
		{
			get
			{
				return this.newText.Length;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600021F RID: 543 RVA: 0x0000EA37 File Offset: 0x0000CC37
		public int NewPosition
		{
			get
			{
				return this.newOffset;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000220 RID: 544 RVA: 0x0000EA3F File Offset: 0x0000CC3F
		public Span NewSpan
		{
			get
			{
				return new Span(this.newOffset, this.newText.Length);
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000221 RID: 545 RVA: 0x0000EA57 File Offset: 0x0000CC57
		public string NewText
		{
			get
			{
				return this.newText;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000222 RID: 546 RVA: 0x0000EA5F File Offset: 0x0000CC5F
		public int OldEnd
		{
			get
			{
				return this.oldOffset + this.oldText.Length;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000223 RID: 547 RVA: 0x0000EA73 File Offset: 0x0000CC73
		public int OldLength
		{
			get
			{
				return this.oldText.Length;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000224 RID: 548 RVA: 0x0000EA80 File Offset: 0x0000CC80
		public int OldPosition
		{
			get
			{
				return this.oldOffset;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000225 RID: 549 RVA: 0x0000EA88 File Offset: 0x0000CC88
		public Span OldSpan
		{
			get
			{
				return new Span(this.oldOffset, this.oldText.Length);
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000226 RID: 550 RVA: 0x0000EAA0 File Offset: 0x0000CCA0
		public string OldText
		{
			get
			{
				return this.oldText;
			}
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000EAA8 File Offset: 0x0000CCA8
		public TextChange(int offset, string oldText, string newText)
		{
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			this.oldOffset = offset;
			this.newOffset = offset;
			if (oldText == null)
			{
				throw new ArgumentNullException("oldText");
			}
			this.oldText = oldText;
			if (newText == null)
			{
				throw new ArgumentNullException("newText");
			}
			this.newText = newText;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000EB04 File Offset: 0x0000CD04
		public TextChange(int oldOffset, string oldText, int newOffset, string newText)
		{
			if (oldOffset < 0)
			{
				throw new ArgumentOutOfRangeException("oldOffset");
			}
			if (newOffset < 0)
			{
				throw new ArgumentOutOfRangeException("newOffset");
			}
			this.oldOffset = oldOffset;
			this.newOffset = newOffset;
			if (oldText == null)
			{
				throw new ArgumentNullException("oldText");
			}
			this.oldText = oldText;
			if (newText == null)
			{
				throw new ArgumentNullException("newText");
			}
			this.newText = newText;
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000EB70 File Offset: 0x0000CD70
		public string GetNewText(Span span)
		{
			if ((ulong)span.End > (ulong)((long)this.newText.Length))
			{
				throw new ArgumentOutOfRangeException("span");
			}
			return this.newText.Substring(span.Start, span.Length);
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000EBAC File Offset: 0x0000CDAC
		public char GetNewTextAt(int position)
		{
			if ((ulong)position >= (ulong)((long)this.newText.Length))
			{
				throw new ArgumentOutOfRangeException("position");
			}
			return this.newText[position];
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000EBD5 File Offset: 0x0000CDD5
		public string GetOldText(Span span)
		{
			if ((ulong)span.End > (ulong)((long)this.oldText.Length))
			{
				throw new ArgumentOutOfRangeException("span");
			}
			return this.oldText.Substring(span.Start, span.Length);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000EC11 File Offset: 0x0000CE11
		public char GetOldTextAt(int position)
		{
			if ((ulong)position >= (ulong)((long)this.oldText.Length))
			{
				throw new ArgumentOutOfRangeException("position");
			}
			return this.oldText[position];
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000EC3A File Offset: 0x0000CE3A
		public override string ToString()
		{
			return string.Format("old={0}:'{1}' new={2}:'{3}'", new object[]
			{
				this.OldSpan,
				this.OldText,
				this.NewSpan,
				this.NewText
			});
		}

		// Token: 0x040000C1 RID: 193
		private readonly int oldOffset;

		// Token: 0x040000C2 RID: 194
		private readonly int newOffset;

		// Token: 0x040000C3 RID: 195
		private readonly string oldText;

		// Token: 0x040000C4 RID: 196
		private readonly string newText;
	}
}
