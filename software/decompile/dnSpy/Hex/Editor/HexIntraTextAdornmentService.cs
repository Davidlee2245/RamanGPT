using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Tagging;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000439 RID: 1081
	internal abstract class HexIntraTextAdornmentService
	{
		// Token: 0x06002433 RID: 9267
		public abstract IEnumerable<IHexTagSpan<HexSpaceNegotiatingAdornmentTag>> GetTags(NormalizedHexBufferSpanCollection spans);

		// Token: 0x06002434 RID: 9268
		public abstract IEnumerable<IHexTextTagSpan<HexSpaceNegotiatingAdornmentTag>> GetLineTags(HexTaggerContext context);

		// Token: 0x06002435 RID: 9269
		public abstract void RegisterTagger(IIntraTextAdornmentServiceSpaceNegotiatingAdornmentTagger tagger);
	}
}
