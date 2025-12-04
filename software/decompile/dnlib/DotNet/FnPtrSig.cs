using System;

namespace dnlib.DotNet
{
	// Token: 0x02000147 RID: 327
	public sealed class FnPtrSig : LeafSig
	{
		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x0600122B RID: 4651 RVA: 0x00030CBA File Offset: 0x0002EEBA
		public override ElementType ElementType
		{
			get
			{
				return ElementType.FnPtr;
			}
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x0600122C RID: 4652 RVA: 0x00030CBE File Offset: 0x0002EEBE
		public CallingConventionSig Signature
		{
			get
			{
				return this.signature;
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x0600122D RID: 4653 RVA: 0x00030CC6 File Offset: 0x0002EEC6
		public MethodSig MethodSig
		{
			get
			{
				return this.signature as MethodSig;
			}
		}

		// Token: 0x0600122E RID: 4654 RVA: 0x00030CD3 File Offset: 0x0002EED3
		public FnPtrSig(CallingConventionSig signature)
		{
			this.signature = signature;
		}

		// Token: 0x04000568 RID: 1384
		private readonly CallingConventionSig signature;
	}
}
