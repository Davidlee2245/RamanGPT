using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Settings;
using dnSpy.Documents.Tabs.DocViewer;
using dnSpy.Extension;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.MainApp
{
	// Token: 0x02000276 RID: 630
	[ExportDocumentTabContentFactory(Order = 1.7976931348623157E+308)]
	internal sealed class AboutScreenDocumentTabContentFactory : IDocumentTabContentFactory
	{
		// Token: 0x06001692 RID: 5778 RVA: 0x0005A499 File Offset: 0x00058699
		[ImportingConstructor]
		private AboutScreenDocumentTabContentFactory(IDocumentViewerContentFactoryProvider documentViewerContentFactoryProvider, IAppWindow appWindow, IExtensionService extensionService, IContentTypeRegistryService contentTypeRegistryService)
		{
			this.documentViewerContentFactoryProvider = documentViewerContentFactoryProvider;
			this.appWindow = appWindow;
			this.extensionService = extensionService;
			this.aboutContentType = contentTypeRegistryService.GetContentType("About dnSpy");
		}

		// Token: 0x06001693 RID: 5779 RVA: 0x0005A4C8 File Offset: 0x000586C8
		public DocumentTabContent Create(IDocumentTabContentFactoryContext context)
		{
			return null;
		}

		// Token: 0x06001694 RID: 5780 RVA: 0x0005A4CB File Offset: 0x000586CB
		public DocumentTabContent Deserialize(Guid guid, ISettingsSection section, IDocumentTabContentFactoryContext context)
		{
			if (guid == AboutScreenDocumentTabContentFactory.GUID_SerializedContent)
			{
				return new AboutScreenDocumentTabContent(this.documentViewerContentFactoryProvider, this.appWindow, this.extensionService, this.aboutContentType);
			}
			return null;
		}

		// Token: 0x06001695 RID: 5781 RVA: 0x0005A4FC File Offset: 0x000586FC
		public Guid? Serialize(DocumentTabContent content, ISettingsSection section)
		{
			if (content is AboutScreenDocumentTabContent)
			{
				return new Guid?(AboutScreenDocumentTabContentFactory.GUID_SerializedContent);
			}
			return null;
		}

		// Token: 0x0400085F RID: 2143
		private readonly IDocumentViewerContentFactoryProvider documentViewerContentFactoryProvider;

		// Token: 0x04000860 RID: 2144
		private readonly IAppWindow appWindow;

		// Token: 0x04000861 RID: 2145
		private readonly IExtensionService extensionService;

		// Token: 0x04000862 RID: 2146
		private readonly IContentType aboutContentType;

		// Token: 0x04000863 RID: 2147
		private static readonly Guid GUID_SerializedContent = new Guid("1C931C0F-D968-4664-B22D-87287A226EEC");
	}
}
