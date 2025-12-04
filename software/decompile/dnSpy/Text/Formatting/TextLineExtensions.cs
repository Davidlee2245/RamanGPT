using System;
using System.Collections.Generic;
using System.Windows.Media.TextFormatting;

namespace dnSpy.Text.Formatting
{
	// Token: 0x020000B8 RID: 184
	internal static class TextLineExtensions
	{
		// Token: 0x06000697 RID: 1687 RVA: 0x0001DFF4 File Offset: 0x0001C1F4
		public static int GetLength(this TextLine textLine, TextRun endOfLine)
		{
			int length = textLine.Length;
			IList<TextSpan<TextRun>> textRuns = textLine.GetTextRunSpans();
			if (textRuns.Count > 0 && textRuns[textRuns.Count - 1].Value == endOfLine)
			{
				return length - endOfLine.Length;
			}
			return length;
		}
	}
}
