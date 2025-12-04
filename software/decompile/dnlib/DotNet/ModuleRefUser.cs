using System;

namespace dnlib.DotNet
{
	// Token: 0x020000F9 RID: 249
	public class ModuleRefUser : ModuleRef
	{
		// Token: 0x06000D31 RID: 3377 RVA: 0x00021AEE File Offset: 0x0001FCEE
		public ModuleRefUser(ModuleDef module) : this(module, UTF8String.Empty)
		{
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x00021AFC File Offset: 0x0001FCFC
		public ModuleRefUser(ModuleDef module, UTF8String name)
		{
			this.module = module;
			this.name = name;
		}
	}
}
