using System;
using System.Runtime.InteropServices;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x0200023B RID: 571
	[ComVisible(true)]
	[Guid("AE932FBA-3FD8-4dba-8232-30A2309B02DB")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface ISymUnmanagedScope2 : ISymUnmanagedScope
	{
		// Token: 0x06001B86 RID: 7046
		void GetMethod(out ISymUnmanagedMethod pRetVal);

		// Token: 0x06001B87 RID: 7047
		void GetParent(out ISymUnmanagedScope pRetVal);

		// Token: 0x06001B88 RID: 7048
		void GetChildren([In] uint cChildren, out uint pcChildren, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] ISymUnmanagedScope[] children);

		// Token: 0x06001B89 RID: 7049
		void GetStartOffset(out uint pRetVal);

		// Token: 0x06001B8A RID: 7050
		void GetEndOffset(out uint pRetVal);

		// Token: 0x06001B8B RID: 7051
		void GetLocalCount(out uint pRetVal);

		// Token: 0x06001B8C RID: 7052
		void GetLocals([In] uint cLocals, out uint pcLocals, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] ISymUnmanagedVariable[] locals);

		// Token: 0x06001B8D RID: 7053
		void GetNamespaces([In] uint cNameSpaces, out uint pcNameSpaces, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] ISymUnmanagedNamespace[] namespaces);

		// Token: 0x06001B8E RID: 7054
		uint GetConstantCount();

		// Token: 0x06001B8F RID: 7055
		void GetConstants([In] uint cConstants, out uint pcConstants, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [Out] ISymUnmanagedConstant[] constants);
	}
}
