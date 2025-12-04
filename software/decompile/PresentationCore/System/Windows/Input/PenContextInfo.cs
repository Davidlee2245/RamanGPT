using System;
using MS.Internal;
using MS.Win32.Penimc;

namespace System.Windows.Input
{
	// Token: 0x0200051F RID: 1311
	internal struct PenContextInfo
	{
		// Token: 0x040022F5 RID: 8949
		public SecurityCriticalDataClass<IPimcContext3> PimcContext;

		// Token: 0x040022F6 RID: 8950
		public SecurityCriticalDataClass<IntPtr> CommHandle;

		// Token: 0x040022F7 RID: 8951
		public int ContextId;

		// Token: 0x040022F8 RID: 8952
		public uint WispContextKey;
	}
}
