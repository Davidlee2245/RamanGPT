using System;
using System.Runtime.InteropServices;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x02000242 RID: 578
	[ComVisible(true)]
	[Guid("BC7E3F53-F458-4C23-9DBD-A189E6E96594")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface ISymUnmanagedWriter4 : ISymUnmanagedWriter3, ISymUnmanagedWriter2
	{
		// Token: 0x06001C38 RID: 7224
		void _VtblGap1_29();

		// Token: 0x06001C39 RID: 7225
		void GetDebugInfoWithPadding([In] [Out] ref IMAGE_DEBUG_DIRECTORY pIDD, uint cData, out uint pcData, IntPtr data);
	}
}
