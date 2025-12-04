using System;
using System.Runtime.InteropServices;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x02000233 RID: 563
	[ComVisible(true)]
	[Guid("6576C987-7E8D-4298-A6E1-6F9783165F07")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface ISymUnmanagedReader5 : ISymUnmanagedReader4, ISymUnmanagedReader3, ISymUnmanagedReader2, ISymUnmanagedReader
	{
		// Token: 0x06001B54 RID: 6996
		void _VtblGap1_25();

		// Token: 0x06001B55 RID: 6997
		void GetPortableDebugMetadataByVersion(uint version, out IntPtr pMetadata, out uint pcMetadata);
	}
}
