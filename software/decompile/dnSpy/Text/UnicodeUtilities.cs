using System;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text
{
	// Token: 0x0200004B RID: 75
	internal static class UnicodeUtilities
	{
		// Token: 0x060002B3 RID: 691 RVA: 0x0000FDC4 File Offset: 0x0000DFC4
		public static bool IsWord(ITextSnapshotLine line, int lineIndex, int length)
		{
			return lineIndex >= 0 && length <= line.Length && ((lineIndex == 0 && length == line.Length) || (length > 0 && (lineIndex == 0 || UnicodeUtilities.IsWordBreak(line, lineIndex)) && (length == line.Length || UnicodeUtilities.IsWordBreak(line, lineIndex + length))));
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000FE1C File Offset: 0x0000E01C
		private static bool IsWordBreak(ITextSnapshotLine line, int lineIndex)
		{
			if (lineIndex <= 0 || lineIndex >= line.Length)
			{
				return true;
			}
			ITextSnapshot snapshot = line.Snapshot;
			int position = line.Start.Position + lineIndex;
			char cr = snapshot[position];
			if (UnicodeUtilities.IsNoBreak(cr))
			{
				return false;
			}
			char cl = snapshot[position - 1];
			if (UnicodeUtilities.IsNoBreak(cl))
			{
				return false;
			}
			bool wr = UnicodeUtilities.IsWordChar(cr);
			bool wl = UnicodeUtilities.IsWordChar(cl);
			return wr != wl || (!wr && !wl);
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000FE98 File Offset: 0x0000E098
		private static bool IsWordChar(char c)
		{
			return char.IsLetterOrDigit(c) || c == '_' || c == '$';
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000FEAE File Offset: 0x0000E0AE
		private static bool IsNoBreak(char c)
		{
			return c == '\u00a0' || c == '‑' || c == '\u202f' || c == 'ー' || c == '﻿';
		}
	}
}
