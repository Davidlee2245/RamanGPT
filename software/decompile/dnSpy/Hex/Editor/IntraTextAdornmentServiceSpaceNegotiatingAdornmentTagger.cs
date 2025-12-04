using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Tagging;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000436 RID: 1078
	internal sealed class IntraTextAdornmentServiceSpaceNegotiatingAdornmentTagger : HexTagger<HexSpaceNegotiatingAdornmentTag>, IIntraTextAdornmentServiceSpaceNegotiatingAdornmentTagger
	{
		// Token: 0x140000A2 RID: 162
		// (add) Token: 0x06002429 RID: 9257 RVA: 0x00096DC4 File Offset: 0x00094FC4
		// (remove) Token: 0x0600242A RID: 9258 RVA: 0x00096DFC File Offset: 0x00094FFC
		public override event EventHandler<HexBufferSpanEventArgs> TagsChanged;

		// Token: 0x0600242B RID: 9259 RVA: 0x00096E31 File Offset: 0x00095031
		public IntraTextAdornmentServiceSpaceNegotiatingAdornmentTagger(HexIntraTextAdornmentService intraTextAdornmentService)
		{
			if (intraTextAdornmentService == null)
			{
				throw new ArgumentNullException("intraTextAdornmentService");
			}
			this.intraTextAdornmentService = intraTextAdornmentService;
			intraTextAdornmentService.RegisterTagger(this);
		}

		// Token: 0x0600242C RID: 9260 RVA: 0x00096E56 File Offset: 0x00095056
		public override IEnumerable<IHexTagSpan<HexSpaceNegotiatingAdornmentTag>> GetTags(NormalizedHexBufferSpanCollection spans)
		{
			return this.intraTextAdornmentService.GetTags(spans);
		}

		// Token: 0x0600242D RID: 9261 RVA: 0x00096E64 File Offset: 0x00095064
		public override IEnumerable<IHexTextTagSpan<HexSpaceNegotiatingAdornmentTag>> GetTags(HexTaggerContext context)
		{
			return this.intraTextAdornmentService.GetLineTags(context);
		}

		// Token: 0x0600242E RID: 9262 RVA: 0x00096E72 File Offset: 0x00095072
		public void RefreshSpans(HexBufferSpanEventArgs e)
		{
			EventHandler<HexBufferSpanEventArgs> tagsChanged = this.TagsChanged;
			if (tagsChanged == null)
			{
				return;
			}
			tagsChanged(this, e);
		}

		// Token: 0x04000E13 RID: 3603
		private readonly HexIntraTextAdornmentService intraTextAdornmentService;
	}
}
