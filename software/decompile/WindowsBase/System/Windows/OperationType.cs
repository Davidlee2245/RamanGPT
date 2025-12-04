using System;
using MS.Internal.WindowsBase;

namespace System.Windows
{
	// Token: 0x0200014A RID: 330
	[FriendAccessAllowed]
	internal enum OperationType : byte
	{
		// Token: 0x040011B1 RID: 4529
		Unknown,
		// Token: 0x040011B2 RID: 4530
		AddChild,
		// Token: 0x040011B3 RID: 4531
		RemoveChild,
		// Token: 0x040011B4 RID: 4532
		Inherit,
		// Token: 0x040011B5 RID: 4533
		ChangeMutableDefaultValue
	}
}
