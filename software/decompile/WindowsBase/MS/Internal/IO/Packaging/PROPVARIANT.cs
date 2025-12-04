using System;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000BD RID: 189
	[FriendAccessAllowed]
	internal struct PROPVARIANT
	{
		// Token: 0x04000C45 RID: 3141
		internal VARTYPE vt;

		// Token: 0x04000C46 RID: 3142
		internal ushort wReserved1;

		// Token: 0x04000C47 RID: 3143
		internal ushort wReserved2;

		// Token: 0x04000C48 RID: 3144
		internal ushort wReserved3;

		// Token: 0x04000C49 RID: 3145
		internal PropVariantUnion union;
	}
}
