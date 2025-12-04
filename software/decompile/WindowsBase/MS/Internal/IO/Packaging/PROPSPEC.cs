using System;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000C6 RID: 198
	[FriendAccessAllowed]
	internal struct PROPSPEC
	{
		// Token: 0x04000C8E RID: 3214
		internal uint propType;

		// Token: 0x04000C8F RID: 3215
		internal PROPSPECunion union;
	}
}
