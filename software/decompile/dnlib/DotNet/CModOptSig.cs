using System;

namespace dnlib.DotNet
{
	// Token: 0x02000151 RID: 337
	public sealed class CModOptSig : ModifierSig
	{
		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06001260 RID: 4704 RVA: 0x00030F76 File Offset: 0x0002F176
		public override ElementType ElementType
		{
			get
			{
				return ElementType.CModOpt;
			}
		}

		// Token: 0x06001261 RID: 4705 RVA: 0x00030F7A File Offset: 0x0002F17A
		public CModOptSig(ITypeDefOrRef modifier, TypeSig nextSig) : base(modifier, nextSig)
		{
		}
	}
}
