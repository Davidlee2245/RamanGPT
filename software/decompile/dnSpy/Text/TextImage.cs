using System;
using System.IO;
using dnSpy.Text.AvalonEdit;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text
{
	// Token: 0x02000042 RID: 66
	internal sealed class TextImage : ITextImage
	{
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000245 RID: 581 RVA: 0x0000EF2A File Offset: 0x0000D12A
		internal TextBuffer TextBuffer { get; }

		// Token: 0x170000B1 RID: 177
		public char this[int position]
		{
			get
			{
				return this.textSource.GetCharAt(position);
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000247 RID: 583 RVA: 0x0000EF40 File Offset: 0x0000D140
		public ITextImageVersion Version { get; }

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000248 RID: 584 RVA: 0x0000EF48 File Offset: 0x0000D148
		public int Length
		{
			get
			{
				return this.textSource.TextLength;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000249 RID: 585 RVA: 0x0000EF55 File Offset: 0x0000D155
		public int LineCount
		{
			get
			{
				if (this.TextBuffer.IsSafeToAccessDocumentFromSnapshot(this))
				{
					return this.TextBuffer.Document.LineCount;
				}
				if (this.lineOffsets == null)
				{
					this.lineOffsets = TextImageUtils.CreateLineOffsets(this);
				}
				return this.lineOffsets.Length;
			}
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000EF94 File Offset: 0x0000D194
		public TextImage(TextBuffer textBuffer, ITextSource textSource, ITextImageVersion version)
		{
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			this.TextBuffer = textBuffer;
			if (textSource == null)
			{
				throw new ArgumentNullException("textSource");
			}
			this.textSource = textSource;
			if (version == null)
			{
				throw new ArgumentNullException("version");
			}
			this.Version = version;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000EFE9 File Offset: 0x0000D1E9
		public void CopyTo(int sourceIndex, char[] destination, int destinationIndex, int count)
		{
			this.textSource.CopyTo(sourceIndex, destination, destinationIndex, count);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000EFFB File Offset: 0x0000D1FB
		public string GetText(Span span)
		{
			return this.textSource.GetText(span.Start, span.Length);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000F016 File Offset: 0x0000D216
		public char[] ToCharArray(int startIndex, int length)
		{
			return this.textSource.ToCharArray(startIndex, length);
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000F025 File Offset: 0x0000D225
		public void Write(TextWriter writer, Span span)
		{
			this.textSource.WriteTextTo(writer, span.Start, span.Length);
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000F041 File Offset: 0x0000D241
		public ITextImage GetSubText(Span span)
		{
			return new SimpleTextImage(this.GetText(span));
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000F050 File Offset: 0x0000D250
		public TextImageLine GetLineFromLineNumber(int lineNumber)
		{
			if (this.TextBuffer.IsSafeToAccessDocumentFromSnapshot(this))
			{
				DocumentLine docLine = this.TextBuffer.Document.GetLineByNumber(lineNumber + 1);
				return new TextImageLine(this, lineNumber, new Span(docLine.Offset, docLine.Length), docLine.DelimiterLength);
			}
			if (this.lineOffsets == null)
			{
				this.lineOffsets = TextImageUtils.CreateLineOffsets(this);
			}
			int start;
			int end;
			int lineBreakLength;
			TextImageUtils.GetLineInfo(this.lineOffsets, lineNumber, this.Length, out start, out end, out lineBreakLength);
			return new TextImageLine(this, lineNumber, new Span(start, end - start), lineBreakLength);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000F0DC File Offset: 0x0000D2DC
		public TextImageLine GetLineFromPosition(int position)
		{
			if (this.TextBuffer.IsSafeToAccessDocumentFromSnapshot(this))
			{
				DocumentLine docLine = this.TextBuffer.Document.GetLineByOffset(position);
				return new TextImageLine(this, docLine.LineNumber - 1, new Span(docLine.Offset, docLine.Length), docLine.DelimiterLength);
			}
			return this.GetLineFromLineNumber(this.GetLineNumberFromPosition(position));
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000F13C File Offset: 0x0000D33C
		public int GetLineNumberFromPosition(int position)
		{
			if (position > this.Length)
			{
				throw new ArgumentOutOfRangeException("position");
			}
			if (this.TextBuffer.IsSafeToAccessDocumentFromSnapshot(this))
			{
				return this.TextBuffer.Document.GetLineByOffset(position).LineNumber - 1;
			}
			if (this.lineOffsets == null)
			{
				this.lineOffsets = TextImageUtils.CreateLineOffsets(this);
			}
			return TextImageUtils.GetLineNumberFromPosition(this.lineOffsets, position, this.Length);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000F1AC File Offset: 0x0000D3AC
		internal uint[] GetOrCreateLineOffsets()
		{
			uint[] result;
			if ((result = this.lineOffsets) == null)
			{
				result = (this.lineOffsets = TextImageUtils.CreateLineOffsets(this));
			}
			return result;
		}

		// Token: 0x040000D0 RID: 208
		private readonly ITextSource textSource;

		// Token: 0x040000D1 RID: 209
		private uint[] lineOffsets;
	}
}
