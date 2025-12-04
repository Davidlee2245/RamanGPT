using System;
using System.Threading;
using System.Windows.Threading;

namespace MS.Internal
{
	// Token: 0x02000041 RID: 65
	internal class CleanupHelper : DispatcherObject
	{
		// Token: 0x06000365 RID: 869 RVA: 0x0003005C File Offset: 0x0002E65C
		internal CleanupHelper(Func<bool, bool> callback, int pollingInterval = 400, int promotionInterval = 10000, int maxInterval = 5000)
		{
			this._cleanupCallback = callback;
			this._basePollingInterval = TimeSpan.FromMilliseconds((double)pollingInterval);
			this._maxPollingInterval = TimeSpan.FromMilliseconds((double)maxInterval);
			this._cleanupTimerPriority = DispatcherPriority.ContextIdle;
			this._defaultCleanupTimer = new DispatcherTimer(this._cleanupTimerPriority);
			this._defaultCleanupTimer.Interval = this._basePollingInterval;
			this._defaultCleanupTimer.Tick += this.OnCleanupTick;
			this._starvationTimer = new DispatcherTimer(DispatcherPriority.Normal);
			this._starvationTimer.Interval = TimeSpan.FromMilliseconds((double)promotionInterval);
			this._starvationTimer.Tick += this.OnStarvationTick;
			this._cleanupTimer = this._defaultCleanupTimer;
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00030114 File Offset: 0x0002E714
		internal void ScheduleCleanup()
		{
			if (Interlocked.Increment(ref this._cleanupRequests) == 1)
			{
				this._cleanupTimer = this._defaultCleanupTimer;
				this._cleanupTimerPriority = DispatcherPriority.ContextIdle;
				this._waitingForGC = true;
				this._cleanupTimer.Start();
				this._starvationTimer.Start();
				new CleanupHelper.GCDetector(this);
			}
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00030168 File Offset: 0x0002E768
		internal bool DoCleanup(bool forceCleanup = false)
		{
			this._cleanupTimer.Stop();
			this._starvationTimer.Stop();
			Interlocked.Exchange(ref this._cleanupRequests, 0);
			bool flag = this._cleanupCallback(forceCleanup);
			if (flag)
			{
				this._defaultCleanupTimer.Interval = this._basePollingInterval;
				return flag;
			}
			if (this._cleanupTimer.Interval < this._maxPollingInterval)
			{
				this._cleanupTimer.Interval += this._basePollingInterval;
			}
			this._defaultCleanupTimer.Interval = this._cleanupTimer.Interval;
			return flag;
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00030203 File Offset: 0x0002E803
		private void OnCleanupTick(object sender, EventArgs e)
		{
			if (!this._waitingForGC)
			{
				this.DoCleanup(false);
			}
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00030218 File Offset: 0x0002E818
		private void OnStarvationTick(object sender, EventArgs e)
		{
			if (this._cleanupTimerPriority < DispatcherPriority.Render)
			{
				this._cleanupTimer.Stop();
				TimeSpan interval = this._cleanupTimer.Interval;
				DispatcherPriority dispatcherPriority = this._cleanupTimerPriority + 1;
				this._cleanupTimerPriority = dispatcherPriority;
				this._cleanupTimer = new DispatcherTimer(interval, dispatcherPriority, new EventHandler(this.OnCleanupTick), this._cleanupTimer.Dispatcher);
				this._waitingForGC = false;
				return;
			}
			this._starvationTimer.Stop();
		}

		// Token: 0x04000869 RID: 2153
		private DispatcherTimer _cleanupTimer;

		// Token: 0x0400086A RID: 2154
		private DispatcherTimer _starvationTimer;

		// Token: 0x0400086B RID: 2155
		private DispatcherTimer _defaultCleanupTimer;

		// Token: 0x0400086C RID: 2156
		private DispatcherPriority _cleanupTimerPriority;

		// Token: 0x0400086D RID: 2157
		private int _cleanupRequests;

		// Token: 0x0400086E RID: 2158
		private bool _waitingForGC;

		// Token: 0x0400086F RID: 2159
		private Func<bool, bool> _cleanupCallback;

		// Token: 0x04000870 RID: 2160
		private TimeSpan _basePollingInterval;

		// Token: 0x04000871 RID: 2161
		private TimeSpan _maxPollingInterval;

		// Token: 0x020002CE RID: 718
		private class GCDetector
		{
			// Token: 0x0600152F RID: 5423 RVA: 0x0005FCB0 File Offset: 0x0005E2B0
			internal GCDetector(CleanupHelper parent)
			{
				this._parent = parent;
			}

			// Token: 0x06001530 RID: 5424 RVA: 0x0005FCC0 File Offset: 0x0005E2C0
			~GCDetector()
			{
				this._parent._waitingForGC = false;
			}

			// Token: 0x04001958 RID: 6488
			private CleanupHelper _parent;
		}
	}
}
