using System;

namespace dnlib.DotNet
{
	// Token: 0x0200014B RID: 331
	public sealed class ByRefSig : NonLeafSig
	{
		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06001240 RID: 4672 RVA: 0x00030E24 File Offset: 0x0002F024
		public override ElementType ElementType
		{
			get
			{
				return ElementType.ByRef;
			}
		}

		// Token: 0x06001241 RID: 4673 RVA: 0x00030E28 File Offset: 0x0002F028
		public ByRefSig(TypeSig nextSig) : base(nextSig)
		{
		}
	}
}
