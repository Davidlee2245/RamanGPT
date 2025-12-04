using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Hex.Formatting
{
	// Token: 0x0200039A RID: 922
	internal sealed class HexLinePartsCollection
	{
		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x06001F6C RID: 8044 RVA: 0x0007B0BF File Offset: 0x000792BF
		public string Text { get; }

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x06001F6D RID: 8045 RVA: 0x0007B0C7 File Offset: 0x000792C7
		public List<HexLinePart> LineParts { get; }

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x06001F6E RID: 8046 RVA: 0x0007B0CF File Offset: 0x000792CF
		public int Length { get; }

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x06001F6F RID: 8047 RVA: 0x0007B0D7 File Offset: 0x000792D7
		public Span Span { get; }

		// Token: 0x06001F70 RID: 8048 RVA: 0x0007B0E0 File Offset: 0x000792E0
		public HexLinePartsCollection(List<HexLinePart> lineParts, Span lineSpan, string text)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			this.Text = text;
			this.Span = lineSpan;
			if (lineParts == null)
			{
				throw new ArgumentNullException("lineParts");
			}
			this.LineParts = lineParts;
			if (lineParts.Count == 0)
			{
				this.Length = 0;
				return;
			}
			HexLinePart last = lineParts[lineParts.Count - 1];
			this.Length = last.Column + last.ColumnLength;
		}

		// Token: 0x06001F71 RID: 8049 RVA: 0x0007B15C File Offset: 0x0007935C
		public HexLinePart? GetLinePartFromColumn(int column)
		{
			int index = 0;
			return this.GetLinePartFromColumn(column, ref index);
		}

		// Token: 0x06001F72 RID: 8050 RVA: 0x0007B174 File Offset: 0x00079374
		public HexLinePart? GetLinePartFromColumn(int column, ref int linePartsIndex)
		{
			if (this.LineParts.Count == 0)
			{
				return null;
			}
			for (int i = 0; i < this.LineParts.Count; i++)
			{
				HexLinePart part = this.LineParts[linePartsIndex];
				if (part.Column <= column && column < part.Column + part.ColumnLength)
				{
					return new HexLinePart?(part);
				}
				linePartsIndex++;
				if (linePartsIndex >= this.LineParts.Count)
				{
					linePartsIndex = 0;
				}
			}
			return null;
		}

		// Token: 0x06001F73 RID: 8051 RVA: 0x0007B200 File Offset: 0x00079400
		public HexLinePart? GetLinePartFromLinePosition(int linePosition)
		{
			if (this.LineParts.Count == 0)
			{
				return null;
			}
			int lineIndex = linePosition - this.Span.Start;
			for (int i = 0; i < this.LineParts.Count; i++)
			{
				HexLinePart part = this.LineParts[i];
				if (part.BelongsTo(lineIndex))
				{
					return new HexLinePart?(part);
				}
			}
			return null;
		}

		// Token: 0x06001F74 RID: 8052 RVA: 0x0007B274 File Offset: 0x00079474
		public int ConvertLinePositionToColumn(int linePosition)
		{
			HexLinePart? linePart = this.GetLinePartFromLinePosition(linePosition);
			if (linePart == null && linePosition == this.Span.End && this.LineParts.Count != 0)
			{
				linePart = new HexLinePart?(this.LineParts[this.LineParts.Count - 1]);
			}
			if (linePart == null)
			{
				return 0;
			}
			if (linePart.Value.AdornmentElement != null)
			{
				return linePart.Value.Column;
			}
			return linePart.Value.Column + (linePosition - this.Span.Start - linePart.Value.Span.Start);
		}

		// Token: 0x06001F75 RID: 8053 RVA: 0x0007B328 File Offset: 0x00079528
		public int ConvertColumnToLinePosition(int column)
		{
			HexLinePart? linePart = this.GetLinePartFromColumn(column);
			if (linePart == null && column == this.Length && this.LineParts.Count != 0)
			{
				linePart = new HexLinePart?(this.LineParts[this.LineParts.Count - 1]);
			}
			return this.Span.Start + ((linePart == null) ? 0 : (linePart.Value.Span.Start + (column - linePart.Value.Column)));
		}

		// Token: 0x06001F76 RID: 8054 RVA: 0x0007B3BC File Offset: 0x000795BC
		public int? ConvertColumnToLinePosition(int column, bool includeHiddenPositions)
		{
			if (includeHiddenPositions)
			{
				return new int?(this.ConvertColumnToLinePosition(column));
			}
			HexLinePart? linePart = this.GetLinePartFromColumn(column);
			if (linePart == null && column == this.Length && this.LineParts.Count != 0)
			{
				linePart = new HexLinePart?(this.LineParts[this.LineParts.Count - 1]);
			}
			if (linePart == null)
			{
				return null;
			}
			if (linePart.Value.AdornmentElement != null)
			{
				return null;
			}
			return new int?(this.Span.Start + linePart.Value.Span.Start + (column - linePart.Value.Column));
		}
	}
}
