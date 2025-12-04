using System;
using dnSpy.Contracts.Documents.Tabs.DocViewer;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000631 RID: 1585
	[ExportDocumentViewerListener(6000.0)]
	internal sealed class LineSeparatorDocumentViewerListener : IDocumentViewerListener
	{
		// Token: 0x06003063 RID: 12387 RVA: 0x000C371F File Offset: 0x000C191F
		public void OnEvent(DocumentViewerEventArgs e)
		{
			if (e.EventType == DocumentViewerEvent.GotNewContent)
			{
				LineSeparatorViewTagger.GetInstance(e.DocumentViewer.TextView).SetLineSeparatorCollection(e.DocumentViewer.Content.GetCustomData<LineSeparatorCollection>("LineSeparator-Content"));
			}
		}
	}
}
