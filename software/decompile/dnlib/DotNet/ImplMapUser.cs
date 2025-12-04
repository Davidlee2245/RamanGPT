using System;

namespace dnlib.DotNet
{
	// Token: 0x020000BE RID: 190
	public class ImplMapUser : ImplMap
	{
		// Token: 0x06000870 RID: 2160 RVA: 0x00015D46 File Offset: 0x00013F46
		public ImplMapUser()
		{
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x00015D4E File Offset: 0x00013F4E
		public ImplMapUser(ModuleRef scope, UTF8String name, PInvokeAttributes flags)
		{
			this.module = scope;
			this.name = name;
			this.attributes = (int)flags;
		}
	}
}
