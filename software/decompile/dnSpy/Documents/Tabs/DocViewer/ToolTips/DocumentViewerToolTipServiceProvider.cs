using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Documents.Tabs.DocViewer.ToolTips;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Documents.Tabs.DocViewer.ToolTips
{
	// Token: 0x02000644 RID: 1604
	[Export(typeof(DocumentViewerToolTipServiceProvider))]
	internal sealed class DocumentViewerToolTipServiceProvider
	{
		// Token: 0x060030DA RID: 12506 RVA: 0x000C6038 File Offset: 0x000C4238
		[ImportingConstructor]
		private DocumentViewerToolTipServiceProvider(IDotNetImageService dotNetImageService, ICodeToolTipSettings codeToolTipSettings, IQuickInfoBroker quickInfoBroker, IClassificationFormatMapService classificationFormatMapService, IThemeClassificationTypeService themeClassificationTypeService, IClassificationTypeRegistryService classificationTypeRegistryService, IDecompilerService decompilerService, [ImportMany] IEnumerable<Lazy<IDocumentViewerToolTipProvider, IDocumentViewerToolTipProviderMetadata>> documentViewerToolTipProviders)
		{
			this.dotNetImageService = dotNetImageService;
			this.codeToolTipSettings = codeToolTipSettings;
			this.quickInfoBroker = quickInfoBroker;
			this.classificationFormatMapService = classificationFormatMapService;
			this.themeClassificationTypeService = themeClassificationTypeService;
			this.classificationTypeRegistryService = classificationTypeRegistryService;
			this.decompilerService = decompilerService;
			this.documentViewerToolTipProviders = (from a in documentViewerToolTipProviders
			orderby a.Metadata.Order
			select a).ToArray<Lazy<IDocumentViewerToolTipProvider, IDocumentViewerToolTipProviderMetadata>>();
		}

		// Token: 0x060030DB RID: 12507 RVA: 0x000C60B4 File Offset: 0x000C42B4
		public DocumentViewerToolTipService GetService(IDocumentViewer documentViewer)
		{
			return documentViewer.TextView.Properties.GetOrCreateSingletonProperty<DocumentViewerToolTipService>(typeof(DocumentViewerToolTipService), () => new DocumentViewerToolTipService(this.dotNetImageService, this.codeToolTipSettings, this.documentViewerToolTipProviders, documentViewer, this.quickInfoBroker, this.classificationFormatMapService.GetClassificationFormatMap("UIMisc"), this.themeClassificationTypeService, this.classificationTypeRegistryService, this.decompilerService));
		}

		// Token: 0x040012B5 RID: 4789
		private readonly IDotNetImageService dotNetImageService;

		// Token: 0x040012B6 RID: 4790
		private readonly ICodeToolTipSettings codeToolTipSettings;

		// Token: 0x040012B7 RID: 4791
		private readonly IQuickInfoBroker quickInfoBroker;

		// Token: 0x040012B8 RID: 4792
		private readonly IClassificationFormatMapService classificationFormatMapService;

		// Token: 0x040012B9 RID: 4793
		private readonly IThemeClassificationTypeService themeClassificationTypeService;

		// Token: 0x040012BA RID: 4794
		private readonly IClassificationTypeRegistryService classificationTypeRegistryService;

		// Token: 0x040012BB RID: 4795
		private readonly IDecompilerService decompilerService;

		// Token: 0x040012BC RID: 4796
		private readonly Lazy<IDocumentViewerToolTipProvider, IDocumentViewerToolTipProviderMetadata>[] documentViewerToolTipProviders;
	}
}
