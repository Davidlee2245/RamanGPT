using System;
using System.Threading;

namespace MS.Internal.PresentationCore
{
	// Token: 0x0200038E RID: 910
	internal class GCNotificationToken
	{
		// Token: 0x06002528 RID: 9512 RVA: 0x0010790E File Offset: 0x00105F0E
		private GCNotificationToken(WaitCallback callback, object state)
		{
			this.callback = callback;
			this.state = state;
		}

		// Token: 0x06002529 RID: 9513 RVA: 0x00107924 File Offset: 0x00105F24
		~GCNotificationToken()
		{
			ThreadPool.QueueUserWorkItem(this.callback, this.state);
		}

		// Token: 0x0600252A RID: 9514 RVA: 0x0010795C File Offset: 0x00105F5C
		internal static void RegisterCallback(WaitCallback callback, object state)
		{
			new GCNotificationToken(callback, state);
		}

		// Token: 0x04001BC2 RID: 7106
		private WaitCallback callback;

		// Token: 0x04001BC3 RID: 7107
		private object state;
	}
}
