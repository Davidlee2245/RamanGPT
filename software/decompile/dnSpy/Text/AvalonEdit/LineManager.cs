using System;
using System.Collections.Generic;

namespace dnSpy.Text.AvalonEdit
{
	// Token: 0x020001CE RID: 462
	internal sealed class LineManager
	{
		// Token: 0x06000F5F RID: 3935 RVA: 0x00045464 File Offset: 0x00043664
		public LineManager(DocumentLineTree documentLineTree, TextDocument document)
		{
			this.document = document;
			this.documentLineTree = documentLineTree;
			this.Rebuild();
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x00045480 File Offset: 0x00043680
		public void Rebuild()
		{
			DocumentLine ls = this.documentLineTree.GetByNumber(1);
			for (DocumentLine line = ls.NextLine; line != null; line = line.NextLine)
			{
				line.isDeleted = true;
				line.parent = (line.left = (line.right = null));
			}
			ls.ResetLine();
			SimpleSegment ds = NewLineFinder.NextNewLine(this.document, 0);
			List<DocumentLine> lines = new List<DocumentLine>();
			int lastDelimiterEnd = 0;
			while (ds != SimpleSegment.Invalid)
			{
				ls.TotalLength = ds.Offset + ds.Length - lastDelimiterEnd;
				ls.DelimiterLength = ds.Length;
				lastDelimiterEnd = ds.Offset + ds.Length;
				lines.Add(ls);
				ls = new DocumentLine(this.document);
				ds = NewLineFinder.NextNewLine(this.document, lastDelimiterEnd);
			}
			ls.TotalLength = this.document.TextLength - lastDelimiterEnd;
			lines.Add(ls);
			this.documentLineTree.RebuildTree(lines);
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x00045578 File Offset: 0x00043778
		public void Remove(int offset, int length)
		{
			if (length == 0)
			{
				return;
			}
			DocumentLine startLine = this.documentLineTree.GetByOffset(offset);
			int startLineOffset = startLine.Offset;
			if (offset > startLineOffset + startLine.Length)
			{
				this.SetLineLength(startLine, startLine.TotalLength - 1);
				this.Remove(offset, length - 1);
				return;
			}
			if (offset + length < startLineOffset + startLine.TotalLength)
			{
				this.SetLineLength(startLine, startLine.TotalLength - length);
				return;
			}
			int charactersRemovedInStartLine = startLineOffset + startLine.TotalLength - offset;
			DocumentLine endLine = this.documentLineTree.GetByOffset(offset + length);
			if (endLine == startLine)
			{
				this.SetLineLength(startLine, startLine.TotalLength - length);
				return;
			}
			int charactersLeftInEndLine = endLine.Offset + endLine.TotalLength - (offset + length);
			DocumentLine tmp = startLine.NextLine;
			DocumentLine lineToRemove;
			do
			{
				lineToRemove = tmp;
				tmp = tmp.NextLine;
				this.RemoveLine(lineToRemove);
			}
			while (lineToRemove != endLine);
			this.SetLineLength(startLine, startLine.TotalLength - charactersRemovedInStartLine + charactersLeftInEndLine);
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x00045658 File Offset: 0x00043858
		private void RemoveLine(DocumentLine lineToRemove)
		{
			this.documentLineTree.RemoveLine(lineToRemove);
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00045668 File Offset: 0x00043868
		public void Insert(int offset, ITextSource text)
		{
			DocumentLine line = this.documentLineTree.GetByOffset(offset);
			int lineOffset = line.Offset;
			if (offset > lineOffset + line.Length)
			{
				this.SetLineLength(line, line.TotalLength - 1);
				line = this.InsertLineAfter(line, 1);
				line = this.SetLineLength(line, 1);
			}
			SimpleSegment ds = NewLineFinder.NextNewLine(text, 0);
			if (ds == SimpleSegment.Invalid)
			{
				this.SetLineLength(line, line.TotalLength + text.TextLength);
				return;
			}
			int lastDelimiterEnd = 0;
			while (ds != SimpleSegment.Invalid)
			{
				int lineBreakOffset = offset + ds.Offset + ds.Length;
				lineOffset = line.Offset;
				int lengthAfterInsertionPos = lineOffset + line.TotalLength - (offset + lastDelimiterEnd);
				line = this.SetLineLength(line, lineBreakOffset - lineOffset);
				DocumentLine newLine = this.InsertLineAfter(line, lengthAfterInsertionPos);
				newLine = this.SetLineLength(newLine, lengthAfterInsertionPos);
				line = newLine;
				lastDelimiterEnd = ds.Offset + ds.Length;
				ds = NewLineFinder.NextNewLine(text, lastDelimiterEnd);
			}
			if (lastDelimiterEnd != text.TextLength)
			{
				this.SetLineLength(line, line.TotalLength + text.TextLength - lastDelimiterEnd);
			}
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x00045774 File Offset: 0x00043974
		private DocumentLine InsertLineAfter(DocumentLine line, int length)
		{
			return this.documentLineTree.InsertLineAfter(line, length);
		}

		// Token: 0x06000F65 RID: 3941 RVA: 0x00045784 File Offset: 0x00043984
		private DocumentLine SetLineLength(DocumentLine line, int newTotalLength)
		{
			if (newTotalLength - line.TotalLength != 0)
			{
				line.TotalLength = newTotalLength;
				DocumentLineTree.UpdateAfterChildrenChange(line);
			}
			if (newTotalLength == 0)
			{
				line.DelimiterLength = 0;
			}
			else
			{
				int lineOffset = line.Offset;
				char lastChar = this.document.GetCharAt(lineOffset + newTotalLength - 1);
				if (lastChar == '\r' || lastChar == '\u0085' || lastChar == '\u2028' || lastChar == '\u2029')
				{
					line.DelimiterLength = 1;
				}
				else if (lastChar == '\n')
				{
					if (newTotalLength >= 2 && this.document.GetCharAt(lineOffset + newTotalLength - 2) == '\r')
					{
						line.DelimiterLength = 2;
					}
					else
					{
						if (newTotalLength == 1 && lineOffset > 0 && this.document.GetCharAt(lineOffset - 1) == '\r')
						{
							DocumentLine previousLine = line.PreviousLine;
							this.RemoveLine(line);
							return this.SetLineLength(previousLine, previousLine.TotalLength + 1);
						}
						line.DelimiterLength = 1;
					}
				}
				else
				{
					line.DelimiterLength = 0;
				}
			}
			return line;
		}

		// Token: 0x040006A2 RID: 1698
		private readonly TextDocument document;

		// Token: 0x040006A3 RID: 1699
		private readonly DocumentLineTree documentLineTree;
	}
}
