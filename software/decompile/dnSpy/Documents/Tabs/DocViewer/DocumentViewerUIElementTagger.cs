using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000625 RID: 1573
	internal sealed class DocumentViewerUIElementTagger : ITagger<IntraTextAdornmentTag>, IDocumentViewerUIElementTagger
	{
		// Token: 0x140000DA RID: 218
		// (add) Token: 0x0600303B RID: 12347 RVA: 0x000C3100 File Offset: 0x000C1300
		// (remove) Token: 0x0600303C RID: 12348 RVA: 0x000C3138 File Offset: 0x000C1338
		public event EventHandler<SnapshotSpanEventArgs> TagsChanged;

		// Token: 0x0600303D RID: 12349 RVA: 0x000C316D File Offset: 0x000C136D
		public DocumentViewerUIElementTagger(IDocumentViewerUIElementService documentViewerUIElementService)
		{
			if (documentViewerUIElementService == null)
			{
				throw new ArgumentNullException("documentViewerUIElementService");
			}
			this.documentViewerUIElementService = documentViewerUIElementService;
			documentViewerUIElementService.RegisterTagger(this);
		}

		// Token: 0x0600303E RID: 12350 RVA: 0x000C3192 File Offset: 0x000C1392
		public IEnumerable<ITagSpan<IntraTextAdornmentTag>> GetTags(NormalizedSnapshotSpanCollection spans)
		{
			return this.documentViewerUIElementService.GetTags(spans);
		}

		// Token: 0x0600303F RID: 12351 RVA: 0x000C31A0 File Offset: 0x000C13A0
		public void RefreshSpans(SnapshotSpanEventArgs e)
		{
			EventHandler<SnapshotSpanEventArgs> tagsChanged = this.TagsChanged;
			if (tagsChanged == null)
			{
				return;
			}
			tagsChanged(this, e);
		}

		// Token: 0x04001273 RID: 4723
		private readonly IDocumentViewerUIElementService documentViewerUIElementService;
	}
}
