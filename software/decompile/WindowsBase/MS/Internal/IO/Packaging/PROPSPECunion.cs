using System;
using System.Runtime.InteropServices;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000C5 RID: 197
	[FriendAccessAllowed]
	[StructLayout(LayoutKind.Explicit)]
	internal struct PROPSPECunion
	{
		// Token: 0x04000C8C RID: 3212
		[FieldOffset(0)]
		internal IntPtr name;

		// Token: 0x04000C8D RID: 3213
		[FieldOffset(0)]
		internal uint propId;
	}
}
