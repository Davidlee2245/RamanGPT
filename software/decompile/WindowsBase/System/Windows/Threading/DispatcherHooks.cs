using System;

namespace System.Windows.Threading
{
	// Token: 0x02000183 RID: 387
	public sealed class DispatcherHooks
	{
		// Token: 0x14000024 RID: 36
		// (add) Token: 0x06000F4B RID: 3915 RVA: 0x00056E40 File Offset: 0x00055440
		// (remove) Token: 0x06000F4C RID: 3916 RVA: 0x00056E94 File Offset: 0x00055494
		public event EventHandler DispatcherInactive
		{
			add
			{
				object instanceLock = this._instanceLock;
				lock (instanceLock)
				{
					this._dispatcherInactive = (EventHandler)Delegate.Combine(this._dispatcherInactive, value);
				}
			}
			remove
			{
				object instanceLock = this._instanceLock;
				lock (instanceLock)
				{
					this._dispatcherInactive = (EventHandler)Delegate.Remove(this._dispatcherInactive, value);
				}
			}
		}

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x06000F4D RID: 3917 RVA: 0x00056EE8 File Offset: 0x000554E8
		// (remove) Token: 0x06000F4E RID: 3918 RVA: 0x00056F3C File Offset: 0x0005553C
		public event DispatcherHookEventHandler OperationPosted
		{
			add
			{
				object instanceLock = this._instanceLock;
				lock (instanceLock)
				{
					this._operationPosted = (DispatcherHookEventHandler)Delegate.Combine(this._operationPosted, value);
				}
			}
			remove
			{
				object instanceLock = this._instanceLock;
				lock (instanceLock)
				{
					this._operationPosted = (DispatcherHookEventHandler)Delegate.Remove(this._operationPosted, value);
				}
			}
		}

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x06000F4F RID: 3919 RVA: 0x00056F90 File Offset: 0x00055590
		// (remove) Token: 0x06000F50 RID: 3920 RVA: 0x00056FE4 File Offset: 0x000555E4
		public event DispatcherHookEventHandler OperationStarted
		{
			add
			{
				object instanceLock = this._instanceLock;
				lock (instanceLock)
				{
					this._operationStarted = (DispatcherHookEventHandler)Delegate.Combine(this._operationStarted, value);
				}
			}
			remove
			{
				object instanceLock = this._instanceLock;
				lock (instanceLock)
				{
					this._operationStarted = (DispatcherHookEventHandler)Delegate.Remove(this._operationStarted, value);
				}
			}
		}

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x06000F51 RID: 3921 RVA: 0x00057038 File Offset: 0x00055638
		// (remove) Token: 0x06000F52 RID: 3922 RVA: 0x0005708C File Offset: 0x0005568C
		public event DispatcherHookEventHandler OperationCompleted
		{
			add
			{
				object instanceLock = this._instanceLock;
				lock (instanceLock)
				{
					this._operationCompleted = (DispatcherHookEventHandler)Delegate.Combine(this._operationCompleted, value);
				}
			}
			remove
			{
				object instanceLock = this._instanceLock;
				lock (instanceLock)
				{
					this._operationCompleted = (DispatcherHookEventHandler)Delegate.Remove(this._operationCompleted, value);
				}
			}
		}

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x06000F53 RID: 3923 RVA: 0x000570E0 File Offset: 0x000556E0
		// (remove) Token: 0x06000F54 RID: 3924 RVA: 0x00057134 File Offset: 0x00055734
		public event DispatcherHookEventHandler OperationPriorityChanged
		{
			add
			{
				object instanceLock = this._instanceLock;
				lock (instanceLock)
				{
					this._operationPriorityChanged = (DispatcherHookEventHandler)Delegate.Combine(this._operationPriorityChanged, value);
				}
			}
			remove
			{
				object instanceLock = this._instanceLock;
				lock (instanceLock)
				{
					this._operationPriorityChanged = (DispatcherHookEventHandler)Delegate.Remove(this._operationPriorityChanged, value);
				}
			}
		}

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x06000F55 RID: 3925 RVA: 0x00057188 File Offset: 0x00055788
		// (remove) Token: 0x06000F56 RID: 3926 RVA: 0x000571DC File Offset: 0x000557DC
		public event DispatcherHookEventHandler OperationAborted
		{
			add
			{
				object instanceLock = this._instanceLock;
				lock (instanceLock)
				{
					this._operationAborted = (DispatcherHookEventHandler)Delegate.Combine(this._operationAborted, value);
				}
			}
			remove
			{
				object instanceLock = this._instanceLock;
				lock (instanceLock)
				{
					this._operationAborted = (DispatcherHookEventHandler)Delegate.Remove(this._operationAborted, value);
				}
			}
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x00057230 File Offset: 0x00055830
		internal DispatcherHooks()
		{
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x00057244 File Offset: 0x00055844
		internal void RaiseDispatcherInactive(Dispatcher dispatcher)
		{
			EventHandler dispatcherInactive = this._dispatcherInactive;
			if (dispatcherInactive != null)
			{
				dispatcherInactive(dispatcher, EventArgs.Empty);
			}
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x00057268 File Offset: 0x00055868
		internal void RaiseOperationPosted(Dispatcher dispatcher, DispatcherOperation operation)
		{
			DispatcherHookEventHandler operationPosted = this._operationPosted;
			if (operationPosted != null)
			{
				operationPosted(dispatcher, new DispatcherHookEventArgs(operation));
			}
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x0005728C File Offset: 0x0005588C
		internal void RaiseOperationStarted(Dispatcher dispatcher, DispatcherOperation operation)
		{
			DispatcherHookEventHandler operationStarted = this._operationStarted;
			if (operationStarted != null)
			{
				operationStarted(dispatcher, new DispatcherHookEventArgs(operation));
			}
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x000572B0 File Offset: 0x000558B0
		internal void RaiseOperationCompleted(Dispatcher dispatcher, DispatcherOperation operation)
		{
			DispatcherHookEventHandler operationCompleted = this._operationCompleted;
			if (operationCompleted != null)
			{
				operationCompleted(dispatcher, new DispatcherHookEventArgs(operation));
			}
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x000572D4 File Offset: 0x000558D4
		internal void RaiseOperationPriorityChanged(Dispatcher dispatcher, DispatcherOperation operation)
		{
			DispatcherHookEventHandler operationPriorityChanged = this._operationPriorityChanged;
			if (operationPriorityChanged != null)
			{
				operationPriorityChanged(dispatcher, new DispatcherHookEventArgs(operation));
			}
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x000572F8 File Offset: 0x000558F8
		internal void RaiseOperationAborted(Dispatcher dispatcher, DispatcherOperation operation)
		{
			DispatcherHookEventHandler operationAborted = this._operationAborted;
			if (operationAborted != null)
			{
				operationAborted(dispatcher, new DispatcherHookEventArgs(operation));
			}
		}

		// Token: 0x04001288 RID: 4744
		private object _instanceLock = new object();

		// Token: 0x04001289 RID: 4745
		private EventHandler _dispatcherInactive;

		// Token: 0x0400128A RID: 4746
		private DispatcherHookEventHandler _operationPosted;

		// Token: 0x0400128B RID: 4747
		private DispatcherHookEventHandler _operationStarted;

		// Token: 0x0400128C RID: 4748
		private DispatcherHookEventHandler _operationCompleted;

		// Token: 0x0400128D RID: 4749
		private DispatcherHookEventHandler _operationPriorityChanged;

		// Token: 0x0400128E RID: 4750
		private DispatcherHookEventHandler _operationAborted;
	}
}
