using System;
using MS.Internal.WindowsBase;

namespace MS.Internal.KnownBoxes
{
	// Token: 0x02000083 RID: 131
	[FriendAccessAllowed]
	internal static class BooleanBoxes
	{
		// Token: 0x06000528 RID: 1320 RVA: 0x00035BA8 File Offset: 0x000341A8
		internal static object Box(bool value)
		{
			if (value)
			{
				return BooleanBoxes.TrueBox;
			}
			return BooleanBoxes.FalseBox;
		}

		// Token: 0x04000984 RID: 2436
		internal static object TrueBox = true;

		// Token: 0x04000985 RID: 2437
		internal static object FalseBox = false;
	}
}
