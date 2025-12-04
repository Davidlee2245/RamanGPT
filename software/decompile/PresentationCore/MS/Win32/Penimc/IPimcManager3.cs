using System;
using System.Runtime.InteropServices;

namespace MS.Win32.Penimc
{
	// Token: 0x02000081 RID: 129
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("BD2C38C2-E064-41D0-A999-940F526219C2")]
	[ComImport]
	internal interface IPimcManager3
	{
		// Token: 0x0600013E RID: 318
		void GetTabletCount(out uint count);

		// Token: 0x0600013F RID: 319
		void GetTablet(uint tablet, out IPimcTablet3 IPimcTablet);
	}
}
