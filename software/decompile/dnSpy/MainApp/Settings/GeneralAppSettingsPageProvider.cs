using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings.Dialog;
using dnSpy.Documents;
using dnSpy.Documents.Tabs;
using dnSpy.Documents.TreeView;
using dnSpy.Themes;

namespace dnSpy.MainApp.Settings
{
	// Token: 0x020002C9 RID: 713
	[Export(typeof(IAppSettingsPageProvider))]
	internal sealed class GeneralAppSettingsPageProvider : IAppSettingsPageProvider
	{
		// Token: 0x06001865 RID: 6245 RVA: 0x00060CFB File Offset: 0x0005EEFB
		[ImportingConstructor]
		private GeneralAppSettingsPageProvider(IThemeServiceImpl themeService, IWindowsExplorerIntegrationService windowsExplorerIntegrationService, IDocumentTabServiceSettings documentTabServiceSettings, DocumentTreeViewSettingsImpl documentTreeViewSettings, IDsDocumentServiceSettings documentServiceSettings, AppSettingsImpl appSettings, MessageBoxService messageBoxService)
		{
			this.themeService = themeService;
			this.windowsExplorerIntegrationService = windowsExplorerIntegrationService;
			this.documentTabServiceSettings = documentTabServiceSettings;
			this.documentTreeViewSettings = documentTreeViewSettings;
			this.documentServiceSettings = documentServiceSettings;
			this.appSettings = appSettings;
			this.messageBoxService = messageBoxService;
		}

		// Token: 0x06001866 RID: 6246 RVA: 0x00060D38 File Offset: 0x0005EF38
		public IEnumerable<AppSettingsPage> Create()
		{
			yield return new GeneralAppSettingsPage(this.themeService, this.windowsExplorerIntegrationService, this.documentTabServiceSettings, this.documentTreeViewSettings, this.documentServiceSettings, this.appSettings, this.messageBoxService);
			yield break;
		}

		// Token: 0x04000934 RID: 2356
		private readonly IThemeServiceImpl themeService;

		// Token: 0x04000935 RID: 2357
		private readonly IWindowsExplorerIntegrationService windowsExplorerIntegrationService;

		// Token: 0x04000936 RID: 2358
		private readonly IDocumentTabServiceSettings documentTabServiceSettings;

		// Token: 0x04000937 RID: 2359
		private readonly DocumentTreeViewSettingsImpl documentTreeViewSettings;

		// Token: 0x04000938 RID: 2360
		private readonly IDsDocumentServiceSettings documentServiceSettings;

		// Token: 0x04000939 RID: 2361
		private readonly AppSettingsImpl appSettings;

		// Token: 0x0400093A RID: 2362
		private readonly MessageBoxService messageBoxService;
	}
}
