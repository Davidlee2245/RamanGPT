using System;
using System.Runtime.ConstrainedExecution;
using System.Threading;
using MS.Win32;

namespace System.Windows.Threading
{
	// Token: 0x02000180 RID: 384
	public sealed class DispatcherSynchronizationContext : SynchronizationContext
	{
		// Token: 0x06000F3D RID: 3901 RVA: 0x00056D08 File Offset: 0x00055308
		public DispatcherSynchronizationContext() : this(Dispatcher.CurrentDispatcher, DispatcherPriority.Normal)
		{
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x00056D17 File Offset: 0x00055317
		public DispatcherSynchronizationContext(Dispatcher dispatcher) : this(dispatcher, DispatcherPriority.Normal)
		{
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x00056D22 File Offset: 0x00055322
		public DispatcherSynchronizationContext(Dispatcher dispatcher, DispatcherPriority priority)
		{
			if (dispatcher == null)
			{
				throw new ArgumentNullException("dispatcher");
			}
			Dispatcher.ValidatePriority(priority, "priority");
			this._dispatcher = dispatcher;
			this._priority = priority;
			base.SetWaitNotificationRequired();
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x00056D57 File Offset: 0x00055357
		public override void Send(SendOrPostCallback d, object state)
		{
			if (BaseCompatibilityPreferences.GetInlineDispatcherSynchronizationContextSend() && this._dispatcher.CheckAccess())
			{
				this._dispatcher.Invoke(DispatcherPriority.Send, d, state);
				return;
			}
			this._dispatcher.Invoke(this._priority, d, state);
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x00056D92 File Offset: 0x00055392
		public override void Post(SendOrPostCallback d, object state)
		{
			this._dispatcher.BeginInvoke(this._priority, d, state);
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x00056DA8 File Offset: 0x000553A8
		[PrePrepareMethod]
		public override int Wait(IntPtr[] waitHandles, bool waitAll, int millisecondsTimeout)
		{
			if (this._dispatcher._disableProcessingCount > 0)
			{
				return UnsafeNativeMethods.WaitForMultipleObjectsEx(waitHandles.Length, waitHandles, waitAll, millisecondsTimeout, false);
			}
			return SynchronizationContext.WaitHelper(waitHandles, waitAll, millisecondsTimeout);
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x00056DD0 File Offset: 0x000553D0
		public override SynchronizationContext CreateCopy()
		{
			DispatcherSynchronizationContext result;
			if (BaseCompatibilityPreferences.GetReuseDispatcherSynchronizationContextInstance())
			{
				result = this;
			}
			else if (BaseCompatibilityPreferences.GetFlowDispatcherSynchronizationContextPriority())
			{
				result = new DispatcherSynchronizationContext(this._dispatcher, this._priority);
			}
			else
			{
				result = new DispatcherSynchronizationContext(this._dispatcher, DispatcherPriority.Normal);
			}
			return result;
		}

		// Token: 0x04001285 RID: 4741
		internal Dispatcher _dispatcher;

		// Token: 0x04001286 RID: 4742
		private DispatcherPriority _priority;
	}
}
