using System;
using System.Windows.Threading;

namespace System.Windows.Input.StylusPlugIns
{
	// Token: 0x02000559 RID: 1369
	internal sealed class DispatcherShutdownStartedEventManager : WeakEventManager
	{
		// Token: 0x060037B5 RID: 14261 RVA: 0x00136BAE File Offset: 0x001351AE
		private DispatcherShutdownStartedEventManager()
		{
		}

		// Token: 0x060037B6 RID: 14262 RVA: 0x00148F23 File Offset: 0x00147523
		public static void AddListener(Dispatcher source, IWeakEventListener listener)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (listener == null)
			{
				throw new ArgumentNullException("listener");
			}
			DispatcherShutdownStartedEventManager.CurrentManager.ProtectedAddListener(source, listener);
		}

		// Token: 0x060037B7 RID: 14263 RVA: 0x00148F4D File Offset: 0x0014754D
		protected override void StartListening(object source)
		{
			((Dispatcher)source).ShutdownStarted += this.OnShutdownStarted;
		}

		// Token: 0x060037B8 RID: 14264 RVA: 0x00148F66 File Offset: 0x00147566
		protected override void StopListening(object source)
		{
			((Dispatcher)source).ShutdownStarted -= this.OnShutdownStarted;
		}

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x060037B9 RID: 14265 RVA: 0x00148F80 File Offset: 0x00147580
		private static DispatcherShutdownStartedEventManager CurrentManager
		{
			get
			{
				Type typeFromHandle = typeof(DispatcherShutdownStartedEventManager);
				DispatcherShutdownStartedEventManager dispatcherShutdownStartedEventManager = (DispatcherShutdownStartedEventManager)WeakEventManager.GetCurrentManager(typeFromHandle);
				if (dispatcherShutdownStartedEventManager == null)
				{
					dispatcherShutdownStartedEventManager = new DispatcherShutdownStartedEventManager();
					WeakEventManager.SetCurrentManager(typeFromHandle, dispatcherShutdownStartedEventManager);
				}
				return dispatcherShutdownStartedEventManager;
			}
		}

		// Token: 0x060037BA RID: 14266 RVA: 0x00136C49 File Offset: 0x00135249
		private void OnShutdownStarted(object sender, EventArgs args)
		{
			base.DeliverEvent(sender, args);
		}
	}
}
