using System;

namespace dnlib.DotNet
{
	// Token: 0x020000C7 RID: 199
	public interface ITypeResolver
	{
		// Token: 0x060008D0 RID: 2256
		TypeDef Resolve(TypeRef typeRef, ModuleDef sourceModule);
	}
}
