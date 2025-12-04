using System;
using System.Runtime.InteropServices;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x02000232 RID: 562
	[ComVisible(true)]
	[Guid("E65C58B7-2948-434D-8A6D-481740A00C16")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface ISymUnmanagedReader4 : ISymUnmanagedReader3, ISymUnmanagedReader2, ISymUnmanagedReader
	{
		// Token: 0x06001B50 RID: 6992
		void _VtblGap1_22();

		// Token: 0x06001B51 RID: 6993
		[PreserveSig]
		int MatchesModule(Guid guid, uint stamp, uint age, [MarshalAs(UnmanagedType.Bool)] out bool result);

		// Token: 0x06001B52 RID: 6994
		void GetPortableDebugMetadata(out IntPtr pMetadata, out uint pcMetadata);

		// Token: 0x06001B53 RID: 6995
		[PreserveSig]
		int GetSourceServerData(out IntPtr data, out int pcData);
	}
}
