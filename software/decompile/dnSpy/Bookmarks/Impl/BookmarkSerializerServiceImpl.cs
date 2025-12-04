using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Settings;

namespace dnSpy.Bookmarks.Impl
{
	// Token: 0x0200072A RID: 1834
	[Export(typeof(BookmarkSerializerService))]
	internal sealed class BookmarkSerializerServiceImpl : BookmarkSerializerService
	{
		// Token: 0x06003771 RID: 14193 RVA: 0x000D9148 File Offset: 0x000D7348
		[ImportingConstructor]
		private BookmarkSerializerServiceImpl(Lazy<ISettingsServiceFactory> settingsServiceFactory, Lazy<BookmarkLocationSerializerService> bookmarkLocationSerializerService, IPickSaveFilename pickSaveFilename, IMessageBoxService messageBoxService)
		{
			this.settingsServiceFactory = settingsServiceFactory;
			this.bookmarkLocationSerializerService = bookmarkLocationSerializerService;
			this.pickSaveFilename = pickSaveFilename;
			this.messageBoxService = messageBoxService;
		}

		// Token: 0x06003772 RID: 14194 RVA: 0x000D9170 File Offset: 0x000D7370
		public override void Save(Bookmark[] bookmarks)
		{
			if (bookmarks == null)
			{
				throw new ArgumentNullException("bookmarks");
			}
			if (bookmarks.Length == 0)
			{
				return;
			}
			string filename = this.pickSaveFilename.GetFilename(null, "xml", PickFilenameConstants.XmlFilenameFilter);
			if (filename == null)
			{
				return;
			}
			ISettingsService2 settingsService = this.settingsServiceFactory.Value.Create();
			new BookmarksSerializer(settingsService, this.bookmarkLocationSerializerService.Value).Save(bookmarks);
			try
			{
				settingsService.Save(filename);
			}
			catch (Exception ex)
			{
				this.messageBoxService.Show(ex, null, null);
			}
		}

		// Token: 0x04001544 RID: 5444
		private readonly Lazy<ISettingsServiceFactory> settingsServiceFactory;

		// Token: 0x04001545 RID: 5445
		private readonly Lazy<BookmarkLocationSerializerService> bookmarkLocationSerializerService;

		// Token: 0x04001546 RID: 5446
		private readonly IPickSaveFilename pickSaveFilename;

		// Token: 0x04001547 RID: 5447
		private readonly IMessageBoxService messageBoxService;
	}
}
