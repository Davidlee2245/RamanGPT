using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Text.Editor;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005E8 RID: 1512
	[ExportDocumentViewerListener(5000.0)]
	internal sealed class BlockStructureDocumentViewerListener : IDocumentViewerListener
	{
		// Token: 0x06002ED7 RID: 11991 RVA: 0x000BD93B File Offset: 0x000BBB3B
		[ImportingConstructor]
		private BlockStructureDocumentViewerListener(IBlockStructureServiceProvider blockStructureServiceProvider)
		{
			this.blockStructureServiceProvider = blockStructureServiceProvider;
		}

		// Token: 0x06002ED8 RID: 11992 RVA: 0x000BD94A File Offset: 0x000BBB4A
		public void OnEvent(DocumentViewerEventArgs e)
		{
			if (e.EventType == DocumentViewerEvent.GotNewContent)
			{
				this.blockStructureServiceProvider.GetService(e.DocumentViewer.TextView).SetDataProvider(BlockStructureServiceDataProvider.TryCreate(e.DocumentViewer));
			}
		}

		// Token: 0x040011EE RID: 4590
		private readonly IBlockStructureServiceProvider blockStructureServiceProvider;
	}
}
