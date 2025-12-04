using System;
using System.Runtime.CompilerServices;
using MS.Internal.WindowsBase;

namespace System.Windows.Threading
{
	// Token: 0x0200017F RID: 383
	public struct DispatcherPriorityAwaiter : INotifyCompletion
	{
		// Token: 0x06000F39 RID: 3897 RVA: 0x00056CCB File Offset: 0x000552CB
		internal DispatcherPriorityAwaiter(Dispatcher dispatcher, DispatcherPriority priority)
		{
			this._dispatcher = dispatcher;
			this._priority = priority;
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000F3A RID: 3898 RVA: 0x000312DA File Offset: 0x0002F8DA
		public bool IsCompleted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x0002771B File Offset: 0x00025D1B
		public void GetResult()
		{
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x00056CDB File Offset: 0x000552DB
		public void OnCompleted(Action continuation)
		{
			if (this._dispatcher == null)
			{
				throw new InvalidOperationException(SR.Get("DispatcherPriorityAwaiterInvalid"));
			}
			this._dispatcher.InvokeAsync(continuation, this._priority);
		}

		// Token: 0x04001283 RID: 4739
		private readonly Dispatcher _dispatcher;

		// Token: 0x04001284 RID: 4740
		private readonly DispatcherPriority _priority;
	}
}
