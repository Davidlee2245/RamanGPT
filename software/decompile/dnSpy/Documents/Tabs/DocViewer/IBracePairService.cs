using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005F7 RID: 1527
	internal interface IBracePairService
	{
		// Token: 0x06002F09 RID: 12041
		void SetBracePairCollection(BracePairCollection bracePairCollection);

		// Token: 0x06002F0A RID: 12042
		void SetBracePairViewTagger(BracePairViewTagger tagger);

		// Token: 0x06002F0B RID: 12043
		IEnumerable<ITagSpan<IBracePairTag>> GetTags(NormalizedSnapshotSpanCollection spans);
	}
}
