using System;

namespace System.Windows.Threading
{
	// Token: 0x0200017E RID: 382
	public struct DispatcherPriorityAwaitable
	{
		// Token: 0x06000F37 RID: 3895 RVA: 0x00056CA8 File Offset: 0x000552A8
		internal DispatcherPriorityAwaitable(Dispatcher dispatcher, DispatcherPriority priority)
		{
			this._dispatcher = dispatcher;
			this._priority = priority;
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x00056CB8 File Offset: 0x000552B8
		public DispatcherPriorityAwaiter GetAwaiter()
		{
			return new DispatcherPriorityAwaiter(this._dispatcher, this._priority);
		}

		// Token: 0x04001281 RID: 4737
		private readonly Dispatcher _dispatcher;

		// Token: 0x04001282 RID: 4738
		private readonly DispatcherPriority _priority;
	}
}
