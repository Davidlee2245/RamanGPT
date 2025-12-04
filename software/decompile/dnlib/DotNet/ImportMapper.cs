using System;

namespace dnlib.DotNet
{
	// Token: 0x020000C1 RID: 193
	public abstract class ImportMapper
	{
		// Token: 0x06000874 RID: 2164 RVA: 0x00015DDE File Offset: 0x00013FDE
		public virtual ITypeDefOrRef Map(ITypeDefOrRef source)
		{
			return null;
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x00015DE1 File Offset: 0x00013FE1
		public virtual IField Map(FieldDef source)
		{
			return null;
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x00015DE4 File Offset: 0x00013FE4
		public virtual IMethod Map(MethodDef source)
		{
			return null;
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x00015DE7 File Offset: 0x00013FE7
		public virtual MemberRef Map(MemberRef source)
		{
			return null;
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x00015DEA File Offset: 0x00013FEA
		public virtual TypeRef Map(Type source)
		{
			return null;
		}
	}
}
