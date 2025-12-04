using System;

namespace dnlib.DotNet
{
	// Token: 0x0200007E RID: 126
	public class ExportedTypeUser : ExportedType
	{
		// Token: 0x06000602 RID: 1538 RVA: 0x0000F32D File Offset: 0x0000D52D
		public ExportedTypeUser(ModuleDef module)
		{
			this.module = module;
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0000F33C File Offset: 0x0000D53C
		public ExportedTypeUser(ModuleDef module, uint typeDefId, UTF8String typeNamespace, UTF8String typeName, TypeAttributes flags, IImplementation implementation)
		{
			this.module = module;
			this.typeDefId = typeDefId;
			this.typeName = typeName;
			this.typeNamespace = typeNamespace;
			this.attributes = (int)flags;
			this.implementation = implementation;
			this.implementation_isInitialized = true;
		}
	}
}
