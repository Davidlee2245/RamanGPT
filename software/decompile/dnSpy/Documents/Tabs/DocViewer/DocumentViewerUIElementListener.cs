using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs.DocViewer;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000622 RID: 1570
	[ExportDocumentViewerListener(7000.0)]
	internal sealed class DocumentViewerUIElementListener : IDocumentViewerListener
	{
		// Token: 0x06003036 RID: 12342 RVA: 0x000C302F File Offset: 0x000C122F
		[ImportingConstructor]
		private DocumentViewerUIElementListener(IDocumentViewerUIElementServiceProvider documentViewerUIElementServiceProvider)
		{
			this.documentViewerUIElementServiceProvider = documentViewerUIElementServiceProvider;
		}

		// Token: 0x06003037 RID: 12343 RVA: 0x000C303E File Offset: 0x000C123E
		public void OnEvent(DocumentViewerEventArgs e)
		{
			if (e.EventType == DocumentViewerEvent.GotNewContent)
			{
				this.documentViewerUIElementServiceProvider.GetService(e.DocumentViewer.TextView).SetData(e.DocumentViewer.Content.GetCustomData<DocumentViewerUIElementCollection>("DocumentViewerUIElement-ContentDataId"));
			}
		}

		// Token: 0x04001270 RID: 4720
		private readonly IDocumentViewerUIElementServiceProvider documentViewerUIElementServiceProvider;
	}
}
