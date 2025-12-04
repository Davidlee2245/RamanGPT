using System;
using System.ComponentModel;
using System.Threading;
using System.Windows.Threading;

namespace System.Windows.Input.StylusPlugIns
{
	// Token: 0x02000552 RID: 1362
	internal class DynamicRendererThreadManager : IWeakEventListener, IDisposable
	{
		// Token: 0x06003772 RID: 14194 RVA: 0x0014807C File Offset: 0x0014667C
		internal static DynamicRendererThreadManager GetCurrentThreadInstance()
		{
			if (DynamicRendererThreadManager._tsDRTMWeakRef == null || DynamicRendererThreadManager._tsDRTMWeakRef.Target == null)
			{
				DynamicRendererThreadManager._tsDRTMWeakRef = new WeakReference(new DynamicRendererThreadManager());
			}
			return DynamicRendererThreadManager._tsDRTMWeakRef.Target as DynamicRendererThreadManager;
		}

		// Token: 0x06003773 RID: 14195 RVA: 0x001480B0 File Offset: 0x001466B0
		private DynamicRendererThreadManager()
		{
			DynamicRendererThreadManager.DynamicRendererThreadManagerWorker dynamicRendererThreadManagerWorker = new DynamicRendererThreadManager.DynamicRendererThreadManagerWorker();
			this.__inkingDispatcher = dynamicRendererThreadManagerWorker.StartUpAndReturnDispatcher();
			DispatcherShutdownStartedEventManager.AddListener(Dispatcher.CurrentDispatcher, this);
		}

		// Token: 0x06003774 RID: 14196 RVA: 0x001480E4 File Offset: 0x001466E4
		~DynamicRendererThreadManager()
		{
			this.Dispose(false);
		}

		// Token: 0x06003775 RID: 14197 RVA: 0x00148114 File Offset: 0x00146714
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06003776 RID: 14198 RVA: 0x00148123 File Offset: 0x00146723
		bool IWeakEventListener.ReceiveWeakEvent(Type managerType, object sender, EventArgs args)
		{
			if (managerType == typeof(DispatcherShutdownStartedEventManager))
			{
				this.OnAppDispatcherShutdown(sender, args);
				return true;
			}
			return false;
		}

		// Token: 0x06003777 RID: 14199 RVA: 0x00148144 File Offset: 0x00146744
		private void OnAppDispatcherShutdown(object sender, EventArgs e)
		{
			Dispatcher _inkingDispatcher = this.__inkingDispatcher;
			if (_inkingDispatcher == null)
			{
				return;
			}
			_inkingDispatcher.Invoke(DispatcherPriority.Send, new DispatcherOperationCallback(delegate(object unused)
			{
				this.Dispose();
				return null;
			}), null);
		}

		// Token: 0x06003778 RID: 14200 RVA: 0x00148174 File Offset: 0x00146774
		private void Dispose(bool disposing)
		{
			if (!this._disposed)
			{
				this._disposed = true;
				if (this.__inkingDispatcher != null && !Environment.HasShutdownStarted)
				{
					try
					{
						this.__inkingDispatcher.CriticalInvokeShutdown();
					}
					catch (Win32Exception ex)
					{
						int nativeErrorCode = ex.NativeErrorCode;
					}
					finally
					{
						this.__inkingDispatcher = null;
					}
				}
			}
			GC.KeepAlive(this);
		}

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x06003779 RID: 14201 RVA: 0x001481EC File Offset: 0x001467EC
		internal Dispatcher ThreadDispatcher
		{
			get
			{
				return this.__inkingDispatcher;
			}
		}

		// Token: 0x0400240B RID: 9227
		[ThreadStatic]
		private static WeakReference _tsDRTMWeakRef;

		// Token: 0x0400240C RID: 9228
		private volatile Dispatcher __inkingDispatcher;

		// Token: 0x0400240D RID: 9229
		private bool _disposed;

		// Token: 0x0200055A RID: 1370
		private class DynamicRendererThreadManagerWorker
		{
			// Token: 0x060037BB RID: 14267 RVA: 0x00084533 File Offset: 0x00082B33
			internal DynamicRendererThreadManagerWorker()
			{
			}

			// Token: 0x060037BC RID: 14268 RVA: 0x00148FB8 File Offset: 0x001475B8
			internal Dispatcher StartUpAndReturnDispatcher()
			{
				this._startupCompleted = new AutoResetEvent(false);
				Thread thread = new Thread(new ThreadStart(this.InkingThreadProc));
				thread.SetApartmentState(ApartmentState.STA);
				thread.IsBackground = true;
				thread.Start();
				this._startupCompleted.WaitOne();
				this._startupCompleted.Close();
				this._startupCompleted = null;
				return this._dispatcher;
			}

			// Token: 0x060037BD RID: 14269 RVA: 0x00149019 File Offset: 0x00147619
			public void InkingThreadProc()
			{
				Thread.CurrentThread.Name = "DynamicRenderer";
				this._dispatcher = Dispatcher.CurrentDispatcher;
				this._startupCompleted.Set();
				Dispatcher.Run();
			}

			// Token: 0x0400241F RID: 9247
			private Dispatcher _dispatcher;

			// Token: 0x04002420 RID: 9248
			private AutoResetEvent _startupCompleted;
		}
	}
}
