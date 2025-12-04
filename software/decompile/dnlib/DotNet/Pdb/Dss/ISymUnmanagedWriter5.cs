using System;
using System.Runtime.InteropServices;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x02000243 RID: 579
	[ComVisible(true)]
	[Guid("DCF7780D-BDE9-45DF-ACFE-21731A32000C")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface ISymUnmanagedWriter5 : ISymUnmanagedWriter4, ISymUnmanagedWriter3, ISymUnmanagedWriter2
	{
		// Token: 0x06001C3A RID: 7226
		void _VtblGap1_30();

		// Token: 0x06001C3B RID: 7227
		void OpenMapTokensToSourceSpans();

		// Token: 0x06001C3C RID: 7228
		void CloseMapTokensToSourceSpans();

		// Token: 0x06001C3D RID: 7229
		void MapTokenToSourceSpan(uint token, ISymUnmanagedDocumentWriter document, uint line, uint column, uint endLine, uint endColumn);
	}
}
