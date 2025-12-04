using System;

namespace dnlib.DotNet
{
	// Token: 0x02000141 RID: 321
	public sealed class ValueTypeSig : ClassOrValueTypeSig
	{
		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06001210 RID: 4624 RVA: 0x00030B60 File Offset: 0x0002ED60
		public override ElementType ElementType
		{
			get
			{
				return ElementType.ValueType;
			}
		}

		// Token: 0x06001211 RID: 4625 RVA: 0x00030B64 File Offset: 0x0002ED64
		public ValueTypeSig(ITypeDefOrRef typeDefOrRef) : base(typeDefOrRef)
		{
		}
	}
}
