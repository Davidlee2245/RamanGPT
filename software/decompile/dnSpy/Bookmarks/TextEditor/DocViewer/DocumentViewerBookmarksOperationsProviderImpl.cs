using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Bookmarks.Navigator;
using dnSpy.Contracts.ToolWindows.App;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Bookmarks.TextEditor.DocViewer
{
	// Token: 0x02000714 RID: 1812
	[Export(typeof(DocumentViewerBookmarksOperationsProvider))]
	internal sealed class DocumentViewerBookmarksOperationsProviderImpl : DocumentViewerBookmarksOperationsProvider
	{
		// Token: 0x060036DD RID: 14045 RVA: 0x000D7AEB File Offset: 0x000D5CEB
		[ImportingConstructor]
		private DocumentViewerBookmarksOperationsProviderImpl(IDsToolWindowService toolWindowService, TextViewBookmarkService textViewBookmarkService, Lazy<BookmarksService> bookmarksService, Lazy<BookmarkNavigator> bookmarkNavigator)
		{
			this.toolWindowService = toolWindowService;
			this.textViewBookmarkService = textViewBookmarkService;
			this.bookmarksService = bookmarksService;
			this.bookmarkNavigator = bookmarkNavigator;
		}

		// Token: 0x060036DE RID: 14046 RVA: 0x000D7B10 File Offset: 0x000D5D10
		public override DocumentViewerBookmarksOperations Create(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			return textView.Properties.GetOrCreateSingletonProperty<DocumentViewerBookmarksOperationsImpl>(() => new DocumentViewerBookmarksOperationsImpl(textView, this.toolWindowService, this.textViewBookmarkService, this.bookmarksService, this.bookmarkNavigator));
		}

		// Token: 0x04001515 RID: 5397
		private readonly IDsToolWindowService toolWindowService;

		// Token: 0x04001516 RID: 5398
		private readonly TextViewBookmarkService textViewBookmarkService;

		// Token: 0x04001517 RID: 5399
		private readonly Lazy<BookmarksService> bookmarksService;

		// Token: 0x04001518 RID: 5400
		private readonly Lazy<BookmarkNavigator> bookmarkNavigator;
	}
}
