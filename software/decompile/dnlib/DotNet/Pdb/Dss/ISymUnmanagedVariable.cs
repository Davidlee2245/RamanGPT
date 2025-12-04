using System;
using System.Runtime.InteropServices;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x02000238 RID: 568
	[ComVisible(true)]
	[Guid("9F60EEBE-2D9A-3F7C-BF58-80BC991C60BB")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface ISymUnmanagedVariable
	{
		// Token: 0x06001B72 RID: 7026
		void GetName([In] uint cchName, out uint pcchName, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] char[] szName);

		// Token: 0x06001B73 RID: 7027
		void GetAttributes(out uint pRetVal);

		// Token: 0x06001B74 RID: 7028
		void GetSignature([In] uint cSig, out uint pcSig, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] byte[] sig);

		// Token: 0x06001B75 RID: 7029
		void GetAddressKind(out uint pRetVal);

		// Token: 0x06001B76 RID: 7030
		void GetAddressField1(out uint pRetVal);

		// Token: 0x06001B77 RID: 7031
		void GetAddressField2(out uint pRetVal);

		// Token: 0x06001B78 RID: 7032
		void GetAddressField3(out uint pRetVal);

		// Token: 0x06001B79 RID: 7033
		void GetStartOffset(out uint pRetVal);

		// Token: 0x06001B7A RID: 7034
		void GetEndOffset(out uint pRetVal);
	}
}
