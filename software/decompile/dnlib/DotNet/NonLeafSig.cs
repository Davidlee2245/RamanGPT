using System;

namespace dnlib.DotNet
{
	// Token: 0x02000149 RID: 329
	public abstract class NonLeafSig : TypeSig
	{
		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x0600123C RID: 4668 RVA: 0x00030E00 File Offset: 0x0002F000
		public sealed override TypeSig Next
		{
			get
			{
				return this.nextSig;
			}
		}

		// Token: 0x0600123D RID: 4669 RVA: 0x00030E08 File Offset: 0x0002F008
		protected NonLeafSig(TypeSig nextSig)
		{
			this.nextSig = nextSig;
		}

		// Token: 0x0400056B RID: 1387
		private readonly TypeSig nextSig;
	}
}
