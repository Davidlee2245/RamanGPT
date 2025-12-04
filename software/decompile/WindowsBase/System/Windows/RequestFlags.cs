using System;
using MS.Internal.WindowsBase;

namespace System.Windows
{
	// Token: 0x02000145 RID: 325
	[FriendAccessAllowed]
	internal enum RequestFlags
	{
		// Token: 0x0400118E RID: 4494
		FullyResolved,
		// Token: 0x0400118F RID: 4495
		AnimationBaseValue,
		// Token: 0x04001190 RID: 4496
		CoercionBaseValue,
		// Token: 0x04001191 RID: 4497
		DeferredReferences = 4,
		// Token: 0x04001192 RID: 4498
		SkipDefault = 8,
		// Token: 0x04001193 RID: 4499
		RawEntry = 16
	}
}
