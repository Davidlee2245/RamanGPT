using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000628 RID: 1576
	internal interface IDocumentViewerUIElementService
	{
		// Token: 0x06003043 RID: 12355
		void SetData(DocumentViewerUIElementCollection collection);

		// Token: 0x06003044 RID: 12356
		void RegisterTagger(IDocumentViewerUIElementTagger tagger);

		// Token: 0x06003045 RID: 12357
		IEnumerable<ITagSpan<IntraTextAdornmentTag>> GetTags(NormalizedSnapshotSpanCollection spans);
	}
}
