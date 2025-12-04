using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000627 RID: 1575
	[Export(typeof(IDocumentViewerUIElementServiceProvider))]
	internal sealed class DocumentViewerUIElementServiceProvider : IDocumentViewerUIElementServiceProvider
	{
		// Token: 0x06003041 RID: 12353 RVA: 0x000C31B4 File Offset: 0x000C13B4
		public IDocumentViewerUIElementService GetService(ITextView textView)
		{
			return textView.Properties.GetOrCreateSingletonProperty<DocumentViewerUIElementService>(typeof(DocumentViewerUIElementService), () => new DocumentViewerUIElementService(textView));
		}
	}
}
