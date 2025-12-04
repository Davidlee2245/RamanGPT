using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using MS.Internal;
using MS.Internal.WindowsBase;

namespace System.Windows.Threading
{
	// Token: 0x02000187 RID: 391
	public class DispatcherOperation
	{
		// Token: 0x06000F70 RID: 3952 RVA: 0x000574F4 File Offset: 0x00055AF4
		internal DispatcherOperation(Dispatcher dispatcher, Delegate method, DispatcherPriority priority, object args, int numArgs, DispatcherOperationTaskSource taskSource, bool useAsyncSemantics)
		{
			this._dispatcher = dispatcher;
			this._method = method;
			this._priority = priority;
			this._numArgs = numArgs;
			this._args = args;
			this._executionContext = CulturePreservingExecutionContext.Capture();
			this._taskSource = taskSource;
			this._taskSource.Initialize(this);
			this._useAsyncSemantics = useAsyncSemantics;
		}

		// Token: 0x06000F71 RID: 3953 RVA: 0x00057553 File Offset: 0x00055B53
		internal DispatcherOperation(Dispatcher dispatcher, Delegate method, DispatcherPriority priority, object args, int numArgs) : this(dispatcher, method, priority, args, numArgs, new DispatcherOperationTaskSource<object>(), false)
		{
		}

