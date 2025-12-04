using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Documents.Tabs.DocViewer;

namespace dnSpy.Bookmarks.TextEditor
{
	// Token: 0x0200070C RID: 1804
	[ExportDocumentViewerListener]
	internal sealed class BookmarkMarkerDocumentViewerListener : IDocumentViewerListener
	{
		// Token: 0x060036A3 RID: 13987 RVA: 0x000D6D83 File Offset: 0x000D4F83
		[ImportingConstructor]
		private BookmarkMarkerDocumentViewerListener(BookmarksService bookmarksService)
		{
		}

		// Token: 0x060036A4 RID: 13988 RVA: 0x000D6D8B File Offset: 0x000D4F8B
		void IDocumentViewerListener.OnEvent(DocumentViewerEventArgs e)
		{
		}
	}
}
