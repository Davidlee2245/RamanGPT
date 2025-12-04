using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Tagging;

namespace dnSpy.Hex.Intellisense
{
	// Token: 0x02000376 RID: 886
	internal abstract class HexToolTipService
	{
		// Token: 0x06001E88 RID: 7816
		public abstract HexToolTipInfoCollection GetToolTipInfo(HexBufferPoint position);

		// Token: 0x06001E89 RID: 7817
		public abstract void SetActiveToolTip(HexToolTipInfoCollection collection);

		// Token: 0x06001E8A RID: 7818
		public abstract void RemoveActiveToolTip(HexToolTipInfoCollection collection);

		// Token: 0x06001E8B RID: 7819
		public abstract IEnumerable<IHexTagSpan<HexMarkerTag>> GetTags(NormalizedHexBufferSpanCollection spans);

		// Token: 0x06001E8C RID: 7820
		public abstract void RegisterTagger(IHexToolTipServiceTagger tagger);
	}
}
