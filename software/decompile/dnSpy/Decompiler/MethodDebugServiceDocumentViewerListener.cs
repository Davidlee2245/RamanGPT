using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Metadata;

namespace dnSpy.Decompiler
{
	// Token: 0x020006AD RID: 1709
	[ExportDocumentViewerListener(2000.0)]
	internal sealed class MethodDebugServiceDocumentViewerListener : IDocumentViewerListener
	{
		// Token: 0x060033E2 RID: 13282 RVA: 0x000CF82D File Offset: 0x000CDA2D
		[ImportingConstructor]
		private MethodDebugServiceDocumentViewerListener(IModuleIdProvider moduleIdProvider)
		{
			this.moduleIdProvider = moduleIdProvider;
		}

		// Token: 0x060033E3 RID: 13283 RVA: 0x000CF83C File Offset: 0x000CDA3C
		public void OnEvent(DocumentViewerEventArgs e)
		{
			if (e.EventType == DocumentViewerEvent.GotNewContent)
			{
				this.AddMethodDebugService(e.DocumentViewer, ((DocumentViewerGotNewContentEventArgs)e).Content);
			}
		}

		// Token: 0x060033E4 RID: 13284 RVA: 0x000CF860 File Offset: 0x000CDA60
		private void AddMethodDebugService(IDocumentViewer documentViewer, DocumentViewerContent content)
		{
			if (content == null)
			{
				return;
			}
			MethodDebugService service = new MethodDebugService(content.MethodDebugInfos, documentViewer.TextView.TextSnapshot, this.moduleIdProvider);
			documentViewer.AddContentData(MethodDebugServiceConstants.MethodDebugServiceKey, service);
		}

		// Token: 0x0400142C RID: 5164
		private readonly IModuleIdProvider moduleIdProvider;
	}
}
