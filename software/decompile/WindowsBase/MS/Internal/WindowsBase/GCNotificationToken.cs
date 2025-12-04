using System;
using System.Threading;

namespace MS.Internal.WindowsBase
{
	// Token: 0x020000F9 RID: 249
	internal class GCNotificationToken
	{
		// Token: 0x0600080A RID: 2058 RVA: 0x000417B6 File Offset: 0x0003FDB6
		private GCNotificationToken(WaitCallback callback, object state)
		{
			this.callback = callback;
			this.state = state;
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x000417CC File Offset: 0x0003FDCC
		~GCNotificationToken()
		{
			ThreadPool.QueueUserWorkItem(this.callback, this.state);
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x00041804 File Offset: 0x0003FE04
		internal static void RegisterCallback(WaitCallback callback, object state)
		{
			new GCNotificationToken(callback, state);
		}

		// Token: 0x04000D9D RID: 3485
		private WaitCallback callback;

		// Token: 0x04000D9E RID: 3486
		private object state;
	}
}
