using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x0200061D RID: 1565
	[Export(typeof(IDocumentViewerService))]
	[Export(typeof(IDocumentViewerServiceImpl))]
	internal sealed class DocumentViewerService : IDocumentViewerServiceImpl, IDocumentViewerService
	{
		// Token: 0x140000D7 RID: 215
		// (add) Token: 0x06003021 RID: 12321 RVA: 0x000C2C80 File Offset: 0x000C0E80
		// (remove) Token: 0x06003022 RID: 12322 RVA: 0x000C2CB8 File Offset: 0x000C0EB8
		public event EventHandler<DocumentViewerAddedEventArgs> Added;

		// Token: 0x140000D8 RID: 216
		// (add) Token: 0x06003023 RID: 12323 RVA: 0x000C2CF0 File Offset: 0x000C0EF0
		// (remove) Token: 0x06003024 RID: 12324 RVA: 0x000C2D28 File Offset: 0x000C0F28
		public event EventHandler<DocumentViewerRemovedEventArgs> Removed;

		// Token: 0x140000D9 RID: 217
		// (add) Token: 0x06003025 RID: 12325 RVA: 0x000C2D60 File Offset: 0x000C0F60
		// (remove) Token: 0x06003026 RID: 12326 RVA: 0x000C2D98 File Offset: 0x000C0F98
		public event EventHandler<DocumentViewerGotNewContentEventArgs> GotNewContent;

		// Token: 0x06003027 RID: 12327 RVA: 0x000C2DCD File Offset: 0x000C0FCD
		[ImportingConstructor]
		private DocumentViewerService([ImportMany] IEnumerable<Lazy<IDocumentViewerListener, IDocumentViewerListenerMetadata>> documentViewerListeners)
		{
			this.documentViewerListeners = (from a in documentViewerListeners
			orderby a.Metadata.Order
			select a).ToArray<Lazy<IDocumentViewerListener, IDocumentViewerListenerMetadata>>();
		}

		// Token: 0x06003028 RID: 12328 RVA: 0x000C2E08 File Offset: 0x000C1008
		private void NotifyListeners(DocumentViewerEventArgs e)
		{
			Lazy<IDocumentViewerListener, IDocumentViewerListenerMetadata>[] array = this.documentViewerListeners;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Value.OnEvent(e);
			}
		}

		// Token: 0x06003029 RID: 12329 RVA: 0x000C2E38 File Offset: 0x000C1038
		public void RaiseAddedEvent(IDocumentViewer documentViewer)
		{
			if (documentViewer == null)
			{
				throw new ArgumentNullException("documentViewer");
			}
			DocumentViewerAddedEventArgs e = new DocumentViewerAddedEventArgs(documentViewer);
			this.NotifyListeners(e);
			EventHandler<DocumentViewerAddedEventArgs> added = this.Added;
			if (added == null)
			{
				return;
			}
			added(this, e);
		}

		// Token: 0x0600302A RID: 12330 RVA: 0x000C2E74 File Offset: 0x000C1074
		public void RaiseRemovedEvent(IDocumentViewer documentViewer)
		{
			if (documentViewer == null)
			{
				throw new ArgumentNullException("documentViewer");
			}
			DocumentViewerRemovedEventArgs e = new DocumentViewerRemovedEventArgs(documentViewer);
			this.NotifyListeners(e);
			EventHandler<DocumentViewerRemovedEventArgs> removed = this.Removed;
			if (removed == null)
			{
				return;
			}
			removed(this, e);
		}

		// Token: 0x0600302B RID: 12331 RVA: 0x000C2EB0 File Offset: 0x000C10B0
		public void RaiseNewContentEvent(IDocumentViewer documentViewer, DocumentViewerContent content, IContentType contentType)
		{
			if (documentViewer == null)
			{
				throw new ArgumentNullException("documentViewer");
			}
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			DocumentViewerGotNewContentEventArgs e = new DocumentViewerGotNewContentEventArgs(documentViewer, content, contentType);
			this.NotifyListeners(e);
			EventHandler<DocumentViewerGotNewContentEventArgs> gotNewContent = this.GotNewContent;
			if (gotNewContent == null)
			{
				return;
			}
			gotNewContent(this, e);
		}

		// Token: 0x04001266 RID: 4710
		private readonly Lazy<IDocumentViewerListener, IDocumentViewerListenerMetadata>[] documentViewerListeners;
	}
}
