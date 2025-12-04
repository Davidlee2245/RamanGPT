using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.DocViewer.ToolTips
{
	// Token: 0x02000645 RID: 1605
	[Export(typeof(IQuickInfoSourceProvider))]
	[Name("dnSpy-DocumentViewer")]
	[ContentType("any")]
	internal sealed class DocumentViewerToolTipServiceQuickInfoSourceProvider : IQuickInfoSourceProvider
	{
		// Token: 0x060030DC RID: 12508 RVA: 0x000C6100 File Offset: 0x000C4300
		[ImportingConstructor]
		private DocumentViewerToolTipServiceQuickInfoSourceProvider(DocumentViewerToolTipServiceProvider documentViewerToolTipServiceProvider)
		{
			this.documentViewerToolTipServiceProvider = documentViewerToolTipServiceProvider;
		}

		// Token: 0x060030DD RID: 12509 RVA: 0x000C6110 File Offset: 0x000C4310
		public IQuickInfoSource TryCreateQuickInfoSource(ITextBuffer textBuffer)
		{
			IDocumentViewer docViewer = textBuffer.TryGetDocumentViewer();
			if (docViewer == null)
			{
				return null;
			}
			return new DocumentViewerToolTipServiceQuickInfoSource(this.documentViewerToolTipServiceProvider.GetService(docViewer));
		}

		// Token: 0x040012BD RID: 4797
		private readonly DocumentViewerToolTipServiceProvider documentViewerToolTipServiceProvider;
	}
}
