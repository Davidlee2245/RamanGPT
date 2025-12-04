using System;

namespace dnlib.DotNet
{
	// Token: 0x02000086 RID: 134
	public class FileDefUser : FileDef
	{
		// Token: 0x060006A9 RID: 1705 RVA: 0x00010390 File Offset: 0x0000E590
		public FileDefUser()
		{
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x00010398 File Offset: 0x0000E598
		public FileDefUser(UTF8String name, FileAttributes flags, byte[] hashValue)
		{
			this.name = name;
			this.attributes = (int)flags;
			this.hashValue = hashValue;
		}
	}
}
