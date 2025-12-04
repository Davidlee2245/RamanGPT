using System;
using System.Runtime.InteropServices;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x0200022D RID: 557
	[ComVisible(true)]
	[Guid("969708D2-05E5-4861-A3B0-96E473CDF63F")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface ISymUnmanagedDispose
	{
		// Token: 0x06001B36 RID: 6966
		[PreserveSig]
		int Destroy();
	}
}
