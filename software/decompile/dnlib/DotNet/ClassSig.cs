using System;

namespace dnlib.DotNet
{
	// Token: 0x02000142 RID: 322
	public sealed class ClassSig : ClassOrValueTypeSig
	{
		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06001212 RID: 4626 RVA: 0x00030B6D File Offset: 0x0002ED6D
		public override ElementType ElementType
		{
			get
			{
				return ElementType.Class;
			}
		}

		// Token: 0x06001213 RID: 4627 RVA: 0x00030B71 File Offset: 0x0002ED71
		public ClassSig(ITypeDefOrRef typeDefOrRef) : base(typeDefOrRef)
		{
		}
	}
}
