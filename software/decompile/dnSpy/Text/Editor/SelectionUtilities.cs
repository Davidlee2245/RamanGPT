using System;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200014D RID: 333
	internal static class SelectionUtilities
	{
		// Token: 0x06000AD1 RID: 2769 RVA: 0x0003242C File Offset: 0x0003062C
		public static SnapshotSpan GetLineAnchorSpan(ITextSelection textSelection)
		{
			if (textSelection == null)
			{
				throw new ArgumentNullException("textSelection");
			}
			if (textSelection.IsEmpty)
			{
				return textSelection.TextView.Caret.ContainingTextViewLine.ExtentIncludingLineBreak;
			}
			SnapshotSpan anchorExtent = textSelection.TextView.GetTextViewLineContainingBufferPosition(textSelection.AnchorPoint.Position).ExtentIncludingLineBreak;
			SnapshotSpan extentIncludingLineBreak = textSelection.TextView.GetTextViewLineContainingBufferPosition(textSelection.ActivePoint.Position).ExtentIncludingLineBreak;
			if (textSelection.AnchorPoint >= textSelection.ActivePoint && new VirtualSnapshotPoint(anchorExtent.Start) == textSelection.AnchorPoint && textSelection.AnchorPoint.Position.Position != 0)
			{
				anchorExtent = textSelection.TextView.GetTextViewLineContainingBufferPosition(textSelection.AnchorPoint.Position - 1).ExtentIncludingLineBreak;
			}
			return anchorExtent;
		}
	}
}
