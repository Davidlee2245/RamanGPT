using System;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text.Operations
{
	// Token: 0x02000089 RID: 137
	internal readonly struct WordParser
	{
		// Token: 0x060005D8 RID: 1496 RVA: 0x0001A9DA File Offset: 0x00018BDA
		public static SnapshotSpan GetWordSpan(SnapshotPoint currentPosition, out WordParser.WordKind kind)
		{
			kind = WordParser.GetWordKind(currentPosition);
			return WordParser.GetWordSpan(currentPosition, kind);
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x0001A9EC File Offset: 0x00018BEC
		private static SnapshotPoint GetStartSpanBefore(ITextSnapshotLine line, int column, WordParser.WordKind kind)
		{
			int position = line.Start.Position + column;
			ITextSnapshot snapshot = line.Snapshot;
			while (position != line.Start.Position)
			{
				position--;
				if (WordParser.GetWordKind(snapshot[position]) != kind)
				{
					return new SnapshotPoint(snapshot, position + 1);
				}
			}
			return line.Start;
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0001AA48 File Offset: 0x00018C48
		private static SnapshotPoint GetEndSpanAfter(ITextSnapshotLine line, int column, WordParser.WordKind kind)
		{
			int position = line.Start.Position + column;
			ITextSnapshot snapshot = line.Snapshot;
			while (position + 1 < line.End.Position)
			{
				position++;
				if (WordParser.GetWordKind(snapshot[position]) != kind)
				{
					return new SnapshotPoint(snapshot, position);
				}
			}
			return new SnapshotPoint(snapshot, line.End.Position);
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0001AAB0 File Offset: 0x00018CB0
		private static SnapshotSpan GetWordSpan(SnapshotPoint currentPosition, WordParser.WordKind kind)
		{
			ITextSnapshotLine line = currentPosition.GetContainingLine();
			int column = currentPosition.Position - line.Start.Position;
			SnapshotPoint startSpanBefore = WordParser.GetStartSpanBefore(line, column, kind);
			SnapshotPoint end = WordParser.GetEndSpanAfter(line, column, kind);
			return new SnapshotSpan(startSpanBefore, end);
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x0001AAF3 File Offset: 0x00018CF3
		private static WordParser.WordKind GetWordKind(SnapshotPoint currentPosition)
		{
			if (currentPosition.Position >= currentPosition.Snapshot.Length)
			{
				return WordParser.WordKind.Whitespace;
			}
			return WordParser.GetWordKind(currentPosition.GetChar());
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x0001AB18 File Offset: 0x00018D18
		private static WordParser.WordKind GetWordKind(char c)
		{
			if (char.IsLetterOrDigit(c) || c == '_')
			{
				return WordParser.WordKind.Word;
			}
			if (char.IsWhiteSpace(c))
			{
				return WordParser.WordKind.Whitespace;
			}
			return WordParser.WordKind.Other;
		}

		// Token: 0x020007B0 RID: 1968
		public enum WordKind
		{
			// Token: 0x040017C9 RID: 6089
			Word,
			// Token: 0x040017CA RID: 6090
			Whitespace,
			// Token: 0x040017CB RID: 6091
			Other
		}
	}
}
