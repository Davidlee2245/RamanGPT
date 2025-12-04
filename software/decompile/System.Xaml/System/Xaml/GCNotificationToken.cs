using System;
using System.Threading;

namespace System.Xaml
{
	// Token: 0x02000057 RID: 87
	internal class GCNotificationToken
	{
		// Token: 0x0600042B RID: 1067 RVA: 0x00028F9A File Offset: 0x00027D9A
		private GCNotificationToken(WaitCallback callback, object state)
		{
			this.callback = callback;
			this.state = state;
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00028FB0 File Offset: 0x00027DB0
		~GCNotificationToken()
		{
			ThreadPool.QueueUserWorkItem(this.callback, this.state);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00028FE8 File Offset: 0x00027DE8
		internal static void RegisterCallback(WaitCallback callback, object state)
		{
			new GCNotificationToken(callback, state);
		}

		// Token: 0x040002A9 RID: 681
		private WaitCallback callback;

		// Token: 0x040002AA RID: 682
		private object state;
	}
}
