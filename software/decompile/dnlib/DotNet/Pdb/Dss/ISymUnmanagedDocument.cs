using System;
using System.Runtime.InteropServices;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x02000234 RID: 564
	[ComVisible(true)]
	[Guid("40DE4037-7C81-3E1E-B022-AE1ABFF2CA08")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface ISymUnmanagedDocument
	{
		// Token: 0x06001B56 RID: 6998
		void GetURL([In] uint cchUrl, out uint pcchUrl, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] char[] szUrl);

		// Token: 0x06001B57 RID: 6999
		void GetDocumentType(out Guid pRetVal);

		// Token: 0x06001B58 RID: 7000
		void GetLanguage(out Guid pRetVal);

		// Token: 0x06001B59 RID: 7001
		void GetLanguageVendor(out Guid pRetVal);

		// Token: 0x06001B5A RID: 7002
		void GetCheckSumAlgorithmId(out Guid pRetVal);

		// Token: 0x06001B5B RID: 7003
		void GetCheckSum([In] uint cData, out uint pcData, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] byte[] data);

		// Token: 0x06001B5C RID: 7004
		void FindClosestLine([In] uint line, out uint pRetVal);

		// Token: 0x06001B5D RID: 7005
		void HasEmbeddedSource(out bool pRetVal);

		// Token: 0x06001B5E RID: 7006
		[PreserveSig]
		int GetSourceLength(out int pRetVal);

		// Token: 0x06001B5F RID: 7007
		[PreserveSig]
		int GetSourceRange([In] uint startLine, [In] uint startColumn, [In] uint endLine, [In] uint endColumn, [In] int cSourceBytes, out int pcSourceBytes, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 4)] [In] [Out] byte[] source);
	}
}
