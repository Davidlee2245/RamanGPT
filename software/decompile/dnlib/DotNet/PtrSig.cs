using System;

namespace dnlib.DotNet
{
	// Token: 0x0200014A RID: 330
	public sealed class PtrSig : NonLeafSig
	{
		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x0600123E RID: 4670 RVA: 0x00030E17 File Offset: 0x0002F017
		public override ElementType ElementType
		{
			get
			{
				return ElementType.Ptr;
			}
		}

		// Token: 0x0600123F RID: 4671 RVA: 0x00030E1B File Offset: 0x0002F01B
		public PtrSig(TypeSig nextSig) : base(nextSig)
		{
		}
	}
}
