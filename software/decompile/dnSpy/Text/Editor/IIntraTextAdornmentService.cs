using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000115 RID: 277
	internal interface IIntraTextAdornmentService
	{
		// Token: 0x06000906 RID: 2310
		IEnumerable<ITagSpan<SpaceNegotiatingAdornmentTag>> GetTags(NormalizedSnapshotSpanCollection spans);

		// Token: 0x06000907 RID: 2311
		void RegisterTagger(IIntraTextAdornmentServiceSpaceNegotiatingAdornmentTagger tagger);
	}
}
