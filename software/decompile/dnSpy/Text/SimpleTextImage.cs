using System;
using System.IO;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text
{
	// Token: 0x0200003C RID: 60
	internal sealed class SimpleTextImage : ITextImage
	{
		// Token: 0x1700008E RID: 142
		public char this[int position]
		{
			get
			{
				return this.text[position];
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x0000DD92 File Offset: 0x0000BF92
		public ITextImageVersion Version
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x0000DD95 File Offset: 0x0000BF95
		public int Length
		{
			get
			{
				return this.text.Length;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000DDA2 File Offset: 0x0000BFA2
		public int LineCount
		{
			get
			{
				if (this.lineOffsets == null)
				{
					this.lineOffsets = TextImageUtils.CreateLineOffsets(this);
				}
				return this.lineOffsets.Length;
			}
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000DDC0 File Offset: 0x0000BFC0
		public SimpleTextImage(string text)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			this.text = text;
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000DDDE File Offset: 0x0000BFDE
		public void CopyTo(int sourceIndex, char[] destination, int destinationIndex, int count)
		{
			this.text.CopyTo(sourceIndex, destination, destinationIndex, count);
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000DDF0 File Offset: 0x0000BFF0
		public string GetText(Span span)
		{
			return this.text.Substring(span.Start, span.Length);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000DE0B File Offset: 0x0000C00B
		public char[] ToCharArray(int startIndex, int length)
		{
			return this.text.ToCharArray(startIndex, length);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000DE1A File Offset: 0x0000C01A
		public void Write(TextWriter writer, Span span)
		{
			writer.Write(this.GetText(span));
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000DE29 File Offset: 0x0000C029
		public ITextImage GetSubText(Span span)
		{
			return new SimpleTextImage(this.GetText(span));
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000DE38 File Offset: 0x0000C038
		public TextImageLine GetLineFromLineNumber(int lineNumber)
		{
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

		// Token: 0x060001DC RID: 476 RVA: 0x0000DE82 File Offset: 0x0000C082
		public TextImageLine GetLineFromPosition(int position)
		{
			return this.GetLineFromLineNumber(this.GetLineNumberFromPosition(position));
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000DE91 File Offset: 0x0000C091
		public int GetLineNumberFromPosition(int position)
		{
			if (position > this.Length)
			{
				throw new ArgumentOutOfRangeException("position");
			}
			if (this.lineOffsets == null)
			{
				this.lineOffsets = TextImageUtils.CreateLineOffsets(this);
			}
			return TextImageUtils.GetLineNumberFromPosition(this.lineOffsets, position, this.Length);
		}

		// Token: 0x040000AC RID: 172
		private readonly string text;

		// Token: 0x040000AD RID: 173
		private uint[] lineOffsets;
	}
}
