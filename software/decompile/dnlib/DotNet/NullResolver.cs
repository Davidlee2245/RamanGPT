using System;

namespace dnlib.DotNet
{
	// Token: 0x020000FC RID: 252
	public sealed class NullResolver : IAssemblyResolver, IResolver, ITypeResolver, IMemberRefResolver
	{
		// Token: 0x06000D37 RID: 3383 RVA: 0x00021C36 File Offset: 0x0001FE36
		private NullResolver()
		{
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x00021C3E File Offset: 0x0001FE3E
		public AssemblyDef Resolve(IAssembly assembly, ModuleDef sourceModule)
		{
			return null;
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x00021C41 File Offset: 0x0001FE41
		public TypeDef Resolve(TypeRef typeRef, ModuleDef sourceModule)
		{
			return null;
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x00021C44 File Offset: 0x0001FE44
		public IMemberForwarded Resolve(MemberRef memberRef)
		{
			return null;
		}

		// Token: 0x0400040A RID: 1034
		public static readonly NullResolver Instance = new NullResolver();
	}
}
