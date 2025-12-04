using System;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000626 RID: 1574
	internal interface IDocumentViewerUIElementServiceProvider
	{
		// Token: 0x06003040 RID: 12352
		IDocumentViewerUIElementService GetService(ITextView textView);
	}
}
