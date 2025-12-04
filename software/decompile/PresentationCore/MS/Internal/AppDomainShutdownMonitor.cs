using System;
using System.Collections.Generic;

namespace MS.Internal
{
	// Token: 0x020000A6 RID: 166
	internal static class AppDomainShutdownMonitor
	{
		// Token: 0x060001C1 RID: 449 RVA: 0x00087770 File Offset: 0x00085D70
		static AppDomainShutdownMonitor()
		{
			AppDomain.CurrentDomain.DomainUnload += AppDomainShutdownMonitor.OnShutdown;
			AppDomain.CurrentDomain.ProcessExit += AppDomainShutdownMonitor.OnShutdown;
			AppDomainShutdownMonitor._dictionary = new Dictionary<WeakReference, WeakReference>();
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x000877A8 File Offset: 0x00085DA8
		public static void Add(WeakReference listener)
		{
			Dictionary<WeakReference, WeakReference> dictionary = AppDomainShutdownMonitor._dictionary;
			lock (dictionary)
			{
				if (!AppDomainShutdownMonitor._shuttingDown)
				{
					AppDomainShutdownMonitor._dictionary.Add(listener, listener);
				}
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x000877F4 File Offset: 0x00085DF4
		public static void Remove(WeakReference listener)
		{
			Dictionary<WeakReference, WeakReference> dictionary = AppDomainShutdownMonitor._dictionary;
			lock (dictionary)
			{
				if (!AppDomainShutdownMonitor._shuttingDown)
				{
					AppDomainShutdownMonitor._dictionary.Remove(listener);
				}
			}
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00087840 File Offset: 0x00085E40
		private static void OnShutdown(object sender, EventArgs e)
		{
			Dictionary<WeakReference, WeakReference> dictionary = AppDomainShutdownMonitor._dictionary;
			lock (dictionary)
			{
				AppDomainShutdownMonitor._shuttingDown = true;
			}
			foreach (WeakReference weakReference in AppDomainShutdownMonitor._dictionary.Values)
			{
				IAppDomainShutdownListener appDomainShutdownListener = weakReference.Target as IAppDomainShutdownListener;
				if (appDomainShutdownListener != null)
				{
					appDomainShutdownListener.NotifyShutdown();
				}
			}
		}

		// Token: 0x04000427 RID: 1063
		private static Dictionary<WeakReference, WeakReference> _dictionary;

		// Token: 0x04000428 RID: 1064
		private static bool _shuttingDown;
	}
}
