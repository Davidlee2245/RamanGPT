using System;

namespace dnlib.W32Resources
{
	// Token: 0x0200000A RID: 10
	public abstract class ResourceDirectoryEntry
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000023 RID: 35 RVA: 0x0000256C File Offset: 0x0000076C
		// (set) Token: 0x06000024 RID: 36 RVA: 0x00002574 File Offset: 0x00000774
		public ResourceName Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x0000257D File Offset: 0x0000077D
		protected ResourceDirectoryEntry(ResourceName name)
		{
			this.name = name;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x0000258C File Offset: 0x0000078C
		public override string ToString()
		{
			return this.name.ToString();
		}

		// Token: 0x04000011 RID: 17
		private ResourceName name;
	}
}
