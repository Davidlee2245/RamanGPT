using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020003A5 RID: 933
	internal static class HandoffBehaviorEnum
	{
		// Token: 0x060026B6 RID: 9910 RVA: 0x0010208A File Offset: 0x0010068A
		[FriendAccessAllowed]
		internal static bool IsDefined(HandoffBehavior handoffBehavior)
		{
			return handoffBehavior >= HandoffBehavior.SnapshotAndReplace && handoffBehavior <= HandoffBehavior.Compose;
		}
	}
}
