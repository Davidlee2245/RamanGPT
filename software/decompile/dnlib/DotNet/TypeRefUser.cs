using System;

namespace dnlib.DotNet
{
	// Token: 0x0200013A RID: 314
	public class TypeRefUser : TypeRef
	{
		// Token: 0x060011CC RID: 4556 RVA: 0x000306F2 File Offset: 0x0002E8F2
		public TypeRefUser(ModuleDef module, UTF8String name) : this(module, UTF8String.Empty, name)
		{
		}

		// Token: 0x060011CD RID: 4557 RVA: 0x00030701 File Offset: 0x0002E901
		public TypeRefUser(ModuleDef module, UTF8String @namespace, UTF8String name) : this(module, @namespace, name, null)
		{
		}

		// Token: 0x060011CE RID: 4558 RVA: 0x0003070D File Offset: 0x0002E90D
		public TypeRefUser(ModuleDef module, UTF8String @namespace, UTF8String name, IResolutionScope resolutionScope)
		{
			this.module = module;
			this.resolutionScope = resolutionScope;
			this.resolutionScope_isInitialized = true;
			this.name = name;
			this.@namespace = @namespace;
		}
	}
}
