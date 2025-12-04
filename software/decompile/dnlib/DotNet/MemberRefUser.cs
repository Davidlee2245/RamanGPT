using System;

namespace dnlib.DotNet
{
	// Token: 0x020000E0 RID: 224
	public class MemberRefUser : MemberRef
	{
		// Token: 0x060009F0 RID: 2544 RVA: 0x0001A61B File Offset: 0x0001881B
		public MemberRefUser(ModuleDef module)
		{
			this.module = module;
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x0001A62A File Offset: 0x0001882A
		public MemberRefUser(ModuleDef module, UTF8String name)
		{
			this.module = module;
			this.name = name;
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x0001A640 File Offset: 0x00018840
		public MemberRefUser(ModuleDef module, UTF8String name, FieldSig sig) : this(module, name, sig, null)
		{
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x0001A64C File Offset: 0x0001884C
		public MemberRefUser(ModuleDef module, UTF8String name, FieldSig sig, IMemberRefParent @class)
		{
			this.module = module;
			this.name = name;
			this.@class = @class;
			this.signature = sig;
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x0001A671 File Offset: 0x00018871
		public MemberRefUser(ModuleDef module, UTF8String name, MethodSig sig) : this(module, name, sig, null)
		{
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x0001A67D File Offset: 0x0001887D
		public MemberRefUser(ModuleDef module, UTF8String name, MethodSig sig, IMemberRefParent @class)
		{
			this.module = module;
			this.name = name;
			this.@class = @class;
			this.signature = sig;
		}
	}
}
