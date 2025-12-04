using System;
using System.Runtime.InteropServices;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x02000231 RID: 561
	[ComVisible(true)]
	[Guid("6151CAD9-E1EE-437A-A808-F64838C0D046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface ISymUnmanagedReader3 : ISymUnmanagedReader2, ISymUnmanagedReader
	{
		// Token: 0x06001B4D RID: 6989
		void _VtblGap1_20();

		// Token: 0x06001B4E RID: 6990
		void GetSymAttributeByVersion(uint token, uint version, [MarshalAs(UnmanagedType.LPWStr)] string name, uint cBuffer, out uint pcBuffer, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] [In] [Out] byte[] buffer);

		// Token: 0x06001B4F RID: 6991
		void GetSymAttributeByVersionPreRemap(int methodToken, int version, [MarshalAs(UnmanagedType.LPWStr)] string name, int cBuffer, out int pcBuffer, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] [In] [Out] byte[] buffer);
	}
}
