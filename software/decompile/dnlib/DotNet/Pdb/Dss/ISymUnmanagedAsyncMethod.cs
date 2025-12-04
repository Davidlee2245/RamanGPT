using System;
using System.Runtime.InteropServices;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x02000237 RID: 567
	[ComVisible(true)]
	[Guid("B20D55B3-532E-4906-87E7-25BD5734ABD2")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface ISymUnmanagedAsyncMethod
	{
		// Token: 0x06001B6C RID: 7020
		bool IsAsyncMethod();

		// Token: 0x06001B6D RID: 7021
		uint GetKickoffMethod();

		// Token: 0x06001B6E RID: 7022
		bool HasCatchHandlerILOffset();

		// Token: 0x06001B6F RID: 7023
		uint GetCatchHandlerILOffset();

		// Token: 0x06001B70 RID: 7024
		uint GetAsyncStepInfoCount();

		// Token: 0x06001B71 RID: 7025
		void GetAsyncStepInfo([In] uint cStepInfo, out uint pcStepInfo, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] uint[] yieldOffsets, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] uint[] breakpointOffset, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] [Out] uint[] breakpointMethod);
	}
}
