using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000618 RID: 1560
	[Export(typeof(IMouseProcessorProvider))]
	[Name("DocumentViewer")]
	[ContentType("any")]
	[TextViewRole("dnSpy-DocumentViewer")]
	internal sealed class DocumentViewerMouseProcessorProvider : IMouseProcessorProvider
	{
		// Token: 0x06002FEE RID: 12270 RVA: 0x000C2218 File Offset: 0x000C0418
		public IMouseProcessor GetAssociatedProcessor(IWpfTextView wpfTextView)
		{
			return wpfTextView.Properties.GetOrCreateSingletonProperty<DocumentViewerMouseProcessor>(typeof(DocumentViewerMouseProcessor), () => new DocumentViewerMouseProcessor(wpfTextView));
		}
	}
}
