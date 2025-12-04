using System;

namespace dnlib.DotNet
{
	// Token: 0x02000104 RID: 260
	[Flags]
	public enum PropertyAttributes : ushort
	{
		// Token: 0x04000446 RID: 1094
		SpecialName = 512,
		// Token: 0x04000447 RID: 1095
		RTSpecialName = 1024,
		// Token: 0x04000448 RID: 1096
		HasDefault = 4096
	}
}
