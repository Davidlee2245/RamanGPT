using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x0200022F RID: 559
	[ComVisible(true)]
	[Guid("B4CE6286-2A6B-3712-A3B7-1EE1DAD467B5")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface ISymUnmanagedReader
	{
		// Token: 0x06001B38 RID: 6968
		void GetDocument([MarshalAs(UnmanagedType.LPWStr)] [In] string url, [In] Guid language, [In] Guid languageVendor, [In] Guid documentType, out ISymUnmanagedDocument pRetVal);

		// Token: 0x06001B39 RID: 6969
		void GetDocuments([In] uint cDocs, out uint pcDocs, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] ISymUnmanagedDocument[] pDocs);

		// Token: 0x06001B3A RID: 6970
		[PreserveSig]
		int GetUserEntryPoint(out uint pToken);

		// Token: 0x06001B3B RID: 6971
		void GetMethod([In] uint token, out ISymUnmanagedMethod retVal);

		// Token: 0x06001B3C RID: 6972
		[PreserveSig]
		int GetMethodByVersion([In] uint token, [In] int version, out ISymUnmanagedMethod pRetVal);

		// Token: 0x06001B3D RID: 6973
		void GetVariables([In] uint parent, [In] uint cVars, out uint pcVars, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [In] [Out] ISymUnmanagedVariable[] pVars);

		// Token: 0x06001B3E RID: 6974
		void GetGlobalVariables([In] uint cVars, out uint pcVars, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] ISymUnmanagedVariable[] pVars);

		// Token: 0x06001B3F RID: 6975
		void GetMethodFromDocumentPosition([In] ISymUnmanagedDocument document, [In] uint line, [In] uint column, out ISymUnmanagedMethod pRetVal);

		// Token: 0x06001B40 RID: 6976
		void GetSymAttribute([In] uint parent, [MarshalAs(UnmanagedType.LPWStr)] [In] string name, [In] uint cBuffer, out uint pcBuffer, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [In] [Out] byte[] buffer);

		// Token: 0x06001B41 RID: 6977
		void GetNamespaces([In] uint cNameSpaces, out uint pcNameSpaces, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] ISymUnmanagedNamespace[] namespaces);

		// Token: 0x06001B42 RID: 6978
		[PreserveSig]
		int Initialize([MarshalAs(UnmanagedType.IUnknown)] [In] object importer, [MarshalAs(UnmanagedType.LPWStr)] [In] string filename, [MarshalAs(UnmanagedType.LPWStr)] [In] string searchPath, [In] IStream pIStream);

		// Token: 0x06001B43 RID: 6979
		void UpdateSymbolStore([MarshalAs(UnmanagedType.LPWStr)] [In] string filename, [In] IStream pIStream);

		// Token: 0x06001B44 RID: 6980
		void ReplaceSymbolStore([MarshalAs(UnmanagedType.LPWStr)] [In] string filename, [In] IStream pIStream);

		// Token: 0x06001B45 RID: 6981
		void GetSymbolStoreFileName([In] uint cchName, out uint pcchName, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] char[] szName);

		// Token: 0x06001B46 RID: 6982
		void GetMethodsFromDocumentPosition([In] ISymUnmanagedDocument document, [In] uint line, [In] uint column, [In] uint cMethod, out uint pcMethod, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] [In] [Out] ISymUnmanagedMethod[] pRetVal);

		// Token: 0x06001B47 RID: 6983
		void GetDocumentVersion([In] ISymUnmanagedDocument pDoc, out int version, out bool pbCurrent);

		// Token: 0x06001B48 RID: 6984
		void GetMethodVersion([In] ISymUnmanagedMethod pMethod, out int version);
	}
}
