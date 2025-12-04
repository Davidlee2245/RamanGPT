using System;
using System.Collections.Generic;
using System.Windows.Input.Tracing;

namespace System.Windows.Input
{
	// Token: 0x0200051E RID: 1310
	internal class PenThreadPool
	{
		// Token: 0x06003569 RID: 13673 RVA: 0x0013F5EB File Offset: 0x0013DBEB
		internal static PenThread GetPenThreadForPenContext(PenContext penContext)
		{
			if (PenThreadPool._penThreadPool == null)
			{
				PenThreadPool._penThreadPool = new PenThreadPool();
			}
			return PenThreadPool._penThreadPool.GetPenThreadForPenContextHelper(penContext);
		}

		// Token: 0x0600356A RID: 13674 RVA: 0x0013F609 File Offset: 0x0013DC09
		internal PenThreadPool()
		{
			this._penThreadWeakRefList = new List<WeakReference<PenThread>>();
		}

		// Token: 0x0600356B RID: 13675 RVA: 0x0013F61C File Offset: 0x0013DC1C
		private PenThread GetPenThreadForPenContextHelper(PenContext penContext)
		{
			List<PenThread> list = new List<PenThread>();
			PenThread penThread = null;
			while (list.Count < 10)
			{
				for (int i = this._penThreadWeakRefList.Count - 1; i >= 0; i--)
				{
					PenThread penThread2 = null;
					if (this._penThreadWeakRefList[i].TryGetTarget(out penThread2) && !list.Contains(penThread2))
					{
						penThread = penThread2;
					}
					else if (penThread2 == null)
					{
						this._penThreadWeakRefList.RemoveAt(i);
					}
				}
				if (penThread == null)
				{
					penThread = new PenThread();
					this._penThreadWeakRefList.Add(new WeakReference<PenThread>(penThread));
				}
				if (penContext == null || penThread.AddPenContext(penContext))
				{
					break;
				}
				list.Add(penThread);
				penThread = null;
				StylusTraceLogger.LogReentrancy("GetPenThreadForPenContextHelper");
			}
			if (penThread == null)
			{
				StylusTraceLogger.LogReentrancyRetryLimitReached();
			}
			return penThread;
		}

		// Token: 0x040022F2 RID: 8946
		private const int MAX_PENTHREAD_RETRIES = 10;

		// Token: 0x040022F3 RID: 8947
		[ThreadStatic]
		private static PenThreadPool _penThreadPool;

		// Token: 0x040022F4 RID: 8948
		private List<WeakReference<PenThread>> _penThreadWeakRefList;
	}
}
