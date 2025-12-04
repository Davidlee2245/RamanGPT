using System;
using System.Threading;

namespace dnlib.W32Resources
{
	// Token: 0x0200000D RID: 13
	public class Win32ResourcesUser : Win32Resources
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000042 RID: 66 RVA: 0x000027A2 File Offset: 0x000009A2
		// (set) Token: 0x06000043 RID: 67 RVA: 0x000027AA File Offset: 0x000009AA
		public override ResourceDirectory Root
		{
			get
			{
				return this.root;
			}
			set
			{
				Interlocked.Exchange<ResourceDirectory>(ref this.root, value);
			}
		}

		// Token: 0x04000014 RID: 20
		private ResourceDirectory root = new ResourceDirectoryUser(new ResourceName("root"));
	}
}
