using System;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x0200061C RID: 1564
	internal interface IDocumentViewerServiceImpl : IDocumentViewerService
	{
		// Token: 0x0600301E RID: 12318
		void RaiseAddedEvent(IDocumentViewer documentViewer);

		// Token: 0x0600301F RID: 12319
		void RaiseRemovedEvent(IDocumentViewer documentViewer);

		// Token: 0x06003020 RID: 12320
		void RaiseNewContentEvent(IDocumentViewer documentViewer, DocumentViewerContent content, IContentType contentType);
	}
}
