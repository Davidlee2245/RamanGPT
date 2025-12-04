using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Bookmarks.Navigator;
using dnSpy.Contracts.Bookmarks;
using dnSpy.UI;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x02000706 RID: 1798
	[Export(typeof(ViewBookmarkProvider))]
	internal sealed class ViewBookmarkProviderImpl : ViewBookmarkProvider
	{
		// Token: 0x140000E9 RID: 233
		// (add) Token: 0x0600367D RID: 13949 RVA: 0x000D6948 File Offset: 0x000D4B48
		// (remove) Token: 0x0600367E RID: 13950 RVA: 0x000D6980 File Offset: 0x000D4B80
		public override event EventHandler BookmarksViewOrderChanged;

		// Token: 0x17000EDE RID: 3806
		// (get) Token: 0x0600367F RID: 13951 RVA: 0x000D69B5 File Offset: 0x000D4BB5
		public override IList<Bookmark> BookmarksViewOrder
		{
			get
			{
				return this.allBookmarks;
			}
		}

		// Token: 0x17000EDF RID: 3807
		// (get) Token: 0x06003680 RID: 13952 RVA: 0x000D69BD File Offset: 0x000D4BBD
		public override Bookmark DefaultBookmark
		{
			get
			{
				return this.allBookmarks.FirstOrDefault<Bookmark>();
			}
		}

		// Token: 0x06003681 RID: 13953 RVA: 0x000D69CA File Offset: 0x000D4BCA
		[ImportingConstructor]
		private ViewBookmarkProviderImpl(UIDispatcher uiDispatcher, BookmarksService bookmarksService, Lazy<IBookmarksVM> bookmarksVM)
		{
			this.uiDispatcher = uiDispatcher;
			this.bookmarksService = bookmarksService;
			this.bookmarksVM = bookmarksVM;
			this.allBookmarks = Array.Empty<Bookmark>();
			this.UI(delegate
			{
				this.Initialize_UI();
			});
		}

		// Token: 0x06003682 RID: 13954 RVA: 0x000D6A04 File Offset: 0x000D4C04
		private void UI(Action callback)
		{
			this.uiDispatcher.UI(callback);
		}

		// Token: 0x06003683 RID: 13955 RVA: 0x000D6A14 File Offset: 0x000D4C14
		private void Initialize_UI()
		{
			this.uiDispatcher.VerifyAccess();
			this.bookmarksVM.Value.OnShowChanged += this.BookmarksVM_OnShowChanged;
			this.bookmarksVM.Value.AllItemsFiltered += this.BookmarksVM_AllItemsFiltered;
			this.bookmarksService.BookmarksChanged += this.BookmarksService_BookmarksChanged;
			this.BookmarksVM_OnShowChanged();
		}

		// Token: 0x06003684 RID: 13956 RVA: 0x000D6A81 File Offset: 0x000D4C81
		private void BookmarksVM_OnShowChanged(object sender, EventArgs e)
		{
			this.BookmarksVM_OnShowChanged();
		}

		// Token: 0x06003685 RID: 13957 RVA: 0x000D6A89 File Offset: 0x000D4C89
		private void BookmarksVM_OnShowChanged()
		{
			this.UpdateBookmarks_UI();
		}

		// Token: 0x06003686 RID: 13958 RVA: 0x000D6A91 File Offset: 0x000D4C91
		private void BookmarksVM_AllItemsFiltered(object sender, EventArgs e)
		{
			this.UpdateBookmarks_UI();
		}

		// Token: 0x06003687 RID: 13959 RVA: 0x000D6A9C File Offset: 0x000D4C9C
		private void BookmarksService_BookmarksChanged(object sender, CollectionChangedEventArgs<Bookmark> e)
		{
			Action <>9__1;
			this.UI(delegate
			{
				ViewBookmarkProviderImpl <>4__this = this;
				Action callback;
				if ((callback = <>9__1) == null)
				{
					callback = (<>9__1 = delegate()
					{
						this.BookmarksService_BookmarksChanged_UI(e);
					});
				}
				<>4__this.UI(callback);
			});
		}

		// Token: 0x06003688 RID: 13960 RVA: 0x000D6ACF File Offset: 0x000D4CCF
		private void BookmarksService_BookmarksChanged_UI(CollectionChangedEventArgs<Bookmark> e)
		{
			this.UpdateBookmarks_UI();
		}

		// Token: 0x06003689 RID: 13961 RVA: 0x000D6AD8 File Offset: 0x000D4CD8
		private void UpdateBookmarks_UI()
		{
			this.uiDispatcher.VerifyAccess();
			if (this.bookmarksVM.Value.IsOpen)
			{
				Bookmark[] bookmarks = (from a in this.bookmarksVM.Value.Sort(this.bookmarksVM.Value.AllItems)
				select a.Bookmark).ToArray<Bookmark>();
				this.UpdateBookmarks_UI(bookmarks);
			}
			else
			{
				Bookmark[] bookmarks2 = (from a in this.bookmarksService.Bookmarks
				orderby a.Id
				select a).ToArray<Bookmark>();
				this.UpdateBookmarks_UI(bookmarks2);
			}
			this.UpdateActiveBookmark_UI();
		}

		// Token: 0x0600368A RID: 13962 RVA: 0x000D6B97 File Offset: 0x000D4D97
		private void UpdateBookmarks_UI(Bookmark[] bookmarks)
		{
			this.uiDispatcher.VerifyAccess();
			if (bookmarks == null)
			{
				throw new ArgumentNullException("bookmarks");
			}
			this.allBookmarks = bookmarks;
			EventHandler bookmarksViewOrderChanged = this.BookmarksViewOrderChanged;
			if (bookmarksViewOrderChanged == null)
			{
				return;
			}
			bookmarksViewOrderChanged(this, EventArgs.Empty);
		}

		// Token: 0x0600368B RID: 13963 RVA: 0x000D6BD0 File Offset: 0x000D4DD0
		public override void SetActiveBookmark(Bookmark bookmark)
		{
			this.uiDispatcher.VerifyAccess();
			if (this.activeBookmark == bookmark)
			{
				return;
			}
			this.activeBookmark = bookmark;
			this.UpdateActiveBookmark_UI();
		}

		// Token: 0x0600368C RID: 13964 RVA: 0x000D6BF4 File Offset: 0x000D4DF4
		private void UpdateActiveBookmark_UI()
		{
			foreach (BookmarkVM bookmarkVM in this.bookmarksVM.Value.AllItems)
			{
				bookmarkVM.IsActive = (bookmarkVM.Bookmark == this.activeBookmark);
			}
		}

		// Token: 0x040014F2 RID: 5362
		private readonly UIDispatcher uiDispatcher;

		// Token: 0x040014F3 RID: 5363
		private readonly BookmarksService bookmarksService;

		// Token: 0x040014F4 RID: 5364
		private readonly Lazy<IBookmarksVM> bookmarksVM;

		// Token: 0x040014F5 RID: 5365
		private Bookmark activeBookmark;

		// Token: 0x040014F6 RID: 5366
		private Bookmark[] allBookmarks;
	}
}
