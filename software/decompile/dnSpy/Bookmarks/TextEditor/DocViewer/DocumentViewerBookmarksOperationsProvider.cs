using System;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Bookmarks.TextEditor.DocViewer
{
	// Token: 0x02000713 RID: 1811
	internal abstract class DocumentViewerBookmarksOperationsProvider
	{
		// Token: 0x060036DB RID: 14043
		public abstract DocumentViewerBookmarksOperations Create(ITextView textView);
	}
}
