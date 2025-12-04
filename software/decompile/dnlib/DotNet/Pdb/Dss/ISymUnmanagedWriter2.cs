using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x02000240 RID: 576
	[ComVisible(true)]
	[Guid("0B97726E-9E6D-4F05-9A26-424022093CAA")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface ISymUnmanagedWriter2
	{
		// Token: 0x06001C1A RID: 7194
		void DefineDocument([MarshalAs(UnmanagedType.LPWStr)] [In] string url, [In] ref Guid language, [In] ref Guid languageVendor, [In] ref Guid documentType, out ISymUnmanagedDocumentWriter pRetVal);

		// Token: 0x06001C1B RID: 7195
		void SetUserEntryPoint([In] uint entryMethod);

		// Token: 0x06001C1C RID: 7196
		void OpenMethod([In] uint method);

		// Token: 0x06001C1D RID: 7197
		void CloseMethod();

		// Token: 0x06001C1E RID: 7198
		void OpenScope([In] uint startOffset, out uint pRetVal);

		// Token: 0x06001C1F RID: 7199
		void CloseScope([In] uint endOffset);

		// Token: 0x06001C20 RID: 7200
		void SetScopeRange([In] uint scopeID, [In] uint startOffset, [In] uint endOffset);

		// Token: 0x06001C21 RID: 7201
		void DefineLocalVariable([MarshalAs(UnmanagedType.LPWStr)] [In] string name, [In] uint attributes, [In] uint cSig, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [In] byte[] signature, [In] uint addrKind, [In] uint addr1, [In] uint addr2, [In] uint addr3, [In] uint startOffset, [In] uint endOffset);

		// Token: 0x06001C22 RID: 7202
		void DefineParameter([MarshalAs(UnmanagedType.LPWStr)] [In] string name, [In] uint attributes, [In] uint sequence, [In] uint addrKind, [In] uint addr1, [In] uint addr2, [In] uint addr3);

		// Token: 0x06001C23 RID: 7203
		void DefineField([In] uint parent, [MarshalAs(UnmanagedType.LPWStr)] [In] string name, [In] uint attributes, [In] uint cSig, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] [In] byte[] signature, [In] uint addrKind, [In] uint addr1, [In] uint addr2, [In] uint addr3);

		// Token: 0x06001C24 RID: 7204
		void DefineGlobalVariable([MarshalAs(UnmanagedType.LPWStr)] [In] string name, [In] uint attributes, [In] uint cSig, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [In] byte[] signature, [In] uint addrKind, [In] uint addr1, [In] uint addr2, [In] uint addr3);

		// Token: 0x06001C25 RID: 7205
		void Close();

		// Token: 0x06001C26 RID: 7206
		void SetSymAttribute([In] uint parent, [MarshalAs(UnmanagedType.LPWStr)] [In] string name, [In] uint cData, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [In] byte[] data);

		// Token: 0x06001C27 RID: 7207
		void OpenNamespace([MarshalAs(UnmanagedType.LPWStr)] [In] string name);

		// Token: 0x06001C28 RID: 7208
		void CloseNamespace();

		// Token: 0x06001C29 RID: 7209
		void UsingNamespace([MarshalAs(UnmanagedType.LPWStr)] [In] string fullName);

		// Token: 0x06001C2A RID: 7210
		void SetMethodSourceRange([In] ISymUnmanagedDocumentWriter startDoc, [In] uint startLine, [In] uint startColumn, [In] ISymUnmanagedDocumentWriter endDoc, [In] uint endLine, [In] uint endColumn);

		// Token: 0x06001C2B RID: 7211
		void Initialize([MarshalAs(UnmanagedType.IUnknown)] [In] object emitter, [MarshalAs(UnmanagedType.LPWStr)] [In] string filename, [In] IStream pIStream, [In] bool fFullBuild);

		// Token: 0x06001C2C RID: 7212
		void GetDebugInfo(out IMAGE_DEBUG_DIRECTORY pIDD, [In] uint cData, out uint pcData, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [Out] byte[] data);

		// Token: 0x06001C2D RID: 7213
		void DefineSequencePoints([In] ISymUnmanagedDocumentWriter document, [In] uint spCount, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [In] int[] offsets, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [In] int[] lines, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [In] int[] columns, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [In] int[] endLines, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [In] int[] endColumns);

		// Token: 0x06001C2E RID: 7214
		void RemapToken([In] uint oldToken, [In] uint newToken);

		// Token: 0x06001C2F RID: 7215
		void Initialize2([MarshalAs(UnmanagedType.IUnknown)] [In] object emitter, [MarshalAs(UnmanagedType.LPWStr)] [In] string tempfilename, [In] IStream pIStream, [In] bool fFullBuild, [MarshalAs(UnmanagedType.LPWStr)] [In] string finalfilename);

		// Token: 0x06001C30 RID: 7216
		void DefineConstant([MarshalAs(UnmanagedType.LPWStr)] [In] string name, [In] object value, [In] uint cSig, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [In] byte[] signature);

		// Token: 0x06001C31 RID: 7217
		void Abort();

		// Token: 0x06001C32 RID: 7218
		void DefineLocalVariable2([MarshalAs(UnmanagedType.LPWStr)] [In] string name, [In] uint attributes, [In] uint sigToken, [In] uint addrKind, [In] uint addr1, [In] uint addr2, [In] uint addr3, [In] uint startOffset, [In] uint endOffset);

		// Token: 0x06001C33 RID: 7219
		void DefineGlobalVariable2([MarshalAs(UnmanagedType.LPWStr)] [In] string name, [In] uint attributes, [In] uint sigToken, [In] uint addrKind, [In] uint addr1, [In] uint addr2, [In] uint addr3);

		// Token: 0x06001C34 RID: 7220
		void DefineConstant2([MarshalAs(UnmanagedType.LPWStr)] [In] string name, [In] object value, [In] uint sigToken);
	}
}
