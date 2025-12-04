using System;
using System.Runtime.InteropServices;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x0200023A RID: 570
	[ComVisible(true)]
	[Guid("68005D0F-B8E0-3B01-84D5-A11A94154942")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface ISymUnmanagedScope
	{
		// Token: 0x06001B7E RID: 7038
		void GetMethod(out ISymUnmanagedMethod pRetVal);

		// Token: 0x06001B7F RID: 7039
		void GetParent(out ISymUnmanagedScope pRetVal);

		// Token: 0x06001B80 RID: 7040
		void GetChildren([In] uint cChildren, out uint pcChildren, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] ISymUnmanagedScope[] children);

		// Token: 0x06001B81 RID: 7041
		void GetStartOffset(out uint pRetVal);

		// Token: 0x06001B82 RID: 7042
		void GetEndOffset(out uint pRetVal);

		// Token: 0x06001B83 RID: 7043
		void GetLocalCount(out uint pRetVal);

		// Token: 0x06001B84 RID: 7044
		void GetLocals([In] uint cLocals, out uint pcLocals, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] ISymUnmanagedVariable[] locals);

		// Token: 0x06001B85 RID: 7045
		void GetNamespaces([In] uint cNameSpaces, out uint pcNameSpaces, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] ISymUnmanagedNamespace[] namespaces);
	}
}
