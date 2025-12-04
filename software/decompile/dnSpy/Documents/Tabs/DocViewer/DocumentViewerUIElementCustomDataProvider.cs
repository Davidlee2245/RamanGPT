using System;
using dnSpy.Contracts.Documents.Tabs.DocViewer;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000621 RID: 1569
	[ExportDocumentViewerCustomDataProvider]
	internal sealed class DocumentViewerUIElementCustomDataProvider : IDocumentViewerCustomDataProvider
	{
		// Token: 0x06003034 RID: 12340 RVA: 0x000C2FF0 File Offset: 0x000C11F0
		public void OnCustomData(IDocumentViewerCustomDataContext context)
		{
			DocumentViewerUIElement[] data = context.GetData<DocumentViewerUIElement>("DocumentViewerUIElement-CustomDataId");
			DocumentViewerUIElementCollection coll = (data.Length == 0) ? DocumentViewerUIElementCollection.Empty : new DocumentViewerUIElementCollection(data);
			context.AddCustomData("DocumentViewerUIElement-ContentDataId", coll);
		}
	}
}
