using System;

namespace dnlib.DotNet
{
	// Token: 0x02000061 RID: 97
	public class ClassLayoutUser : ClassLayout
	{
		// Token: 0x0600047A RID: 1146 RVA: 0x0000BF69 File Offset: 0x0000A169
		public ClassLayoutUser()
		{
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x0000BF71 File Offset: 0x0000A171
		public ClassLayoutUser(ushort packingSize, uint classSize)
		{
			this.packingSize = packingSize;
			this.classSize = classSize;
		}
	}
}
