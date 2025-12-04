using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;
using dnSpy.Documents.Tabs.DocViewer;
using dnSpy.Extension;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.MainApp
{
	// Token: 0x02000277 RID: 631
	[ExportMenuItem(OwnerGuid = "52504C1B-7C35-464A-A35D-6D9F59E035D9", Header = "res:About_Menu", Group = "1000000,835F06B5-67FB-4D01-8920-9D9E2FED9238", Order = 1000000.0)]
	internal sealed class AboutScreenMenuItem : MenuItemBase
	{
		// Token: 0x06001697 RID: 5783 RVA: 0x0005A536 File Offset: 0x00058736
		[ImportingConstructor]
		private AboutScreenMenuItem(IDocumentViewerContentFactoryProvider documentViewerContentFactoryProvider, IDocumentTabService documentTabService, IAppWindow appWindow, IExtensionService extensionService, IContentTypeRegistryService contentTypeRegistryService)
		{
			this.documentViewerContentFactoryProvider = documentViewerContentFactoryProvider;
			this.documentTabService = documentTabService;
			this.appWindow = appWindow;
			this.extensionService = extensionService;
			this.aboutContentType = contentTypeRegistryService.GetContentType("About dnSpy");
		}

		// Token: 0x06001698 RID: 5784 RVA: 0x0005A570 File Offset: 0x00058770
		public override void Execute(IMenuItemContext context)
		{
			IDocumentTab tab = this.documentTabService.GetOrCreateActiveTab();
			tab.Show(new AboutScreenDocumentTabContent(this.documentViewerContentFactoryProvider, this.appWindow, this.extensionService, this.aboutContentType), null, null);
			this.documentTabService.SetFocus(tab);
		}

		// Token: 0x04000864 RID: 2148
		private readonly IDocumentViewerContentFactoryProvider documentViewerContentFactoryProvider;

		// Token: 0x04000865 RID: 2149
		private readonly IDocumentTabService documentTabService;

		// Token: 0x04000866 RID: 2150
		private readonly IAppWindow appWindow;

		// Token: 0x04000867 RID: 2151
		private readonly IExtensionService extensionService;

		// Token: 0x04000868 RID: 2152
		private readonly IContentType aboutContentType;
	}
}
