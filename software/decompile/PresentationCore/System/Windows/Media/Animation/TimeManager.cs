using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Threading;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media.Animation
{
	// Token: 0x020005F2 RID: 1522
	internal sealed class TimeManager : DispatcherObject
	{
		// Token: 0x06003D02 RID: 15618 RVA: 0x00157D60 File Offset: 0x00156360
		public TimeManager() : this(null)
		{
		}

		// Token: 0x06003D03 RID: 15619 RVA: 0x00157D6C File Offset: 0x0015636C
		public TimeManager(IClock clock)
		{
			this._eventQueue = new Queue<WeakReference>();
			this.Clock = clock;
			this._timeState = TimeState.Stopped;
			this._lastTimeState = TimeState.Stopped;
			this._globalTime = new TimeSpan(-1L);
			this._lastTickTime = new TimeSpan(-1L);
			this._nextTickTimeQueried = false;
			this._isInTick = false;
			ParallelTimeline parallelTimeline = new ParallelTimeline(new TimeSpan?(new TimeSpan(0L)), Duration.Forever);
			parallelTimeline.Freeze();
			this._timeManagerClock = new ClockGroup(parallelTimeline);
			this._timeManagerClock.MakeRoot(this);
		}

		// Token: 0x17000D54 RID: 3412
		// (get) Token: 0x06003D04 RID: 15620 RVA: 0x00157DFC File Offset: 0x001563FC
		// (set) Token: 0x06003D05 RID: 15621 RVA: 0x00157E04 File Offset: 0x00156404
		public IClock Clock
		{
			get
			{
				return this._systemClock;
			}
			set
			{
				if (value != null)
				{
					this._systemClock = value;
					return;
				}
				if (MediaContext.IsClockSupported)
				{
					this._systemClock = MediaContext.From(base.Dispatcher);
					return;
				}
				this._systemClock = new TimeManager.GTCClock();
			}
		}

		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x06003D06 RID: 15622 RVA: 0x00157E38 File Offset: 0x00156438
		public TimeSpan? CurrentTime
		{
			get
			{
				if (this._timeState == TimeState.Stopped)
				{
					return null;
				}
				return new TimeSpan?(this._globalTime);
			}
		}

		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x06003D07 RID: 15623 RVA: 0x00157E62 File Offset: 0x00156462
		public bool IsDirty
		{
			get
			{
				return this._isDirty;
			}
		}

		// Token: 0x06003D08 RID: 15624 RVA: 0x00157E6A File Offset: 0x0015646A
		public void Pause()
		{
			if (this._timeState == TimeState.Running)
			{
				this._pauseTime = this._systemClock.CurrentTime;
				this._timeState = TimeState.Paused;
			}
		}

		// Token: 0x06003D09 RID: 15625 RVA: 0x00157E90 File Offset: 0x00156490
		public void Restart()
		{
			TimeState timeState = this._timeState;
			this.Stop();
			this.Start();
			this._timeState = timeState;
			if (this._timeState == TimeState.Paused)
			{
				this._pauseTime = this._startTime;
			}
		}

		// Token: 0x06003D0A RID: 15626 RVA: 0x00157ECC File Offset: 0x001564CC
		public void Resume()
		{
			if (this._timeState == TimeState.Paused)
			{
				this._startTime = this._startTime + this._systemClock.CurrentTime - this._pauseTime;
				this._timeState = TimeState.Running;
				if (this.GetNextTickNeeded() >= TimeSpan.Zero)
				{
					this.NotifyNewEarliestFutureActivity();
				}
			}
		}

		// Token: 0x06003D0B RID: 15627 RVA: 0x00157F28 File Offset: 0x00156528
		public void Seek(int offset, TimeSeekOrigin origin)
		{
			if (this._timeState >= TimeState.Paused)
			{
				if (origin != TimeSeekOrigin.BeginTime)
				{
					if (origin == TimeSeekOrigin.Duration)
					{
						return;
					}
					throw new InvalidEnumArgumentException(SR.Get("Enum_Invalid", new object[]
					{
						"TimeSeekOrigin"
					}));
				}
				else
				{
					if (offset < 0)
					{
						offset = 0;
					}
					TimeSpan timeSpan = TimeSpan.FromMilliseconds((double)offset);
					if (timeSpan != this._globalTime)
					{
						this._globalTime = timeSpan;
						this._startTime = this._systemClock.CurrentTime - this._globalTime;
						this._timeManagerClock.ComputeTreeState();
					}
				}
			}
		}

		// Token: 0x06003D0C RID: 15628 RVA: 0x00157FB0 File Offset: 0x001565B0
		public void Start()
		{
			if (this._timeState == TimeState.Stopped)
			{
				this._lastTickTime = TimeSpan.Zero;
				this._startTime = this._systemClock.CurrentTime;
				this._globalTime = TimeSpan.Zero;
				this._timeState = TimeState.Running;
				this._timeManagerClock.RootActivate();
			}
		}

		// Token: 0x06003D0D RID: 15629 RVA: 0x00157FFE File Offset: 0x001565FE
		public void Stop()
		{
			if (this._timeState >= TimeState.Paused)
			{
				this._timeManagerClock.RootDisable();
				this._timeState = TimeState.Stopped;
			}
		}

		// Token: 0x06003D0E RID: 15630 RVA: 0x0015801C File Offset: 0x0015661C
		public void Tick()
		{
			try
			{
				this._nextTickTimeQueried = false;
				this._isDirty = false;
				if (this._timeState == TimeState.Running)
				{
					this._globalTime = this.GetCurrentGlobalTime();
					this._isInTick = true;
				}
				EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordAnimation, EventTrace.Event.WClientTimeManagerTickBegin, (this._startTime + this._globalTime).Ticks / 10000L);
				if (this._lastTimeState == TimeState.Stopped && this._timeState == TimeState.Stopped)
				{
					this._currentTickInterval = TimeIntervalCollection.CreateNullPoint();
				}
				else
				{
					this._currentTickInterval = TimeIntervalCollection.CreateOpenClosedInterval(this._lastTickTime, this._globalTime);
					if (this._lastTimeState == TimeState.Stopped || this._timeState == TimeState.Stopped)
					{
						this._currentTickInterval.AddNullPoint();
					}
				}
				this._timeManagerClock.ComputeTreeState();
				this._lastTimeState = this._timeState;
				this.RaiseEnqueuedEvents();
			}
			finally
			{
				this._isInTick = false;
				this._lastTickTime = this._globalTime;
				EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordAnimation, EventTrace.Event.WClientTimeManagerTickEnd);
			}
			this.CleanupClocks();
		}

		// Token: 0x06003D0F RID: 15631 RVA: 0x00158130 File Offset: 0x00156730
		internal int GetMaxDesiredFrameRate()
		{
			return this._timeManagerClock.GetMaxDesiredFrameRate();
		}

		// Token: 0x06003D10 RID: 15632 RVA: 0x0015813D File Offset: 0x0015673D
		private void CleanupClocks()
		{
			if (this._needClockCleanup)
			{
				this._needClockCleanup = false;
				this._timeManagerClock.RootCleanChildren();
			}
		}

		// Token: 0x06003D11 RID: 15633 RVA: 0x00158159 File Offset: 0x00156759
		internal void AddToEventQueue(Clock sender)
		{
			this._eventQueue.Enqueue(sender.WeakReference);
		}

		// Token: 0x06003D12 RID: 15634 RVA: 0x0015816C File Offset: 0x0015676C
		internal TimeSpan GetCurrentGlobalTime()
		{
			switch (this._timeState)
			{
			case TimeState.Stopped:
				return TimeSpan.Zero;
			case TimeState.Paused:
				return this._pauseTime - this._startTime;
			case TimeState.Running:
				if (this._isInTick || this._lockTickTime)
				{
					return this._globalTime;
				}
				return this._systemClock.CurrentTime - this._startTime;
			default:
				return TimeSpan.Zero;
			}
		}

		// Token: 0x06003D13 RID: 15635 RVA: 0x001581DF File Offset: 0x001567DF
		internal void LockTickTime()
		{
			this._lockTickTime = true;
		}

		// Token: 0x06003D14 RID: 15636 RVA: 0x001581E8 File Offset: 0x001567E8
		internal void NotifyNewEarliestFutureActivity()
		{
			if (this._nextTickTimeQueried && this._userNeedTickSooner != null)
			{
				this._nextTickTimeQueried = false;
				this._userNeedTickSooner(this, EventArgs.Empty);
			}
		}

		// Token: 0x06003D15 RID: 15637 RVA: 0x00158214 File Offset: 0x00156814
		private void RaiseEnqueuedEvents()
		{
			while (this._eventQueue.Count > 0)
			{
				Clock clock = (Clock)this._eventQueue.Dequeue().Target;
				if (clock != null)
				{
					clock.RaiseAccumulatedEvents();
				}
			}
		}

		// Token: 0x06003D16 RID: 15638 RVA: 0x00158250 File Offset: 0x00156850
		internal void ScheduleClockCleanup()
		{
			this._needClockCleanup = true;
		}

		// Token: 0x06003D17 RID: 15639 RVA: 0x00158259 File Offset: 0x00156859
		internal void SetDirty()
		{
			this._isDirty = true;
		}

		// Token: 0x06003D18 RID: 15640 RVA: 0x00158262 File Offset: 0x00156862
		internal void UnlockTickTime()
		{
			this._lockTickTime = false;
		}

		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x06003D19 RID: 15641 RVA: 0x0015826B File Offset: 0x0015686B
		internal TimeSpan InternalCurrentGlobalTime
		{
			get
			{
				return this._globalTime;
			}
		}

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x06003D1A RID: 15642 RVA: 0x00158273 File Offset: 0x00156873
		internal bool InternalIsStopped
		{
			get
			{
				return this._timeState == TimeState.Stopped;
			}
		}

		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x06003D1B RID: 15643 RVA: 0x0015827E File Offset: 0x0015687E
		// (set) Token: 0x06003D1C RID: 15644 RVA: 0x00158286 File Offset: 0x00156886
		internal TimeIntervalCollection InternalCurrentIntervals
		{
			get
			{
				return this._currentTickInterval;
			}
			set
			{
				this._currentTickInterval = value;
			}
		}

		// Token: 0x06003D1D RID: 15645 RVA: 0x00158290 File Offset: 0x00156890
		internal TimeSpan GetNextTickNeeded()
		{
			this._nextTickTimeQueried = true;
			if (this._timeState != TimeState.Running)
			{
				return TimeSpan.FromTicks(-1L);
			}
			TimeSpan? internalNextTickNeededTime = this._timeManagerClock.InternalNextTickNeededTime;
			if (internalNextTickNeededTime == null)
			{
				return TimeSpan.FromTicks(-1L);
			}
			TimeSpan t = this._systemClock.CurrentTime - this._startTime;
			TimeSpan timeSpan = internalNextTickNeededTime.Value - t;
			if (timeSpan <= TimeSpan.Zero)
			{
				return TimeSpan.Zero;
			}
			return timeSpan;
		}

		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x06003D1E RID: 15646 RVA: 0x0015830B File Offset: 0x0015690B
		internal TimeSpan LastTickDelta
		{
			get
			{
				return this._globalTime - this._lastTickTime;
			}
		}

		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x06003D1F RID: 15647 RVA: 0x0015831E File Offset: 0x0015691E
		internal TimeSpan LastTickTime
		{
			get
			{
				return this._lastTickTime;
			}
		}

		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x06003D20 RID: 15648 RVA: 0x00158326 File Offset: 0x00156926
		internal ClockGroup TimeManagerClock
		{
			get
			{
				return this._timeManagerClock;
			}
		}

		// Token: 0x17000D5D RID: 3421
		// (get) Token: 0x06003D21 RID: 15649 RVA: 0x0015832E File Offset: 0x0015692E
		internal TimeState State
		{
			get
			{
				return this._timeState;
			}
		}

		// Token: 0x140001A3 RID: 419
		// (add) Token: 0x06003D22 RID: 15650 RVA: 0x00158336 File Offset: 0x00156936
		// (remove) Token: 0x06003D23 RID: 15651 RVA: 0x0015834F File Offset: 0x0015694F
		internal event EventHandler NeedTickSooner
		{
			add
			{
				this._userNeedTickSooner = (EventHandler)Delegate.Combine(this._userNeedTickSooner, value);
			}
			remove
			{
				this._userNeedTickSooner = (EventHandler)Delegate.Remove(this._userNeedTickSooner, value);
			}
		}

		// Token: 0x04002775 RID: 10101
		private TimeState _timeState;

		// Token: 0x04002776 RID: 10102
		private TimeState _lastTimeState;

		// Token: 0x04002777 RID: 10103
		private IClock _systemClock;

		// Token: 0x04002778 RID: 10104
		private TimeSpan _globalTime;

		// Token: 0x04002779 RID: 10105
		private TimeSpan _startTime;

		// Token: 0x0400277A RID: 10106
		private TimeSpan _lastTickTime;

		// Token: 0x0400277B RID: 10107
		private TimeSpan _pauseTime;

		// Token: 0x0400277C RID: 10108
		private TimeIntervalCollection _currentTickInterval;

		// Token: 0x0400277D RID: 10109
		private bool _nextTickTimeQueried;

		// Token: 0x0400277E RID: 10110
		private bool _isDirty;

		// Token: 0x0400277F RID: 10111
		private bool _isInTick;

		// Token: 0x04002780 RID: 10112
		private bool _lockTickTime;

		// Token: 0x04002781 RID: 10113
		private EventHandler _userNeedTickSooner;

		// Token: 0x04002782 RID: 10114
		private ClockGroup _timeManagerClock;

		// Token: 0x04002783 RID: 10115
		private Queue<WeakReference> _eventQueue;

		// Token: 0x04002784 RID: 10116
		private bool _needClockCleanup;

		// Token: 0x02000793 RID: 1939
		internal class GTCClock : IClock
		{
			// Token: 0x06004A5F RID: 19039 RVA: 0x00084533 File Offset: 0x00082B33
			internal GTCClock()
			{
			}

			// Token: 0x17000FDF RID: 4063
			// (get) Token: 0x06004A60 RID: 19040 RVA: 0x0017E514 File Offset: 0x0017CB14
			TimeSpan IClock.CurrentTime
			{
				get
				{
					return TimeSpan.FromTicks(DateTime.Now.Ticks);
				}
			}
		}

		// Token: 0x02000794 RID: 1940
		internal class TestTimingClock : IClock
		{
			// Token: 0x17000FE0 RID: 4064
			// (get) Token: 0x06004A61 RID: 19041 RVA: 0x0017E533 File Offset: 0x0017CB33
			// (set) Token: 0x06004A62 RID: 19042 RVA: 0x0017E53B File Offset: 0x0017CB3B
			public TimeSpan CurrentTime
			{
				get
				{
					return this._currentTime;
				}
				set
				{
					this._currentTime = value;
				}
			}

			// Token: 0x04002DCB RID: 11723
			private TimeSpan _currentTime;
		}
	}
}
