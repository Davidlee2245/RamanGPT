using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x0200023F RID: 575
	[ComVisible(true)]
	[Guid("ED14AA72-78E2-4884-84E2-334293AE5214")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface ISymUnmanagedWriter
	{
		// Token: 0x06001C02 RID: 7170
		void DefineDocument([MarshalAs(UnmanagedType.LPWStr)] [In] string url, [In] ref Guid language, [In] ref Guid languageVendor, [In] ref Guid documentType, out ISymUnmanagedDocumentWriter pRetVal);

		// Token: 0x06001C03 RID: 7171
		void SetUserEntryPoint([In] uint entryMethod);

		// Token: 0x06001C04 RID: 7172
		void OpenMethod([In] uint method);

		// Token: 0x06001C05 RID: 7173
		void CloseMethod();

		// Token: 0x06001C06 RID: 7174
		void OpenScope([In] uint startOffset, out uint pRetVal);

		// Token: 0x06001C07 RID: 7175
		void CloseScope([In] uint endOffset);

		// Token: 0x06001C08 RID: 7176
		void SetScopeRange([In] uint scopeID, [In] uint startOffset, [In] uint endOffset);

		// Token: 0x06001C09 RID: 7177
		void DefineLocalVariable([MarshalAs(UnmanagedType.LPWStr)] [In] string name, [In] uint attributes, [In] uint cSig, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [In] byte[] signature, [In] uint addrKind, [In] uint addr1, [In] uint addr2, [In] uint addr3, [In] uint startOffset, [In] uint endOffset);

		// Token: 0x06001C0A RID: 7178
		void DefineParameter([MarshalAs(UnmanagedType.LPWStr)] [In] string name, [In] uint attributes, [In] uint sequence, [In] uint addrKind, [In] uint addr1, [In] uint addr2, [In] uint addr3);

		// Token: 0x06001C0B RID: 7179
		void DefineField([In] uint parent, [MarshalAs(UnmanagedType.LPWStr)] [In] string name, [In] uint attributes, [In] uint cSig, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] [In] byte[] signature, [In] uint addrKind, [In] uint addr1, [In] uint addr2, [In] uint addr3);

		// Token: 0x06001C0C RID: 7180
		void DefineGlobalVariable([MarshalAs(UnmanagedType.LPWStr)] [In] string name, [In] uint attributes, [In] uint cSig, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [In] byte[] signature, [In] uint addrKind, [In] uint addr1, [In] uint addr2, [In] uint addr3);

		// Token: 0x06001C0D RID: 7181
		void Close();

		// Token: 0x06001C0E RID: 7182
		void SetSymAttribute([In] uint parent, [MarshalAs(UnmanagedType.LPWStr)] [In] string name, [In] uint cData, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [In] byte[] data);

		// Token: 0x06001C0F RID: 7183
		void OpenNamespace([MarshalAs(UnmanagedType.LPWStr)] [In] string name);

		// Token: 0x06001C10 RID: 7184
		void CloseNamespace();

		// Token: 0x06001C11 RID: 7185
		void UsingNamespace([MarshalAs(UnmanagedType.LPWStr)] [In] string fullName);

		// Token: 0x06001C12 RID: 7186
		void SetMethodSourceRange([In] ISymUnmanagedDocumentWriter startDoc, [In] uint startLine, [In] uint startColumn, [In] ISymUnmanagedDocumentWriter endDoc, [In] uint endLine, [In] uint endColumn);

		// Token: 0x06001C13 RID: 7187
		void Initialize([In] IntPtr emitter, [MarshalAs(UnmanagedType.LPWStr)] [In] string filename, [In] IStream pIStream, [In] bool fFullBuild);

		// Token: 0x06001C14 RID: 7188
		void GetDebugInfo(out IMAGE_DEBUG_DIRECTORY pIDD, [In] uint cData, out uint pcData, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [Out] byte[] data);

		// Token: 0x06001C15 RID: 7189
		void DefineSequencePoints([In] ISymUnmanagedDocumentWriter document, [In] uint spCount, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [In] int[] offsets, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [In] int[] lines, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [In] int[] columns, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [In] int[] endLines, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [In] int[] endColumns);

		// Token: 0x06001C16 RID: 7190
		void RemapToken([In] uint oldToken, [In] uint newToken);

		// Token: 0x06001C17 RID: 7191
		void Initialize2([MarshalAs(UnmanagedType.IUnknown)] [In] object emitter, [MarshalAs(UnmanagedType.LPWStr)] [In] string tempfilename, [In] IStream pIStream, [In] bool fFullBuild, [MarshalAs(UnmanagedType.LPWStr)] [In] string finalfilename);

		// Token: 0x06001C18 RID: 7192
		void DefineConstant([MarshalAs(UnmanagedType.LPWStr)] [In] string name, [In] object value, [In] uint cSig, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [In] byte[] signature);

		// Token: 0x06001C19 RID: 7193
		void Abort();
	}
}
