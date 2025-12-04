using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Hex
{
	// Token: 0x0200030F RID: 783
	internal sealed class HexBufferLineImpl : HexBufferLine
	{
		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x06001B7A RID: 7034 RVA: 0x0006CF6F File Offset: 0x0006B16F
		public override HexBufferLineFormatter LineProvider { get; }

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06001B7B RID: 7035 RVA: 0x0006CF77 File Offset: 0x0006B177
		public override HexPosition LineNumber { get; }

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06001B7C RID: 7036 RVA: 0x0006CF7F File Offset: 0x0006B17F
		public override ReadOnlyCollection<HexColumnType> ColumnOrder { get; }

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06001B7D RID: 7037 RVA: 0x0006CF87 File Offset: 0x0006B187
		public override HexBufferSpan BufferSpan { get; }

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06001B7E RID: 7038 RVA: 0x0006CF8F File Offset: 0x0006B18F
		public override HexBytes HexBytes { get; }

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06001B7F RID: 7039 RVA: 0x0006CF97 File Offset: 0x0006B197
		public override string Text { get; }

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06001B80 RID: 7040 RVA: 0x0006CF9F File Offset: 0x0006B19F
		public override bool IsOffsetColumnPresent { get; }

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06001B81 RID: 7041 RVA: 0x0006CFA7 File Offset: 0x0006B1A7
		public override bool IsValuesColumnPresent { get; }

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06001B82 RID: 7042 RVA: 0x0006CFAF File Offset: 0x0006B1AF
		public override bool IsAsciiColumnPresent { get; }

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06001B83 RID: 7043 RVA: 0x0006CFB7 File Offset: 0x0006B1B7
		public override HexPosition LogicalOffset { get; }

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06001B84 RID: 7044 RVA: 0x0006CFBF File Offset: 0x0006B1BF
		public override HexCellCollection ValueCells { get; }

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06001B85 RID: 7045 RVA: 0x0006CFC7 File Offset: 0x0006B1C7
		public override HexCellCollection AsciiCells { get; }

		// Token: 0x06001B86 RID: 7046 RVA: 0x0006CFD0 File Offset: 0x0006B1D0
		public HexBufferLineImpl(HexBufferLineFormatter hexBufferLineFormatter, HexPosition lineNumber, ReadOnlyCollection<HexColumnType> columnOrder, HexBufferSpan bufferSpan, HexBytes hexBytes, string text, bool isOffsetColumnPresent, bool isValuesColumnPresent, bool isAsciiColumnPresent, HexPosition logicalOffset, HexCellCollection valueCells, HexCellCollection asciiCells, Span offsetSpan, Span fullValuesSpan, Span visibleValuesSpan, Span fullAsciiSpan, Span visibleAsciiSpan)
		{
			if (bufferSpan.IsDefault)
			{
				throw new ArgumentException();
			}
			if (hexBytes.IsDefault)
			{
				throw new ArgumentException();
			}
			if (valueCells.IsDefault)
			{
				throw new ArgumentNullException("valueCells");
			}
			if (asciiCells.IsDefault)
			{
				throw new ArgumentNullException("asciiCells");
			}
			if (hexBufferLineFormatter == null)
			{
				throw new ArgumentNullException("hexBufferLineFormatter");
			}
			this.LineProvider = hexBufferLineFormatter;
			this.LineNumber = lineNumber;
			if (columnOrder == null)
			{
				throw new ArgumentNullException("columnOrder");
			}
			this.ColumnOrder = columnOrder;
			this.BufferSpan = bufferSpan;
			this.HexBytes = hexBytes;
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			this.Text = text;
			this.IsOffsetColumnPresent = isOffsetColumnPresent;
			this.IsValuesColumnPresent = isValuesColumnPresent;
			this.IsAsciiColumnPresent = isAsciiColumnPresent;
			this.LogicalOffset = logicalOffset;
			this.ValueCells = valueCells;
			this.AsciiCells = asciiCells;
			this.offsetSpan = offsetSpan;
			this.fullValuesSpan = fullValuesSpan;
			this.visibleValuesSpan = visibleValuesSpan;
			this.fullAsciiSpan = fullAsciiSpan;
			this.visibleAsciiSpan = visibleAsciiSpan;
		}

		// Token: 0x06001B87 RID: 7047 RVA: 0x0006D0DB File Offset: 0x0006B2DB
		public override Span GetOffsetSpan()
		{
			return this.offsetSpan;
		}

		// Token: 0x06001B88 RID: 7048 RVA: 0x0006D0E3 File Offset: 0x0006B2E3
		public override Span GetValuesSpan(bool onlyVisibleCells)
		{
			if (!onlyVisibleCells)
			{
				return this.fullValuesSpan;
			}
			return this.visibleValuesSpan;
		}

		// Token: 0x06001B89 RID: 7049 RVA: 0x0006D0F5 File Offset: 0x0006B2F5
		public override Span GetAsciiSpan(bool onlyVisibleCells)
		{
			if (!onlyVisibleCells)
			{
				return this.fullAsciiSpan;
			}
			return this.visibleAsciiSpan;
		}

		// Token: 0x04000A48 RID: 2632
		private readonly Span offsetSpan;

		// Token: 0x04000A49 RID: 2633
		private readonly Span fullValuesSpan;

		// Token: 0x04000A4A RID: 2634
		private readonly Span visibleValuesSpan;

		// Token: 0x04000A4B RID: 2635
		private readonly Span fullAsciiSpan;

		// Token: 0x04000A4C RID: 2636
		private readonly Span visibleAsciiSpan;
	}
}
