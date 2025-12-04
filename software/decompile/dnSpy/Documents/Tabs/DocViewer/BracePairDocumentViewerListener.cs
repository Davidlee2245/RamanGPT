using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs.DocViewer;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005F4 RID: 1524
	[ExportDocumentViewerListener(4000.0)]
	internal sealed class BracePairDocumentViewerListener : IDocumentViewerListener
	{
		// Token: 0x06002F04 RID: 12036 RVA: 0x000BE50F File Offset: 0x000BC70F
		[ImportingConstructor]
		private BracePairDocumentViewerListener(IBracePairServiceProvider bracePairServiceProvider)
		{
			this.bracePairServiceProvider = bracePairServiceProvider;
		}

		// Token: 0x06002F05 RID: 12037 RVA: 0x000BE51E File Offset: 0x000BC71E
		public void OnEvent(DocumentViewerEventArgs e)
		{
			if (e.EventType == DocumentViewerEvent.GotNewContent)
			{
				this.bracePairServiceProvider.GetBracePairService(e.DocumentViewer.TextView).SetBracePairCollection(e.DocumentViewer.Content.GetCustomData<BracePairCollection>("BracePair-Content"));
			}
		}

		// Token: 0x040011FF RID: 4607
		private readonly IBracePairServiceProvider bracePairServiceProvider;
	}
}
