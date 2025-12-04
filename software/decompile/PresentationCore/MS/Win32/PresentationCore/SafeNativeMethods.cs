using System;
using System.Runtime.InteropServices;

namespace MS.Win32.PresentationCore
{
	// Token: 0x02000007 RID: 7
	internal static class SafeNativeMethods
	{
		// Token: 0x06000009 RID: 9 RVA: 0x000845B4 File Offset: 0x00082BB4
		internal static int MilCompositionEngine_InitializePartitionManager(int nPriority)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.MilCompositionEngine_InitializePartitionManager(nPriority);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000845BC File Offset: 0x00082BBC
		internal static int MilCompositionEngine_DeinitializePartitionManager()
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.MilCompositionEngine_DeinitializePartitionManager();
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000845C3 File Offset: 0x00082BC3
		internal static long GetNextPerfElementId()
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.GetNextPerfElementId();
		}

		// Token: 0x0200000C RID: 12
		private static class SafeNativeMethodsPrivate
		{
			// Token: 0x0600001A RID: 26
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern int MilCompositionEngine_InitializePartitionManager(int nPriority);

			// Token: 0x0600001B RID: 27
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern int MilCompositionEngine_DeinitializePartitionManager();

			// Token: 0x0600001C RID: 28
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern long GetNextPerfElementId();
		}
	}
}
