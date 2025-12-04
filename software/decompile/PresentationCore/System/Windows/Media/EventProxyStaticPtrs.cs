using System;

namespace System.Windows.Media
{
	// Token: 0x02000636 RID: 1590
	internal static class EventProxyStaticPtrs
	{
		// Token: 0x0400289D RID: 10397
		internal static EventProxyDescriptor.Dispose pfnDispose = new EventProxyDescriptor.Dispose(EventProxyDescriptor.StaticDispose);

		// Token: 0x0400289E RID: 10398
		internal static EventProxyDescriptor.RaiseEvent pfnRaiseEvent = new EventProxyDescriptor.RaiseEvent(EventProxyWrapper.RaiseEvent);
	}
}
