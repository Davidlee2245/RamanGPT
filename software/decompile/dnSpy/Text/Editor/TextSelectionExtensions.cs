using System;
using System.Text;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000160 RID: 352
	internal static class TextSelectionExtensions
	{
		// Token: 0x06000BB8 RID: 3000 RVA: 0x00036650 File Offset: 0x00034850
		public static string GetText(this ITextSelection textSelection)
		{
			if (textSelection.Mode == TextSelectionMode.Stream)
			{
				return textSelection.StreamSelectionSpan.GetText();
			}
			StringBuilder sb = new StringBuilder();
			ITextSnapshot snapshot = textSelection.TextView.TextSnapshot;
			int i = 0;
			foreach (SnapshotSpan s in textSelection.SelectedSpans)
			{
				if (i++ > 0)
				{
					sb.AppendLine();
				}
				sb.Append(snapshot.GetText(s));
			}
			if (i > 1)
			{
				sb.AppendLine();
			}
			return sb.ToString();
		}
	}
}
