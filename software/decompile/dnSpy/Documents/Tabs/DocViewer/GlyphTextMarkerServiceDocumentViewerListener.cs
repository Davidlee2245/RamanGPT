using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Metadata;
using dnSpy.Contracts.Text.Editor;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x0200062B RID: 1579
	[ExportDocumentViewerListener(1000.0)]
	internal sealed class GlyphTextMarkerServiceDocumentViewerListener : IDocumentViewerListener
	{
		// Token: 0x0600304D RID: 12365 RVA: 0x000C33EC File Offset: 0x000C15EC
		[ImportingConstructor]
		private GlyphTextMarkerServiceDocumentViewerListener(IGlyphTextMarkerService glyphTextMarkerService, IModuleIdProvider moduleIdProvider)
		{
			this.glyphTextMarkerService = glyphTextMarkerService;
			this.moduleIdProvider = moduleIdProvider;
		}

		// Token: 0x0600304E RID: 12366 RVA: 0x000C3404 File Offset: 0x000C1604
		void IDocumentViewerListener.OnEvent(DocumentViewerEventArgs e)
		{
			if (e.EventType == DocumentViewerEvent.GotNewContent)
			{
				this.glyphTextMarkerService.SetDotNetSpanMap(e.DocumentViewer.TextView, new DocumentViewerDotNetSpanMap(this.moduleIdProvider, e.DocumentViewer.Content.MethodDebugInfos, e.DocumentViewer.ReferenceCollection));
			}
		}

		// Token: 0x0400127B RID: 4731
		private readonly IGlyphTextMarkerService glyphTextMarkerService;

		// Token: 0x0400127C RID: 4732
		private readonly IModuleIdProvider moduleIdProvider;
	}
}
