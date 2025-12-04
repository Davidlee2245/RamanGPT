using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs.DocViewer;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000616 RID: 1558
	[ExportDocumentViewerListener]
	internal sealed class HighlightReferencesDocumentViewerListener : IDocumentViewerListener
	{
		// Token: 0x06002FD5 RID: 12245 RVA: 0x000C1A2C File Offset: 0x000BFC2C
		[ImportingConstructor]
		private HighlightReferencesDocumentViewerListener([ImportMany] Lazy<IDocumentViewerReferenceEnablerProvider, IDocumentViewerReferenceEnablerProviderMetadata>[] documentViewerReferenceEnablerProviders)
		{
			this.documentViewerReferenceEnablerProviders = new Dictionary<string, Lazy<IDocumentViewerReferenceEnablerProvider, IDocumentViewerReferenceEnablerProviderMetadata>>(documentViewerReferenceEnablerProviders.Length, StringComparer.Ordinal);
			foreach (Lazy<IDocumentViewerReferenceEnablerProvider, IDocumentViewerReferenceEnablerProviderMetadata> lazy in documentViewerReferenceEnablerProviders)
			{
				string id = lazy.Metadata.Id;
				if (id != null && !this.documentViewerReferenceEnablerProviders.ContainsKey(id))
				{
					this.documentViewerReferenceEnablerProviders.Add(id, lazy);
				}
			}
		}

		// Token: 0x06002FD6 RID: 12246 RVA: 0x000C1A90 File Offset: 0x000BFC90
		public void OnEvent(DocumentViewerEventArgs e)
		{
			if (e.EventType == DocumentViewerEvent.Added)
			{
				DocumentViewerHighlightReferencesTagger.OnDocumentViewerCreated(e.DocumentViewer, this.documentViewerReferenceEnablerProviders);
			}
		}

		// Token: 0x04001246 RID: 4678
		private readonly Dictionary<string, Lazy<IDocumentViewerReferenceEnablerProvider, IDocumentViewerReferenceEnablerProviderMetadata>> documentViewerReferenceEnablerProviders;
	}
}
