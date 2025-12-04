using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings.Dialog;

namespace dnSpy.Bookmarks.Settings
{
	// Token: 0x0200071A RID: 1818
	[Export(typeof(IAppSettingsPageProvider))]
	internal sealed class BookmarksAppSettingsPageProvider : IAppSettingsPageProvider
	{
		// Token: 0x06003703 RID: 14083 RVA: 0x000D7E8A File Offset: 0x000D608A
		[ImportingConstructor]
		private BookmarksAppSettingsPageProvider(BookmarksSettingsImpl bookmarksSettingsImpl)
		{
			this.bookmarksSettingsImpl = bookmarksSettingsImpl;
		}

		// Token: 0x06003704 RID: 14084 RVA: 0x000D7E99 File Offset: 0x000D6099
		public IEnumerable<AppSettingsPage> Create()
		{
			yield return new BookmarksAppSettingsPage(this.bookmarksSettingsImpl);
			yield break;
		}

		// Token: 0x04001520 RID: 5408
		private readonly BookmarksSettingsImpl bookmarksSettingsImpl;
	}
}
