using System;

namespace dnlib.DotNet
{
	// Token: 0x02000144 RID: 324
	public sealed class GenericVar : GenericSig
	{
		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x0600121F RID: 4639 RVA: 0x00030C52 File Offset: 0x0002EE52
		public override ElementType ElementType
		{
			get
			{
				return ElementType.Var;
			}
		}

		// Token: 0x06001220 RID: 4640 RVA: 0x00030C56 File Offset: 0x0002EE56
		public GenericVar(uint number) : base(true, number)
		{
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x00030C60 File Offset: 0x0002EE60
		public GenericVar(int number) : base(true, (uint)number)
		{
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x00030C6A File Offset: 0x0002EE6A
		public GenericVar(uint number, TypeDef genericParamProvider) : base(true, number, genericParamProvider)
		{
		}

		// Token: 0x06001223 RID: 4643 RVA: 0x00030C75 File Offset: 0x0002EE75
		public GenericVar(int number, TypeDef genericParamProvider) : base(true, (uint)number, genericParamProvider)
		{
		}
	}
}
