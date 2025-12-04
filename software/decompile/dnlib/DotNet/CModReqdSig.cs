using System;

namespace dnlib.DotNet
{
	// Token: 0x02000150 RID: 336
	public sealed class CModReqdSig : ModifierSig
	{
		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x0600125E RID: 4702 RVA: 0x00030F68 File Offset: 0x0002F168
		public override ElementType ElementType
		{
			get
			{
				return ElementType.CModReqd;
			}
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x00030F6C File Offset: 0x0002F16C
		public CModReqdSig(ITypeDefOrRef modifier, TypeSig nextSig) : base(modifier, nextSig)
		{
		}
	}
}
