using System;
using System.ComponentModel.Composition;
using dnSpy.Bookmarks.TextEditor;
using dnSpy.Contracts.Bookmarks.Navigator;

namespace dnSpy.Bookmarks.Commands
{
	// Token: 0x02000746 RID: 1862
	[Export(typeof(MainMenuOperations))]
	internal sealed class MainMenuOperationsImpl : MainMenuOperations
	{
		// Token: 0x06003809 RID: 14345 RVA: 0x000DAEF8 File Offset: 0x000D90F8
		[ImportingConstructor]
		private MainMenuOperationsImpl(Lazy<TextViewBookmarkService> textViewBookmarkService, Lazy<BookmarkNavigator> bookmarkNavigator)
		{
			this.textViewBookmarkService = textViewBookmarkService;
			this.bookmarkNavigator = bookmarkNavigator;
		}

		// Token: 0x17000F2A RID: 3882
		// (get) Token: 0x0600380A RID: 14346 RVA: 0x000DAF0E File Offset: 0x000D910E
		public override bool CanToggleBookmark
		{
			get
			{
				return this.textViewBookmarkService.Value.CanToggleCreateBookmark;
			}
		}

		// Token: 0x0600380B RID: 14347 RVA: 0x000DAF20 File Offset: 0x000D9120
		public override void ToggleBookmark()
		{
			this.textViewBookmarkService.Value.ToggleCreateBookmark();
		}

		// Token: 0x0600380C RID: 14348 RVA: 0x000DAF32 File Offset: 0x000D9132
		public override EnableAllBookmarksKind GetEnableAllBookmarksKind()
		{
			return this.textViewBookmarkService.Value.GetEnableAllBookmarksKind();
		}

		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x0600380D RID: 14349 RVA: 0x000DAF44 File Offset: 0x000D9144
		public override bool CanEnableAllBookmarks
		{
			get
			{
				return this.textViewBookmarkService.Value.CanEnableAllBookmarks;
			}
		}

		// Token: 0x0600380E RID: 14350 RVA: 0x000DAF56 File Offset: 0x000D9156
		public override void EnableAllBookmarks()
		{
			this.textViewBookmarkService.Value.EnableAllBookmarks();
		}

		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x0600380F RID: 14351 RVA: 0x000DAF68 File Offset: 0x000D9168
		public override bool CanEnableBookmark
		{
			get
			{
				return this.textViewBookmarkService.Value.CanToggleEnableBookmark;
			}
		}

		// Token: 0x06003810 RID: 14352 RVA: 0x000DAF7A File Offset: 0x000D917A
		public override void EnableBookmark()
		{
			this.textViewBookmarkService.Value.ToggleEnableBookmark();
		}

		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x06003811 RID: 14353 RVA: 0x000DAF8C File Offset: 0x000D918C
		public override bool CanClearBookmarks
		{
			get
			{
				return this.textViewBookmarkService.Value.CanClearBookmarks;
			}
		}

		// Token: 0x06003812 RID: 14354 RVA: 0x000DAF9E File Offset: 0x000D919E
		public override void ClearBookmarks()
		{
			this.textViewBookmarkService.Value.ClearBookmarks();
		}

		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x06003813 RID: 14355 RVA: 0x000DAFB0 File Offset: 0x000D91B0
		public override bool CanClearAllBookmarksInDocument
		{
			get
			{
				return this.textViewBookmarkService.Value.CanClearAllBookmarksInDocument;
			}
		}

		// Token: 0x06003814 RID: 14356 RVA: 0x000DAFC2 File Offset: 0x000D91C2
		public override void ClearAllBookmarksInDocument()
		{
			this.textViewBookmarkService.Value.ClearAllBookmarksInDocument();
		}

		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x06003815 RID: 14357 RVA: 0x000DAFD4 File Offset: 0x000D91D4
		public override bool CanSelectPreviousBookmark
		{
			get
			{
				return this.bookmarkNavigator.Value.CanSelectPreviousBookmark;
			}
		}

		// Token: 0x06003816 RID: 14358 RVA: 0x000DAFE6 File Offset: 0x000D91E6
		public override void SelectPreviousBookmark()
		{
			this.bookmarkNavigator.Value.SelectPreviousBookmark();
		}

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x06003817 RID: 14359 RVA: 0x000DAFF8 File Offset: 0x000D91F8
		public override bool CanSelectNextBookmark
		{
			get
			{
				return this.bookmarkNavigator.Value.CanSelectNextBookmark;
			}
		}

		// Token: 0x06003818 RID: 14360 RVA: 0x000DB00A File Offset: 0x000D920A
		public override void SelectNextBookmark()
		{
			this.bookmarkNavigator.Value.SelectNextBookmark();
		}

		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x06003819 RID: 14361 RVA: 0x000DB01C File Offset: 0x000D921C
		public override bool CanSelectPreviousBookmarkWithSameLabel
		{
			get
			{
				return this.bookmarkNavigator.Value.CanSelectPreviousBookmarkWithSameLabel;
			}
		}

		// Token: 0x0600381A RID: 14362 RVA: 0x000DB02E File Offset: 0x000D922E
		public override void SelectPreviousBookmarkWithSameLabel()
		{
			this.bookmarkNavigator.Value.SelectPreviousBookmarkWithSameLabel();
		}

		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x0600381B RID: 14363 RVA: 0x000DB040 File Offset: 0x000D9240
		public override bool CanSelectNextBookmarkWithSameLabel
		{
			get
			{
				return this.bookmarkNavigator.Value.CanSelectNextBookmarkWithSameLabel;
			}
		}

		// Token: 0x0600381C RID: 14364 RVA: 0x000DB052 File Offset: 0x000D9252
		public override void SelectNextBookmarkWithSameLabel()
		{
			this.bookmarkNavigator.Value.SelectNextBookmarkWithSameLabel();
		}

		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x0600381D RID: 14365 RVA: 0x000DB064 File Offset: 0x000D9264
		public override bool CanSelectPreviousBookmarkInDocument
		{
			get
			{
				return this.bookmarkNavigator.Value.CanSelectPreviousBookmarkInDocument;
			}
		}

		// Token: 0x0600381E RID: 14366 RVA: 0x000DB076 File Offset: 0x000D9276
		public override void SelectPreviousBookmarkInDocument()
		{
			this.bookmarkNavigator.Value.SelectPreviousBookmarkInDocument();
		}

		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x0600381F RID: 14367 RVA: 0x000DB088 File Offset: 0x000D9288
		public override bool CanSelectNextBookmarkInDocument
		{
			get
			{
				return this.bookmarkNavigator.Value.CanSelectNextBookmarkInDocument;
			}
		}

		// Token: 0x06003820 RID: 14368 RVA: 0x000DB09A File Offset: 0x000D929A
		public override void SelectNextBookmarkInDocument()
		{
			this.bookmarkNavigator.Value.SelectNextBookmarkInDocument();
		}

		// Token: 0x04001579 RID: 5497
		private readonly Lazy<TextViewBookmarkService> textViewBookmarkService;

		// Token: 0x0400157A RID: 5498
		private readonly Lazy<BookmarkNavigator> bookmarkNavigator;
	}
}
