using System;
using System.Runtime.InteropServices;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x0200023C RID: 572
	[ComVisible(true)]
	[Guid("48B25ED8-5BAD-41bc-9CEE-CD62FABC74E9")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface ISymUnmanagedConstant
	{
		// Token: 0x06001B90 RID: 7056
		void GetName([In] uint cchName, out uint pcchName, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] char[] szName);

		// Token: 0x06001B91 RID: 7057
		void GetValue(out object pValue);

		// Token: 0x06001B92 RID: 7058
		[PreserveSig]
		int GetSignature([In] uint cSig, out uint pcSig, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [Out] byte[] sig);
	}
}
