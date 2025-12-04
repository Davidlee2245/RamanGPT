using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Tagging;

namespace dnSpy.Hex.Intellisense
{
	// Token: 0x0200037B RID: 891
	internal sealed class HexToolTipServiceTagger : HexTagger<HexMarkerTag>, IHexToolTipServiceTagger
	{
		// Token: 0x06001E97 RID: 7831 RVA: 0x0007747C File Offset: 0x0007567C
		public HexToolTipServiceTagger(HexToolTipService hexToolTipService)
		{
			if (hexToolTipService == null)
			{
				throw new ArgumentNullException("hexToolTipService");
			}
			this.hexToolTipService = hexToolTipService;
			hexToolTipService.RegisterTagger(this);
		}

		// Token: 0x14000095 RID: 149
		// (add) Token: 0x06001E98 RID: 7832 RVA: 0x000774A4 File Offset: 0x000756A4
		// (remove) Token: 0x06001E99 RID: 7833 RVA: 0x000774DC File Offset: 0x000756DC
		public override event EventHandler<HexBufferSpanEventArgs> TagsChanged;

		// Token: 0x06001E9A RID: 7834 RVA: 0x00077511 File Offset: 0x00075711
		public override IEnumerable<IHexTextTagSpan<HexMarkerTag>> GetTags(HexTaggerContext context)
		{
			yield break;
		}

		// Token: 0x06001E9B RID: 7835 RVA: 0x0007751A File Offset: 0x0007571A
		public override IEnumerable<IHexTagSpan<HexMarkerTag>> GetTags(NormalizedHexBufferSpanCollection spans)
		{
			return this.hexToolTipService.GetTags(spans);
		}

		// Token: 0x06001E9C RID: 7836 RVA: 0x00077528 File Offset: 0x00075728
		void IHexToolTipServiceTagger.RaiseTagsChanged(HexBufferSpan span)
		{
			EventHandler<HexBufferSpanEventArgs> tagsChanged = this.TagsChanged;
			if (tagsChanged == null)
			{
				return;
			}
			tagsChanged(this, new HexBufferSpanEventArgs(span));
		}

		// Token: 0x04000B1C RID: 2844
		private readonly HexToolTipService hexToolTipService;
	}
}
