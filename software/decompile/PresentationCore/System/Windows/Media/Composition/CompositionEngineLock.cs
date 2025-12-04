using System;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Composition
{
	// Token: 0x020005DB RID: 1499
	internal struct CompositionEngineLock : IDisposable
	{
		// Token: 0x06003C38 RID: 15416 RVA: 0x001555D8 File Offset: 0x00153BD8
		internal static CompositionEngineLock Acquire()
		{
			UnsafeNativeMethods.MilCoreApi.EnterCompositionEngineLock();
			return default(CompositionEngineLock);
		}

		// Token: 0x06003C39 RID: 15417 RVA: 0x001555F3 File Offset: 0x00153BF3
		public void Dispose()
		{
			UnsafeNativeMethods.MilCoreApi.ExitCompositionEngineLock();
		}
	}
}
