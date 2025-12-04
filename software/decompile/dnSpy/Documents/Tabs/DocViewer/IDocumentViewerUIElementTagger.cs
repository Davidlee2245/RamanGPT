using System;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000624 RID: 1572
	internal interface IDocumentViewerUIElementTagger
	{
		// Token: 0x0600303A RID: 12346
		void RefreshSpans(SnapshotSpanEventArgs e);
	}
}
