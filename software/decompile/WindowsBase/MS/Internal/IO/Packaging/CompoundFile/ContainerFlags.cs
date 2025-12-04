using System;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000D7 RID: 215
	[FriendAccessAllowed]
	[Flags]
	internal enum ContainerFlags
	{
		// Token: 0x04000CF4 RID: 3316
		HostInBrowser = 1,
		// Token: 0x04000CF5 RID: 3317
		Writable = 2,
		// Token: 0x04000CF6 RID: 3318
		Metro = 8,
		// Token: 0x04000CF7 RID: 3319
		ExecuteInstrumentation = 16
	}
}
