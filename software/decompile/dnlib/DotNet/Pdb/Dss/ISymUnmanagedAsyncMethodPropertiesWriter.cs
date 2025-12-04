using System;
using System.Runtime.InteropServices;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x02000249 RID: 585
	[ComVisible(true)]
	[Guid("FC073774-1739-4232-BD56-A027294BEC15")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface ISymUnmanagedAsyncMethodPropertiesWriter
	{
		// Token: 0x06001C4A RID: 7242
		void DefineKickoffMethod([In] uint kickoffMethod);

		// Token: 0x06001C4B RID: 7243
		void DefineCatchHandlerILOffset([In] uint catchHandlerOffset);

		// Token: 0x06001C4C RID: 7244
		void DefineAsyncStepInfo([In] uint count, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] uint[] yieldOffsets, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] uint[] breakpointOffset, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] uint[] breakpointMethod);
	}
}
