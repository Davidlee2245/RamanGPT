using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Disassembly.Viewer;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Documents.Tabs.DocViewer;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Disassembly.Viewer
{
	// Token: 0x0200069B RID: 1691
	[Export(typeof(DisassemblyViewerService))]
	internal sealed class DisassemblyViewerServiceImpl : DisassemblyViewerService
	{
		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x06003389 RID: 13193 RVA: 0x000CD801 File Offset: 0x000CBA01
		public override DisassemblyViewerServiceSettings Settings
		{
			get
			{
				return this.settings;
			}
		}

		// Token: 0x0600338A RID: 13194 RVA: 0x000CD809 File Offset: 0x000CBA09
		[ImportingConstructor]
		private DisassemblyViewerServiceImpl(IDocumentTabService documentTabService, IDocumentViewerContentFactoryProvider documentViewerContentFactoryProvider, IContentTypeRegistryService contentTypeRegistryService)
		{
			this.documentTabService = documentTabService;
			this.documentViewerContentFactoryProvider = documentViewerContentFactoryProvider;
			this.asmContentType = contentTypeRegistryService.GetContentType("Assembler");
			this.settings = new DisassemblyViewerServiceSettingsImpl();
		}

		// Token: 0x0600338B RID: 13195 RVA: 0x000CD83C File Offset: 0x000CBA3C
		public override void Show(DisassemblyContentProvider contentProvider, bool newTab)
		{
			if (contentProvider == null)
			{
				throw new ArgumentNullException("contentProvider");
			}
			IDocumentTab tab;
			if (newTab)
			{
				tab = this.documentTabService.OpenEmptyTab();
			}
			else
			{
				tab = this.documentTabService.GetOrCreateActiveTab();
			}
			DisassemblyDocumentTabContent tabContent = new DisassemblyDocumentTabContent(this.documentViewerContentFactoryProvider, this.asmContentType, contentProvider);
			tab.Show(tabContent, null, null);
		}

		// Token: 0x040013EA RID: 5098
		private readonly IDocumentTabService documentTabService;

		// Token: 0x040013EB RID: 5099
		private readonly IDocumentViewerContentFactoryProvider documentViewerContentFactoryProvider;

		// Token: 0x040013EC RID: 5100
		private readonly IContentType asmContentType;

		// Token: 0x040013ED RID: 5101
		private readonly DisassemblyViewerServiceSettingsImpl settings;
	}
}
