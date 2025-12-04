using System;
using System.Globalization;
using System.Threading;

namespace MS.Internal
{
	// Token: 0x0200002E RID: 46
	internal class CulturePreservingExecutionContext : IDisposable
	{
		// Token: 0x060002DC RID: 732 RVA: 0x0002DF80 File Offset: 0x0002C580
		public static CulturePreservingExecutionContext Capture()
		{
			if (ExecutionContext.IsFlowSuppressed())
			{
				return null;
			}
			CulturePreservingExecutionContext culturePreservingExecutionContext = new CulturePreservingExecutionContext();
			if (culturePreservingExecutionContext._context != null)
			{
				return culturePreservingExecutionContext;
			}
			culturePreservingExecutionContext.Dispose();
			return null;
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0002DFB0 File Offset: 0x0002C5B0
		public static void Run(CulturePreservingExecutionContext executionContext, ContextCallback callback, object state)
		{
			if (executionContext == null)
			{
				throw new ArgumentNullException("executionContext");
			}
			if (callback == null)
			{
				return;
			}
			if (BaseAppContextSwitches.DoNotUseCulturePreservingDispatcherOperations)
			{
				ExecutionContext.Run(executionContext._context, callback, state);
				return;
			}
			executionContext._cultureAndContext = CulturePreservingExecutionContext.CultureAndContextManager.Initialize(callback, state);
			try
			{
				ExecutionContext.Run(executionContext._context, CulturePreservingExecutionContext.CallbackWrapperDelegate, executionContext._cultureAndContext);
			}
			finally
			{
				executionContext._cultureAndContext.WriteCultureInfosToCurrentThread();
			}
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0002E028 File Offset: 0x0002C628
		private static void CallbackWrapper(object obj)
		{
			CulturePreservingExecutionContext.CultureAndContextManager cultureAndContextManager = obj as CulturePreservingExecutionContext.CultureAndContextManager;
			ContextCallback callback = cultureAndContextManager.Callback;
			object state = cultureAndContextManager.State;
			cultureAndContextManager.WriteCultureInfosToCurrentThread();
			callback(state);
			cultureAndContextManager.ReadCultureInfosFromCurrentThread();
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0002E06E File Offset: 0x0002C66E
		private CulturePreservingExecutionContext()
		{
			this._context = ExecutionContext.Capture();
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0002E081 File Offset: 0x0002C681
		protected virtual void Dispose(bool disposing)
		{
			if (!this._disposed && disposing)
			{
				ExecutionContext context = this._context;
				if (context != null)
				{
					context.Dispose();
				}
				this._disposed = true;
			}
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0002E0A8 File Offset: 0x0002C6A8
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x04000819 RID: 2073
		private bool _disposed;

		// Token: 0x0400081A RID: 2074
		private ExecutionContext _context;

		// Token: 0x0400081B RID: 2075
		private CulturePreservingExecutionContext.CultureAndContextManager _cultureAndContext;

		// Token: 0x0400081C RID: 2076
		private static ContextCallback CallbackWrapperDelegate = new ContextCallback(CulturePreservingExecutionContext.CallbackWrapper);

		// Token: 0x020002C6 RID: 710
		private class CultureAndContextManager
		{
			// Token: 0x06001514 RID: 5396 RVA: 0x0005FB54 File Offset: 0x0005E154
			private CultureAndContextManager(ContextCallback callback, object state)
			{
				this.Callback = callback;
				this.State = state;
				this.ReadCultureInfosFromCurrentThread();
			}

			// Token: 0x06001515 RID: 5397 RVA: 0x0005FB70 File Offset: 0x0005E170
			public static CulturePreservingExecutionContext.CultureAndContextManager Initialize(ContextCallback callback, object state)
			{
				return new CulturePreservingExecutionContext.CultureAndContextManager(callback, state);
			}

			// Token: 0x06001516 RID: 5398 RVA: 0x0005FB79 File Offset: 0x0005E179
			public void ReadCultureInfosFromCurrentThread()
			{
				this._culture = Thread.CurrentThread.CurrentCulture;
				this._uICulture = Thread.CurrentThread.CurrentUICulture;
			}

			// Token: 0x06001517 RID: 5399 RVA: 0x0005FB9B File Offset: 0x0005E19B
			public void WriteCultureInfosToCurrentThread()
			{
				Thread.CurrentThread.CurrentCulture = this._culture;
				Thread.CurrentThread.CurrentUICulture = this._uICulture;
			}

			// Token: 0x17000373 RID: 883
			// (get) Token: 0x06001518 RID: 5400 RVA: 0x0005FBBD File Offset: 0x0005E1BD
			// (set) Token: 0x06001519 RID: 5401 RVA: 0x0005FBC5 File Offset: 0x0005E1C5
			public ContextCallback Callback { get; private set; }

			// Token: 0x17000374 RID: 884
			// (get) Token: 0x0600151A RID: 5402 RVA: 0x0005FBCE File Offset: 0x0005E1CE
			// (set) Token: 0x0600151B RID: 5403 RVA: 0x0005FBD6 File Offset: 0x0005E1D6
			public object State { get; private set; }

			// Token: 0x0400194D RID: 6477
			private CultureInfo _culture;

			// Token: 0x0400194E RID: 6478
			private CultureInfo _uICulture;
		}
	}
}
