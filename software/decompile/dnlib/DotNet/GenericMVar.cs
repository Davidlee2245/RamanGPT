using System;

namespace dnlib.DotNet
{
	// Token: 0x02000145 RID: 325
	public sealed class GenericMVar : GenericSig
	{
		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06001224 RID: 4644 RVA: 0x00030C80 File Offset: 0x0002EE80
		public override ElementType ElementType
		{
			get
			{
				return ElementType.MVar;
			}
		}

		// Token: 0x06001225 RID: 4645 RVA: 0x00030C84 File Offset: 0x0002EE84
		public GenericMVar(uint number) : base(false, number)
		{
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x00030C8E File Offset: 0x0002EE8E
		public GenericMVar(int number) : base(false, (uint)number)
		{
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x00030C98 File Offset: 0x0002EE98
		public GenericMVar(uint number, MethodDef genericParamProvider) : base(false, number, genericParamProvider)
		{
		}

		// Token: 0x06001228 RID: 4648 RVA: 0x00030CA3 File Offset: 0x0002EEA3
		public GenericMVar(int number, MethodDef genericParamProvider) : base(false, (uint)number, genericParamProvider)
		{
		}
	}
}
