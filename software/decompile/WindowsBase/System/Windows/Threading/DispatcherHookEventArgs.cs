using System;

namespace System.Windows.Threading
{
	// Token: 0x02000181 RID: 385
	public sealed class DispatcherHookEventArgs : EventArgs
	{
		// Token: 0x06000F44 RID: 3908 RVA: 0x00056E12 File Offset: 0x00055412
		public DispatcherHookEventArgs(DispatcherOperation operation)
		{
			this._operation = operation;
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000F45 RID: 3909 RVA: 0x00056E21 File Offset: 0x00055421
		public Dispatcher Dispatcher
		{
			get
			{
				if (this._operation == null)
				{
					return null;
				}
				return this._operation.Dispatcher;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000F46 RID: 3910 RVA: 0x00056E38 File Offset: 0x00055438
		public DispatcherOperation Operation
		{
			get
			{
				return this._operation;
			}
		}

		// Token: 0x04001287 RID: 4743
		private DispatcherOperation _operation;
	}
}
