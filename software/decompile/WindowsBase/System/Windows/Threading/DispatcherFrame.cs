using System;

namespace System.Windows.Threading
{
	// Token: 0x02000186 RID: 390
	public class DispatcherFrame : DispatcherObject
	{
		// Token: 0x06000F6B RID: 3947 RVA: 0x00057450 File Offset: 0x00055A50
		public DispatcherFrame() : this(true)
		{
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x00057459 File Offset: 0x00055A59
		public DispatcherFrame(bool exitWhenRequested)
		{
			this._exitWhenRequested = exitWhenRequested;
			this._continue = true;
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000F6D RID: 3949 RVA: 0x00057470 File Offset: 0x00055A70
		// (set) Token: 0x06000F6E RID: 3950 RVA: 0x000574A9 File Offset: 0x00055AA9
		public bool Continue
		{
			get
			{
				bool flag = this._continue;
				if (flag && this._exitWhenRequested)
				{
					Dispatcher dispatcher = base.Dispatcher;
					if (dispatcher._exitAllFrames || dispatcher._hasShutdownStarted)
					{
						flag = false;
					}
				}
				return flag;
			}
			set
			{
				this._continue = value;
				base.Dispatcher.BeginInvoke(DispatcherPriority.Send, new DispatcherOperationCallback((object unused) => null), null);
			}
		}

		// Token: 0x04001292 RID: 4754
		private bool _exitWhenRequested;

		// Token: 0x04001293 RID: 4755
		private bool _continue;
	}
}
