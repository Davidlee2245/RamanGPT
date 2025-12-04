using System;

namespace System.Windows.Threading
{
	// Token: 0x0200018E RID: 398
	public class DispatcherEventArgs : EventArgs
	{
		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000FA2 RID: 4002 RVA: 0x00057C0D File Offset: 0x0005620D
		public Dispatcher Dispatcher
		{
			get
			{
				return this._dispatcher;
			}
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x00057C15 File Offset: 0x00056215
		internal DispatcherEventArgs(Dispatcher dispatcher)
		{
			this._dispatcher = dispatcher;
		}

		// Token: 0x040012AA RID: 4778
		private Dispatcher _dispatcher;
	}
}
