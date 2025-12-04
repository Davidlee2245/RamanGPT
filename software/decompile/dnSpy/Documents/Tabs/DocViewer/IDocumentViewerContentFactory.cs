using System;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000610 RID: 1552
	internal interface IDocumentViewerContentFactory
	{
		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x06002FA4 RID: 12196
		IDocumentViewerOutput Output { get; }

		// Token: 0x06002FA5 RID: 12197
		DocumentViewerContent CreateContent(IDocumentViewer documentViewer, IContentType contentType);
	}
}
