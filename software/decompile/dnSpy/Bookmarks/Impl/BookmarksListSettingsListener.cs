using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Settings;
using dnSpy.UI;

namespace dnSpy.Bookmarks.Impl
{
	// Token: 0x0200072B RID: 1835
	[Export(typeof(IBookmarksServiceListener))]
	internal sealed class BookmarksListSettingsListener : IBookmarksServiceListener
	{
		// Token: 0x06003773 RID: 14195 RVA: 0x000D9200 File Offset: 0x000D7400
		[ImportingConstructor]
		private BookmarksListSettingsListener(UIDispatcher uiDispatcher, ISettingsService settingsService, BookmarkLocationSerializerService bookmarkLocationSerializerService)
		{
			this.uiDispatcher = uiDispatcher;
			this.settingsService = settingsService;
			this.bookmarkLocationSerializerService = bookmarkLocationSerializerService;
		}

		// Token: 0x06003774 RID: 14196 RVA: 0x000D921D File Offset: 0x000D741D
		void IBookmarksServiceListener.Initialize(BookmarksService bookmarksService)
		{
			new BookmarksListSettings(this.uiDispatcher, this.settingsService, this.bookmarkLocationSerializerService, bookmarksService);
		}

		// Token: 0x04001548 RID: 5448
		private readonly UIDispatcher uiDispatcher;

		// Token: 0x04001549 RID: 5449
		private readonly ISettingsService settingsService;

		// Token: 0x0400154A RID: 5450
		private readonly BookmarkLocationSerializerService bookmarkLocationSerializerService;
	}
}
