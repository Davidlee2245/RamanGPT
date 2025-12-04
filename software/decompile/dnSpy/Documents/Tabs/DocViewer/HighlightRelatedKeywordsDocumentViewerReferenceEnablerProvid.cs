using System;
using dnSpy.Contracts.Documents.Tabs.DocViewer;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x0200062C RID: 1580
	[ExportDocumentViewerReferenceEnablerProvider("HighlightRelatedKeywords")]
	internal sealed class HighlightRelatedKeywordsDocumentViewerReferenceEnablerProvider : IDocumentViewerReferenceEnablerProvider
	{
		// Token: 0x0600304F RID: 12367 RVA: 0x000C3456 File Offset: 0x000C1656
		public IDocumentViewerReferenceEnabler Create(IDocumentViewer documentViewer)
		{
			return new HighlightRelatedKeywordsDocumentViewerReferenceEnabler(documentViewer);
		}
	}
}
