using System;

namespace dnlib.DotNet
{
	// Token: 0x020000D0 RID: 208
	public class ManifestResourceUser : ManifestResource
	{
		// Token: 0x060008FF RID: 2303 RVA: 0x00018009 File Offset: 0x00016209
		public ManifestResourceUser()
		{
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x00018011 File Offset: 0x00016211
		public ManifestResourceUser(UTF8String name, IImplementation implementation) : this(name, implementation, (ManifestResourceAttributes)0U)
		{
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x0001801C File Offset: 0x0001621C
		public ManifestResourceUser(UTF8String name, IImplementation implementation, ManifestResourceAttributes flags) : this(name, implementation, flags, 0U)
		{
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x00018028 File Offset: 0x00016228
		public ManifestResourceUser(UTF8String name, IImplementation implementation, ManifestResourceAttributes flags, uint offset)
		{
			this.name = name;
			this.implementation = implementation;
			this.attributes = (int)flags;
			this.offset = offset;
		}
	}
}
