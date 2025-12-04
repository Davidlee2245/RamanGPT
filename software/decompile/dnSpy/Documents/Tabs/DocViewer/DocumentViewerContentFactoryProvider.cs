using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Documents.Tabs.DocViewer;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000611 RID: 1553
	[Export(typeof(IDocumentViewerContentFactoryProvider))]
	internal sealed class DocumentViewerContentFactoryProvider : IDocumentViewerContentFactoryProvider
	{
		// Token: 0x06002FA6 RID: 12198 RVA: 0x000C02FC File Offset: 0x000BE4FC
		[ImportingConstructor]
		private DocumentViewerContentFactoryProvider([ImportMany] IEnumerable<Lazy<IDocumentViewerPostProcessor, IDocumentViewerPostProcessorMetadata>> documentViewerPostProcessors, [ImportMany] IEnumerable<Lazy<IDocumentViewerCustomDataProvider, IDocumentViewerCustomDataProviderMetadata>> documentViewerCustomDataProviders)
		{
			this.documentViewerPostProcessors = (from a in documentViewerPostProcessors
			orderby a.Metadata.Order
			select a).ToArray<Lazy<IDocumentViewerPostProcessor, IDocumentViewerPostProcessorMetadata>>();
			this.documentViewerCustomDataProviders = (from a in documentViewerCustomDataProviders
			orderby a.Metadata.Order
			select a).ToArray<Lazy<IDocumentViewerCustomDataProvider, IDocumentViewerCustomDataProviderMetadata>>();
		}

		// Token: 0x06002FA7 RID: 12199 RVA: 0x000C036F File Offset: 0x000BE56F
		public IDocumentViewerContentFactory Create()
		{
			return new DocumentViewerContentFactory(this.documentViewerPostProcessors, this.documentViewerCustomDataProviders);
		}

		// Token: 0x04001232 RID: 4658
		private readonly Lazy<IDocumentViewerPostProcessor, IDocumentViewerPostProcessorMetadata>[] documentViewerPostProcessors;

		// Token: 0x04001233 RID: 4659
		private readonly Lazy<IDocumentViewerCustomDataProvider, IDocumentViewerCustomDataProviderMetadata>[] documentViewerCustomDataProviders;
	}
}
