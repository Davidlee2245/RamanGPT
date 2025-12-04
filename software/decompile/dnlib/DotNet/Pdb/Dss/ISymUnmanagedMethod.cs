using System;
using System.Runtime.InteropServices;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x02000235 RID: 565
	[ComVisible(true)]
	[Guid("B62B923C-B500-3158-A543-24F307A8B7E1")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface ISymUnmanagedMethod
	{
		// Token: 0x06001B60 RID: 7008
		void GetToken(out uint pToken);

		// Token: 0x06001B61 RID: 7009
		void GetSequencePointCount(out uint pRetVal);

		// Token: 0x06001B62 RID: 7010
		void GetRootScope(out ISymUnmanagedScope pRetVal);

		// Token: 0x06001B63 RID: 7011
		void GetScopeFromOffset([In] uint offset, out ISymUnmanagedScope pRetVal);

		// Token: 0x06001B64 RID: 7012
		void GetOffset([In] ISymUnmanagedDocument document, [In] uint line, [In] uint column, out uint pRetVal);

		// Token: 0x06001B65 RID: 7013
		void GetRanges([In] ISymUnmanagedDocument document, [In] uint line, [In] uint column, [In] uint cRanges, out uint pcRanges, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] [In] [Out] int[] ranges);

		// Token: 0x06001B66 RID: 7014
		void GetParameters([In] uint cParams, out uint pcParams, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] ISymUnmanagedVariable[] parameters);

		// Token: 0x06001B67 RID: 7015
		void GetNamespace(out ISymUnmanagedNamespace pRetVal);

		// Token: 0x06001B68 RID: 7016
		void GetSourceStartEnd([In] ISymUnmanagedDocument[] docs, [In] int[] lines, [In] int[] columns, out bool pRetVal);

		// Token: 0x06001B69 RID: 7017
		void GetSequencePoints([In] uint cPoints, out uint pcPoints, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] int[] offsets, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] ISymUnmanagedDocument[] documents, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] int[] lines, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] int[] columns, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] int[] endLines, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] int[] endColumns);
	}
}
