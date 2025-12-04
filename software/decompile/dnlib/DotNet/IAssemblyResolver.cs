using System;

namespace dnlib.DotNet
{
	// Token: 0x02000095 RID: 149
	public interface IAssemblyResolver
	{
		// Token: 0x060007C3 RID: 1987
		AssemblyDef Resolve(IAssembly assembly, ModuleDef sourceModule);
	}
}
