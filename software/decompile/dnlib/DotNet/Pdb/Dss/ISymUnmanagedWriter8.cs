using System;
using System.Runtime.InteropServices;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x02000246 RID: 582
	[ComVisible(true)]
	[Guid("5BA52F3B-6BF8-40FC-B476-D39C529B331E")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface ISymUnmanagedWriter8 : ISymUnmanagedWriter7, ISymUnmanagedWriter6, ISymUnmanagedWriter5, ISymUnmanagedWriter4, ISymUnmanagedWriter3, ISymUnmanagedWriter2
	{
		// Token: 0x06001C42 RID: 7234
		void _VtblGap1_35();

		// Token: 0x06001C43 RID: 7235
		void UpdateSignature(Guid pdbId, uint stamp, uint age);

		// Token: 0x06001C44 RID: 7236
		void SetSourceServerData(IntPtr data, uint cData);

		// Token: 0x06001C45 RID: 7237
		void SetSourceLinkData(IntPtr data, uint cData);
	}
}
