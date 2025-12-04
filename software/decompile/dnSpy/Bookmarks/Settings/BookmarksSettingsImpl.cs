using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Settings;

namespace dnSpy.Bookmarks.Settings
{
	// Token: 0x0200071D RID: 1821
	[Export(typeof(BookmarksSettingsImpl))]
	[Export(typeof(BookmarksSettings))]
	internal sealed class BookmarksSettingsImpl : BookmarksSettingsBase
	{
		// Token: 0x06003712 RID: 14098 RVA: 0x000D7FE4 File Offset: 0x000D61E4
		[ImportingConstructor]
		private BookmarksSettingsImpl(ISettingsService settingsService)
		{
			this.settingsService = settingsService;
			this.SyntaxHighlight = (settingsService.GetOrCreateSection(BookmarksSettingsImpl.SETTINGS_GUID).Attribute<bool?>("SyntaxHighlight") ?? this.SyntaxHighlight);
			base.PropertyChanged += this.BookmarksSettingsImpl_PropertyChanged;
		}

		// Token: 0x06003713 RID: 14099 RVA: 0x000D8046 File Offset: 0x000D6246
		private void BookmarksSettingsImpl_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			this.settingsService.RecreateSection(BookmarksSettingsImpl.SETTINGS_GUID).Attribute<bool>("SyntaxHighlight", this.SyntaxHighlight);
		}

		// Token: 0x04001526 RID: 5414
		private static readonly Guid SETTINGS_GUID = new Guid("0118143A-DAAA-4614-9DE4-034B028F791E");

		// Token: 0x04001527 RID: 5415
		private readonly ISettingsService settingsService;
	}
}
