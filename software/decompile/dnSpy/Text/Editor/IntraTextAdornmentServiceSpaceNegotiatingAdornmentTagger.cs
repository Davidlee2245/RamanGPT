using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000112 RID: 274
	internal sealed class IntraTextAdornmentServiceSpaceNegotiatingAdornmentTagger : ITagger<SpaceNegotiatingAdornmentTag>, IIntraTextAdornmentServiceSpaceNegotiatingAdornmentTagger
	{
		// Token: 0x1400002B RID: 43
		// (add) Token: 0x060008FE RID: 2302 RVA: 0x00029124 File Offset: 0x00027324
		// (remove) Token: 0x060008FF RID: 2303 RVA: 0x0002915C File Offset: 0x0002735C
		public event EventHandler<SnapshotSpanEventArgs> TagsChanged;

		// Token: 0x06000900 RID: 2304 RVA: 0x00029191 File Offset: 0x00027391
		public IntraTextAdornmentServiceSpaceNegotiatingAdornmentTagger(IIntraTextAdornmentService intraTextAdornmentService)
		{
			if (intraTextAdornmentService == null)
			{
				throw new ArgumentNullException("intraTextAdornmentService");
			}
			this.intraTextAdornmentService = intraTextAdornmentService;
			intraTextAdornmentService.RegisterTagger(this);
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x000291B6 File Offset: 0x000273B6
		public IEnumerable<ITagSpan<SpaceNegotiatingAdornmentTag>> GetTags(NormalizedSnapshotSpanCollection spans)
		{
			return this.intraTextAdornmentService.GetTags(spans);
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x000291C4 File Offset: 0x000273C4
		public void RefreshSpans(SnapshotSpanEventArgs e)
		{
			EventHandler<SnapshotSpanEventArgs> tagsChanged = this.TagsChanged;
			if (tagsChanged == null)
			{
				return;
			}
			tagsChanged(this, e);
		}

		// Token: 0x040002F8 RID: 760
		private readonly IIntraTextAdornmentService intraTextAdornmentService;
	}
}
