using System;

namespace MS.Internal.Interop
{
	// Token: 0x02000091 RID: 145
	[Flags]
	internal enum KF_FLAG : uint
	{
		// Token: 0x04000A06 RID: 2566
		DEFAULT = 0U,
		// Token: 0x04000A07 RID: 2567
		CREATE = 32768U,
		// Token: 0x04000A08 RID: 2568
		DONT_VERIFY = 16384U,
		// Token: 0x04000A09 RID: 2569
		DONT_UNEXPAND = 8192U,
		// Token: 0x04000A0A RID: 2570
		NO_ALIAS = 4096U,
		// Token: 0x04000A0B RID: 2571
		INIT = 2048U,
		// Token: 0x04000A0C RID: 2572
		DEFAULT_PATH = 1024U,
		// Token: 0x04000A0D RID: 2573
		NOT_PARENT_RELATIVE = 512U,
		// Token: 0x04000A0E RID: 2574
		SIMPLE_IDLIST = 256U,
		// Token: 0x04000A0F RID: 2575
		ALIAS_ONLY = 2147483648U
	}
}
