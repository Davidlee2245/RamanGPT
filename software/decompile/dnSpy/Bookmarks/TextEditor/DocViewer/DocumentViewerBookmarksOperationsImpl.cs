using System;
using dnSpy.Bookmarks.ToolWindows.Bookmarks;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Bookmarks.Navigator;
using dnSpy.Contracts.ToolWindows.App;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Bookmarks.TextEditor.DocViewer
{
	// Token: 0x02000716 RID: 1814
	internal sealed class DocumentViewerBookmarksOperationsImpl : DocumentViewerBookmarksOperations
	{
		// Token: 0x060036EC RID: 14060 RVA: 0x000D7B68 File Offset: 0x000D5D68
		public DocumentViewerBookmarksOperationsImpl(ITextView textView, IDsToolWindowService toolWindowService, TextViewBookmarkService textViewBookmarkService, Lazy<BookmarksService> bookmarksService, Lazy<BookmarkNavigator> bookmarkNavigator)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.textView = textView;
			if (toolWindowService == null)
			{
				throw new ArgumentNullException("toolWindowService");
			}
			this.toolWindowService = toolWindowService;
			if (textViewBookmarkService == null)
			{
				throw new ArgumentNullException("textViewBookmarkService");
			}
			this.textViewBookmarkService = textViewBookmarkService;
			if (bookmarksService == null)
			{
				throw new ArgumentNullException("bookmarksService");
			}
			this.bookmarksService = bookmarksService;
			if (bookmarkNavigator == null)
			{
				throw new ArgumentNullException("bookmarkNavigator");
			}
			this.bookmarkNavigator = bookmarkNavigator;
		}

		// Token: 0x060036ED RID: 14061 RVA: 0x000D7BEC File Offset: 0x000D5DEC
		public override void ShowBookmarkWindow()
		{
			this.toolWindowService.Show(BookmarksToolWindowContent.THE_GUID, null);
		}

		// Token: 0x060036EE RID: 14062 RVA: 0x000D7C13 File Offset: 0x000D5E13
		public override void ClearAllBookmarksInDocument()
		{
			this.textViewBookmarkService.ClearAllBookmarksInDocument();
		}

		// Token: 0x060036EF RID: 14063 RVA: 0x000D7C20 File Offset: 0x000D5E20
		public override void ClearBookmarks()
		{
			this.bookmarksService.Value.Clear();
		}

		// Token: 0x060036F0 RID: 14064 RVA: 0x000D7C32 File Offset: 0x000D5E32
		public override void EnableAllBookmarks()
		{
			this.textViewBookmarkService.EnableAllBookmarks();
		}

		// Token: 0x060036F1 RID: 14065 RVA: 0x000D7C3F File Offset: 0x000D5E3F
		public override void EnableBookmark()
		{
			this.textViewBookmarkService.ToggleEnableBookmark(this.textView);
		}

		// Token: 0x060036F2 RID: 14066 RVA: 0x000D7C52 File Offset: 0x000D5E52
		public override void ToggleBookmark()
		{
			this.textViewBookmarkService.ToggleCreateBookmark(this.textView);
		}

		// Token: 0x060036F3 RID: 14067 RVA: 0x000D7C65 File Offset: 0x000D5E65
		public override void SelectNextBookmark()
		{
			this.bookmarkNavigator.Value.SelectNextBookmark();
		}

		// Token: 0x060036F4 RID: 14068 RVA: 0x000D7C77 File Offset: 0x000D5E77
		public override void SelectPreviousBookmark()
		{
			this.bookmarkNavigator.Value.SelectPreviousBookmark();
		}

		// Token: 0x060036F5 RID: 14069 RVA: 0x000D7C89 File Offset: 0x000D5E89
		public override void SelectNextBookmarkInDocument()
		{
			this.bookmarkNavigator.Value.SelectNextBookmarkInDocument();
		}

		// Token: 0x060036F6 RID: 14070 RVA: 0x000D7C9B File Offset: 0x000D5E9B
		public override void SelectPreviousBookmarkInDocument()
		{
			this.bookmarkNavigator.Value.SelectPreviousBookmarkInDocument();
		}

		// Token: 0x060036F7 RID: 14071 RVA: 0x000D7CAD File Offset: 0x000D5EAD
		public override void SelectNextBookmarkWithSameLabel()
		{
			this.bookmarkNavigator.Value.SelectNextBookmarkWithSameLabel();
		}

		// Token: 0x060036F8 RID: 14072 RVA: 0x000D7CBF File Offset: 0x000D5EBF
		public override void SelectPreviousBookmarkWithSameLabel()
		{
			this.bookmarkNavigator.Value.SelectPreviousBookmarkWithSameLabel();
		}

		// Token: 0x04001519 RID: 5401
		private readonly ITextView textView;

		// Token: 0x0400151A RID: 5402
		private readonly IDsToolWindowService toolWindowService;

		// Token: 0x0400151B RID: 5403
		private readonly TextViewBookmarkService textViewBookmarkService;

		// Token: 0x0400151C RID: 5404
		private readonly Lazy<BookmarksService> bookmarksService;

		// Token: 0x0400151D RID: 5405
		private readonly Lazy<BookmarkNavigator> bookmarkNavigator;
	}
}
