using System;

namespace dnlib.DotNet
{
	// Token: 0x02000152 RID: 338
	public sealed class PinnedSig : NonLeafSig
	{
		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06001262 RID: 4706 RVA: 0x00030F84 File Offset: 0x0002F184
		public override ElementType ElementType
		{
			get
			{
				return ElementType.Pinned;
			}
		}

		// Token: 0x06001263 RID: 4707 RVA: 0x00030F88 File Offset: 0x0002F188
		public PinnedSig(TypeSig nextSig) : base(nextSig)
		{
		}
	}
}
