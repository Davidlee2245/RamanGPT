using System;

namespace dnlib.W32Resources
{
	// Token: 0x0200000C RID: 12
	public abstract class Win32Resources : IDisposable
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600003A RID: 58
		// (set) Token: 0x0600003B RID: 59
		public abstract ResourceDirectory Root { get; set; }

		// Token: 0x0600003C RID: 60 RVA: 0x00002718 File Offset: 0x00000918
		public ResourceDirectory Find(ResourceName type)
		{
			ResourceDirectory root = this.Root;
			if (root == null)
			{
				return null;
			}
			return root.FindDirectory(type);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002738 File Offset: 0x00000938
		public ResourceDirectory Find(ResourceName type, ResourceName name)
		{
			ResourceDirectory resourceDirectory = this.Find(type);
			if (resourceDirectory == null)
			{
				return null;
			}
			return resourceDirectory.FindDirectory(name);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x0000275C File Offset: 0x0000095C
		public ResourceData Find(ResourceName type, ResourceName name, ResourceName langId)
		{
			ResourceDirectory resourceDirectory = this.Find(type, name);
			if (resourceDirectory == null)
			{
				return null;
			}
			return resourceDirectory.FindData(langId);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000277E File Offset: 0x0000097E
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0000278D File Offset: 0x0000098D
		protected virtual void Dispose(bool disposing)
		{
			if (!disposing)
			{
				return;
			}
			this.Root = null;
		}
	}
}
