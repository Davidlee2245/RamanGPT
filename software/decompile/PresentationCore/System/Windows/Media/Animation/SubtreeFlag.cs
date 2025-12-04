using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200078F RID: 1935
	[FriendAccessAllowed]
	[Flags]
	internal enum SubtreeFlag
	{
		// Token: 0x04002DC0 RID: 11712
		Reset = 1,
		// Token: 0x04002DC1 RID: 11713
		ProcessRoot = 2,
		// Token: 0x04002DC2 RID: 11714
		SkipSubtree = 4
	}
}
