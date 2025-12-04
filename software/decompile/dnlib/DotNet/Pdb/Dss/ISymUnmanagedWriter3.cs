using System;
using System.Runtime.InteropServices;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x02000241 RID: 577
	[ComVisible(true)]
	[Guid("12F1E02C-1E05-4B0E-9468-EBC9D1BB040F")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface ISymUnmanagedWriter3 : ISymUnmanagedWriter2
	{
		// Token: 0x06001C35 RID: 7221
		void _VtblGap1_27();

		// Token: 0x06001C36 RID: 7222
		void OpenMethod2(uint method, uint isect, uint offset);

		// Token: 0x06001C37 RID: 7223
		void Commit();
	}
}
