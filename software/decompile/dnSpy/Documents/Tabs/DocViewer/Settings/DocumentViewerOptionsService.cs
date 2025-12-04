using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings.Groups;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.DocViewer.Settings
{
	// Token: 0x02000651 RID: 1617
	[Export(typeof(IDocumentViewerOptionsService))]
	internal sealed class DocumentViewerOptionsService : IDocumentViewerOptionsService
	{
		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x0600310C RID: 12556 RVA: 0x000C6DCA File Offset: 0x000C4FCA
		public IDocumentViewerOptions Default { get; }

		// Token: 0x0600310D RID: 12557 RVA: 0x000C6DD4 File Offset: 0x000C4FD4
		[ImportingConstructor]
		private DocumentViewerOptionsService(ITextViewOptionsGroupService textViewOptionsGroupService, IContentTypeRegistryService contentTypeRegistryService)
		{
			ITextViewOptionsGroup group = textViewOptionsGroupService.GetGroup("DocumentViewer");
			this.Default = new DocumentViewerOptions(group, contentTypeRegistryService.GetContentType("any"));
		}
	}
}
