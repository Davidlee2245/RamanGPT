using System;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Settings;
using dnSpy.UI;

namespace dnSpy.Bookmarks.Impl
{
	// Token: 0x0200072C RID: 1836
	internal sealed class BookmarksListSettings
	{
		// Token: 0x06003775 RID: 14197 RVA: 0x000D9238 File Offset: 0x000D7438
		public BookmarksListSettings(UIDispatcher uiDispatcher, ISettingsService settingsService, BookmarkLocationSerializerService bookmarkLocationSerializerService, BookmarksService bookmarksService)
		{
			if (uiDispatcher == null)
			{
				throw new ArgumentNullException("uiDispatcher");
			}
			this.uiDispatcher = uiDispatcher;
			if (settingsService == null)
			{
				throw new ArgumentNullException("settingsService");
			}
			this.settingsService = settingsService;
			if (bookmarkLocationSerializerService == null)
			{
				throw new ArgumentNullException("bookmarkLocationSerializerService");
			}
			this.bookmarkLocationSerializerService = bookmarkLocationSerializerService;
			if (bookmarksService == null)
			{
				throw new ArgumentNullException("bookmarksService");
			}
			this.bookmarksService = bookmarksService;
			bookmarksService.BookmarksChanged += this.BookmarksService_BookmarksChanged;
			bookmarksService.BookmarksModified += this.BookmarksService_BookmarksModified;
			uiDispatcher.UI(delegate
			{
				this.Load();
			});
		}

		// Token: 0x06003776 RID: 14198 RVA: 0x000D92DC File Offset: 0x000D74DC
		private void Load()
		{
			this.uiDispatcher.VerifyAccess();
			this.ignoreSave = true;
			this.bookmarksService.Add(new BookmarksSerializer(this.settingsService, this.bookmarkLocationSerializerService).Load());
			this.uiDispatcher.UI(delegate
			{
				this.ignoreSave = false;
			});
		}

		// Token: 0x06003777 RID: 14199 RVA: 0x000D9337 File Offset: 0x000D7537
		private void BookmarksService_BookmarksChanged(object sender, CollectionChangedEventArgs<Bookmark> e)
		{
			this.Save();
		}

		// Token: 0x06003778 RID: 14200 RVA: 0x000D933F File Offset: 0x000D753F
		private void BookmarksService_BookmarksModified(object sender, BookmarksModifiedEventArgs e)
		{
			this.Save();
		}

		// Token: 0x06003779 RID: 14201 RVA: 0x000D9348 File Offset: 0x000D7548
		private void Save()
		{
			this.uiDispatcher.VerifyAccess();
			if (this.ignoreSave)
			{
				return;
			}
			new BookmarksSerializer(this.settingsService, this.bookmarkLocationSerializerService).Save(this.bookmarksService.Bookmarks);
		}

		// Token: 0x0400154B RID: 5451
		private readonly UIDispatcher uiDispatcher;

		// Token: 0x0400154C RID: 5452
		private readonly ISettingsService settingsService;

		// Token: 0x0400154D RID: 5453
		private readonly BookmarkLocationSerializerService bookmarkLocationSerializerService;

		// Token: 0x0400154E RID: 5454
		private readonly BookmarksService bookmarksService;

		// Token: 0x0400154F RID: 5455
		private bool ignoreSave;
	}
}
