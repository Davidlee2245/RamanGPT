using System;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x02000050 RID: 80
	[FriendAccessAllowed]
	[Flags]
	internal enum ShutDownEvents : ushort
	{
		// Token: 0x0400089D RID: 2205
		DomainUnload = 1,
		// Token: 0x0400089E RID: 2206
		ProcessExit = 2,
		// Token: 0x0400089F RID: 2207
		DispatcherShutdown = 4,
		// Token: 0x040008A0 RID: 2208
		AppDomain = 3,
		// Token: 0x040008A1 RID: 2209
		All = 7
	}
}
