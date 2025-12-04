using System;

namespace System.Xaml
{
	// Token: 0x02000036 RID: 54
	[Flags]
	internal enum BoolMemberBits
	{
		// Token: 0x040001EF RID: 495
		ReadOnly = 1,
		// Token: 0x040001F0 RID: 496
		WriteOnly = 2,
		// Token: 0x040001F1 RID: 497
		Event = 4,
		// Token: 0x040001F2 RID: 498
		Unknown = 8,
		// Token: 0x040001F3 RID: 499
		Ambient = 16,
		// Token: 0x040001F4 RID: 500
		ReadPublic = 32,
		// Token: 0x040001F5 RID: 501
		WritePublic = 64,
		// Token: 0x040001F6 RID: 502
		Default = 96,
		// Token: 0x040001F7 RID: 503
		Directive = 96,
		// Token: 0x040001F8 RID: 504
		AllValid = -65536
	}
}
