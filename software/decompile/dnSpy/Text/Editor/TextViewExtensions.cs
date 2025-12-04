using System;
using System.Linq;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000163 RID: 355
	internal static class TextViewExtensions
	{
		// Token: 0x06000BCF RID: 3023 RVA: 0x00036D98 File Offset: 0x00034F98
		public static ITextViewLine GetFirstFullyVisibleLine(this ITextView textView)
		{
			return textView.TextViewLines.FirstOrDefault((ITextViewLine a) => a.VisibilityState == VisibilityState.FullyVisible) ?? textView.TextViewLines.FirstVisibleLine;
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x00036DD3 File Offset: 0x00034FD3
		public static ITextViewLine GetLastFullyVisibleLine(this ITextView textView)
		{
			return textView.TextViewLines.LastOrDefault((ITextViewLine a) => a.VisibilityState == VisibilityState.FullyVisible) ?? textView.TextViewLines.LastVisibleLine;
		}
	}
}
