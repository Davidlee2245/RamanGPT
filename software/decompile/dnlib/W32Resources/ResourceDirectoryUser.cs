using System;
using dnlib.Utils;

namespace dnlib.W32Resources
{
	// Token: 0x02000008 RID: 8
	public class ResourceDirectoryUser : ResourceDirectory
	{
		// Token: 0x0600001A RID: 26 RVA: 0x00002230 File Offset: 0x00000430
		public ResourceDirectoryUser(ResourceName name) : base(name)
		{
			this.directories = new LazyList<ResourceDirectory>();
			this.data = new LazyList<ResourceData>();
		}
	}
}
