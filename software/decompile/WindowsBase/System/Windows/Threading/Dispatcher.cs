using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Interop;
using MS.Internal;
using MS.Internal.Interop;
using MS.Internal.WindowsBase;
using MS.Utility;
using MS.Win32;

namespace System.Windows.Threading
{
	// Token: 0x0200017D RID: 381
	public sealed class Dispatcher
	{
		// Token: 0x06000EC7 RID: 3783 RVA: 0x00054E64 File Offset: 0x00053464
		static Dispatcher()
		{
			Dispatcher._msgProcessQueue = UnsafeNativeMethods.RegisterWindowMessage("DispatcherProcessQueue");
			Dispatcher._globalLock = new object();
			Dispatcher._dispatchers = new List<WeakReference>();
			Dispatcher._possibleDispatcher = new WeakReference(null);
			Dispatcher._exceptionWrapper = new ExceptionWrapper();
			Dispatcher._exceptionWrapper.Catch += Dispatcher.CatchExceptionStatic;
			Dispatcher._exceptionWrapper.Filter += Dispatcher.ExceptionFilterStatic;
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000EC8 RID: 3784 RVA: 0x00054F0C File Offset: 0x0005350C
		public static Dispatcher CurrentDispatcher
		{
			get
			{
				Dispatcher dispatcher = Dispatcher.FromThread(Thread.CurrentThread);
				if (dispatcher == null)
				{
					dispatcher = new Dispatcher();
				}
				return dispatcher;
			}
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x00054F30 File Offset: 0x00053530
		public static Dispatcher FromThread(Thread thread)
		{
			object globalLock = Dispatcher._globalLock;
			Dispatcher result;
			lock (globalLock)
			{
				Dispatcher dispatcher = null;
				if (thread != null)
				{
					dispatcher = (Dispatcher._possibleDispatcher.Target as Dispatcher);
					if (dispatcher == null || dispatcher.Thread != thread)
					{
						dispatcher = null;
						for (int i = 0; i < Dispatcher._dispatchers.Count; i++)
						{
							Dispatcher dispatcher2 = Dispatcher._dispatchers[i].Target as Dispatcher;
							if (dispatcher2 != null)
							{
								if (dispatcher2.Thread == thread)
								{
									dispatcher = dispatcher2;
								}
							}
							else
							{
								Dispatcher._dispatchers.RemoveAt(i);
								i--;
							}
						}
						if (dispatcher != null)
						{
							if (Dispatcher._possibleDispatcher.IsAlive)
							{
								Dispatcher._possibleDispatcher.Target = dispatcher;
							}
							else
							{
								Dispatcher._possibleDispatcher = new WeakReference(dispatcher);
							}
						}
					}
				}
				result = dispatcher;
			}
			return result;
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000ECA RID: 3786 RVA: 0x0005500C File Offset: 0x0005360C
		public Thread Thread
		{
			get
			{
				return this._dispatcherThread;
			}
		}

		// Token: 0x06000ECB RID: 3787 RVA: 0x00055014 File Offset: 0x00053614
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool CheckAccess()
		{
			return this.Thread == Thread.CurrentThread;
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x00055023 File Offset: 0x00053623
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void VerifyAccess()
		{
			if (!this.CheckAccess())
			{
				throw new InvalidOperationException(SR.Get("VerifyAccess"));
			}
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x0005503D File Offset: 0x0005363D
		public void BeginInvokeShutdown(DispatcherPriority priority)
		{
			this.BeginInvoke(priority, new Dispatcher.ShutdownCallback(this.ShutdownCallbackInternal));
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x00055053 File Offset: 0x00053653
		public void InvokeShutdown()
		{
			this.CriticalInvokeShutdown();
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x0005505B File Offset: 0x0005365B
		[FriendAccessAllowed]
		internal void CriticalInvokeShutdown()
		{
			this.Invoke(DispatcherPriority.Send, new Dispatcher.ShutdownCallback(this.ShutdownCallbackInternal));
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000ED0 RID: 3792 RVA: 0x00055072 File Offset: 0x00053672
		public bool HasShutdownStarted
		{
			get
			{
				return this._hasShutdownStarted;
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000ED1 RID: 3793 RVA: 0x0005507A File Offset: 0x0005367A
		public bool HasShutdownFinished
		{
			get
			{
				return this._hasShutdownFinished;
			}
		}

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06000ED2 RID: 3794 RVA: 0x00055084 File Offset: 0x00053684
		// (remove) Token: 0x06000ED3 RID: 3795 RVA: 0x000550BC File Offset: 0x000536BC
		public event EventHandler ShutdownStarted;

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06000ED4 RID: 3796 RVA: 0x000550F4 File Offset: 0x000536F4
		// (remove) Token: 0x06000ED5 RID: 3797 RVA: 0x0005512C File Offset: 0x0005372C
		public event EventHandler ShutdownFinished;

		// Token: 0x06000ED6 RID: 3798 RVA: 0x00055161 File Offset: 0x00053761
		public static void Run()
		{
			Dispatcher.PushFrame(new DispatcherFrame());
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x00055170 File Offset: 0x00053770
		public static void PushFrame(DispatcherFrame frame)
		{
			if (frame == null)
			{
				throw new ArgumentNullException("frame");
			}
			Dispatcher currentDispatcher = Dispatcher.CurrentDispatcher;
			if (currentDispatcher._hasShutdownFinished)
			{
				throw new InvalidOperationException(SR.Get("DispatcherHasShutdown"));
			}
			if (frame.Dispatcher != currentDispatcher)
			{
				throw new InvalidOperationException(SR.Get("MismatchedDispatchers"));
			}
			if (currentDispatcher._disableProcessingCount > 0)
			{
				throw new InvalidOperationException(SR.Get("DispatcherProcessingDisabled"));
			}
			currentDispatcher.PushFrameImpl(frame);
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x000551E4 File Offset: 0x000537E4
		public static void ExitAllFrames()
		{
			Dispatcher currentDispatcher = Dispatcher.CurrentDispatcher;
			if (currentDispatcher._frameDepth > 0)
			{
				currentDispatcher._exitAllFrames = true;
				currentDispatcher.BeginInvoke(DispatcherPriority.Send, new Action(delegate()
				{
				}));
			}
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x0005522F File Offset: 0x0005382F
		public static DispatcherPriorityAwaitable Yield()
		{
			return Dispatcher.Yield(DispatcherPriority.Background);
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x00055237 File Offset: 0x00053837
		public static DispatcherPriorityAwaitable Yield(DispatcherPriority priority)
		{
			Dispatcher.ValidatePriority(priority, "priority");
			Dispatcher dispatcher = Dispatcher.FromThread(Thread.CurrentThread);
			if (dispatcher == null)
			{
				throw new InvalidOperationException(SR.Get("DispatcherYieldNoAvailableDispatcher"));
			}
			return new DispatcherPriorityAwaitable(dispatcher, priority);
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x00055267 File Offset: 0x00053867
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DispatcherOperation BeginInvoke(DispatcherPriority priority, Delegate method)
		{
			return this.LegacyBeginInvokeImpl(priority, method, null, 0);
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x00055273 File Offset: 0x00053873
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public DispatcherOperation BeginInvoke(DispatcherPriority priority, Delegate method, object arg)
		{
			return this.LegacyBeginInvokeImpl(priority, method, arg, 1);
		}

		// Token: 0x06000EDD RID: 3805 RVA: 0x0005527F File Offset: 0x0005387F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DispatcherOperation BeginInvoke(DispatcherPriority priority, Delegate method, object arg, params object[] args)
		{
			return this.LegacyBeginInvokeImpl(priority, method, this.CombineParameters(arg, args), -1);
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x00055293 File Offset: 0x00053893
		public DispatcherOperation BeginInvoke(Delegate method, params object[] args)
		{
			return this.LegacyBeginInvokeImpl(DispatcherPriority.Normal, method, args, -1);
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x000552A0 File Offset: 0x000538A0
		public DispatcherOperation BeginInvoke(Delegate method, DispatcherPriority priority, params object[] args)
		{
			return this.LegacyBeginInvokeImpl(priority, method, args, -1);
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x000552AC File Offset: 0x000538AC
		public void Invoke(Action callback)
		{
			this.Invoke(callback, DispatcherPriority.Send, CancellationToken.None, TimeSpan.FromMilliseconds(-1.0));
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x000552CA File Offset: 0x000538CA
		public void Invoke(Action callback, DispatcherPriority priority)
		{
			this.Invoke(callback, priority, CancellationToken.None, TimeSpan.FromMilliseconds(-1.0));
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x000552E7 File Offset: 0x000538E7
		public void Invoke(Action callback, DispatcherPriority priority, CancellationToken cancellationToken)
		{
			this.Invoke(callback, priority, cancellationToken, TimeSpan.FromMilliseconds(-1.0));
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x00055300 File Offset: 0x00053900
		public void Invoke(Action callback, DispatcherPriority priority, CancellationToken cancellationToken, TimeSpan timeout)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			Dispatcher.ValidatePriority(priority, "priority");
			if (timeout.TotalMilliseconds < 0.0 && timeout != TimeSpan.FromMilliseconds(-1.0))
			{
				throw new ArgumentOutOfRangeException("timeout");
			}
			if (!cancellationToken.IsCancellationRequested && priority == DispatcherPriority.Send && this.CheckAccess())
			{
				SynchronizationContext synchronizationContext = SynchronizationContext.Current;
				try
				{
					DispatcherSynchronizationContext synchronizationContext2;
					if (BaseCompatibilityPreferences.GetReuseDispatcherSynchronizationContextInstance())
					{
						synchronizationContext2 = this._defaultDispatcherSynchronizationContext;
					}
					else if (BaseCompatibilityPreferences.GetFlowDispatcherSynchronizationContextPriority())
					{
						synchronizationContext2 = new DispatcherSynchronizationContext(this, priority);
					}
					else
					{
						synchronizationContext2 = new DispatcherSynchronizationContext(this, DispatcherPriority.Normal);
					}
					SynchronizationContext.SetSynchronizationContext(synchronizationContext2);
					callback();
					return;
				}
				finally
				{
					SynchronizationContext.SetSynchronizationContext(synchronizationContext);
				}
			}
			DispatcherOperation operation = new DispatcherOperation(this, priority, callback);
			this.InvokeImpl(operation, cancellationToken, timeout);
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x000553DC File Offset: 0x000539DC
		public TResult Invoke<TResult>(Func<TResult> callback)
		{
			return this.Invoke<TResult>(callback, DispatcherPriority.Send, CancellationToken.None, TimeSpan.FromMilliseconds(-1.0));
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x000553FA File Offset: 0x000539FA
		public TResult Invoke<TResult>(Func<TResult> callback, DispatcherPriority priority)
		{
			return this.Invoke<TResult>(callback, priority, CancellationToken.None, TimeSpan.FromMilliseconds(-1.0));
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x00055417 File Offset: 0x00053A17
		public TResult Invoke<TResult>(Func<TResult> callback, DispatcherPriority priority, CancellationToken cancellationToken)
		{
			return this.Invoke<TResult>(callback, priority, cancellationToken, TimeSpan.FromMilliseconds(-1.0));
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x00055430 File Offset: 0x00053A30
		public TResult Invoke<TResult>(Func<TResult> callback, DispatcherPriority priority, CancellationToken cancellationToken, TimeSpan timeout)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			Dispatcher.ValidatePriority(priority, "priority");
			if (timeout.TotalMilliseconds < 0.0 && timeout != TimeSpan.FromMilliseconds(-1.0))
			{
				throw new ArgumentOutOfRangeException("timeout");
			}
			if (!cancellationToken.IsCancellationRequested && priority == DispatcherPriority.Send && this.CheckAccess())
			{
				SynchronizationContext synchronizationContext = SynchronizationContext.Current;
				try
				{
					DispatcherSynchronizationContext synchronizationContext2;
					if (BaseCompatibilityPreferences.GetReuseDispatcherSynchronizationContextInstance())
					{
						synchronizationContext2 = this._defaultDispatcherSynchronizationContext;
					}
					else if (BaseCompatibilityPreferences.GetFlowDispatcherSynchronizationContextPriority())
					{
						synchronizationContext2 = new DispatcherSynchronizationContext(this, priority);
					}
					else
					{
						synchronizationContext2 = new DispatcherSynchronizationContext(this, DispatcherPriority.Normal);
					}
					SynchronizationContext.SetSynchronizationContext(synchronizationContext2);
					return callback();
				}
				finally
				{
					SynchronizationContext.SetSynchronizationContext(synchronizationContext);
				}
			}
			DispatcherOperation<TResult> operation = new DispatcherOperation<TResult>(this, priority, callback);
			return (TResult)((object)this.InvokeImpl(operation, cancellationToken, timeout));
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x00055510 File Offset: 0x00053B10
		public DispatcherOperation InvokeAsync(Action callback)
		{
			return this.InvokeAsync(callback, DispatcherPriority.Normal, CancellationToken.None);
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x00055520 File Offset: 0x00053B20
		public DispatcherOperation InvokeAsync(Action callback, DispatcherPriority priority)
		{
			return this.InvokeAsync(callback, priority, CancellationToken.None);
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x00055530 File Offset: 0x00053B30
		public DispatcherOperation InvokeAsync(Action callback, DispatcherPriority priority, CancellationToken cancellationToken)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			Dispatcher.ValidatePriority(priority, "priority");
			DispatcherOperation dispatcherOperation = new DispatcherOperation(this, priority, callback);
			this.InvokeAsyncImpl(dispatcherOperation, cancellationToken);
			return dispatcherOperation;
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x00055568 File Offset: 0x00053B68
		public DispatcherOperation<TResult> InvokeAsync<TResult>(Func<TResult> callback)
		{
			return this.InvokeAsync<TResult>(callback, DispatcherPriority.Normal, CancellationToken.None);
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x00055578 File Offset: 0x00053B78
		public DispatcherOperation<TResult> InvokeAsync<TResult>(Func<TResult> callback, DispatcherPriority priority)
		{
			return this.InvokeAsync<TResult>(callback, priority, CancellationToken.None);
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x00055588 File Offset: 0x00053B88
		public DispatcherOperation<TResult> InvokeAsync<TResult>(Func<TResult> callback, DispatcherPriority priority, CancellationToken cancellationToken)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			Dispatcher.ValidatePriority(priority, "priority");
			DispatcherOperation<TResult> dispatcherOperation = new DispatcherOperation<TResult>(this, priority, callback);
			this.InvokeAsyncImpl(dispatcherOperation, cancellationToken);
			return dispatcherOperation;
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x000555C0 File Offset: 0x00053BC0
		private DispatcherOperation LegacyBeginInvokeImpl(DispatcherPriority priority, Delegate method, object args, int numArgs)
		{
			Dispatcher.ValidatePriority(priority, "priority");
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			DispatcherOperation dispatcherOperation = new DispatcherOperation(this, method, priority, args, numArgs);
			this.InvokeAsyncImpl(dispatcherOperation, CancellationToken.None);
			return dispatcherOperation;
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x00055600 File Offset: 0x00053C00
		private void InvokeAsyncImpl(DispatcherOperation operation, CancellationToken cancellationToken)
		{
			DispatcherHooks dispatcherHooks = null;
			bool flag = false;
			object instanceLock = this._instanceLock;
			lock (instanceLock)
			{
				if (!cancellationToken.IsCancellationRequested && !this._hasShutdownFinished && !Environment.HasShutdownStarted)
				{
					operation._item = this._queue.Enqueue(operation.Priority, operation);
					flag = this.RequestProcessing();
					if (flag)
					{
						dispatcherHooks = this._hooks;
					}
					else
					{
						this._queue.RemoveItem(operation._item);
					}
				}
			}
			if (flag)
			{
				if (cancellationToken.CanBeCanceled)
				{
					CancellationTokenRegistration cancellationRegistration = cancellationToken.Register(delegate(object s)
					{
						((DispatcherOperation)s).Abort();
					}, operation);
					operation.Aborted += delegate(object s, EventArgs e)
					{
						cancellationRegistration.Dispose();
					};
					operation.Completed += delegate(object s, EventArgs e)
					{
						cancellationRegistration.Dispose();
					};
				}
				if (dispatcherHooks != null)
				{
					dispatcherHooks.RaiseOperationPosted(this, operation);
				}
				if (EventTrace.IsEnabled(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordDispatcher, EventTrace.Level.Info))
				{
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientUIContextPost, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordDispatcher, EventTrace.Level.Info, new object[]
					{
						operation.Priority,
						operation.Name,
						operation.Id
					});
					return;
				}
			}
			else
			{
				operation._status = DispatcherOperationStatus.Aborted;
				operation._taskSource.SetCanceled();
			}
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x00055768 File Offset: 0x00053D68
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public object Invoke(DispatcherPriority priority, Delegate method)
		{
			return this.LegacyInvokeImpl(priority, TimeSpan.FromMilliseconds(-1.0), method, null, 0);
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x00055782 File Offset: 0x00053D82
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object Invoke(DispatcherPriority priority, Delegate method, object arg)
		{
			return this.LegacyInvokeImpl(priority, TimeSpan.FromMilliseconds(-1.0), method, arg, 1);
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x0005579C File Offset: 0x00053D9C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object Invoke(DispatcherPriority priority, Delegate method, object arg, params object[] args)
		{
			return this.LegacyInvokeImpl(priority, TimeSpan.FromMilliseconds(-1.0), method, this.CombineParameters(arg, args), -1);
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x000557BE File Offset: 0x00053DBE
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object Invoke(DispatcherPriority priority, TimeSpan timeout, Delegate method)
		{
			return this.LegacyInvokeImpl(priority, timeout, method, null, 0);
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x000557CB File Offset: 0x00053DCB
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object Invoke(DispatcherPriority priority, TimeSpan timeout, Delegate method, object arg)
		{
			return this.LegacyInvokeImpl(priority, timeout, method, arg, 1);
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x000557D9 File Offset: 0x00053DD9
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public object Invoke(DispatcherPriority priority, TimeSpan timeout, Delegate method, object arg, params object[] args)
		{
			return this.LegacyInvokeImpl(priority, timeout, method, this.CombineParameters(arg, args), -1);
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x000557EF File Offset: 0x00053DEF
		public object Invoke(Delegate method, params object[] args)
		{
			return this.LegacyInvokeImpl(DispatcherPriority.Normal, TimeSpan.FromMilliseconds(-1.0), method, args, -1);
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x0005580A File Offset: 0x00053E0A
		public object Invoke(Delegate method, DispatcherPriority priority, params object[] args)
		{
			return this.LegacyInvokeImpl(priority, TimeSpan.FromMilliseconds(-1.0), method, args, -1);
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x00055824 File Offset: 0x00053E24
		public object Invoke(Delegate method, TimeSpan timeout, params object[] args)
		{
			return this.LegacyInvokeImpl(DispatcherPriority.Normal, timeout, method, args, -1);
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x00055832 File Offset: 0x00053E32
		public object Invoke(Delegate method, TimeSpan timeout, DispatcherPriority priority, params object[] args)
		{
			return this.LegacyInvokeImpl(priority, timeout, method, args, -1);
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x00055840 File Offset: 0x00053E40
		internal object LegacyInvokeImpl(DispatcherPriority priority, TimeSpan timeout, Delegate method, object args, int numArgs)
		{
			Dispatcher.ValidatePriority(priority, "priority");
			if (priority == DispatcherPriority.Inactive)
			{
				throw new ArgumentException(SR.Get("InvalidPriority"), "priority");
			}
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if (timeout.TotalMilliseconds < 0.0 && timeout != TimeSpan.FromMilliseconds(-1.0))
			{
				if (!this.CheckAccess())
				{
					throw new ArgumentOutOfRangeException("timeout");
				}
				timeout = TimeSpan.FromMilliseconds(-1.0);
			}
			if (priority == DispatcherPriority.Send && this.CheckAccess())
			{
				SynchronizationContext synchronizationContext = SynchronizationContext.Current;
				try
				{
					DispatcherSynchronizationContext synchronizationContext2;
					if (BaseCompatibilityPreferences.GetReuseDispatcherSynchronizationContextInstance())
					{
						synchronizationContext2 = this._defaultDispatcherSynchronizationContext;
					}
					else if (BaseCompatibilityPreferences.GetFlowDispatcherSynchronizationContextPriority())
					{
						synchronizationContext2 = new DispatcherSynchronizationContext(this, priority);
					}
					else
					{
						synchronizationContext2 = new DispatcherSynchronizationContext(this, DispatcherPriority.Normal);
					}
					SynchronizationContext.SetSynchronizationContext(synchronizationContext2);
					return this.WrappedInvoke(method, args, numArgs, null);
				}
				finally
				{
					SynchronizationContext.SetSynchronizationContext(synchronizationContext);
				}
			}
			DispatcherOperation operation = new DispatcherOperation(this, method, priority, args, numArgs);
			return this.InvokeImpl(operation, CancellationToken.None, timeout);
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x00055950 File Offset: 0x00053F50
		private object InvokeImpl(DispatcherOperation operation, CancellationToken cancellationToken, TimeSpan timeout)
		{
			object result = null;
			if (!cancellationToken.IsCancellationRequested)
			{
				this.InvokeAsyncImpl(operation, cancellationToken);
				CancellationToken cancellationToken2 = CancellationToken.None;
				CancellationTokenRegistration cancellationTokenRegistration = default(CancellationTokenRegistration);
				CancellationTokenSource cancellationTokenSource = null;
				if (timeout.TotalMilliseconds >= 0.0)
				{
					cancellationTokenSource = new CancellationTokenSource(timeout);
					cancellationToken2 = cancellationTokenSource.Token;
					cancellationTokenRegistration = cancellationToken2.Register(delegate(object s)
					{
						((DispatcherOperation)s).Abort();
					}, operation);
				}
				try
				{
					operation.Wait();
					result = operation.Result;
				}
				catch (OperationCanceledException)
				{
					if (cancellationToken2.IsCancellationRequested)
					{
						throw new TimeoutException();
					}
					throw;
				}
				finally
				{
					cancellationTokenRegistration.Dispose();
					if (cancellationTokenSource != null)
					{
						cancellationTokenSource.Dispose();
					}
				}
			}
			return result;
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x00055A1C File Offset: 0x0005401C
		public DispatcherProcessingDisabled DisableProcessing()
		{
			this.VerifyAccess();
			this._disableProcessingCount++;
			return new DispatcherProcessingDisabled
			{
				_dispatcher = this
			};
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x00055A4E File Offset: 0x0005404E
		public static void ValidatePriority(DispatcherPriority priority, string parameterName)
		{
			if (!Dispatcher._foregroundPriorityRange.Contains(priority) && !Dispatcher._backgroundPriorityRange.Contains(priority) && !Dispatcher._idlePriorityRange.Contains(priority) && priority != DispatcherPriority.Inactive)
			{
				throw new InvalidEnumArgumentException(parameterName, (int)priority, typeof(DispatcherPriority));
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000EFE RID: 3838 RVA: 0x00055A8C File Offset: 0x0005408C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public DispatcherHooks Hooks
		{
			get
			{
				DispatcherHooks result = null;
				object instanceLock = this._instanceLock;
				lock (instanceLock)
				{
					if (this._hooks == null)
					{
						this._hooks = new DispatcherHooks();
					}
					result = this._hooks;
				}
				return result;
			}
		}

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x06000EFF RID: 3839 RVA: 0x00055AE4 File Offset: 0x000540E4
		// (remove) Token: 0x06000F00 RID: 3840 RVA: 0x00055AFD File Offset: 0x000540FD
		public event DispatcherUnhandledExceptionFilterEventHandler UnhandledExceptionFilter
		{
			add
			{
				this._unhandledExceptionFilter = (DispatcherUnhandledExceptionFilterEventHandler)Delegate.Combine(this._unhandledExceptionFilter, value);
			}
			remove
			{
				this._unhandledExceptionFilter = (DispatcherUnhandledExceptionFilterEventHandler)Delegate.Remove(this._unhandledExceptionFilter, value);
			}
		}

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x06000F01 RID: 3841 RVA: 0x00055B18 File Offset: 0x00054118
		// (remove) Token: 0x06000F02 RID: 3842 RVA: 0x00055B50 File Offset: 0x00054150
		public event DispatcherUnhandledExceptionEventHandler UnhandledException;

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000F03 RID: 3843 RVA: 0x00055B85 File Offset: 0x00054185
		// (set) Token: 0x06000F04 RID: 3844 RVA: 0x00055B8D File Offset: 0x0005418D
		internal object Reserved0
		{
			[FriendAccessAllowed]
			get
			{
				return this._reserved0;
			}
			[FriendAccessAllowed]
			set
			{
				this._reserved0 = value;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000F05 RID: 3845 RVA: 0x00055B96 File Offset: 0x00054196
		// (set) Token: 0x06000F06 RID: 3846 RVA: 0x00055B9E File Offset: 0x0005419E
		internal object Reserved1
		{
			[FriendAccessAllowed]
			get
			{
				return this._reserved1;
			}
			[FriendAccessAllowed]
			set
			{
				this._reserved1 = value;
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000F07 RID: 3847 RVA: 0x00055BA7 File Offset: 0x000541A7
		// (set) Token: 0x06000F08 RID: 3848 RVA: 0x00055BAF File Offset: 0x000541AF
		internal object Reserved2
		{
			[FriendAccessAllowed]
			get
			{
				return this._reserved2;
			}
			[FriendAccessAllowed]
			set
			{
				this._reserved2 = value;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000F09 RID: 3849 RVA: 0x00055BB8 File Offset: 0x000541B8
		// (set) Token: 0x06000F0A RID: 3850 RVA: 0x00055BC0 File Offset: 0x000541C0
		internal object Reserved3
		{
			[FriendAccessAllowed]
			get
			{
				return this._reserved3;
			}
			[FriendAccessAllowed]
			set
			{
				this._reserved3 = value;
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000F0B RID: 3851 RVA: 0x00055BC9 File Offset: 0x000541C9
		// (set) Token: 0x06000F0C RID: 3852 RVA: 0x00055BD1 File Offset: 0x000541D1
		internal object Reserved4
		{
			[FriendAccessAllowed]
			get
			{
				return this._reserved4;
			}
			[FriendAccessAllowed]
			set
			{
				this._reserved4 = value;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000F0D RID: 3853 RVA: 0x00055BDC File Offset: 0x000541DC
		// (set) Token: 0x06000F0E RID: 3854 RVA: 0x00055C14 File Offset: 0x00054214
		internal object PtsCache
		{
			[FriendAccessAllowed]
			get
			{
				if (!this._hasRequestProcessingFailed)
				{
					return this._reservedPtsCache;
				}
				Tuple<object, List<string>> tuple = this._reservedPtsCache as Tuple<object, List<string>>;
				if (tuple == null)
				{
					return this._reservedPtsCache;
				}
				return tuple.Item1;
			}
			[FriendAccessAllowed]
			set
			{
				if (!this._hasRequestProcessingFailed)
				{
					this._reservedPtsCache = value;
					return;
				}
				Tuple<object, List<string>> tuple = this._reservedPtsCache as Tuple<object, List<string>>;
				List<string> item = (tuple != null) ? tuple.Item2 : new List<string>();
				this._reservedPtsCache = new Tuple<object, List<string>>(value, item);
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000F0F RID: 3855 RVA: 0x00055C5B File Offset: 0x0005425B
		// (set) Token: 0x06000F10 RID: 3856 RVA: 0x00055C63 File Offset: 0x00054263
		internal object InputMethod
		{
			[FriendAccessAllowed]
			get
			{
				return this._reservedInputMethod;
			}
			[FriendAccessAllowed]
			set
			{
				this._reservedInputMethod = value;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000F11 RID: 3857 RVA: 0x00055C6C File Offset: 0x0005426C
		// (set) Token: 0x06000F12 RID: 3858 RVA: 0x00055C74 File Offset: 0x00054274
		internal object InputManager
		{
			[FriendAccessAllowed]
			get
			{
				return this._reservedInputManager;
			}
			[FriendAccessAllowed]
			set
			{
				this._reservedInputManager = value;
			}
		}

		// Token: 0x06000F13 RID: 3859 RVA: 0x00055C80 File Offset: 0x00054280
		private Dispatcher()
		{
			this._queue = new PriorityQueue<DispatcherOperation>();
			Dispatcher._tlsDispatcher = this;
			this._dispatcherThread = Thread.CurrentThread;
			object globalLock = Dispatcher._globalLock;
			lock (globalLock)
			{
				Dispatcher._dispatchers.Add(new WeakReference(this));
			}
			this._unhandledExceptionEventArgs = new DispatcherUnhandledExceptionEventArgs(this);
			this._exceptionFilterEventArgs = new DispatcherUnhandledExceptionFilterEventArgs(this);
			this._defaultDispatcherSynchronizationContext = new DispatcherSynchronizationContext(this);
			MessageOnlyHwndWrapper value = new MessageOnlyHwndWrapper();
			this._window = new SecurityCriticalData<MessageOnlyHwndWrapper>(value);
			this._hook = new HwndWrapperHook(this.WndProcHook);
			this._window.Value.AddHook(this._hook);
			AccessibilitySwitches.VerifySwitches(this);
		}

		// Token: 0x06000F14 RID: 3860 RVA: 0x00055D68 File Offset: 0x00054368
		internal Dispatcher(bool isSentinel)
		{
			this._dispatcherThread = null;
			this._startingShutdown = true;
			this._hasShutdownStarted = true;
			this._hasShutdownFinished = true;
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x00055DA4 File Offset: 0x000543A4
		private void StartShutdownImpl()
		{
			if (!this._startingShutdown)
			{
				this._startingShutdown = true;
				if (this.ShutdownStarted != null)
				{
					this.ShutdownStarted(this, EventArgs.Empty);
				}
				this._hasShutdownStarted = true;
				CulturePreservingExecutionContext value = CulturePreservingExecutionContext.Capture();
				this._shutdownExecutionContext = new SecurityCriticalDataClass<CulturePreservingExecutionContext>(value);
				if (this._frameDepth <= 0)
				{
					this.ShutdownImpl();
				}
			}
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x00055E04 File Offset: 0x00054404
		private void ShutdownImpl()
		{
			if (!this._hasShutdownFinished)
			{
				if (this._shutdownExecutionContext != null && this._shutdownExecutionContext.Value != null)
				{
					CulturePreservingExecutionContext.Run(this._shutdownExecutionContext.Value, new ContextCallback(this.ShutdownImplInSecurityContext), null);
				}
				else
				{
					this.ShutdownImplInSecurityContext(null);
				}
				this._shutdownExecutionContext = null;
			}
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x00055E5C File Offset: 0x0005445C
		private void ShutdownImplInSecurityContext(object state)
		{
			if (this.ShutdownFinished != null)
			{
				this.ShutdownFinished(this, EventArgs.Empty);
			}
			MessageOnlyHwndWrapper messageOnlyHwndWrapper = null;
			object instanceLock = this._instanceLock;
			lock (instanceLock)
			{
				messageOnlyHwndWrapper = this._window.Value;
				this._window = new SecurityCriticalData<MessageOnlyHwndWrapper>(null);
			}
			messageOnlyHwndWrapper.Dispose();
			instanceLock = this._instanceLock;
			lock (instanceLock)
			{
				this._hasShutdownFinished = true;
			}
			DispatcherOperation dispatcherOperation = null;
			do
			{
				instanceLock = this._instanceLock;
				lock (instanceLock)
				{
					if (this._queue.MaxPriority != DispatcherPriority.Invalid)
					{
						dispatcherOperation = this._queue.Peek();
					}
					else
					{
						dispatcherOperation = null;
					}
				}
				if (dispatcherOperation != null)
				{
					dispatcherOperation.Abort();
				}
			}
			while (dispatcherOperation != null);
			instanceLock = this._instanceLock;
			lock (instanceLock)
			{
				this._queue = null;
				this._timers = null;
				this._reserved0 = null;
				this._reserved1 = null;
				this._reserved2 = null;
				this._reserved3 = null;
				this._reserved4 = null;
				this._reservedInputMethod = null;
				this._reservedInputManager = null;
			}
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x00055FC0 File Offset: 0x000545C0
		internal bool SetPriority(DispatcherOperation operation, DispatcherPriority priority)
		{
			bool flag = false;
			DispatcherHooks dispatcherHooks = null;
			object instanceLock = this._instanceLock;
			lock (instanceLock)
			{
				if (this._queue != null && operation._item.IsQueued)
				{
					this._queue.ChangeItemPriority(operation._item, priority);
					flag = true;
					if (flag)
					{
						this.RequestProcessing();
						dispatcherHooks = this._hooks;
					}
				}
			}
			if (flag)
			{
				if (dispatcherHooks != null)
				{
					dispatcherHooks.RaiseOperationPriorityChanged(this, operation);
				}
				if (EventTrace.IsEnabled(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordDispatcher, EventTrace.Level.Info))
				{
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientUIContextPromote, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordDispatcher, EventTrace.Level.Info, new object[]
					{
						priority,
						operation.Name,
						operation.Id
					});
				}
			}
			return flag;
		}

		// Token: 0x06000F19 RID: 3865 RVA: 0x00056090 File Offset: 0x00054690
		internal bool Abort(DispatcherOperation operation)
		{
			bool flag = false;
			DispatcherHooks dispatcherHooks = null;
			object instanceLock = this._instanceLock;
			lock (instanceLock)
			{
				if (this._queue != null && operation._item.IsQueued)
				{
					this._queue.RemoveItem(operation._item);
					operation._status = DispatcherOperationStatus.Aborted;
					flag = true;
					dispatcherHooks = this._hooks;
				}
			}
			if (flag)
			{
				if (dispatcherHooks != null)
				{
					dispatcherHooks.RaiseOperationAborted(this, operation);
				}
				if (EventTrace.IsEnabled(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordDispatcher, EventTrace.Level.Info))
				{
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientUIContextAbort, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordDispatcher, EventTrace.Level.Info, new object[]
					{
						operation.Priority,
						operation.Name,
						operation.Id
					});
				}
			}
			return flag;
		}

		// Token: 0x06000F1A RID: 3866 RVA: 0x00056164 File Offset: 0x00054764
		private void ProcessQueue()
		{
			DispatcherPriority dispatcherPriority = DispatcherPriority.Invalid;
			DispatcherOperation dispatcherOperation = null;
			DispatcherHooks dispatcherHooks = null;
			object instanceLock = this._instanceLock;
			lock (instanceLock)
			{
				this._postedProcessingType = 0;
				bool flag2 = !this.IsInputPending();
				dispatcherPriority = this._queue.MaxPriority;
				if (dispatcherPriority != DispatcherPriority.Invalid && dispatcherPriority != DispatcherPriority.Inactive && (Dispatcher._foregroundPriorityRange.Contains(dispatcherPriority) || flag2))
				{
					dispatcherOperation = this._queue.Dequeue();
					dispatcherHooks = this._hooks;
				}
				dispatcherPriority = this._queue.MaxPriority;
				this.RequestProcessing();
			}
			if (dispatcherOperation != null)
			{
				bool flag3 = false;
				if (EventTrace.IsEnabled(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordDispatcher, EventTrace.Level.Info))
				{
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientUIContextDispatchBegin, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordDispatcher, EventTrace.Level.Info, new object[]
					{
						dispatcherOperation.Priority,
						dispatcherOperation.Name,
						dispatcherOperation.Id
					});
					flag3 = true;
				}
				if (dispatcherHooks != null)
				{
					dispatcherHooks.RaiseOperationStarted(this, dispatcherOperation);
				}
				dispatcherOperation.Invoke();
				if (dispatcherHooks != null)
				{
					dispatcherHooks.RaiseOperationCompleted(this, dispatcherOperation);
				}
				if (flag3)
				{
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientUIContextDispatchEnd, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordDispatcher, EventTrace.Level.Info);
					if (Dispatcher._idlePriorityRange.Contains(dispatcherPriority))
					{
						EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientUIContextIdle, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordDispatcher, EventTrace.Level.Info);
					}
				}
				dispatcherOperation.InvokeCompletions();
			}
		}

		// Token: 0x06000F1B RID: 3867 RVA: 0x000562BC File Offset: 0x000548BC
		private void ShutdownCallbackInternal()
		{
			this.StartShutdownImpl();
		}

		// Token: 0x06000F1C RID: 3868 RVA: 0x000562C4 File Offset: 0x000548C4
		private void PushFrameImpl(DispatcherFrame frame)
		{
			SynchronizationContext synchronizationContext = null;
			MSG msg = default(MSG);
			this._frameDepth++;
			try
			{
				synchronizationContext = SynchronizationContext.Current;
				SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(this));
				try
				{
					while (frame.Continue && this.GetMessage(ref msg, IntPtr.Zero, 0, 0))
					{
						this.TranslateAndDispatchMessage(ref msg);
					}
					if (this._frameDepth == 1 && this._hasShutdownStarted)
					{
						this.ShutdownImpl();
					}
				}
				finally
				{
					SynchronizationContext.SetSynchronizationContext(synchronizationContext);
				}
			}
			finally
			{
				this._frameDepth--;
				if (this._frameDepth == 0)
				{
					this._exitAllFrames = false;
				}
			}
		}

		// Token: 0x06000F1D RID: 3869 RVA: 0x00056378 File Offset: 0x00054978
		private bool GetMessage(ref MSG msg, IntPtr hwnd, int minMessage, int maxMessage)
		{
			UnsafeNativeMethods.ITfMessagePump messagePump = this.GetMessagePump();
			bool result;
			try
			{
				if (messagePump == null)
				{
					result = UnsafeNativeMethods.GetMessageW(ref msg, new HandleRef(this, hwnd), minMessage, maxMessage);
				}
				else
				{
					int num;
					messagePump.GetMessageW(ref msg, hwnd, minMessage, maxMessage, out num);
					if (num == -1)
					{
						throw new Win32Exception();
					}
					if (num == 0)
					{
						result = false;
					}
					else
					{
						result = true;
					}
				}
			}
			finally
			{
				if (messagePump != null)
				{
					Marshal.ReleaseComObject(messagePump);
				}
			}
			return result;
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x000563E0 File Offset: 0x000549E0
		private UnsafeNativeMethods.ITfMessagePump GetMessagePump()
		{
			UnsafeNativeMethods.ITfMessagePump result = null;
			if (this._isTSFMessagePumpEnabled && Thread.CurrentThread.GetApartmentState() == ApartmentState.STA && TextServicesLoader.ServicesInstalled)
			{
				UnsafeNativeMethods.ITfThreadMgr tfThreadMgr = TextServicesLoader.Load();
				if (tfThreadMgr != null)
				{
					result = (tfThreadMgr as UnsafeNativeMethods.ITfMessagePump);
				}
			}
			return result;
		}

		// Token: 0x170002CE RID: 718
		// (set) Token: 0x06000F1F RID: 3871 RVA: 0x0005641B File Offset: 0x00054A1B
		[FriendAccessAllowed]
		internal bool IsTSFMessagePumpEnabled
		{
			set
			{
				this._isTSFMessagePumpEnabled = value;
			}
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x00056424 File Offset: 0x00054A24
		private void TranslateAndDispatchMessage(ref MSG msg)
		{
			if (!ComponentDispatcher.RaiseThreadMessage(ref msg))
			{
				UnsafeNativeMethods.TranslateMessage(ref msg);
				UnsafeNativeMethods.DispatchMessage(ref msg);
			}
		}

		// Token: 0x06000F21 RID: 3873 RVA: 0x0005643C File Offset: 0x00054A3C
		private IntPtr WndProcHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
		{
			if (this._disableProcessingCount > 0)
			{
				throw new InvalidOperationException(SR.Get("DispatcherProcessingDisabledButStillPumping"));
			}
			if (msg == 2)
			{
				if (!this._hasShutdownStarted && !this._hasShutdownFinished)
				{
					this.ShutdownImpl();
				}
			}
			else if (msg == (int)Dispatcher._msgProcessQueue)
			{
				this.ProcessQueue();
			}
			else if (msg == 275 && (int)wParam == 1)
			{
				SafeNativeMethods.KillTimer(new HandleRef(this, hwnd), 1);
				this.ProcessQueue();
			}
			else if (msg == 275 && (int)wParam == 2)
			{
				this.KillWin32Timer();
				this.PromoteTimers(Environment.TickCount);
			}
			DispatcherHooks dispatcherHooks = null;
			bool flag = false;
			object instanceLock = this._instanceLock;
			lock (instanceLock)
			{
				flag = (this._postedProcessingType < 1);
				if (flag)
				{
					dispatcherHooks = this._hooks;
				}
			}
			if (flag)
			{
				if (dispatcherHooks != null)
				{
					dispatcherHooks.RaiseDispatcherInactive(this);
				}
				ComponentDispatcher.RaiseIdle();
			}
			return IntPtr.Zero;
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x00056538 File Offset: 0x00054B38
		private bool IsInputPending()
		{
			return UnsafeNativeMethods.MsgWaitForMultipleObjectsEx(0, null, 0, 8207, 4) == 0;
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x0005654B File Offset: 0x00054B4B
		private bool RequestProcessing()
		{
			return this.CriticalRequestProcessing(false);
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x00056554 File Offset: 0x00054B54
		internal bool CriticalRequestProcessing(bool force)
		{
			bool result = true;
			if (this.IsWindowNull())
			{
				return false;
			}
			DispatcherPriority maxPriority = this._queue.MaxPriority;
			if (maxPriority != DispatcherPriority.Invalid && maxPriority != DispatcherPriority.Inactive)
			{
				if (force)
				{
					if (this._postedProcessingType == 1)
					{
						SafeNativeMethods.KillTimer(new HandleRef(this, this._window.Value.Handle), 1);
					}
					else if (this._postedProcessingType == 2)
					{
						MSG msg = default(MSG);
						UnsafeNativeMethods.PeekMessage(ref msg, new HandleRef(this, this._window.Value.Handle), Dispatcher._msgProcessQueue, Dispatcher._msgProcessQueue, 1);
					}
					this._postedProcessingType = 0;
				}
				if (Dispatcher._foregroundPriorityRange.Contains(maxPriority))
				{
					result = this.RequestForegroundProcessing();
				}
				else
				{
					result = this.RequestBackgroundProcessing();
				}
			}
			return result;
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x00056610 File Offset: 0x00054C10
		private bool IsWindowNull()
		{
			return this._window.Value == null;
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x00056624 File Offset: 0x00054C24
		private bool RequestForegroundProcessing()
		{
			if (this._postedProcessingType < 2)
			{
				if (this._postedProcessingType == 1)
				{
					SafeNativeMethods.KillTimer(new HandleRef(this, this._window.Value.Handle), 1);
				}
				this._postedProcessingType = 2;
				bool flag = UnsafeNativeMethods.TryPostMessage(new HandleRef(this, this._window.Value.Handle), Dispatcher._msgProcessQueue, IntPtr.Zero, IntPtr.Zero);
				if (!flag)
				{
					this.OnRequestProcessingFailure("TryPostMessage");
				}
				return flag;
			}
			return true;
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x000566A4 File Offset: 0x00054CA4
		private bool RequestBackgroundProcessing()
		{
			bool flag = true;
			if (this._postedProcessingType < 1)
			{
				if (this.IsInputPending())
				{
					this._postedProcessingType = 1;
					flag = SafeNativeMethods.TrySetTimer(new HandleRef(this, this._window.Value.Handle), 1, 1);
					if (!flag)
					{
						this.OnRequestProcessingFailure("TrySetTimer");
					}
				}
				else
				{
					flag = this.RequestForegroundProcessing();
				}
			}
			return flag;
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x00056704 File Offset: 0x00054D04
		private void OnRequestProcessingFailure(string methodName)
		{
			if (!this._hasRequestProcessingFailed)
			{
				this._reservedPtsCache = new Tuple<object, List<string>>(this._reservedPtsCache, new List<string>());
				this._hasRequestProcessingFailed = true;
			}
			Tuple<object, List<string>> tuple = this._reservedPtsCache as Tuple<object, List<string>>;
			if (tuple != null)
			{
				List<string> item = tuple.Item2;
				item.Add(string.Format(CultureInfo.InvariantCulture, "{0:O} {1} failed", DateTime.Now, methodName));
				if (item.Count > 1000)
				{
					item.RemoveRange(100, item.Count - 200);
					item.Insert(100, "... entries removed to conserve memory ...");
				}
			}
			switch (BaseCompatibilityPreferences.HandleDispatcherRequestProcessingFailure)
			{
			case BaseCompatibilityPreferences.HandleDispatcherRequestProcessingFailureOptions.Continue:
				break;
			case BaseCompatibilityPreferences.HandleDispatcherRequestProcessingFailureOptions.Throw:
				throw new InvalidOperationException(SR.Get("DispatcherRequestProcessingFailed"));
			case BaseCompatibilityPreferences.HandleDispatcherRequestProcessingFailureOptions.Reset:
				this._postedProcessingType = 0;
				break;
			default:
				return;
			}
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x000567CC File Offset: 0x00054DCC
		internal void PromoteTimers(int currentTimeInTicks)
		{
			try
			{
				List<DispatcherTimer> list = null;
				long num = 0L;
				object instanceLock = this._instanceLock;
				lock (instanceLock)
				{
					if (!this._hasShutdownFinished && this._dueTimeFound && this._dueTimeInTicks - currentTimeInTicks <= 0)
					{
						list = this._timers;
						num = this._timersVersion;
					}
				}
				if (list != null)
				{
					DispatcherTimer dispatcherTimer = null;
					int i = 0;
					do
					{
						instanceLock = this._instanceLock;
						lock (instanceLock)
						{
							dispatcherTimer = null;
							if (num != this._timersVersion)
							{
								num = this._timersVersion;
								i = 0;
							}
							while (i < this._timers.Count)
							{
								if (list[i]._dueTimeInTicks - currentTimeInTicks <= 0)
								{
									dispatcherTimer = list[i];
									list.RemoveAt(i);
									break;
								}
								i++;
							}
						}
						if (dispatcherTimer != null)
						{
							dispatcherTimer.Promote();
						}
					}
					while (dispatcherTimer != null);
				}
			}
			finally
			{
				this.UpdateWin32Timer();
			}
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x000568E0 File Offset: 0x00054EE0
		internal void AddTimer(DispatcherTimer timer)
		{
			object instanceLock = this._instanceLock;
			lock (instanceLock)
			{
				if (!this._hasShutdownFinished)
				{
					this._timers.Add(timer);
					this._timersVersion += 1L;
				}
			}
			this.UpdateWin32Timer();
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x00056944 File Offset: 0x00054F44
		internal void RemoveTimer(DispatcherTimer timer)
		{
			object instanceLock = this._instanceLock;
			lock (instanceLock)
			{
				if (!this._hasShutdownFinished)
				{
					this._timers.Remove(timer);
					this._timersVersion += 1L;
				}
			}
			this.UpdateWin32Timer();
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x000569A8 File Offset: 0x00054FA8
		internal void UpdateWin32Timer()
		{
			if (this.CheckAccess())
			{
				this.UpdateWin32TimerFromDispatcherThread(null);
				return;
			}
			this.BeginInvoke(DispatcherPriority.Send, new DispatcherOperationCallback(this.UpdateWin32TimerFromDispatcherThread), null);
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x000569D4 File Offset: 0x00054FD4
		private object UpdateWin32TimerFromDispatcherThread(object unused)
		{
			object instanceLock = this._instanceLock;
			lock (instanceLock)
			{
				if (!this._hasShutdownFinished)
				{
					bool dueTimeFound = this._dueTimeFound;
					int dueTimeInTicks = this._dueTimeInTicks;
					this._dueTimeFound = false;
					this._dueTimeInTicks = 0;
					if (this._timers.Count > 0)
					{
						for (int i = 0; i < this._timers.Count; i++)
						{
							DispatcherTimer dispatcherTimer = this._timers[i];
							if (!this._dueTimeFound || dispatcherTimer._dueTimeInTicks - this._dueTimeInTicks < 0)
							{
								this._dueTimeFound = true;
								this._dueTimeInTicks = dispatcherTimer._dueTimeInTicks;
							}
						}
					}
					if (this._dueTimeFound)
					{
						if (!this._isWin32TimerSet || !dueTimeFound || dueTimeInTicks != this._dueTimeInTicks)
						{
							this.SetWin32Timer(this._dueTimeInTicks);
						}
					}
					else if (dueTimeFound)
					{
						this.KillWin32Timer();
					}
				}
			}
			return null;
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x00056AD0 File Offset: 0x000550D0
		private void SetWin32Timer(int dueTimeInTicks)
		{
			if (!this.IsWindowNull())
			{
				int num = dueTimeInTicks - Environment.TickCount;
				if (num < 1)
				{
					num = 1;
				}
				SafeNativeMethods.SetTimer(new HandleRef(this, this._window.Value.Handle), 2, num);
				this._isWin32TimerSet = true;
			}
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x00056B17 File Offset: 0x00055117
		private void KillWin32Timer()
		{
			if (!this.IsWindowNull())
			{
				SafeNativeMethods.KillTimer(new HandleRef(this, this._window.Value.Handle), 2);
				this._isWin32TimerSet = false;
			}
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x00056B45 File Offset: 0x00055145
		private static bool ExceptionFilterStatic(object source, Exception e)
		{
			return ((Dispatcher)source).ExceptionFilter(e);
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x00056B54 File Offset: 0x00055154
		private bool ExceptionFilter(Exception e)
		{
			if (!e.Data.Contains(Dispatcher.ExceptionDataKey))
			{
				e.Data.Add(Dispatcher.ExceptionDataKey, null);
				bool flag = this.HasUnhandledExceptionHandler;
				if (this._unhandledExceptionFilter != null)
				{
					this._exceptionFilterEventArgs.Initialize(e, flag);
					bool flag2 = false;
					try
					{
						this._unhandledExceptionFilter(this, this._exceptionFilterEventArgs);
						flag2 = true;
					}
					finally
					{
						if (flag2)
						{
							flag = this._exceptionFilterEventArgs.RequestCatch;
						}
					}
				}
				return flag;
			}
			return false;
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x00056BE0 File Offset: 0x000551E0
		private static bool CatchExceptionStatic(object source, Exception e)
		{
			return ((Dispatcher)source).CatchException(e);
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x00056BF0 File Offset: 0x000551F0
		private bool CatchException(Exception e)
		{
			bool result = false;
			if (this.UnhandledException != null)
			{
				this._unhandledExceptionEventArgs.Initialize(e, false);
				bool flag = false;
				try
				{
					this.UnhandledException(this, this._unhandledExceptionEventArgs);
					result = this._unhandledExceptionEventArgs.Handled;
					flag = true;
				}
				finally
				{
					if (!flag)
					{
						result = false;
					}
				}
			}
			return result;
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000F34 RID: 3892 RVA: 0x00056C50 File Offset: 0x00055250
		private bool HasUnhandledExceptionHandler
		{
			get
			{
				return this.UnhandledException != null;
			}
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x00056C5B File Offset: 0x0005525B
		[FriendAccessAllowed]
		internal object WrappedInvoke(Delegate callback, object args, int numArgs, Delegate catchHandler)
		{
			return Dispatcher._exceptionWrapper.TryCatchWhen(this, callback, args, numArgs, catchHandler);
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x00056C70 File Offset: 0x00055270
		private object[] CombineParameters(object arg, object[] args)
		{
			object[] array = new object[1 + ((args == null) ? 1 : args.Length)];
			array[0] = arg;
			if (args != null)
			{
				Array.Copy(args, 0, array, 1, args.Length);
			}
			else
			{
				array[1] = null;
			}
			return array;
		}

		// Token: 0x04001250 RID: 4688
		private const int PROCESS_NONE = 0;

		// Token: 0x04001251 RID: 4689
		private const int PROCESS_BACKGROUND = 1;

		// Token: 0x04001252 RID: 4690
		private const int PROCESS_FOREGROUND = 2;

		// Token: 0x04001253 RID: 4691
		private const int TIMERID_BACKGROUND = 1;

		// Token: 0x04001254 RID: 4692
		private const int TIMERID_TIMERS = 2;

		// Token: 0x04001255 RID: 4693
		private const int DELTA_BACKGROUND = 1;

		// Token: 0x04001256 RID: 4694
		private static List<WeakReference> _dispatchers;

		// Token: 0x04001257 RID: 4695
		private static WeakReference _possibleDispatcher;

		// Token: 0x04001258 RID: 4696
		private static object _globalLock;

		// Token: 0x04001259 RID: 4697
		[ThreadStatic]
		private static Dispatcher _tlsDispatcher;

		// Token: 0x0400125A RID: 4698
		private Thread _dispatcherThread;

		// Token: 0x0400125B RID: 4699
		private int _frameDepth;

		// Token: 0x0400125C RID: 4700
		internal bool _exitAllFrames;

		// Token: 0x0400125D RID: 4701
		private bool _startingShutdown;

		// Token: 0x0400125E RID: 4702
		internal bool _hasShutdownStarted;

		// Token: 0x0400125F RID: 4703
		private SecurityCriticalDataClass<CulturePreservingExecutionContext> _shutdownExecutionContext;

		// Token: 0x04001260 RID: 4704
		internal int _disableProcessingCount;

		// Token: 0x04001261 RID: 4705
		private static PriorityRange _foregroundPriorityRange = new PriorityRange(DispatcherPriority.Loaded, true, DispatcherPriority.Send, true);

		// Token: 0x04001262 RID: 4706
		private static PriorityRange _backgroundPriorityRange = new PriorityRange(DispatcherPriority.Background, true, DispatcherPriority.Input, true);

		// Token: 0x04001263 RID: 4707
		private static PriorityRange _idlePriorityRange = new PriorityRange(DispatcherPriority.SystemIdle, true, DispatcherPriority.ContextIdle, true);

		// Token: 0x04001264 RID: 4708
		private SecurityCriticalData<MessageOnlyHwndWrapper> _window;

		// Token: 0x04001265 RID: 4709
		private HwndWrapperHook _hook;

		// Token: 0x04001266 RID: 4710
		private int _postedProcessingType;

		// Token: 0x04001267 RID: 4711
		private static WindowMessage _msgProcessQueue;

		// Token: 0x04001268 RID: 4712
		private static ExceptionWrapper _exceptionWrapper;

		// Token: 0x04001269 RID: 4713
		private static readonly object ExceptionDataKey = new object();

		// Token: 0x0400126A RID: 4714
		private DispatcherUnhandledExceptionEventArgs _unhandledExceptionEventArgs;

		// Token: 0x0400126B RID: 4715
		private DispatcherUnhandledExceptionFilterEventHandler _unhandledExceptionFilter;

		// Token: 0x0400126C RID: 4716
		private DispatcherUnhandledExceptionFilterEventArgs _exceptionFilterEventArgs;

		// Token: 0x0400126D RID: 4717
		private object _reserved0;

		// Token: 0x0400126E RID: 4718
		private object _reserved1;

		// Token: 0x0400126F RID: 4719
		private object _reserved2;

		// Token: 0x04001270 RID: 4720
		private object _reserved3;

		// Token: 0x04001271 RID: 4721
		private object _reserved4;

		// Token: 0x04001272 RID: 4722
		private object _reservedPtsCache;

		// Token: 0x04001273 RID: 4723
		private object _reservedInputMethod;

		// Token: 0x04001274 RID: 4724
		private object _reservedInputManager;

		// Token: 0x04001275 RID: 4725
		internal DispatcherSynchronizationContext _defaultDispatcherSynchronizationContext;

		// Token: 0x04001276 RID: 4726
		internal object _instanceLock = new object();

		// Token: 0x04001277 RID: 4727
		private PriorityQueue<DispatcherOperation> _queue;

		// Token: 0x04001278 RID: 4728
		private List<DispatcherTimer> _timers = new List<DispatcherTimer>();

		// Token: 0x04001279 RID: 4729
		private long _timersVersion;

		// Token: 0x0400127A RID: 4730
		private bool _dueTimeFound;

		// Token: 0x0400127B RID: 4731
		private int _dueTimeInTicks;

		// Token: 0x0400127C RID: 4732
		private bool _isWin32TimerSet;

		// Token: 0x0400127D RID: 4733
		private bool _hasShutdownFinished;

		// Token: 0x0400127E RID: 4734
		private bool _isTSFMessagePumpEnabled;

		// Token: 0x0400127F RID: 4735
		private bool _hasRequestProcessingFailed;

		// Token: 0x04001280 RID: 4736
		private DispatcherHooks _hooks;

		// Token: 0x02000322 RID: 802
		// (Invoke) Token: 0x060016F4 RID: 5876
		internal delegate void ShutdownCallback();
	}
}
