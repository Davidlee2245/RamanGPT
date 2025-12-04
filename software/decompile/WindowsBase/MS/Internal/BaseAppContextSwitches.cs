using System;
using System.Runtime.CompilerServices;

namespace MS.Internal
{
	// Token: 0x02000042 RID: 66
	internal static class BaseAppContextSwitches
	{
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600036A RID: 874 RVA: 0x0003028A File Offset: 0x0002E88A
		public static bool DoNotUseCulturePreservingDispatcherOperations
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.MS.Internal.DoNotUseCulturePreservingDispatcherOperations", ref BaseAppContextSwitches._doNotUseCulturePreservingDispatcherOperations);
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600036B RID: 875 RVA: 0x0003029B File Offset: 0x0002E89B
		public static bool UseSha1AsDefaultHashAlgorithmForDigitalSignatures
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.MS.Internal.UseSha1AsDefaultHashAlgorithmForDigitalSignatures", ref BaseAppContextSwitches._useSha1AsDefaultHashAlgorithmForDigitalSignatures);
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600036C RID: 876 RVA: 0x000302AC File Offset: 0x0002E8AC
		public static bool DoNotInvokeInWeakEventTableShutdownListener
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.MS.Internal.DoNotInvokeInWeakEventTableShutdownListener", ref BaseAppContextSwitches._doNotInvokeInWeakEventTableShutdownListener);
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600036D RID: 877 RVA: 0x000302BD File Offset: 0x0002E8BD
		public static bool EnableWeakEventMemoryImprovements
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.MS.Internal.EnableWeakEventMemoryImprovements", ref BaseAppContextSwitches._enableWeakEventMemoryImprovements);
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600036E RID: 878 RVA: 0x000302CE File Offset: 0x0002E8CE
		public static bool EnableCleanupSchedulingImprovements
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.MS.Internal.EnableCleanupSchedulingImprovements", ref BaseAppContextSwitches._enableCleanupSchedulingImprovements);
			}
		}

		// Token: 0x04000872 RID: 2162
		internal const string SwitchDoNotUseCulturePreservingDispatcherOperations = "Switch.MS.Internal.DoNotUseCulturePreservingDispatcherOperations";

		// Token: 0x04000873 RID: 2163
		private static int _doNotUseCulturePreservingDispatcherOperations;

		// Token: 0x04000874 RID: 2164
		internal const string SwitchUseSha1AsDefaultHashAlgorithmForDigitalSignatures = "Switch.MS.Internal.UseSha1AsDefaultHashAlgorithmForDigitalSignatures";

		// Token: 0x04000875 RID: 2165
		private static int _useSha1AsDefaultHashAlgorithmForDigitalSignatures;

		// Token: 0x04000876 RID: 2166
		internal const string SwitchDoNotInvokeInWeakEventTableShutdownListener = "Switch.MS.Internal.DoNotInvokeInWeakEventTableShutdownListener";

		// Token: 0x04000877 RID: 2167
		private static int _doNotInvokeInWeakEventTableShutdownListener;

		// Token: 0x04000878 RID: 2168
		internal const string SwitchEnableWeakEventMemoryImprovements = "Switch.MS.Internal.EnableWeakEventMemoryImprovements";

		// Token: 0x04000879 RID: 2169
		private static int _enableWeakEventMemoryImprovements;

		// Token: 0x0400087A RID: 2170
		internal const string SwitchEnableCleanupSchedulingImprovements = "Switch.MS.Internal.EnableCleanupSchedulingImprovements";

		// Token: 0x0400087B RID: 2171
		private static int _enableCleanupSchedulingImprovements;
	}
}
