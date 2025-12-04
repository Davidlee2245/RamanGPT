using System;

namespace System.Windows.Threading
{
	// Token: 0x02000191 RID: 401
	public sealed class DispatcherUnhandledExceptionFilterEventArgs : DispatcherEventArgs
	{
		// Token: 0x06000FAD RID: 4013 RVA: 0x00057C24 File Offset: 0x00056224
		internal DispatcherUnhandledExceptionFilterEventArgs(Dispatcher dispatcher) : base(dispatcher)
		{
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000FAE RID: 4014 RVA: 0x00057C59 File Offset: 0x00056259
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000FAF RID: 4015 RVA: 0x00057C61 File Offset: 0x00056261
		// (set) Token: 0x06000FB0 RID: 4016 RVA: 0x00057C69 File Offset: 0x00056269
		public bool RequestCatch
		{
			get
			{
				return this._requestCatch;
			}
			set
			{
				if (!value)
				{
					this._requestCatch = value;
				}
			}
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x00057C75 File Offset: 0x00056275
		internal void Initialize(Exception exception, bool requestCatch)
		{
			this._exception = exception;
			this._requestCatch = requestCatch;
		}

		// Token: 0x040012AD RID: 4781
		private Exception _exception;

		// Token: 0x040012AE RID: 4782
		private bool _requestCatch;
	}
}