		// Token: 0x06000F72 RID: 3954 RVA: 0x00057568 File Offset: 0x00055B68
		internal DispatcherOperation(Dispatcher dispatcher, DispatcherPriority priority, Action action) : this(dispatcher, action, priority, null, 0, new DispatcherOperationTaskSource<object>(), true)
		{
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x0005757B File Offset: 0x00055B7B
		internal DispatcherOperation(Dispatcher dispatcher, DispatcherPriority priority, Delegate method, object[] args) : this(dispatcher, method, priority, args, -1, new DispatcherOperationTaskSource<object>(), true)
		{
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000F74 RID: 3956 RVA: 0x0005758F File Offset: 0x00055B8F
		public Dispatcher Dispatcher
		{
			get
			{
				return this._dispatcher;
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000F75 RID: 3957 RVA: 0x00057597 File Offset: 0x00055B97
		// (set) Token: 0x06000F76 RID: 3958 RVA: 0x0005759F File Offset: 0x00055B9F
		public DispatcherPriority Priority
		{
			get
			{
				return this._priority;
			}
			set
			{
				Dispatcher.ValidatePriority(value, "value");
				if (value != this._priority && this._dispatcher.SetPriority(this, value))
				{
					this._priority = value;
				}
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000F77 RID: 3959 RVA: 0x000575CB File Offset: 0x00055BCB
		public DispatcherOperationStatus Status
		{
			get
			{
				return this._status;
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000F78 RID: 3960 RVA: 0x000575D3 File Offset: 0x00055BD3
		public Task Task
		{
			get
			{
				return this._taskSource.GetTask();
			}
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x000575E0 File Offset: 0x00055BE0
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public TaskAwaiter GetAwaiter()
		{
			return this.Task.GetAwaiter();
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x000575ED File Offset: 0x00055BED
		public DispatcherOperationStatus Wait()
		{
			return this.Wait(TimeSpan.FromMilliseconds(-1.0));
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x00057604 File Offset: 0x00055C04
		public DispatcherOperationStatus Wait(TimeSpan timeout)
		{
			if ((this._status == DispatcherOperationStatus.Pending || this._status == DispatcherOperationStatus.Executing) && timeout.TotalMilliseconds != 0.0)
			{
				if (this._dispatcher.Thread == Thread.CurrentThread)
				{
					if (this._status == DispatcherOperationStatus.Executing)
					{
						throw new InvalidOperationException(SR.Get("ThreadMayNotWaitOnOperationsAlreadyExecutingOnTheSameThread"));
					}
					Dispatcher.PushFrame(new DispatcherOperation.DispatcherOperationFrame(this, timeout));
				}
				else
				{
					new DispatcherOperation.DispatcherOperationEvent(this, timeout).WaitOne();
				}
			}
			if (this._useAsyncSemantics && (this._status == DispatcherOperationStatus.Completed || this._status == DispatcherOperationStatus.Aborted))
			{
				this.Task.GetAwaiter().GetResult();
			}
			return this._status;
		}

		// Token: 0x06000F7C RID: 3964 RVA: 0x000576AC File Offset: 0x00055CAC
		public bool Abort()
		{
			bool flag = false;
			if (this._dispatcher != null)
			{
				flag = this._dispatcher.Abort(this);
				if (flag)
				{
					this._taskSource.SetCanceled();
					EventHandler aborted = this._aborted;
					if (aborted != null)
					{
						aborted(this, EventArgs.Empty);
					}
				}
			}
			return flag;
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000F7D RID: 3965 RVA: 0x000576F5 File Offset: 0x00055CF5
		internal string Name
		{
			get
			{
				Type declaringType = this._method.Method.DeclaringType;
				return ((declaringType != null) ? declaringType.ToString() : null) + "." + this._method.Method.Name;
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000F7E RID: 3966 RVA: 0x00057730 File Offset: 0x00055D30
		internal unsafe long Id
		{
			get
			{
				long result;
				fixed (DispatcherPriority* ptr = &this._priority)
				{
					result = ptr;
				}
				return result;
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000F7F RID: 3967 RVA: 0x0005774C File Offset: 0x00055D4C
		public object Result
		{
			get
			{
				if (this._useAsyncSemantics)
				{
					this.Wait();
					if (this._status == DispatcherOperationStatus.Completed || this._status == DispatcherOperationStatus.Aborted)
					{
						this.Task.GetAwaiter().GetResult();
					}
				}
				return this._result;
			}
		}

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x06000F80 RID: 3968 RVA: 0x00057794 File Offset: 0x00055D94
		// (remove) Token: 0x06000F81 RID: 3969 RVA: 0x000577E8 File Offset: 0x00055DE8
		public event EventHandler Aborted
		{
			add
			{
				object dispatcherLock = this.DispatcherLock;
				lock (dispatcherLock)
				{
					this._aborted = (EventHandler)Delegate.Combine(this._aborted, value);
				}
			}
			remove
			{
				object dispatcherLock = this.DispatcherLock;
				lock (dispatcherLock)
				{
					this._aborted = (EventHandler)Delegate.Remove(this._aborted, value);
				}
			}
		}

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x06000F82 RID: 3970 RVA: 0x0005783C File Offset: 0x00055E3C
		// (remove) Token: 0x06000F83 RID: 3971 RVA: 0x00057890 File Offset: 0x00055E90
		public event EventHandler Completed
		{
			add
			{
				object dispatcherLock = this.DispatcherLock;
				lock (dispatcherLock)
				{
					this._completed = (EventHandler)Delegate.Combine(this._completed, value);
				}
			}
			remove
			{
				object dispatcherLock = this.DispatcherLock;
				lock (dispatcherLock)
				{
					this._completed = (EventHandler)Delegate.Remove(this._completed, value);
				}
			}
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x000578E4 File Offset: 0x00055EE4
		internal void Invoke()
		{
			this._status = DispatcherOperationStatus.Executing;
			if (this._executionContext != null)
			{
				CulturePreservingExecutionContext.Run(this._executionContext, DispatcherOperation._invokeInSecurityContext, this);
				this._executionContext.Dispose();
				this._executionContext = null;
			}
			else
			{
				DispatcherOperation._invokeInSecurityContext(this);
			}
			object dispatcherLock = this.DispatcherLock;
			EventHandler eventHandler;
			lock (dispatcherLock)
			{
				if (this._exception != null && this._exception is OperationCanceledException)
				{
					eventHandler = this._aborted;
					this._status = DispatcherOperationStatus.Aborted;
				}
				else
				{
					eventHandler = this._completed;
					this._status = DispatcherOperationStatus.Completed;
				}
			}
			if (eventHandler != null)
			{
				eventHandler(this, EventArgs.Empty);
			}
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x000579A0 File Offset: 0x00055FA0
		internal void InvokeCompletions()
		{
			DispatcherOperationStatus status = this._status;
			if (status == DispatcherOperationStatus.Aborted)
			{
				this._taskSource.SetCanceled();
				return;
			}
			if (status != DispatcherOperationStatus.Completed)
			{
				Invariant.Assert(false, "Operation should be either Aborted or Completed!");
				return;
			}
			if (this._exception != null)
			{
				this._taskSource.SetException(this._exception);
				return;
			}
			this._taskSource.SetResult(this._result);
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x00057A01 File Offset: 0x00056001
		private static void InvokeInSecurityContext(object state)
		{
			((DispatcherOperation)state).InvokeImpl();
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x00057A10 File Offset: 0x00056010
		private void InvokeImpl()
		{
			SynchronizationContext synchronizationContext = SynchronizationContext.Current;
			try
			{
				DispatcherSynchronizationContext synchronizationContext2;
				if (BaseCompatibilityPreferences.GetReuseDispatcherSynchronizationContextInstance())
				{
					synchronizationContext2 = this.Dispatcher._defaultDispatcherSynchronizationContext;
				}
				else if (BaseCompatibilityPreferences.GetFlowDispatcherSynchronizationContextPriority())
				{
					synchronizationContext2 = new DispatcherSynchronizationContext(this._dispatcher, this._priority);
				}
				else
				{
					synchronizationContext2 = new DispatcherSynchronizationContext(this._dispatcher, DispatcherPriority.Normal);
				}
				SynchronizationContext.SetSynchronizationContext(synchronizationContext2);
				this._dispatcher.PromoteTimers(Environment.TickCount);
				if (this._useAsyncSemantics)
				{
					try
					{
						this._result = this.InvokeDelegateCore();
						return;
					}
					catch (Exception exception)
					{
						this._exception = exception;
						return;
					}
				}
				this._result = this._dispatcher.WrappedInvoke(this._method, this._args, this._numArgs, null);
			}
			finally
			{
				SynchronizationContext.SetSynchronizationContext(synchronizationContext);
			}
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x00057AE0 File Offset: 0x000560E0
		protected virtual object InvokeDelegateCore()
		{
			((Action)this._method)();
			return null;
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000F89 RID: 3977 RVA: 0x00057AF3 File Offset: 0x000560F3
		private object DispatcherLock
		{
			get
			{
				return this._dispatcher._instanceLock;
			}
		}

		// Token: 0x04001294 RID: 4756
		private CulturePreservingExecutionContext _executionContext;

		// Token: 0x04001295 RID: 4757
		private static readonly ContextCallback _invokeInSecurityContext = new ContextCallback(DispatcherOperation.InvokeInSecurityContext);

		// Token: 0x04001296 RID: 4758
		private readonly Dispatcher _dispatcher;

		// Token: 0x04001297 RID: 4759
		private DispatcherPriority _priority;

		// Token: 0x04001298 RID: 4760
		internal readonly Delegate _method;

		// Token: 0x04001299 RID: 4761
		private readonly object _args;

		// Token: 0x0400129A RID: 4762
		private readonly int _numArgs;

		// Token: 0x0400129B RID: 4763
		internal DispatcherOperationStatus _status;

		// Token: 0x0400129C RID: 4764
		private object _result;

		// Token: 0x0400129D RID: 4765
		private Exception _exception;

		// Token: 0x0400129E RID: 4766
		internal PriorityItem<DispatcherOperation> _item;

		// Token: 0x0400129F RID: 4767
		private EventHandler _aborted;

		// Token: 0x040012A0 RID: 4768
		private EventHandler _completed;

		// Token: 0x040012A1 RID: 4769
		internal readonly DispatcherOperationTaskSource _taskSource;

		// Token: 0x040012A2 RID: 4770
		private readonly bool _useAsyncSemantics;

		// Token: 0x02000326 RID: 806
		private class DispatcherOperationFrame : DispatcherFrame
		{
			// Token: 0x06001702 RID: 5890 RVA: 0x00062100 File Offset: 0x00060700
			public DispatcherOperationFrame(DispatcherOperation op, TimeSpan timeout) : base(false)
			{
				this._operation = op;
				this._operation.Aborted += this.OnCompletedOrAborted;
				this._operation.Completed += this.OnCompletedOrAborted;
				if (timeout.TotalMilliseconds > 0.0)
				{
					this._waitTimer = new Timer(new TimerCallback(this.OnTimeout), null, timeout, TimeSpan.FromMilliseconds(-1.0));
				}
				if (this._operation._status != DispatcherOperationStatus.Pending)
				{
					this.Exit();
				}
			}

			// Token: 0x06001703 RID: 5891 RVA: 0x00062195 File Offset: 0x00060795
			private void OnCompletedOrAborted(object sender, EventArgs e)
			{
				this.Exit();
			}

			// Token: 0x06001704 RID: 5892 RVA: 0x00062195 File Offset: 0x00060795
			private void OnTimeout(object arg)
			{
				this.Exit();
			}

			// Token: 0x06001705 RID: 5893 RVA: 0x000621A0 File Offset: 0x000607A0
			private void Exit()
			{
				base.Continue = false;
				if (this._waitTimer != null)
				{
					this._waitTimer.Dispose();
				}
				this._operation.Aborted -= this.OnCompletedOrAborted;
				this._operation.Completed -= this.OnCompletedOrAborted;
			}

			// Token: 0x04001A4D RID: 6733
			private DispatcherOperation _operation;

			// Token: 0x04001A4E RID: 6734
			private Timer _waitTimer;
		}

		// Token: 0x02000327 RID: 807
		private class DispatcherOperationEvent
		{
			// Token: 0x06001706 RID: 5894 RVA: 0x000621F8 File Offset: 0x000607F8
			public DispatcherOperationEvent(DispatcherOperation op, TimeSpan timeout)
			{
				this._operation = op;
				this._timeout = timeout;
				this._event = new ManualResetEvent(false);
				this._eventClosed = false;
				object dispatcherLock = this.DispatcherLock;
				lock (dispatcherLock)
				{
					this._operation.Aborted += this.OnCompletedOrAborted;
					this._operation.Completed += this.OnCompletedOrAborted;
					if (this._operation._status != DispatcherOperationStatus.Pending && this._operation._status != DispatcherOperationStatus.Executing)
					{
						this._event.Set();
					}
				}
			}

			// Token: 0x06001707 RID: 5895 RVA: 0x000622B0 File Offset: 0x000608B0
			private void OnCompletedOrAborted(object sender, EventArgs e)
			{
				object dispatcherLock = this.DispatcherLock;
				lock (dispatcherLock)
				{
					if (!this._eventClosed)
					{
						this._event.Set();
					}
				}
			}

			// Token: 0x06001708 RID: 5896 RVA: 0x00062300 File Offset: 0x00060900
			public void WaitOne()
			{
				this._event.WaitOne(this._timeout, false);
				object dispatcherLock = this.DispatcherLock;
				lock (dispatcherLock)
				{
					if (!this._eventClosed)
					{
						this._operation.Aborted -= this.OnCompletedOrAborted;
						this._operation.Completed -= this.OnCompletedOrAborted;
						this._event.Close();
						this._eventClosed = true;
					}
				}
			}

			// Token: 0x170003AB RID: 939
			// (get) Token: 0x06001709 RID: 5897 RVA: 0x00062398 File Offset: 0x00060998
			private object DispatcherLock
			{
				get
				{
					return this._operation.DispatcherLock;
				}
			}

			// Token: 0x04001A4F RID: 6735
			private DispatcherOperation _operation;

			// Token: 0x04001A50 RID: 6736
			private TimeSpan _timeout;

			// Token: 0x04001A51 RID: 6737
			private ManualResetEvent _event;

			// Token: 0x04001A52 RID: 6738
			private bool _eventClosed;
		}
	}
}
