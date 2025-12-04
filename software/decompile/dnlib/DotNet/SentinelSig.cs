using System;

namespace dnlib.DotNet
{
	// Token: 0x02000146 RID: 326
	public sealed class SentinelSig : LeafSig
	{
		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06001229 RID: 4649 RVA: 0x00030CAE File Offset: 0x0002EEAE
		public override ElementType ElementType
		{
			get
			{
				return ElementType.Sentinel;
			}
		}
	}
}
