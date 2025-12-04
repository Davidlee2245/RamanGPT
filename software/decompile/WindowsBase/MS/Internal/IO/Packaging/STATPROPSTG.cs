using System;
using System.Runtime.InteropServices;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000BB RID: 187
	internal struct STATPROPSTG
	{
		// Token: 0x04000C3B RID: 3131
		[MarshalAs(UnmanagedType.LPWStr)]
		private string lpwstrName;

		// Token: 0x04000C3C RID: 3132
		private uint propid;

		// Token: 0x04000C3D RID: 3133
		private VARTYPE vt;
	}
}
