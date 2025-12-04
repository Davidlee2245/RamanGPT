using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings.Dialog;

namespace dnSpy.Documents.Tabs.DocViewer.Settings
{
	// Token: 0x0200064D RID: 1613
	[Export(typeof(IAppSettingsPageProvider))]
	internal sealed class AppSettingsPageProvider : IAppSettingsPageProvider
	{
		// Token: 0x06003106 RID: 12550 RVA: 0x000C6D90 File Offset: 0x000C4F90
		[ImportingConstructor]
		private AppSettingsPageProvider(IDocumentViewerOptionsService documentViewerOptionsService)
		{
			this.documentViewerOptionsService = documentViewerOptionsService;
		}

		// Token: 0x06003107 RID: 12551 RVA: 0x000C6D9F File Offset: 0x000C4F9F
		public IEnumerable<AppSettingsPage> Create()
		{
			yield return new GeneralAppSettingsPage(this.documentViewerOptionsService.Default);
			yield return new ScrollBarsAppSettingsPage(this.documentViewerOptionsService.Default);
			yield return new TabsAppSettingsPage(this.documentViewerOptionsService.Default);
			yield return new AdvancedAppSettingsPage(this.documentViewerOptionsService.Default);
			yield break;
		}

		// Token: 0x040012D0 RID: 4816
		private readonly IDocumentViewerOptionsService documentViewerOptionsService;
	}
}
