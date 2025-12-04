using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Threading;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000677 RID: 1655
	public class Clock : DispatcherObject
	{
		// Token: 0x06004137 RID: 16695 RVA: 0x0016439C File Offset: 0x0016299C
		protected internal Clock(Timeline timeline)
		{
			this._timeline = (Timeline)timeline.GetCurrentValueAsFrozen();
			this._eventHandlersStore = timeline.InternalEventHandlersStore;
			this.SetFlag(Clock.ClockFlags.NeedsTicksWhenActive, this._eventHandlersStore != null);
			this._beginTime = this._timeline.BeginTime;
			this._resolvedDuration = this._timeline.Duration;
			if (this._resolvedDuration == Duration.Automatic)
			{
				this._resolvedDuration = Duration.Forever;
			}
			else
			{
				this.HasResolvedDuration = true;
			}
			this._currentDuration = this._resolvedDuration;
			this._appliedSpeedRatio = this._timeline.SpeedRatio;
			this._currentClockState = ClockState.Stopped;
			if (this._beginTime != null)
			{
				this._nextTickNeededTime = new TimeSpan?(TimeSpan.Zero);
			}
		}

		// Token: 0x17000E31 RID: 3633
		// (get) Token: 0x06004138 RID: 16696 RVA: 0x00164469 File Offset: 0x00162A69
		internal bool CanGrow
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.CanGrow);
			}
		}

		// Token: 0x17000E32 RID: 3634
		// (get) Token: 0x06004139 RID: 16697 RVA: 0x00164476 File Offset: 0x00162A76
		internal bool CanSlip
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.CanSlip);
			}
		}

		// Token: 0x17000E33 RID: 3635
		// (get) Token: 0x0600413A RID: 16698 RVA: 0x00164483 File Offset: 0x00162A83
		public ClockController Controller
		{
			get
			{
				if (this.IsRoot && this.HasControllableRoot)
				{
					return new ClockController(this);
				}
				return null;
			}
		}

		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x0600413B RID: 16699 RVA: 0x0016449D File Offset: 0x00162A9D
		public int? CurrentIteration
		{
			get
			{
				return this._currentIteration;
			}
		}

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x0600413C RID: 16700 RVA: 0x001644A5 File Offset: 0x00162AA5
		public double? CurrentGlobalSpeed
		{
			get
			{
				return this._currentGlobalSpeed;
			}
		}

		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x0600413D RID: 16701 RVA: 0x001644AD File Offset: 0x00162AAD
		public double? CurrentProgress
		{
			get
			{
				return this._currentProgress;
			}
		}

		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x0600413E RID: 16702 RVA: 0x001644B5 File Offset: 0x00162AB5
		public ClockState CurrentState
		{
			get
			{
				return this._currentClockState;
			}
		}

		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x0600413F RID: 16703 RVA: 0x001644BD File Offset: 0x00162ABD
		public TimeSpan? CurrentTime
		{
			get
			{
				return this._currentTime;
			}
		}

		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x06004140 RID: 16704 RVA: 0x001644C5 File Offset: 0x00162AC5
		public bool HasControllableRoot
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.HasControllableRoot);
			}
		}

		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x06004141 RID: 16705 RVA: 0x001644D2 File Offset: 0x00162AD2
		public bool IsPaused
		{
			get
			{
				return this.IsInteractivelyPaused;
			}
		}

		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x06004142 RID: 16706 RVA: 0x001644DA File Offset: 0x00162ADA
		public Duration NaturalDuration
		{
			get
			{
				return this._timeline.GetNaturalDuration(this);
			}
		}

		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x06004143 RID: 16707 RVA: 0x001644E8 File Offset: 0x00162AE8
		public Clock Parent
		{
			get
			{
				if (this.IsRoot)
				{
					return null;
				}
				return this._parent;
			}
		}

		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x06004144 RID: 16708 RVA: 0x001644FA File Offset: 0x00162AFA
		public Timeline Timeline
		{
			get
			{
				return this._timeline;
			}
		}

		// Token: 0x140001A8 RID: 424
		// (add) Token: 0x06004145 RID: 16709 RVA: 0x00164502 File Offset: 0x00162B02
		// (remove) Token: 0x06004146 RID: 16710 RVA: 0x00164510 File Offset: 0x00162B10
		public event EventHandler Completed
		{
			add
			{
				this.AddEventHandler(Timeline.CompletedKey, value);
			}
			remove
			{
				this.RemoveEventHandler(Timeline.CompletedKey, value);
			}
		}

		// Token: 0x140001A9 RID: 425
		// (add) Token: 0x06004147 RID: 16711 RVA: 0x0016451E File Offset: 0x00162B1E
		// (remove) Token: 0x06004148 RID: 16712 RVA: 0x0016452C File Offset: 0x00162B2C
		public event EventHandler CurrentGlobalSpeedInvalidated
		{
			add
			{
				this.AddEventHandler(Timeline.CurrentGlobalSpeedInvalidatedKey, value);
			}
			remove
			{
				this.RemoveEventHandler(Timeline.CurrentGlobalSpeedInvalidatedKey, value);
			}
		}

		// Token: 0x140001AA RID: 426
		// (add) Token: 0x06004149 RID: 16713 RVA: 0x0016453A File Offset: 0x00162B3A
		// (remove) Token: 0x0600414A RID: 16714 RVA: 0x00164548 File Offset: 0x00162B48
		public event EventHandler CurrentStateInvalidated
		{
			add
			{
				this.AddEventHandler(Timeline.CurrentStateInvalidatedKey, value);
			}
			remove
			{
				this.RemoveEventHandler(Timeline.CurrentStateInvalidatedKey, value);
			}
		}

		// Token: 0x140001AB RID: 427
		// (add) Token: 0x0600414B RID: 16715 RVA: 0x00164556 File Offset: 0x00162B56
		// (remove) Token: 0x0600414C RID: 16716 RVA: 0x00164564 File Offset: 0x00162B64
		public event EventHandler CurrentTimeInvalidated
		{
			add
			{
				this.AddEventHandler(Timeline.CurrentTimeInvalidatedKey, value);
			}
			remove
			{
				this.RemoveEventHandler(Timeline.CurrentTimeInvalidatedKey, value);
			}
		}

		// Token: 0x140001AC RID: 428
		// (add) Token: 0x0600414D RID: 16717 RVA: 0x00164572 File Offset: 0x00162B72
		// (remove) Token: 0x0600414E RID: 16718 RVA: 0x00164580 File Offset: 0x00162B80
		public event EventHandler RemoveRequested
		{
			add
			{
				this.AddEventHandler(Timeline.RemoveRequestedKey, value);
			}
			remove
			{
				this.RemoveEventHandler(Timeline.RemoveRequestedKey, value);
			}
		}

		// Token: 0x0600414F RID: 16719 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void DiscontinuousTimeMovement()
		{
		}

		// Token: 0x06004150 RID: 16720 RVA: 0x000864F4 File Offset: 0x00084AF4
		protected virtual bool GetCanSlip()
		{
			return false;
		}

		// Token: 0x06004151 RID: 16721 RVA: 0x0016458E File Offset: 0x00162B8E
		protected virtual TimeSpan GetCurrentTimeCore()
		{
			if (this._currentTime == null)
			{
				return TimeSpan.Zero;
			}
			return this._currentTime.Value;
		}

		// Token: 0x06004152 RID: 16722 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void SpeedChanged()
		{
		}

		// Token: 0x06004153 RID: 16723 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void Stopped()
		{
		}

		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x06004154 RID: 16724 RVA: 0x001645B0 File Offset: 0x00162BB0
		protected TimeSpan CurrentGlobalTime
		{
			get
			{
				if (this._timeManager == null)
				{
					return TimeSpan.Zero;
				}
				if (this.IsTimeManager)
				{
					return this._timeManager.InternalCurrentGlobalTime;
				}
				Clock clock = this;
				while (!clock.IsRoot)
				{
					clock = clock._parent;
				}
				if (clock.HasDesiredFrameRate)
				{
					return clock._rootData.CurrentAdjustedGlobalTime;
				}
				return this._timeManager.InternalCurrentGlobalTime;
			}
		}

		// Token: 0x06004155 RID: 16725 RVA: 0x00087B63 File Offset: 0x00086163
		internal virtual void AddNullPointToCurrentIntervals()
		{
		}

		// Token: 0x06004156 RID: 16726 RVA: 0x00164614 File Offset: 0x00162C14
		internal static Clock AllocateClock(Timeline timeline, bool hasControllableRoot)
		{
			Clock clock = timeline.AllocateClock();
			ClockGroup clockGroup = clock as ClockGroup;
			if (clock._parent != null || (clockGroup != null && clockGroup.InternalChildren != null))
			{
				throw new InvalidOperationException(SR.Get("Timing_CreateClockMustReturnNewClock", new object[]
				{
					timeline.GetType().Name
				}));
			}
			clock.SetFlag(Clock.ClockFlags.HasControllableRoot, hasControllableRoot);
			return clock;
		}

		// Token: 0x06004157 RID: 16727 RVA: 0x00164674 File Offset: 0x00162C74
		internal virtual void BuildClockSubTreeFromTimeline(Timeline timeline, bool hasControllableRoot)
		{
			this.SetFlag(Clock.ClockFlags.CanSlip, this.GetCanSlip());
			if (this.CanSlip && (this.IsRoot || this._timeline.BeginTime != null))
			{
				this.ResolveDuration();
				if (!this._resolvedDuration.HasTimeSpan || this._resolvedDuration.TimeSpan > TimeSpan.Zero)
				{
					if (this._timeline.AutoReverse || this._timeline.AccelerationRatio > 0.0 || this._timeline.DecelerationRatio > 0.0)
					{
						throw new NotSupportedException(SR.Get("Timing_CanSlipOnlyOnSimpleTimelines"));
					}
					this._syncData = new Clock.SyncData(this);
					this.HasDescendantsWithUnresolvedDuration = !this.HasResolvedDuration;
					for (Clock parent = this._parent; parent != null; parent = parent._parent)
					{
						if (parent._timeline.AutoReverse || parent._timeline.AccelerationRatio > 0.0 || parent._timeline.DecelerationRatio > 0.0)
						{
							throw new InvalidOperationException(SR.Get("Timing_SlipBehavior_SyncOnlyWithSimpleParents"));
						}
						parent.SetFlag(Clock.ClockFlags.CanGrow, true);
						if (!this.HasResolvedDuration)
						{
							parent.HasDescendantsWithUnresolvedDuration = true;
						}
						parent._currentIterationBeginTime = parent._beginTime;
					}
				}
			}
		}

		// Token: 0x06004158 RID: 16728 RVA: 0x001647D1 File Offset: 0x00162DD1
		internal static Clock BuildClockTreeFromTimeline(Timeline rootTimeline, bool hasControllableRoot)
		{
			Clock clock = Clock.AllocateClock(rootTimeline, hasControllableRoot);
			clock.IsRoot = true;
			clock._rootData = new Clock.RootData();
			clock.BuildClockSubTreeFromTimeline(clock.Timeline, hasControllableRoot);
			clock.AddToTimeManager();
			return clock;
		}

		// Token: 0x06004159 RID: 16729 RVA: 0x00087B63 File Offset: 0x00086163
		internal virtual void ClearCurrentIntervalsToNull()
		{
		}

		// Token: 0x0600415A RID: 16730 RVA: 0x00164800 File Offset: 0x00162E00
		internal void ClipNextTickByParent()
		{
			if (!this.IsTimeManager && !this._parent.IsTimeManager && (this.InternalNextTickNeededTime == null || (this._parent.InternalNextTickNeededTime != null && this._parent.InternalNextTickNeededTime.Value < this.InternalNextTickNeededTime.Value)))
			{
				this.InternalNextTickNeededTime = this._parent.InternalNextTickNeededTime;
			}
		}

		// Token: 0x0600415B RID: 16731 RVA: 0x00087B63 File Offset: 0x00086163
		internal virtual void ComputeCurrentIntervals(TimeIntervalCollection parentIntervalCollection, TimeSpan beginTime, TimeSpan? endTime, Duration fillDuration, Duration period, double appliedSpeedRatio, double accelRatio, double decelRatio, bool isAutoReversed)
		{
		}

		// Token: 0x0600415C RID: 16732 RVA: 0x00087B63 File Offset: 0x00086163
		internal virtual void ComputeCurrentFillInterval(TimeIntervalCollection parentIntervalCollection, TimeSpan beginTime, TimeSpan endTime, Duration period, double appliedSpeedRatio, double accelRatio, double decelRatio, bool isAutoReversed)
		{
		}

		// Token: 0x0600415D RID: 16733 RVA: 0x00164880 File Offset: 0x00162E80
		internal void ComputeLocalState()
		{
			ClockState currentClockState = this._currentClockState;
			TimeSpan? currentTime = this._currentTime;
			double? currentGlobalSpeed = this._currentGlobalSpeed;
			double? currentProgress = this._currentProgress;
			int? currentIteration = this._currentIteration;
			this.PauseStateChangedDuringTick = false;
			this.ComputeLocalStateHelper(true, false);
			if (currentClockState != this._currentClockState)
			{
				this.RaiseCurrentStateInvalidated();
				this.RaiseCurrentGlobalSpeedInvalidated();
				this.RaiseCurrentTimeInvalidated();
			}
			double? currentGlobalSpeed2 = this._currentGlobalSpeed;
			double? num = currentGlobalSpeed;
			if (!(currentGlobalSpeed2.GetValueOrDefault() == num.GetValueOrDefault() & currentGlobalSpeed2 != null == (num != null)))
			{
				this.RaiseCurrentGlobalSpeedInvalidated();
			}
			if (this.HasDiscontinuousTimeMovementOccured)
			{
				this.DiscontinuousTimeMovement();
				this.HasDiscontinuousTimeMovementOccured = false;
			}
		}

		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x0600415E RID: 16734 RVA: 0x0016491F File Offset: 0x00162F1F
		internal virtual Duration CurrentDuration
		{
			get
			{
				return Duration.Automatic;
			}
		}

		// Token: 0x0600415F RID: 16735 RVA: 0x00164926 File Offset: 0x00162F26
		internal void InternalBegin()
		{
			this.InternalSeek(TimeSpan.Zero);
		}

		// Token: 0x06004160 RID: 16736 RVA: 0x00164933 File Offset: 0x00162F33
		internal double InternalGetSpeedRatio()
		{
			return this._rootData.InteractiveSpeedRatio;
		}

		// Token: 0x06004161 RID: 16737 RVA: 0x00164940 File Offset: 0x00162F40
		internal void InternalPause()
		{
			if (this.PendingInteractiveResume)
			{
				this.PendingInteractiveResume = false;
			}
			else if (!this.IsInteractivelyPaused)
			{
				this.PendingInteractivePause = true;
			}
			this.NotifyNewEarliestFutureActivity();
		}

		// Token: 0x06004162 RID: 16738 RVA: 0x00164968 File Offset: 0x00162F68
		internal void InternalRemove()
		{
			this.PendingInteractiveRemove = true;
			this.InternalStop();
		}

		// Token: 0x06004163 RID: 16739 RVA: 0x00164977 File Offset: 0x00162F77
		internal void InternalResume()
		{
			if (this.PendingInteractivePause)
			{
				this.PendingInteractivePause = false;
			}
			else if (this.IsInteractivelyPaused)
			{
				this.PendingInteractiveResume = true;
			}
			this.NotifyNewEarliestFutureActivity();
		}

		// Token: 0x06004164 RID: 16740 RVA: 0x0016499F File Offset: 0x00162F9F
		internal void InternalSeek(TimeSpan destination)
		{
			this.IsInteractivelyStopped = false;
			this.PendingInteractiveStop = false;
			this.ResetNodesWithSlip();
			this._rootData.PendingSeekDestination = new TimeSpan?(destination);
			this.RootBeginPending = false;
			this.NotifyNewEarliestFutureActivity();
		}

		// Token: 0x06004165 RID: 16741 RVA: 0x001649D4 File Offset: 0x00162FD4
		internal void InternalSeekAlignedToLastTick(TimeSpan destination)
		{
			if (this._timeManager == null || this.HasDescendantsWithUnresolvedDuration)
			{
				return;
			}
			this._beginTime = new TimeSpan?(this.CurrentGlobalTime - this.DivideTimeSpan(destination, this._appliedSpeedRatio));
			if (this.CanGrow)
			{
				this._currentIteration = null;
				this._currentIterationBeginTime = this._beginTime;
				this.ResetSlipOnSubtree();
				this.UpdateSyncBeginTime();
			}
			this.IsInteractivelyStopped = false;
			this.PendingInteractiveStop = false;
			this.RootBeginPending = false;
			this.ResetNodesWithSlip();
			this._timeManager.InternalCurrentIntervals = TimeIntervalCollection.Empty;
			PrefixSubtreeEnumerator prefixSubtreeEnumerator = new PrefixSubtreeEnumerator(this, true);
			while (prefixSubtreeEnumerator.MoveNext())
			{
				Clock clock = prefixSubtreeEnumerator.Current;
				clock.ComputeLocalStateHelper(false, true);
				if (this.HasDiscontinuousTimeMovementOccured)
				{
					this.DiscontinuousTimeMovement();
					this.HasDiscontinuousTimeMovementOccured = false;
				}
				prefixSubtreeEnumerator.Current.ClipNextTickByParent();
				prefixSubtreeEnumerator.Current.NeedsPostfixTraversal = (prefixSubtreeEnumerator.Current is ClockGroup);
			}
			this._parent.ComputeTreeStateRoot();
			prefixSubtreeEnumerator.Reset();
			while (prefixSubtreeEnumerator.MoveNext())
			{
				Clock clock2 = prefixSubtreeEnumerator.Current;
				clock2.CurrentTimeInvalidatedEventRaised = true;
				prefixSubtreeEnumerator.Current.CurrentStateInvalidatedEventRaised = true;
				prefixSubtreeEnumerator.Current.CurrentGlobalSpeedInvalidatedEventRaised = true;
				prefixSubtreeEnumerator.Current.RaiseAccumulatedEvents();
			}
		}

		// Token: 0x06004166 RID: 16742 RVA: 0x00164B1A File Offset: 0x0016311A
		internal void InternalSetSpeedRatio(double ratio)
		{
			this._rootData.PendingSpeedRatio = new double?(ratio);
		}

		// Token: 0x06004167 RID: 16743 RVA: 0x00164B30 File Offset: 0x00163130
		internal void InternalSkipToFill()
		{
			TimeSpan? timeSpan = this.ComputeEffectiveDuration();
			if (timeSpan == null)
			{
				throw new InvalidOperationException(SR.Get("Timing_SkipToFillDestinationIndefinite"));
			}
			this.IsInteractivelyStopped = false;
			this.PendingInteractiveStop = false;
			this.ResetNodesWithSlip();
			this.RootBeginPending = false;
			this._rootData.PendingSeekDestination = new TimeSpan?(timeSpan.Value);
			this.NotifyNewEarliestFutureActivity();
		}

		// Token: 0x06004168 RID: 16744 RVA: 0x00164B98 File Offset: 0x00163198
		internal void InternalStop()
		{
			this.PendingInteractiveStop = true;
			this._rootData.PendingSeekDestination = null;
			this.RootBeginPending = false;
			this.ResetNodesWithSlip();
			this.NotifyNewEarliestFutureActivity();
		}

		// Token: 0x06004169 RID: 16745 RVA: 0x00164BD4 File Offset: 0x001631D4
		internal void RaiseAccumulatedEvents()
		{
			try
			{
				if (this.CurrentTimeInvalidatedEventRaised)
				{
					this.FireCurrentTimeInvalidatedEvent();
				}
				if (this.CurrentGlobalSpeedInvalidatedEventRaised)
				{
					this.FireCurrentGlobalSpeedInvalidatedEvent();
					this.SpeedChanged();
				}
				if (this.CurrentStateInvalidatedEventRaised)
				{
					this.FireCurrentStateInvalidatedEvent();
					if (!this.CurrentGlobalSpeedInvalidatedEventRaised)
					{
						this.DiscontinuousTimeMovement();
					}
				}
				if (this.CompletedEventRaised)
				{
					this.FireCompletedEvent();
				}
				if (this.RemoveRequestedEventRaised)
				{
					this.FireRemoveRequestedEvent();
				}
			}
			finally
			{
				this.CurrentTimeInvalidatedEventRaised = false;
				this.CurrentGlobalSpeedInvalidatedEventRaised = false;
				this.CurrentStateInvalidatedEventRaised = false;
				this.CompletedEventRaised = false;
				this.RemoveRequestedEventRaised = false;
				this.IsInEventQueue = false;
			}
		}

		// Token: 0x0600416A RID: 16746 RVA: 0x00164C78 File Offset: 0x00163278
		internal void RaiseCompleted()
		{
			this.CompletedEventRaised = true;
			if (!this.IsInEventQueue)
			{
				this._timeManager.AddToEventQueue(this);
				this.IsInEventQueue = true;
			}
		}

		// Token: 0x0600416B RID: 16747 RVA: 0x00164C9C File Offset: 0x0016329C
		internal void RaiseCurrentGlobalSpeedInvalidated()
		{
			this.CurrentGlobalSpeedInvalidatedEventRaised = true;
			if (!this.IsInEventQueue)
			{
				this._timeManager.AddToEventQueue(this);
				this.IsInEventQueue = true;
			}
		}

		// Token: 0x0600416C RID: 16748 RVA: 0x00164CC0 File Offset: 0x001632C0
		internal void RaiseCurrentStateInvalidated()
		{
			if (this._currentClockState == ClockState.Stopped)
			{
				this.Stopped();
			}
			this.CurrentStateInvalidatedEventRaised = true;
			if (!this.IsInEventQueue)
			{
				this._timeManager.AddToEventQueue(this);
				this.IsInEventQueue = true;
			}
		}

		// Token: 0x0600416D RID: 16749 RVA: 0x00164CF3 File Offset: 0x001632F3
		internal void RaiseCurrentTimeInvalidated()
		{
			this.CurrentTimeInvalidatedEventRaised = true;
			if (!this.IsInEventQueue)
			{
				this._timeManager.AddToEventQueue(this);
				this.IsInEventQueue = true;
			}
		}

		// Token: 0x0600416E RID: 16750 RVA: 0x00164D17 File Offset: 0x00163317
		internal void RaiseRemoveRequested()
		{
			this.RemoveRequestedEventRaised = true;
			if (!this.IsInEventQueue)
			{
				this._timeManager.AddToEventQueue(this);
				this.IsInEventQueue = true;
			}
		}

		// Token: 0x0600416F RID: 16751 RVA: 0x00164D3B File Offset: 0x0016333B
		internal void ResetCachedStateToStopped()
		{
			this._currentGlobalSpeed = null;
			this._currentIteration = null;
			this.IsBackwardsProgressingGlobal = false;
			this._currentProgress = null;
			this._currentTime = null;
			this._currentClockState = ClockState.Stopped;
		}

		// Token: 0x06004170 RID: 16752 RVA: 0x00164D7B File Offset: 0x0016337B
		internal virtual void ResetNodesWithSlip()
		{
			if (this._syncData != null)
			{
				this._syncData.IsInSyncPeriod = false;
			}
		}

		// Token: 0x06004171 RID: 16753 RVA: 0x00164D91 File Offset: 0x00163391
		internal virtual void UpdateDescendantsWithUnresolvedDuration()
		{
			if (this.HasResolvedDuration)
			{
				this.HasDescendantsWithUnresolvedDuration = false;
			}
		}

		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x06004172 RID: 16754 RVA: 0x00164DA2 File Offset: 0x001633A2
		internal int Depth
		{
			get
			{
				return this._depth;
			}
		}

		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x06004173 RID: 16755 RVA: 0x00164DAC File Offset: 0x001633AC
		internal Duration EndOfActivePeriod
		{
			get
			{
				if (!this.HasResolvedDuration)
				{
					return Duration.Automatic;
				}
				TimeSpan? timeSpan;
				this.ComputeExpirationTime(out timeSpan);
				if (timeSpan != null)
				{
					return timeSpan.Value;
				}
				return Duration.Forever;
			}
		}

		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x06004174 RID: 16756 RVA: 0x000884F9 File Offset: 0x00086AF9
		internal virtual Clock FirstChild
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x06004175 RID: 16757 RVA: 0x001644B5 File Offset: 0x00162AB5
		// (set) Token: 0x06004176 RID: 16758 RVA: 0x00164DEB File Offset: 0x001633EB
		internal ClockState InternalCurrentClockState
		{
			get
			{
				return this._currentClockState;
			}
			set
			{
				this._currentClockState = value;
			}
		}

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x06004177 RID: 16759 RVA: 0x001644A5 File Offset: 0x00162AA5
		// (set) Token: 0x06004178 RID: 16760 RVA: 0x00164DF4 File Offset: 0x001633F4
		internal double? InternalCurrentGlobalSpeed
		{
			get
			{
				return this._currentGlobalSpeed;
			}
			set
			{
				this._currentGlobalSpeed = value;
			}
		}

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x06004179 RID: 16761 RVA: 0x0016449D File Offset: 0x00162A9D
		// (set) Token: 0x0600417A RID: 16762 RVA: 0x00164DFD File Offset: 0x001633FD
		internal int? InternalCurrentIteration
		{
			get
			{
				return this._currentIteration;
			}
			set
			{
				this._currentIteration = value;
			}
		}

		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x0600417B RID: 16763 RVA: 0x001644AD File Offset: 0x00162AAD
		// (set) Token: 0x0600417C RID: 16764 RVA: 0x00164E06 File Offset: 0x00163406
		internal double? InternalCurrentProgress
		{
			get
			{
				return this._currentProgress;
			}
			set
			{
				this._currentProgress = value;
			}
		}

		// Token: 0x17000E47 RID: 3655
		// (get) Token: 0x0600417D RID: 16765 RVA: 0x00164E0F File Offset: 0x0016340F
		// (set) Token: 0x0600417E RID: 16766 RVA: 0x00164E17 File Offset: 0x00163417
		internal TimeSpan? InternalNextTickNeededTime
		{
			get
			{
				return this._nextTickNeededTime;
			}
			set
			{
				this._nextTickNeededTime = value;
			}
		}

		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x0600417F RID: 16767 RVA: 0x00164E20 File Offset: 0x00163420
		internal ClockGroup InternalParent
		{
			get
			{
				return this._parent;
			}
		}

		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x06004180 RID: 16768 RVA: 0x00164E28 File Offset: 0x00163428
		internal Duration ResolvedDuration
		{
			get
			{
				this.ResolveDuration();
				return this._resolvedDuration;
			}
		}

		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x06004181 RID: 16769 RVA: 0x00164E38 File Offset: 0x00163438
		internal Clock NextSibling
		{
			get
			{
				List<Clock> internalChildren = this._parent.InternalChildren;
				if (this._childIndex == internalChildren.Count - 1)
				{
					return null;
				}
				return internalChildren[this._childIndex + 1];
			}
		}

		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x06004182 RID: 16770 RVA: 0x00164E74 File Offset: 0x00163474
		internal WeakReference WeakReference
		{
			get
			{
				WeakReference weakReference = this._weakReference;
				if (weakReference == null)
				{
					weakReference = new WeakReference(this);
					this._weakReference = weakReference;
				}
				return weakReference;
			}
		}

		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x06004183 RID: 16771 RVA: 0x00164E9C File Offset: 0x0016349C
		internal int? DesiredFrameRate
		{
			get
			{
				int? result = null;
				if (this.HasDesiredFrameRate)
				{
					result = new int?(this._rootData.DesiredFrameRate);
				}
				return result;
			}
		}

		// Token: 0x17000E4D RID: 3661
		// (get) Token: 0x06004184 RID: 16772 RVA: 0x00164ECC File Offset: 0x001634CC
		// (set) Token: 0x06004185 RID: 16773 RVA: 0x00164ED9 File Offset: 0x001634D9
		internal bool CompletedEventRaised
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.CompletedEventRaised);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.CompletedEventRaised, value);
			}
		}

		// Token: 0x17000E4E RID: 3662
		// (get) Token: 0x06004186 RID: 16774 RVA: 0x00164EE7 File Offset: 0x001634E7
		// (set) Token: 0x06004187 RID: 16775 RVA: 0x00164EF4 File Offset: 0x001634F4
		internal bool CurrentGlobalSpeedInvalidatedEventRaised
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.CurrentGlobalSpeedInvalidatedEventRaised);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.CurrentGlobalSpeedInvalidatedEventRaised, value);
			}
		}

		// Token: 0x17000E4F RID: 3663
		// (get) Token: 0x06004188 RID: 16776 RVA: 0x00164F02 File Offset: 0x00163502
		// (set) Token: 0x06004189 RID: 16777 RVA: 0x00164F0F File Offset: 0x0016350F
		internal bool CurrentStateInvalidatedEventRaised
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.CurrentStateInvalidatedEventRaised);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.CurrentStateInvalidatedEventRaised, value);
			}
		}

		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x0600418A RID: 16778 RVA: 0x00164F1D File Offset: 0x0016351D
		// (set) Token: 0x0600418B RID: 16779 RVA: 0x00164F2A File Offset: 0x0016352A
		internal bool CurrentTimeInvalidatedEventRaised
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.CurrentTimeInvalidatedEventRaised);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.CurrentTimeInvalidatedEventRaised, value);
			}
		}

		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x0600418C RID: 16780 RVA: 0x00164F38 File Offset: 0x00163538
		// (set) Token: 0x0600418D RID: 16781 RVA: 0x00164F45 File Offset: 0x00163545
		private bool HasDesiredFrameRate
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.HasDesiredFrameRate);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.HasDesiredFrameRate, value);
			}
		}

		// Token: 0x17000E52 RID: 3666
		// (get) Token: 0x0600418E RID: 16782 RVA: 0x00164F53 File Offset: 0x00163553
		// (set) Token: 0x0600418F RID: 16783 RVA: 0x00164F60 File Offset: 0x00163560
		internal bool HasResolvedDuration
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.HasResolvedDuration);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.HasResolvedDuration, value);
			}
		}

		// Token: 0x17000E53 RID: 3667
		// (get) Token: 0x06004190 RID: 16784 RVA: 0x00164F6E File Offset: 0x0016356E
		// (set) Token: 0x06004191 RID: 16785 RVA: 0x00164F77 File Offset: 0x00163577
		internal bool IsBackwardsProgressingGlobal
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.IsBackwardsProgressingGlobal);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.IsBackwardsProgressingGlobal, value);
			}
		}

		// Token: 0x17000E54 RID: 3668
		// (get) Token: 0x06004192 RID: 16786 RVA: 0x00164F81 File Offset: 0x00163581
		// (set) Token: 0x06004193 RID: 16787 RVA: 0x00164F8E File Offset: 0x0016358E
		internal bool IsInEventQueue
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.IsInEventQueue);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.IsInEventQueue, value);
			}
		}

		// Token: 0x17000E55 RID: 3669
		// (get) Token: 0x06004194 RID: 16788 RVA: 0x00164F9C File Offset: 0x0016359C
		// (set) Token: 0x06004195 RID: 16789 RVA: 0x00164FA5 File Offset: 0x001635A5
		internal bool IsInteractivelyPaused
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.IsInteractivelyPaused);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.IsInteractivelyPaused, value);
			}
		}

		// Token: 0x17000E56 RID: 3670
		// (get) Token: 0x06004196 RID: 16790 RVA: 0x00164FAF File Offset: 0x001635AF
		// (set) Token: 0x06004197 RID: 16791 RVA: 0x00164FB9 File Offset: 0x001635B9
		internal bool IsInteractivelyStopped
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.IsInteractivelyStopped);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.IsInteractivelyStopped, value);
			}
		}

		// Token: 0x17000E57 RID: 3671
		// (get) Token: 0x06004198 RID: 16792 RVA: 0x00164FC4 File Offset: 0x001635C4
		// (set) Token: 0x06004199 RID: 16793 RVA: 0x00164FCD File Offset: 0x001635CD
		internal bool IsRoot
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.IsRoot);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.IsRoot, value);
			}
		}

		// Token: 0x17000E58 RID: 3672
		// (get) Token: 0x0600419A RID: 16794 RVA: 0x00164FD7 File Offset: 0x001635D7
		// (set) Token: 0x0600419B RID: 16795 RVA: 0x00164FE0 File Offset: 0x001635E0
		internal bool IsTimeManager
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.IsTimeManager);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.IsTimeManager, value);
			}
		}

		// Token: 0x17000E59 RID: 3673
		// (get) Token: 0x0600419C RID: 16796 RVA: 0x00164FEA File Offset: 0x001635EA
		// (set) Token: 0x0600419D RID: 16797 RVA: 0x00164FF7 File Offset: 0x001635F7
		internal bool NeedsPostfixTraversal
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.NeedsPostfixTraversal);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.NeedsPostfixTraversal, value);
			}
		}

		// Token: 0x17000E5A RID: 3674
		// (get) Token: 0x0600419E RID: 16798 RVA: 0x00165005 File Offset: 0x00163605
		// (set) Token: 0x0600419F RID: 16799 RVA: 0x00165012 File Offset: 0x00163612
		internal virtual bool NeedsTicksWhenActive
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.NeedsTicksWhenActive);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.NeedsTicksWhenActive, value);
			}
		}

		// Token: 0x17000E5B RID: 3675
		// (get) Token: 0x060041A0 RID: 16800 RVA: 0x00165020 File Offset: 0x00163620
		// (set) Token: 0x060041A1 RID: 16801 RVA: 0x0016502D File Offset: 0x0016362D
		internal bool PauseStateChangedDuringTick
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.PauseStateChangedDuringTick);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.PauseStateChangedDuringTick, value);
			}
		}

		// Token: 0x17000E5C RID: 3676
		// (get) Token: 0x060041A2 RID: 16802 RVA: 0x0016503B File Offset: 0x0016363B
		// (set) Token: 0x060041A3 RID: 16803 RVA: 0x00165045 File Offset: 0x00163645
		internal bool PendingInteractivePause
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.PendingInteractivePause);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.PendingInteractivePause, value);
			}
		}

		// Token: 0x17000E5D RID: 3677
		// (get) Token: 0x060041A4 RID: 16804 RVA: 0x00165050 File Offset: 0x00163650
		// (set) Token: 0x060041A5 RID: 16805 RVA: 0x0016505D File Offset: 0x0016365D
		internal bool PendingInteractiveRemove
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.PendingInteractiveRemove);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.PendingInteractiveRemove, value);
			}
		}

		// Token: 0x17000E5E RID: 3678
		// (get) Token: 0x060041A6 RID: 16806 RVA: 0x0016506B File Offset: 0x0016366B
		// (set) Token: 0x060041A7 RID: 16807 RVA: 0x00165075 File Offset: 0x00163675
		internal bool PendingInteractiveResume
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.PendingInteractiveResume);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.PendingInteractiveResume, value);
			}
		}

		// Token: 0x17000E5F RID: 3679
		// (get) Token: 0x060041A8 RID: 16808 RVA: 0x00165080 File Offset: 0x00163680
		// (set) Token: 0x060041A9 RID: 16809 RVA: 0x0016508D File Offset: 0x0016368D
		internal bool PendingInteractiveStop
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.PendingInteractiveStop);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.PendingInteractiveStop, value);
			}
		}

		// Token: 0x17000E60 RID: 3680
		// (get) Token: 0x060041AA RID: 16810 RVA: 0x0016509B File Offset: 0x0016369B
		// (set) Token: 0x060041AB RID: 16811 RVA: 0x001650A8 File Offset: 0x001636A8
		internal bool RemoveRequestedEventRaised
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.RemoveRequestedEventRaised);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.RemoveRequestedEventRaised, value);
			}
		}

		// Token: 0x17000E61 RID: 3681
		// (get) Token: 0x060041AC RID: 16812 RVA: 0x001650B6 File Offset: 0x001636B6
		// (set) Token: 0x060041AD RID: 16813 RVA: 0x001650C3 File Offset: 0x001636C3
		private bool HasDiscontinuousTimeMovementOccured
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.HasDiscontinuousTimeMovementOccured);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.HasDiscontinuousTimeMovementOccured, value);
			}
		}

		// Token: 0x17000E62 RID: 3682
		// (get) Token: 0x060041AE RID: 16814 RVA: 0x001650D1 File Offset: 0x001636D1
		// (set) Token: 0x060041AF RID: 16815 RVA: 0x001650DE File Offset: 0x001636DE
		internal bool HasDescendantsWithUnresolvedDuration
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.HasDescendantsWithUnresolvedDuration);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.HasDescendantsWithUnresolvedDuration, value);
			}
		}

		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x060041B0 RID: 16816 RVA: 0x001650EC File Offset: 0x001636EC
		// (set) Token: 0x060041B1 RID: 16817 RVA: 0x001650F9 File Offset: 0x001636F9
		private bool HasSeekOccuredAfterLastTick
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.HasSeekOccuredAfterLastTick);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.HasSeekOccuredAfterLastTick, value);
			}
		}

		// Token: 0x060041B2 RID: 16818 RVA: 0x00165108 File Offset: 0x00163708
		private void AdjustBeginTime()
		{
			if (this._rootData.PendingSeekDestination != null && !this.HasDescendantsWithUnresolvedDuration)
			{
				this._beginTime = new TimeSpan?(this.CurrentGlobalTime - this.DivideTimeSpan(this._rootData.PendingSeekDestination.Value, this._appliedSpeedRatio));
				if (this.CanGrow)
				{
					this._currentIterationBeginTime = this._beginTime;
					this._currentIteration = null;
					this.ResetSlipOnSubtree();
				}
				this.UpdateSyncBeginTime();
				this._rootData.PendingSeekDestination = null;
				PrefixSubtreeEnumerator prefixSubtreeEnumerator = new PrefixSubtreeEnumerator(this, true);
				while (prefixSubtreeEnumerator.MoveNext())
				{
					Clock clock = prefixSubtreeEnumerator.Current;
					clock.RaiseCurrentStateInvalidated();
					prefixSubtreeEnumerator.Current.RaiseCurrentTimeInvalidated();
					prefixSubtreeEnumerator.Current.RaiseCurrentGlobalSpeedInvalidated();
				}
			}
			else if (this.RootBeginPending)
			{
				this._beginTime = this.CurrentGlobalTime + this._timeline.BeginTime;
				if (this.CanGrow)
				{
					this._currentIterationBeginTime = this._beginTime;
				}
				this.UpdateSyncBeginTime();
				this.RootBeginPending = false;
			}
			else if ((this.IsInteractivelyPaused || this._rootData.InteractiveSpeedRatio == 0.0) && (this._syncData == null || !this._syncData.IsInSyncPeriod) && this._beginTime != null)
			{
				this._beginTime += this._timeManager.LastTickDelta;
				this.UpdateSyncBeginTime();
				if (this._currentIterationBeginTime != null)
				{
					this._currentIterationBeginTime += this._timeManager.LastTickDelta;
				}
			}
			if (this._rootData.PendingSpeedRatio != null)
			{
				double num = this._rootData.PendingSpeedRatio.Value * this._timeline.SpeedRatio;
				if (num == 0.0)
				{
					num = 1.0;
				}
				TimeSpan currentGlobalTime = this.CurrentGlobalTime;
				if (this._currentIterationBeginTime != null)
				{
					this._currentIterationBeginTime = new TimeSpan?(currentGlobalTime - Clock.MultiplyTimeSpan(currentGlobalTime - this._currentIterationBeginTime.Value, this._appliedSpeedRatio / num));
				}
				else
				{
					this._beginTime = new TimeSpan?(currentGlobalTime - Clock.MultiplyTimeSpan(currentGlobalTime - this._beginTime.Value, this._appliedSpeedRatio / num));
				}
				this.RaiseCurrentGlobalSpeedInvalidated();
				this._appliedSpeedRatio = num;
				this._rootData.InteractiveSpeedRatio = this._rootData.PendingSpeedRatio.Value;
				this._rootData.PendingSpeedRatio = null;
				this.UpdateSyncBeginTime();
			}
		}

		// Token: 0x060041B3 RID: 16819 RVA: 0x00165447 File Offset: 0x00163A47
		internal void ApplyDesiredFrameRateToGlobalTime()
		{
			if (this.HasDesiredFrameRate)
			{
				this._rootData.LastAdjustedGlobalTime = this._rootData.CurrentAdjustedGlobalTime;
				this._rootData.CurrentAdjustedGlobalTime = this.GetCurrentDesiredFrameTime(this._timeManager.InternalCurrentGlobalTime);
			}
		}

		// Token: 0x060041B4 RID: 16820 RVA: 0x00165484 File Offset: 0x00163A84
		internal void ApplyDesiredFrameRateToNextTick()
		{
			if (this.HasDesiredFrameRate && this.InternalNextTickNeededTime != null)
			{
				TimeSpan? internalNextTickNeededTime = this.InternalNextTickNeededTime;
				TimeSpan zero = TimeSpan.Zero;
				TimeSpan time = (internalNextTickNeededTime != null && (internalNextTickNeededTime == null || internalNextTickNeededTime.GetValueOrDefault() == zero)) ? this._rootData.CurrentAdjustedGlobalTime : this.InternalNextTickNeededTime.Value;
				this.InternalNextTickNeededTime = new TimeSpan?(this.GetNextDesiredFrameTime(time));
			}
		}

		// Token: 0x060041B5 RID: 16821 RVA: 0x0016550C File Offset: 0x00163B0C
		private bool ComputeCurrentIteration(TimeSpan parentTime, double parentSpeed, TimeSpan? expirationTime, out TimeSpan localProgress)
		{
			RepeatBehavior repeatBehavior = this._timeline.RepeatBehavior;
			TimeSpan t = (this._currentIterationBeginTime != null) ? this._currentIterationBeginTime.Value : this._beginTime.Value;
			TimeSpan timeSpan = Clock.MultiplyTimeSpan(parentTime - t, this._appliedSpeedRatio);
			this.IsBackwardsProgressingGlobal = this._parent.IsBackwardsProgressingGlobal;
			if (this._currentDuration.HasTimeSpan)
			{
				if (this._currentDuration.TimeSpan == TimeSpan.Zero)
				{
					localProgress = TimeSpan.Zero;
					this._currentTime = new TimeSpan?(TimeSpan.Zero);
					double num;
					if (repeatBehavior.HasCount)
					{
						double count = repeatBehavior.Count;
						if (count <= 1.0)
						{
							num = count;
							this._currentIteration = new int?(1);
						}
						else
						{
							double num2 = (double)((int)count);
							if (count == num2)
							{
								num = 1.0;
								this._currentIteration = new int?((int)count);
							}
							else
							{
								num = count - num2;
								this._currentIteration = new int?((int)(count + 1.0));
							}
						}
					}
					else
					{
						this._currentIteration = new int?(1);
						num = 1.0;
					}
					if (this._timeline.AutoReverse)
					{
						if (num == 1.0)
						{
							num = 0.0;
						}
						else if (num < 0.5)
						{
							num *= 2.0;
						}
						else
						{
							num = 1.0 - (num - 0.5) * 2.0;
						}
					}
					this._currentProgress = new double?(num);
					return true;
				}
				if (this._currentClockState == ClockState.Filling && repeatBehavior.HasCount && this._currentIterationBeginTime == null)
				{
					double num3 = repeatBehavior.Count;
					if (this._timeline.AutoReverse)
					{
						num3 *= 2.0;
					}
					timeSpan = Clock.MultiplyTimeSpan(this._resolvedDuration.TimeSpan, num3);
				}
				int num4;
				if (this._currentIterationBeginTime != null)
				{
					this.ComputeCurrentIterationWithGrow(parentTime, expirationTime, out localProgress, out num4);
				}
				else
				{
					localProgress = TimeSpan.FromTicks(timeSpan.Ticks % this._currentDuration.TimeSpan.Ticks);
					num4 = (int)(timeSpan.Ticks / this._resolvedDuration.TimeSpan.Ticks);
				}
				if (localProgress == TimeSpan.Zero && num4 > 0 && (this._currentClockState == ClockState.Filling || this._parent.IsBackwardsProgressingGlobal))
				{
					localProgress = this._currentDuration.TimeSpan;
					num4--;
				}
				if (this._timeline.AutoReverse)
				{
					if ((num4 & 1) == 1)
					{
						if (localProgress == TimeSpan.Zero)
						{
							this.InternalNextTickNeededTime = new TimeSpan?(TimeSpan.Zero);
						}
						localProgress = this._currentDuration.TimeSpan - localProgress;
						this.IsBackwardsProgressingGlobal = !this.IsBackwardsProgressingGlobal;
						parentSpeed = -parentSpeed;
					}
					num4 /= 2;
				}
				this._currentIteration = new int?(1 + num4);
				if (this._currentClockState == ClockState.Active && parentSpeed != 0.0 && !this.NeedsTicksWhenActive)
				{
					TimeSpan t2;
					if (localProgress == TimeSpan.Zero)
					{
						t2 = this.DivideTimeSpan(this._currentDuration.TimeSpan, Math.Abs(parentSpeed));
					}
					else if (parentSpeed > 0.0)
					{
						TimeSpan t3 = Clock.MultiplyTimeSpan(this._currentDuration.TimeSpan, 1.0 - this._timeline.DecelerationRatio);
						t2 = this.DivideTimeSpan(t3 - localProgress, parentSpeed);
					}
					else
					{
						TimeSpan t4 = Clock.MultiplyTimeSpan(this._currentDuration.TimeSpan, this._timeline.AccelerationRatio);
						t2 = this.DivideTimeSpan(t4 - localProgress, parentSpeed);
					}
					TimeSpan timeSpan2 = this.CurrentGlobalTime + t2;
					if (this.InternalNextTickNeededTime == null || timeSpan2 < this.InternalNextTickNeededTime.Value)
					{
						this.InternalNextTickNeededTime = new TimeSpan?(timeSpan2);
					}
				}
			}
			else
			{
				localProgress = timeSpan;
				this._currentIteration = new int?(1);
			}
			return false;
		}

		// Token: 0x060041B6 RID: 16822 RVA: 0x0016595C File Offset: 0x00163F5C
		private void ComputeCurrentIterationWithGrow(TimeSpan parentTime, TimeSpan? expirationTime, out TimeSpan localProgress, out int newIteration)
		{
			TimeSpan timeSpan = Clock.MultiplyTimeSpan(parentTime - this._currentIterationBeginTime.Value, this._appliedSpeedRatio);
			int num;
			if (timeSpan < this._currentDuration.TimeSpan)
			{
				localProgress = timeSpan;
				num = 0;
			}
			else
			{
				long ticks = (timeSpan - this._currentDuration.TimeSpan).Ticks;
				localProgress = TimeSpan.FromTicks(ticks % this._resolvedDuration.TimeSpan.Ticks);
				num = 1 + (int)(ticks / this._resolvedDuration.TimeSpan.Ticks);
				this._currentIterationBeginTime += this._currentDuration.TimeSpan + Clock.MultiplyTimeSpan(this._resolvedDuration.TimeSpan, (double)(num - 1));
				if (this._currentClockState == ClockState.Filling && expirationTime != null && this._currentIterationBeginTime >= expirationTime)
				{
					if (num > 1)
					{
						this._currentIterationBeginTime -= this._resolvedDuration.TimeSpan;
					}
					else
					{
						this._currentIterationBeginTime -= this._currentDuration.TimeSpan;
					}
				}
				else
				{
					this.ResetSlipOnSubtree();
				}
			}
			newIteration = ((this._currentIteration != null) ? (num + (this._currentIteration.Value - 1)) : num);
		}

		// Token: 0x060041B7 RID: 16823 RVA: 0x00165B58 File Offset: 0x00164158
		private bool ComputeCurrentState(TimeSpan? expirationTime, ref TimeSpan parentTime, double parentSpeed, bool isInTick)
		{
			FillBehavior fillBehavior = this._timeline.FillBehavior;
			if (parentTime < this._beginTime)
			{
				this.ResetCachedStateToStopped();
				return true;
			}
			if (expirationTime != null && parentTime >= expirationTime)
			{
				this.RaiseCompletedForRoot(isInTick);
				if (fillBehavior != FillBehavior.HoldEnd)
				{
					this.ResetCachedStateToStopped();
					return true;
				}
				this.ResetCachedStateToFilling();
				parentTime = expirationTime.Value;
			}
			else
			{
				this._currentClockState = ClockState.Active;
			}
			if (parentSpeed != 0.0 && this._currentClockState == ClockState.Active && this.NeedsTicksWhenActive)
			{
				this.InternalNextTickNeededTime = new TimeSpan?(TimeSpan.Zero);
			}
			return false;
		}

		// Token: 0x060041B8 RID: 16824 RVA: 0x00165C2C File Offset: 0x0016422C
		private bool ComputeCurrentSpeed(double localSpeed)
		{
			if (this.IsInteractivelyPaused)
			{
				this._currentGlobalSpeed = new double?(0.0);
			}
			else
			{
				localSpeed *= this._appliedSpeedRatio;
				if (this.IsBackwardsProgressingGlobal)
				{
					localSpeed = -localSpeed;
				}
				this._currentGlobalSpeed = localSpeed * this._parent._currentGlobalSpeed;
			}
			return false;
		}

		// Token: 0x060041B9 RID: 16825 RVA: 0x00165CA4 File Offset: 0x001642A4
		private bool ComputeCurrentTime(TimeSpan localProgress, out double localSpeed)
		{
			if (this._currentDuration.HasTimeSpan)
			{
				double accelerationRatio = this._timeline.AccelerationRatio;
				double decelerationRatio = this._timeline.DecelerationRatio;
				double num = accelerationRatio + decelerationRatio;
				double num2 = (double)this._currentDuration.TimeSpan.Ticks;
				double num3 = (double)localProgress.Ticks / num2;
				if (num == 0.0)
				{
					localSpeed = 1.0;
					this._currentTime = new TimeSpan?(localProgress);
				}
				else
				{
					double num4 = 2.0 / (2.0 - num);
					if (num3 < accelerationRatio)
					{
						localSpeed = num4 * num3 / accelerationRatio;
						num3 = num4 * num3 * num3 / (2.0 * accelerationRatio);
						if (this._currentClockState == ClockState.Active && this._parent._currentClockState == ClockState.Active)
						{
							this.InternalNextTickNeededTime = new TimeSpan?(TimeSpan.Zero);
						}
					}
					else if (num3 <= 1.0 - decelerationRatio)
					{
						localSpeed = num4;
						num3 = num4 * (num3 - accelerationRatio / 2.0);
					}
					else
					{
						double num5 = 1.0 - num3;
						localSpeed = num4 * num5 / decelerationRatio;
						num3 = 1.0 - num4 * num5 * num5 / (2.0 * decelerationRatio);
						if (this._currentClockState == ClockState.Active && this._parent._currentClockState == ClockState.Active)
						{
							this.InternalNextTickNeededTime = new TimeSpan?(TimeSpan.Zero);
						}
					}
					this._currentTime = new TimeSpan?(TimeSpan.FromTicks((long)(num3 * num2 + 0.5)));
				}
				this._currentProgress = new double?(num3);
			}
			else
			{
				this._currentTime = new TimeSpan?(localProgress);
				this._currentProgress = new double?(0.0);
				localSpeed = 1.0;
			}
			return this._currentClockState > ClockState.Active;
		}

		// Token: 0x060041BA RID: 16826 RVA: 0x00165E78 File Offset: 0x00164478
		private void ResolveDuration()
		{
			if (!this.HasResolvedDuration)
			{
				Duration naturalDuration = this.NaturalDuration;
				if (naturalDuration != Duration.Automatic)
				{
					this._resolvedDuration = naturalDuration;
					this._currentDuration = naturalDuration;
					this.HasResolvedDuration = true;
				}
			}
			if (this.CanGrow)
			{
				this._currentDuration = this.CurrentDuration;
				if (this._currentDuration == Duration.Automatic)
				{
					this._currentDuration = Duration.Forever;
				}
			}
			if (this.HasDescendantsWithUnresolvedDuration)
			{
				this.UpdateDescendantsWithUnresolvedDuration();
			}
		}

		// Token: 0x060041BB RID: 16827 RVA: 0x00165EF8 File Offset: 0x001644F8
		private TimeSpan? ComputeEffectiveDuration()
		{
			this.ResolveDuration();
			RepeatBehavior repeatBehavior = this._timeline.RepeatBehavior;
			TimeSpan? result;
			if (this._currentDuration.HasTimeSpan && this._currentDuration.TimeSpan == TimeSpan.Zero)
			{
				result = new TimeSpan?(TimeSpan.Zero);
			}
			else if (repeatBehavior.HasCount)
			{
				if (repeatBehavior.Count == 0.0)
				{
					result = new TimeSpan?(TimeSpan.Zero);
				}
				else if (this._currentDuration == Duration.Forever)
				{
					result = null;
				}
				else if (!this.CanGrow)
				{
					double num = repeatBehavior.Count / this._appliedSpeedRatio;
					if (this._timeline.AutoReverse)
					{
						num *= 2.0;
					}
					result = new TimeSpan?(Clock.MultiplyTimeSpan(this._currentDuration.TimeSpan, num));
				}
				else
				{
					TimeSpan t = TimeSpan.Zero;
					double num2 = repeatBehavior.Count;
					if (this.CanGrow && this._currentIterationBeginTime != null && this._currentIteration != null)
					{
						num2 -= (double)(this._currentIteration.Value - 1);
						t = this._currentIterationBeginTime.Value - this._beginTime.Value;
					}
					double num3;
					if (num2 <= 1.0)
					{
						num3 = (double)this._currentDuration.TimeSpan.Ticks * num2;
					}
					else
					{
						num3 = (double)this._currentDuration.TimeSpan.Ticks + (double)this._resolvedDuration.TimeSpan.Ticks * (num2 - 1.0);
					}
					if (this._timeline.AutoReverse)
					{
						num3 *= 2.0;
					}
					result = new TimeSpan?(TimeSpan.FromTicks((long)(num3 / this._appliedSpeedRatio + 0.5)) + t);
				}
			}
			else if (repeatBehavior.HasDuration)
			{
				result = new TimeSpan?(repeatBehavior.Duration);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060041BC RID: 16828 RVA: 0x00166110 File Offset: 0x00164710
		private void ComputeEvents(TimeSpan? expirationTime, TimeIntervalCollection parentIntervalCollection)
		{
			this.ClearCurrentIntervalsToNull();
			if (this._beginTime != null && !(this.IsInteractivelyPaused ^ this.PauseStateChangedDuringTick))
			{
				Duration duration;
				if (expirationTime != null)
				{
					duration = Duration.Forever;
				}
				else
				{
					duration = TimeSpan.Zero;
				}
				if (expirationTime == null || expirationTime >= this._beginTime)
				{
					TimeIntervalCollection timeIntervalCollection;
					if (expirationTime != null)
					{
						if (expirationTime == this._beginTime)
						{
							timeIntervalCollection = TimeIntervalCollection.Empty;
						}
						else
						{
							timeIntervalCollection = TimeIntervalCollection.CreateClosedOpenInterval(this._beginTime.Value, expirationTime.Value);
						}
					}
					else
					{
						timeIntervalCollection = TimeIntervalCollection.CreateInfiniteClosedInterval(this._beginTime.Value);
					}
					if (parentIntervalCollection.Intersects(timeIntervalCollection))
					{
						this.ComputeIntervalsWithParentIntersection(parentIntervalCollection, timeIntervalCollection, expirationTime, duration);
					}
					else if (duration != TimeSpan.Zero && this._timeline.FillBehavior == FillBehavior.HoldEnd)
					{
						this.ComputeIntervalsWithHoldEnd(parentIntervalCollection, expirationTime);
					}
				}
			}
			if (this.PendingInteractiveRemove)
			{
				this.RaiseRemoveRequestedForRoot();
				this.RaiseCompletedForRoot(true);
				this.PendingInteractiveRemove = false;
			}
		}

		// Token: 0x060041BD RID: 16829 RVA: 0x00166274 File Offset: 0x00164874
		private bool ComputeExpirationTime(out TimeSpan? expirationTime)
		{
			if (this._beginTime == null)
			{
				expirationTime = null;
				return true;
			}
			TimeSpan? timeSpan = this.ComputeEffectiveDuration();
			if (timeSpan != null)
			{
				expirationTime = this._beginTime + timeSpan;
				if (this._syncData != null && this._syncData.IsInSyncPeriod && !this._syncData.SyncClockHasReachedEffectiveDuration)
				{
					expirationTime += TimeSpan.FromMilliseconds(50.0);
				}
			}
			else
			{
				expirationTime = null;
			}
			return false;
		}

		// Token: 0x060041BE RID: 16830 RVA: 0x00166360 File Offset: 0x00164960
		private bool ComputeInteractiveValues()
		{
			bool result = false;
			if (this.PendingInteractiveStop)
			{
				this.PendingInteractiveStop = false;
				this.IsInteractivelyStopped = true;
				this._beginTime = null;
				this._currentIterationBeginTime = null;
				if (this.CanGrow)
				{
					this.ResetSlipOnSubtree();
				}
				PrefixSubtreeEnumerator prefixSubtreeEnumerator = new PrefixSubtreeEnumerator(this, true);
				while (prefixSubtreeEnumerator.MoveNext())
				{
					Clock clock = prefixSubtreeEnumerator.Current;
					if (clock._currentClockState != ClockState.Stopped)
					{
						clock.ResetCachedStateToStopped();
						clock.RaiseCurrentStateInvalidated();
						clock.RaiseCurrentTimeInvalidated();
						clock.RaiseCurrentGlobalSpeedInvalidated();
					}
					else
					{
						prefixSubtreeEnumerator.SkipSubtree();
					}
				}
			}
			if (this.IsInteractivelyStopped)
			{
				this.ResetCachedStateToStopped();
				this.InternalNextTickNeededTime = null;
				result = true;
			}
			else
			{
				this.AdjustBeginTime();
			}
			if (this.PendingInteractivePause)
			{
				this.PendingInteractivePause = false;
				this.RaiseCurrentGlobalSpeedInvalidated();
				PrefixSubtreeEnumerator prefixSubtreeEnumerator2 = new PrefixSubtreeEnumerator(this, true);
				while (prefixSubtreeEnumerator2.MoveNext())
				{
					Clock clock2 = prefixSubtreeEnumerator2.Current;
					clock2.IsInteractivelyPaused = true;
					prefixSubtreeEnumerator2.Current.PauseStateChangedDuringTick = true;
				}
			}
			if (this.PendingInteractiveResume)
			{
				this.PendingInteractiveResume = false;
				if (this._currentClockState != ClockState.Filling)
				{
					this.RaiseCurrentGlobalSpeedInvalidated();
				}
				PrefixSubtreeEnumerator prefixSubtreeEnumerator3 = new PrefixSubtreeEnumerator(this, true);
				while (prefixSubtreeEnumerator3.MoveNext())
				{
					Clock clock3 = prefixSubtreeEnumerator3.Current;
					clock3.IsInteractivelyPaused = false;
					prefixSubtreeEnumerator3.Current.PauseStateChangedDuringTick = true;
				}
			}
			return result;
		}

		// Token: 0x060041BF RID: 16831 RVA: 0x001664A8 File Offset: 0x00164AA8
		private void ComputeIntervalsWithHoldEnd(TimeIntervalCollection parentIntervalCollection, TimeSpan? endOfActivePeriod)
		{
			TimeIntervalCollection other = TimeIntervalCollection.CreateInfiniteClosedInterval(endOfActivePeriod.Value);
			if (parentIntervalCollection.Intersects(other))
			{
				TimeSpan beginTime = (this._currentIterationBeginTime != null) ? this._currentIterationBeginTime.Value : this._beginTime.Value;
				this.ComputeCurrentFillInterval(parentIntervalCollection, beginTime, endOfActivePeriod.Value, this._currentDuration, this._appliedSpeedRatio, this._timeline.AccelerationRatio, this._timeline.DecelerationRatio, this._timeline.AutoReverse);
				if (parentIntervalCollection.IntersectsInverseOf(other))
				{
					this.RaiseCurrentStateInvalidated();
					this.RaiseCurrentTimeInvalidated();
					this.RaiseCurrentGlobalSpeedInvalidated();
					this.AddNullPointToCurrentIntervals();
				}
			}
		}

		// Token: 0x060041C0 RID: 16832 RVA: 0x00166554 File Offset: 0x00164B54
		private void ComputeIntervalsWithParentIntersection(TimeIntervalCollection parentIntervalCollection, TimeIntervalCollection activePeriod, TimeSpan? endOfActivePeriod, Duration postFillDuration)
		{
			TimeSpan beginTime = (this._currentIterationBeginTime != null) ? this._currentIterationBeginTime.Value : this._beginTime.Value;
			this.RaiseCurrentTimeInvalidated();
			if (parentIntervalCollection.IntersectsInverseOf(activePeriod))
			{
				this.RaiseCurrentStateInvalidated();
				this.RaiseCurrentGlobalSpeedInvalidated();
			}
			else if (parentIntervalCollection.IntersectsPeriodicCollection(beginTime, this._currentDuration, this._appliedSpeedRatio, this._timeline.AccelerationRatio, this._timeline.DecelerationRatio, this._timeline.AutoReverse))
			{
				this.RaiseCurrentGlobalSpeedInvalidated();
			}
			else if (parentIntervalCollection.IntersectsMultiplePeriods(beginTime, this._currentDuration, this._appliedSpeedRatio))
			{
				this.HasDiscontinuousTimeMovementOccured = true;
				if (this._syncData != null)
				{
					this._syncData.SyncClockDiscontinuousEvent = true;
				}
			}
			this.ComputeCurrentIntervals(parentIntervalCollection, beginTime, endOfActivePeriod, postFillDuration, this._currentDuration, this._appliedSpeedRatio, this._timeline.AccelerationRatio, this._timeline.DecelerationRatio, this._timeline.AutoReverse);
		}

		// Token: 0x060041C1 RID: 16833 RVA: 0x00166650 File Offset: 0x00164C50
		private void ComputeLocalStateHelper(bool performTickOperations, bool seekedAlignedToLastTick)
		{
			bool flag = false;
			TimeSpan? timeSpan;
			double? num;
			TimeIntervalCollection parentIntervalCollection;
			if (this.ComputeParentParameters(out timeSpan, out num, out parentIntervalCollection, seekedAlignedToLastTick))
			{
				flag = true;
			}
			if (this._syncData != null && this._syncData.IsInSyncPeriod && this._parent.CurrentState != ClockState.Stopped)
			{
				this.ComputeSyncSlip(ref parentIntervalCollection, timeSpan.Value, num.Value);
			}
			this.ResolveDuration();
			if (performTickOperations && this.IsRoot && this.ComputeInteractiveValues())
			{
				flag = true;
			}
			if (this._syncData != null && !this._syncData.IsInSyncPeriod && this._parent.CurrentState != ClockState.Stopped && (!parentIntervalCollection.IsEmptyOfRealPoints || this.HasSeekOccuredAfterLastTick))
			{
				this.ComputeSyncEnter(ref parentIntervalCollection, timeSpan.Value);
			}
			TimeSpan? expirationTime;
			if (this.ComputeExpirationTime(out expirationTime))
			{
				flag = true;
			}
			if (performTickOperations)
			{
				this.ComputeEvents(expirationTime, parentIntervalCollection);
			}
			if (flag)
			{
				return;
			}
			TimeSpan value = timeSpan.Value;
			if (this.ComputeNextTickNeededTime(expirationTime, value, num.Value))
			{
				return;
			}
			if (this.ComputeCurrentState(expirationTime, ref value, num.Value, performTickOperations))
			{
				return;
			}
			TimeSpan localProgress;
			if (this.ComputeCurrentIteration(value, num.Value, expirationTime, out localProgress))
			{
				return;
			}
			double localSpeed;
			if (this.ComputeCurrentTime(localProgress, out localSpeed))
			{
				return;
			}
			this.ComputeCurrentSpeed(localSpeed);
		}

		// Token: 0x060041C2 RID: 16834 RVA: 0x00166780 File Offset: 0x00164D80
		private bool ComputeNextTickNeededTime(TimeSpan? expirationTime, TimeSpan parentTime, double parentSpeed)
		{
			if (parentSpeed == 0.0)
			{
				this.InternalNextTickNeededTime = (this.IsInteractivelyPaused ? new TimeSpan?(TimeSpan.Zero) : null);
			}
			else
			{
				double factor = 1.0 / parentSpeed;
				TimeSpan? timeSpan = null;
				TimeSpan timeSpan2 = Clock.MultiplyTimeSpan(this._beginTime.Value - parentTime, factor);
				if (timeSpan2 >= TimeSpan.Zero)
				{
					timeSpan = new TimeSpan?(timeSpan2);
				}
				if (expirationTime != null)
				{
					TimeSpan timeSpan3 = Clock.MultiplyTimeSpan(expirationTime.Value - parentTime, factor);
					if (timeSpan3 >= TimeSpan.Zero && (timeSpan == null || timeSpan3 < timeSpan.Value))
					{
						timeSpan = new TimeSpan?(timeSpan3);
					}
				}
				if (timeSpan != null)
				{
					this.InternalNextTickNeededTime = this.CurrentGlobalTime + timeSpan;
				}
				else
				{
					this.InternalNextTickNeededTime = null;
				}
			}
			return false;
		}

		// Token: 0x060041C3 RID: 16835 RVA: 0x001668A4 File Offset: 0x00164EA4
		private bool ComputeParentParameters(out TimeSpan? parentTime, out double? parentSpeed, out TimeIntervalCollection parentIntervalCollection, bool seekedAlignedToLastTick)
		{
			if (this.IsRoot)
			{
				this.HasSeekOccuredAfterLastTick = (seekedAlignedToLastTick || this._rootData.PendingSeekDestination != null);
				if (this._timeManager == null || this._timeManager.InternalIsStopped)
				{
					this.ResetCachedStateToStopped();
					parentTime = null;
					parentSpeed = null;
					this.InternalNextTickNeededTime = new TimeSpan?(TimeSpan.Zero);
					parentIntervalCollection = TimeIntervalCollection.Empty;
					return true;
				}
				parentSpeed = new double?(1.0);
				parentIntervalCollection = this._timeManager.InternalCurrentIntervals;
				if (this.HasDesiredFrameRate)
				{
					parentTime = new TimeSpan?(this._rootData.CurrentAdjustedGlobalTime);
					if (!parentIntervalCollection.IsEmptyOfRealPoints)
					{
						parentIntervalCollection = parentIntervalCollection.SetBeginningOfConnectedInterval(this._rootData.LastAdjustedGlobalTime);
					}
				}
				else
				{
					parentTime = new TimeSpan?(this._timeManager.InternalCurrentGlobalTime);
				}
				return false;
			}
			else
			{
				this.HasSeekOccuredAfterLastTick = (seekedAlignedToLastTick || this._parent.HasSeekOccuredAfterLastTick);
				parentTime = this._parent._currentTime;
				parentSpeed = this._parent._currentGlobalSpeed;
				parentIntervalCollection = this._parent.CurrentIntervals;
				if (this._parent._currentClockState != ClockState.Stopped)
				{
					return false;
				}
				if (this._currentClockState != ClockState.Stopped)
				{
					this.RaiseCurrentStateInvalidated();
					this.RaiseCurrentGlobalSpeedInvalidated();
					this.RaiseCurrentTimeInvalidated();
				}
				this.ResetCachedStateToStopped();
				this.InternalNextTickNeededTime = null;
				return true;
			}
		}

		// Token: 0x060041C4 RID: 16836 RVA: 0x00166A2C File Offset: 0x0016502C
		private void ComputeSyncEnter(ref TimeIntervalCollection parentIntervalCollection, TimeSpan currentParentTimePT)
		{
			if (this._beginTime != null && currentParentTimePT >= this._beginTime.Value)
			{
				TimeSpan t = (this._currentIterationBeginTime != null) ? this._currentIterationBeginTime.Value : this._beginTime.Value;
				TimeSpan timeSpan = currentParentTimePT - t;
				TimeSpan timeSpan2 = Clock.MultiplyTimeSpan(timeSpan, this._appliedSpeedRatio);
				if (this._syncData.SyncClock == this || timeSpan2 >= this._syncData.SyncClockBeginTime)
				{
					if (this.HasSeekOccuredAfterLastTick)
					{
						TimeSpan? timeSpan3;
						this.ComputeExpirationTime(out timeSpan3);
						if (timeSpan3 == null || currentParentTimePT < timeSpan3.Value)
						{
							TimeSpan timeSpan4 = (this._syncData.SyncClock == this) ? timeSpan2 : Clock.MultiplyTimeSpan(timeSpan2 - this._syncData.SyncClockBeginTime, this._syncData.SyncClockSpeedRatio);
							TimeSpan? syncClockEffectiveDuration = this._syncData.SyncClockEffectiveDuration;
							if (this._syncData.SyncClock == this || syncClockEffectiveDuration == null || timeSpan4 < syncClockEffectiveDuration)
							{
								Duration syncClockResolvedDuration = this._syncData.SyncClockResolvedDuration;
								if (syncClockResolvedDuration.HasTimeSpan)
								{
									this._syncData.PreviousSyncClockTime = TimeSpan.FromTicks(timeSpan4.Ticks % syncClockResolvedDuration.TimeSpan.Ticks);
									this._syncData.PreviousRepeatTime = timeSpan4 - this._syncData.PreviousSyncClockTime;
								}
								else
								{
									if (!(syncClockResolvedDuration == Duration.Forever))
									{
										throw new InvalidOperationException(SR.Get("Timing_SeekDestinationAmbiguousDueToSlip"));
									}
									this._syncData.PreviousSyncClockTime = timeSpan4;
									this._syncData.PreviousRepeatTime = TimeSpan.Zero;
								}
								this._syncData.IsInSyncPeriod = true;
								return;
							}
						}
					}
					else
					{
						TimeSpan? timeSpan5 = (this._syncData.SyncClock == this) ? new TimeSpan?(parentIntervalCollection.FirstNodeTime) : this._currentTime;
						if (timeSpan5 == null || this._syncData.SyncClockDiscontinuousEvent || timeSpan5.Value <= this._syncData.SyncClockBeginTime)
						{
							TimeSpan timeSpan6 = timeSpan;
							if (this._syncData.SyncClock != this)
							{
								timeSpan6 -= this.DivideTimeSpan(this._syncData.SyncClockBeginTime, this._appliedSpeedRatio);
							}
							if (this._currentIterationBeginTime != null)
							{
								this._currentIterationBeginTime += timeSpan6;
							}
							else
							{
								this._beginTime += timeSpan6;
							}
							this.UpdateSyncBeginTime();
							parentIntervalCollection = parentIntervalCollection.SlipBeginningOfConnectedInterval(timeSpan6);
							this._syncData.IsInSyncPeriod = true;
							this._syncData.PreviousSyncClockTime = TimeSpan.Zero;
							this._syncData.PreviousRepeatTime = TimeSpan.Zero;
							this._syncData.SyncClockDiscontinuousEvent = false;
						}
					}
				}
			}
		}

		// Token: 0x060041C5 RID: 16837 RVA: 0x00166D68 File Offset: 0x00165368
		private void ComputeSyncSlip(ref TimeIntervalCollection parentIntervalCollection, TimeSpan currentParentTimePT, double currentParentSpeed)
		{
			TimeSpan t = parentIntervalCollection.IsEmptyOfRealPoints ? currentParentTimePT : parentIntervalCollection.FirstNodeTime;
			TimeSpan timeSpan = currentParentTimePT - t;
			Clock.MultiplyTimeSpan(timeSpan, this._appliedSpeedRatio);
			TimeSpan currentTimeCore = this._syncData.SyncClock.GetCurrentTimeCore();
			TimeSpan timeSpan2 = currentTimeCore - this._syncData.PreviousSyncClockTime;
			if (timeSpan2 > TimeSpan.Zero)
			{
				TimeSpan? syncClockEffectiveDuration = this._syncData.SyncClockEffectiveDuration;
				Duration syncClockResolvedDuration = this._syncData.SyncClockResolvedDuration;
				if (syncClockEffectiveDuration != null && this._syncData.PreviousRepeatTime + currentTimeCore >= syncClockEffectiveDuration.Value)
				{
					this._syncData.IsInSyncPeriod = false;
					this._syncData.PreviousRepeatTime = TimeSpan.Zero;
					this._syncData.SyncClockDiscontinuousEvent = false;
				}
				else if (syncClockResolvedDuration.HasTimeSpan && currentTimeCore >= syncClockResolvedDuration.TimeSpan)
				{
					this._syncData.PreviousSyncClockTime = TimeSpan.Zero;
					this._syncData.PreviousRepeatTime += syncClockResolvedDuration.TimeSpan;
				}
				else
				{
					this._syncData.PreviousSyncClockTime = currentTimeCore;
				}
			}
			else
			{
				timeSpan2 = TimeSpan.Zero;
			}
			TimeSpan timeSpan3 = (this._syncData.SyncClock == this) ? timeSpan2 : this.DivideTimeSpan(timeSpan2, this._syncData.SyncClockSpeedRatio);
			TimeSpan timeSpan4 = timeSpan - this.DivideTimeSpan(timeSpan3, this._appliedSpeedRatio);
			if (this._currentIterationBeginTime != null)
			{
				this._currentIterationBeginTime += timeSpan4;
			}
			else
			{
				this._beginTime += timeSpan4;
			}
			this.UpdateSyncBeginTime();
			parentIntervalCollection = parentIntervalCollection.SlipBeginningOfConnectedInterval(timeSpan4);
		}

		// Token: 0x060041C6 RID: 16838 RVA: 0x00166F64 File Offset: 0x00165564
		private void ResetSlipOnSubtree()
		{
			PrefixSubtreeEnumerator prefixSubtreeEnumerator = new PrefixSubtreeEnumerator(this, false);
			while (prefixSubtreeEnumerator.MoveNext())
			{
				Clock clock = prefixSubtreeEnumerator.Current;
				if (clock._syncData != null)
				{
					clock._syncData.IsInSyncPeriod = false;
					clock._syncData.SyncClockDiscontinuousEvent = true;
				}
				if (clock.CanSlip)
				{
					clock._beginTime = clock._timeline.BeginTime;
					clock._currentIteration = null;
					clock.UpdateSyncBeginTime();
					clock.HasDiscontinuousTimeMovementOccured = true;
				}
				else if (clock.CanGrow)
				{
					clock._currentIterationBeginTime = clock._beginTime;
					clock._currentDuration = clock._resolvedDuration;
				}
				else
				{
					prefixSubtreeEnumerator.SkipSubtree();
				}
			}
		}

		// Token: 0x060041C7 RID: 16839 RVA: 0x00167010 File Offset: 0x00165610
		private void AddEventHandler(EventPrivateKey key, Delegate handler)
		{
			if (this._eventHandlersStore == null)
			{
				this._eventHandlersStore = new EventHandlersStore();
			}
			this._eventHandlersStore.Add(key, handler);
			this.VerifyNeedsTicksWhenActive();
		}

		// Token: 0x060041C8 RID: 16840 RVA: 0x00167038 File Offset: 0x00165638
		private void FireCompletedEvent()
		{
			this.FireEvent(Timeline.CompletedKey);
		}

		// Token: 0x060041C9 RID: 16841 RVA: 0x00167045 File Offset: 0x00165645
		private void FireCurrentGlobalSpeedInvalidatedEvent()
		{
			this.FireEvent(Timeline.CurrentGlobalSpeedInvalidatedKey);
		}

		// Token: 0x060041CA RID: 16842 RVA: 0x00167052 File Offset: 0x00165652
		private void FireCurrentStateInvalidatedEvent()
		{
			this.FireEvent(Timeline.CurrentStateInvalidatedKey);
		}

		// Token: 0x060041CB RID: 16843 RVA: 0x0016705F File Offset: 0x0016565F
		private void FireCurrentTimeInvalidatedEvent()
		{
			this.FireEvent(Timeline.CurrentTimeInvalidatedKey);
		}

		// Token: 0x060041CC RID: 16844 RVA: 0x0016706C File Offset: 0x0016566C
		private void FireEvent(EventPrivateKey key)
		{
			if (this._eventHandlersStore != null)
			{
				EventHandler eventHandler = (EventHandler)this._eventHandlersStore.Get(key);
				if (eventHandler != null)
				{
					eventHandler(this, null);
				}
			}
		}

		// Token: 0x060041CD RID: 16845 RVA: 0x0016709E File Offset: 0x0016569E
		private void FireRemoveRequestedEvent()
		{
			this.FireEvent(Timeline.RemoveRequestedKey);
		}

		// Token: 0x060041CE RID: 16846 RVA: 0x001670AB File Offset: 0x001656AB
		private TimeSpan GetCurrentDesiredFrameTime(TimeSpan time)
		{
			return this.GetDesiredFrameTime(time, 0);
		}

		// Token: 0x060041CF RID: 16847 RVA: 0x001670B8 File Offset: 0x001656B8
		private TimeSpan GetDesiredFrameTime(TimeSpan time, int frameOffset)
		{
			long num = (long)this._rootData.DesiredFrameRate;
			return TimeSpan.FromTicks((time.Ticks * num / Clock.s_TimeSpanTicksPerSecond + (long)frameOffset) * Clock.s_TimeSpanTicksPerSecond / num);
		}

		// Token: 0x060041D0 RID: 16848 RVA: 0x001670F1 File Offset: 0x001656F1
		private TimeSpan GetNextDesiredFrameTime(TimeSpan time)
		{
			return this.GetDesiredFrameTime(time, 1);
		}

		// Token: 0x060041D1 RID: 16849 RVA: 0x001670FB File Offset: 0x001656FB
		private void RemoveEventHandler(EventPrivateKey key, Delegate handler)
		{
			if (this._eventHandlersStore != null)
			{
				this._eventHandlersStore.Remove(key, handler);
				if (this._eventHandlersStore.Count == 0)
				{
					this._eventHandlersStore = null;
				}
			}
			this.UpdateNeedsTicksWhenActive();
		}

		// Token: 0x060041D2 RID: 16850 RVA: 0x0016712C File Offset: 0x0016572C
		private void AddToTimeManager()
		{
			TimeManager timeManager = MediaContext.From(base.Dispatcher).TimeManager;
			if (timeManager == null)
			{
				return;
			}
			this._parent = timeManager.TimeManagerClock;
			this.SetTimeManager(this._parent._timeManager);
			int? desiredFrameRate = Timeline.GetDesiredFrameRate(this._timeline);
			if (desiredFrameRate != null)
			{
				this.HasDesiredFrameRate = true;
				this._rootData.DesiredFrameRate = desiredFrameRate.Value;
			}
			this._parent.InternalRootChildren.Add(this.WeakReference);
			this._subtreeFinalizer = new Clock.SubtreeFinalizer(this._timeManager);
			PrefixSubtreeEnumerator prefixSubtreeEnumerator = new PrefixSubtreeEnumerator(this, true);
			while (prefixSubtreeEnumerator.MoveNext())
			{
				Clock clock = prefixSubtreeEnumerator.Current;
				clock._depth = clock._parent._depth + 1;
			}
			if (this.IsInTimingTree)
			{
				this._timeManager.SetDirty();
			}
			TimeIntervalCollection internalCurrentIntervals = TimeIntervalCollection.CreatePoint(this._timeManager.InternalCurrentGlobalTime);
			internalCurrentIntervals.AddNullPoint();
			this._timeManager.InternalCurrentIntervals = internalCurrentIntervals;
			this._beginTime = null;
			this._currentIterationBeginTime = null;
			prefixSubtreeEnumerator.Reset();
			while (prefixSubtreeEnumerator.MoveNext())
			{
				Clock clock2 = prefixSubtreeEnumerator.Current;
				clock2.ComputeLocalState();
				prefixSubtreeEnumerator.Current.ClipNextTickByParent();
				prefixSubtreeEnumerator.Current.NeedsPostfixTraversal = (prefixSubtreeEnumerator.Current is ClockGroup);
			}
			this._parent.ComputeTreeStateRoot();
			if (this._timeline.BeginTime != null)
			{
				this.RootBeginPending = true;
			}
			this.NotifyNewEarliestFutureActivity();
		}

		// Token: 0x060041D3 RID: 16851 RVA: 0x001672AF File Offset: 0x001658AF
		private TimeSpan DivideTimeSpan(TimeSpan timeSpan, double factor)
		{
			return TimeSpan.FromTicks((long)((double)timeSpan.Ticks / factor + 0.5));
		}

		// Token: 0x060041D4 RID: 16852 RVA: 0x001672CB File Offset: 0x001658CB
		private bool GetFlag(Clock.ClockFlags flagMask)
		{
			return (this._flags & flagMask) == flagMask;
		}

		// Token: 0x060041D5 RID: 16853 RVA: 0x001672D8 File Offset: 0x001658D8
		private static TimeSpan MultiplyTimeSpan(TimeSpan timeSpan, double factor)
		{
			return TimeSpan.FromTicks((long)(factor * (double)timeSpan.Ticks + 0.5));
		}

		// Token: 0x060041D6 RID: 16854 RVA: 0x001672F4 File Offset: 0x001658F4
		private void NotifyNewEarliestFutureActivity()
		{
			PrefixSubtreeEnumerator prefixSubtreeEnumerator = new PrefixSubtreeEnumerator(this, true);
			while (prefixSubtreeEnumerator.MoveNext())
			{
				Clock clock = prefixSubtreeEnumerator.Current;
				clock.InternalNextTickNeededTime = new TimeSpan?(TimeSpan.Zero);
			}
			for (Clock parent = this._parent; parent != null; parent = parent._parent)
			{
				TimeSpan? internalNextTickNeededTime = parent.InternalNextTickNeededTime;
				TimeSpan zero = TimeSpan.Zero;
				if (internalNextTickNeededTime != null && (internalNextTickNeededTime == null || !(internalNextTickNeededTime.GetValueOrDefault() != zero)))
				{
					break;
				}
				parent.InternalNextTickNeededTime = new TimeSpan?(TimeSpan.Zero);
				if (parent.IsTimeManager)
				{
					this._timeManager.NotifyNewEarliestFutureActivity();
					break;
				}
			}
			if (this._timeManager != null)
			{
				this._timeManager.SetDirty();
			}
		}

		// Token: 0x060041D7 RID: 16855 RVA: 0x001673AA File Offset: 0x001659AA
		private void ResetCachedStateToFilling()
		{
			this._currentGlobalSpeed = new double?(0.0);
			this.IsBackwardsProgressingGlobal = false;
			this._currentClockState = ClockState.Filling;
		}

		// Token: 0x060041D8 RID: 16856 RVA: 0x001673D0 File Offset: 0x001659D0
		private void RaiseCompletedForRoot(bool isInTick)
		{
			if (this.IsRoot && (this.CurrentStateInvalidatedEventRaised || !isInTick))
			{
				PrefixSubtreeEnumerator prefixSubtreeEnumerator = new PrefixSubtreeEnumerator(this, true);
				while (prefixSubtreeEnumerator.MoveNext())
				{
					Clock clock = prefixSubtreeEnumerator.Current;
					clock.RaiseCompleted();
				}
			}
		}

		// Token: 0x060041D9 RID: 16857 RVA: 0x00167410 File Offset: 0x00165A10
		private void RaiseRemoveRequestedForRoot()
		{
			PrefixSubtreeEnumerator prefixSubtreeEnumerator = new PrefixSubtreeEnumerator(this, true);
			while (prefixSubtreeEnumerator.MoveNext())
			{
				Clock clock = prefixSubtreeEnumerator.Current;
				clock.RaiseRemoveRequested();
			}
		}

		// Token: 0x060041DA RID: 16858 RVA: 0x0016743D File Offset: 0x00165A3D
		private void SetFlag(Clock.ClockFlags flagMask, bool value)
		{
			if (value)
			{
				this._flags |= flagMask;
				return;
			}
			this._flags &= ~flagMask;
		}

		// Token: 0x060041DB RID: 16859 RVA: 0x00167460 File Offset: 0x00165A60
		private void SetTimeManager(TimeManager timeManager)
		{
			if (this._timeManager != timeManager)
			{
				PrefixSubtreeEnumerator prefixSubtreeEnumerator = new PrefixSubtreeEnumerator(this, true);
				while (prefixSubtreeEnumerator.MoveNext())
				{
					Clock clock = prefixSubtreeEnumerator.Current;
					clock._timeManager = timeManager;
				}
				if (timeManager != null)
				{
					prefixSubtreeEnumerator.Reset();
					while (prefixSubtreeEnumerator.MoveNext())
					{
						Clock clock2 = prefixSubtreeEnumerator.Current;
					}
				}
			}
		}

		// Token: 0x060041DC RID: 16860 RVA: 0x001674B4 File Offset: 0x00165AB4
		private void UpdateNeedsTicksWhenActive()
		{
			if (this._eventHandlersStore == null)
			{
				this.NeedsTicksWhenActive = false;
				return;
			}
			this.NeedsTicksWhenActive = true;
		}

		// Token: 0x060041DD RID: 16861 RVA: 0x001674CD File Offset: 0x00165ACD
		private void UpdateSyncBeginTime()
		{
			if (this._syncData != null)
			{
				this._syncData.UpdateClockBeginTime();
			}
		}

		// Token: 0x060041DE RID: 16862 RVA: 0x001674E2 File Offset: 0x00165AE2
		private void VerifyNeedsTicksWhenActive()
		{
			if (!this.NeedsTicksWhenActive)
			{
				this.NeedsTicksWhenActive = true;
				this.NotifyNewEarliestFutureActivity();
			}
		}

		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x060041DF RID: 16863 RVA: 0x001674F9 File Offset: 0x00165AF9
		private bool IsInTimingTree
		{
			get
			{
				return this._timeManager != null && this._timeManager.State > TimeState.Stopped;
			}
		}

		// Token: 0x17000E65 RID: 3685
		// (get) Token: 0x060041E0 RID: 16864 RVA: 0x00167513 File Offset: 0x00165B13
		// (set) Token: 0x060041E1 RID: 16865 RVA: 0x00167520 File Offset: 0x00165B20
		private bool RootBeginPending
		{
			get
			{
				return this.GetFlag(Clock.ClockFlags.RootBeginPending);
			}
			set
			{
				this.SetFlag(Clock.ClockFlags.RootBeginPending, value);
			}
		}

		// Token: 0x060041E2 RID: 16866 RVA: 0x0016752E File Offset: 0x00165B2E
		[Conditional("DEBUG")]
		private void Debug_VerifyOffsetFromBegin(long inputTime, long optimizedInputTime)
		{
			Math.Max(this._appliedSpeedRatio, 1.0);
		}

		// Token: 0x040029A5 RID: 10661
		private Clock.ClockFlags _flags;

		// Token: 0x040029A6 RID: 10662
		private int? _currentIteration;

		// Token: 0x040029A7 RID: 10663
		private double? _currentProgress;

		// Token: 0x040029A8 RID: 10664
		private double? _currentGlobalSpeed;

		// Token: 0x040029A9 RID: 10665
		private TimeSpan? _currentTime;

		// Token: 0x040029AA RID: 10666
		private ClockState _currentClockState;

		// Token: 0x040029AB RID: 10667
		private Clock.RootData _rootData;

		// Token: 0x040029AC RID: 10668
		internal Clock.SyncData _syncData;

		// Token: 0x040029AD RID: 10669
		internal TimeSpan? _beginTime;

		// Token: 0x040029AE RID: 10670
		private TimeSpan? _currentIterationBeginTime;

		// Token: 0x040029AF RID: 10671
		internal TimeSpan? _nextTickNeededTime;

		// Token: 0x040029B0 RID: 10672
		private WeakReference _weakReference;

		// Token: 0x040029B1 RID: 10673
		private Clock.SubtreeFinalizer _subtreeFinalizer;

		// Token: 0x040029B2 RID: 10674
		private EventHandlersStore _eventHandlersStore;

		// Token: 0x040029B3 RID: 10675
		internal Duration _resolvedDuration;

		// Token: 0x040029B4 RID: 10676
		internal Duration _currentDuration;

		// Token: 0x040029B5 RID: 10677
		private double _appliedSpeedRatio;

		// Token: 0x040029B6 RID: 10678
		internal Timeline _timeline;

		// Token: 0x040029B7 RID: 10679
		internal TimeManager _timeManager;

		// Token: 0x040029B8 RID: 10680
		internal ClockGroup _parent;

		// Token: 0x040029B9 RID: 10681
		internal int _childIndex;

		// Token: 0x040029BA RID: 10682
		internal int _depth;

		// Token: 0x040029BB RID: 10683
		private static long s_TimeSpanTicksPerSecond = TimeSpan.FromSeconds(1.0).Ticks;

		// Token: 0x02000764 RID: 1892
		[Flags]
		private enum ClockFlags : uint
		{
			// Token: 0x04002D46 RID: 11590
			IsTimeManager = 1U,
			// Token: 0x04002D47 RID: 11591
			IsRoot = 2U,
			// Token: 0x04002D48 RID: 11592
			IsBackwardsProgressingGlobal = 4U,
			// Token: 0x04002D49 RID: 11593
			IsInteractivelyPaused = 8U,
			// Token: 0x04002D4A RID: 11594
			IsInteractivelyStopped = 16U,
			// Token: 0x04002D4B RID: 11595
			PendingInteractivePause = 32U,
			// Token: 0x04002D4C RID: 11596
			PendingInteractiveResume = 64U,
			// Token: 0x04002D4D RID: 11597
			PendingInteractiveStop = 128U,
			// Token: 0x04002D4E RID: 11598
			PendingInteractiveRemove = 256U,
			// Token: 0x04002D4F RID: 11599
			CanGrow = 512U,
			// Token: 0x04002D50 RID: 11600
			CanSlip = 1024U,
			// Token: 0x04002D51 RID: 11601
			CurrentStateInvalidatedEventRaised = 2048U,
			// Token: 0x04002D52 RID: 11602
			CurrentTimeInvalidatedEventRaised = 4096U,
			// Token: 0x04002D53 RID: 11603
			CurrentGlobalSpeedInvalidatedEventRaised = 8192U,
			// Token: 0x04002D54 RID: 11604
			CompletedEventRaised = 16384U,
			// Token: 0x04002D55 RID: 11605
			RemoveRequestedEventRaised = 32768U,
			// Token: 0x04002D56 RID: 11606
			IsInEventQueue = 65536U,
			// Token: 0x04002D57 RID: 11607
			NeedsTicksWhenActive = 131072U,
			// Token: 0x04002D58 RID: 11608
			NeedsPostfixTraversal = 262144U,
			// Token: 0x04002D59 RID: 11609
			PauseStateChangedDuringTick = 524288U,
			// Token: 0x04002D5A RID: 11610
			RootBeginPending = 1048576U,
			// Token: 0x04002D5B RID: 11611
			HasControllableRoot = 2097152U,
			// Token: 0x04002D5C RID: 11612
			HasResolvedDuration = 4194304U,
			// Token: 0x04002D5D RID: 11613
			HasDesiredFrameRate = 8388608U,
			// Token: 0x04002D5E RID: 11614
			HasDiscontinuousTimeMovementOccured = 16777216U,
			// Token: 0x04002D5F RID: 11615
			HasDescendantsWithUnresolvedDuration = 33554432U,
			// Token: 0x04002D60 RID: 11616
			HasSeekOccuredAfterLastTick = 67108864U
		}

		// Token: 0x02000765 RID: 1893
		private enum ResolveCode
		{
			// Token: 0x04002D62 RID: 11618
			NoChanges,
			// Token: 0x04002D63 RID: 11619
			NewTimes,
			// Token: 0x04002D64 RID: 11620
			NeedNewChildResolve
		}

		// Token: 0x02000766 RID: 1894
		private class SubtreeFinalizer
		{
			// Token: 0x060048B8 RID: 18616 RVA: 0x00179325 File Offset: 0x00177925
			internal SubtreeFinalizer(TimeManager timeManager)
			{
				this._timeManager = timeManager;
			}

			// Token: 0x060048B9 RID: 18617 RVA: 0x00179334 File Offset: 0x00177934
			~SubtreeFinalizer()
			{
				this._timeManager.ScheduleClockCleanup();
			}

			// Token: 0x04002D65 RID: 11621
			private TimeManager _timeManager;
		}

		// Token: 0x02000767 RID: 1895
		internal class SyncData
		{
			// Token: 0x060048BA RID: 18618 RVA: 0x00179368 File Offset: 0x00177968
			internal SyncData(Clock syncClock)
			{
				this._syncClock = syncClock;
				this.UpdateClockBeginTime();
			}

			// Token: 0x060048BB RID: 18619 RVA: 0x00179388 File Offset: 0x00177988
			internal void UpdateClockBeginTime()
			{
				this._syncClockBeginTime = this._syncClock._beginTime;
				this._syncClockSpeedRatio = this._syncClock._appliedSpeedRatio;
				this._syncClockResolvedDuration = this.SyncClockResolvedDuration;
			}

			// Token: 0x17000F7D RID: 3965
			// (get) Token: 0x060048BC RID: 18620 RVA: 0x001793B8 File Offset: 0x001779B8
			internal Clock SyncClock
			{
				get
				{
					return this._syncClock;
				}
			}

			// Token: 0x17000F7E RID: 3966
			// (get) Token: 0x060048BD RID: 18621 RVA: 0x001793C0 File Offset: 0x001779C0
			internal Duration SyncClockResolvedDuration
			{
				get
				{
					if (!this._syncClockResolvedDuration.HasTimeSpan)
					{
						this._syncClockEffectiveDuration = this._syncClock.ComputeEffectiveDuration();
						this._syncClockResolvedDuration = this._syncClock._resolvedDuration;
					}
					return this._syncClockResolvedDuration;
				}
			}

			// Token: 0x17000F7F RID: 3967
			// (get) Token: 0x060048BE RID: 18622 RVA: 0x001793F7 File Offset: 0x001779F7
			internal bool SyncClockHasReachedEffectiveDuration
			{
				get
				{
					return this._syncClockEffectiveDuration != null && this._previousRepeatTime + this._syncClock.GetCurrentTimeCore() >= this._syncClockEffectiveDuration.Value;
				}
			}

			// Token: 0x17000F80 RID: 3968
			// (get) Token: 0x060048BF RID: 18623 RVA: 0x0017942E File Offset: 0x00177A2E
			internal TimeSpan? SyncClockEffectiveDuration
			{
				get
				{
					return this._syncClockEffectiveDuration;
				}
			}

			// Token: 0x17000F81 RID: 3969
			// (get) Token: 0x060048C0 RID: 18624 RVA: 0x00179436 File Offset: 0x00177A36
			internal double SyncClockSpeedRatio
			{
				get
				{
					return this._syncClockSpeedRatio;
				}
			}

			// Token: 0x17000F82 RID: 3970
			// (get) Token: 0x060048C1 RID: 18625 RVA: 0x0017943E File Offset: 0x00177A3E
			// (set) Token: 0x060048C2 RID: 18626 RVA: 0x00179446 File Offset: 0x00177A46
			internal bool IsInSyncPeriod
			{
				get
				{
					return this._isInSyncPeriod;
				}
				set
				{
					this._isInSyncPeriod = value;
				}
			}

			// Token: 0x17000F83 RID: 3971
			// (get) Token: 0x060048C3 RID: 18627 RVA: 0x0017944F File Offset: 0x00177A4F
			// (set) Token: 0x060048C4 RID: 18628 RVA: 0x00179457 File Offset: 0x00177A57
			internal bool SyncClockDiscontinuousEvent
			{
				get
				{
					return this._syncClockDiscontinuousEvent;
				}
				set
				{
					this._syncClockDiscontinuousEvent = value;
				}
			}

			// Token: 0x17000F84 RID: 3972
			// (get) Token: 0x060048C5 RID: 18629 RVA: 0x00179460 File Offset: 0x00177A60
			// (set) Token: 0x060048C6 RID: 18630 RVA: 0x00179468 File Offset: 0x00177A68
			internal TimeSpan PreviousSyncClockTime
			{
				get
				{
					return this._previousSyncClockTime;
				}
				set
				{
					this._previousSyncClockTime = value;
				}
			}

			// Token: 0x17000F85 RID: 3973
			// (get) Token: 0x060048C7 RID: 18631 RVA: 0x00179471 File Offset: 0x00177A71
			// (set) Token: 0x060048C8 RID: 18632 RVA: 0x00179479 File Offset: 0x00177A79
			internal TimeSpan PreviousRepeatTime
			{
				get
				{
					return this._previousRepeatTime;
				}
				set
				{
					this._previousRepeatTime = value;
				}
			}

			// Token: 0x17000F86 RID: 3974
			// (get) Token: 0x060048C9 RID: 18633 RVA: 0x00179482 File Offset: 0x00177A82
			internal TimeSpan SyncClockBeginTime
			{
				get
				{
					return this._syncClockBeginTime.Value;
				}
			}

			// Token: 0x04002D66 RID: 11622
			private Clock _syncClock;

			// Token: 0x04002D67 RID: 11623
			private double _syncClockSpeedRatio;

			// Token: 0x04002D68 RID: 11624
			private bool _isInSyncPeriod;

			// Token: 0x04002D69 RID: 11625
			private bool _syncClockDiscontinuousEvent;

			// Token: 0x04002D6A RID: 11626
			private Duration _syncClockResolvedDuration = Duration.Automatic;

			// Token: 0x04002D6B RID: 11627
			private TimeSpan? _syncClockEffectiveDuration;

			// Token: 0x04002D6C RID: 11628
			private TimeSpan? _syncClockBeginTime;

			// Token: 0x04002D6D RID: 11629
			private TimeSpan _previousSyncClockTime;

			// Token: 0x04002D6E RID: 11630
			private TimeSpan _previousRepeatTime;
		}

		// Token: 0x02000768 RID: 1896
		internal class RootData
		{
			// Token: 0x060048CA RID: 18634 RVA: 0x0017948F File Offset: 0x00177A8F
			internal RootData()
			{
			}

			// Token: 0x17000F87 RID: 3975
			// (get) Token: 0x060048CB RID: 18635 RVA: 0x001794A6 File Offset: 0x00177AA6
			// (set) Token: 0x060048CC RID: 18636 RVA: 0x001794AE File Offset: 0x00177AAE
			internal TimeSpan CurrentAdjustedGlobalTime
			{
				get
				{
					return this._currentAdjustedGlobalTime;
				}
				set
				{
					this._currentAdjustedGlobalTime = value;
				}
			}

			// Token: 0x17000F88 RID: 3976
			// (get) Token: 0x060048CD RID: 18637 RVA: 0x001794B7 File Offset: 0x00177AB7
			// (set) Token: 0x060048CE RID: 18638 RVA: 0x001794BF File Offset: 0x00177ABF
			internal int DesiredFrameRate
			{
				get
				{
					return this._desiredFrameRate;
				}
				set
				{
					this._desiredFrameRate = value;
				}
			}

			// Token: 0x17000F89 RID: 3977
			// (get) Token: 0x060048CF RID: 18639 RVA: 0x001794C8 File Offset: 0x00177AC8
			// (set) Token: 0x060048D0 RID: 18640 RVA: 0x001794D0 File Offset: 0x00177AD0
			internal double InteractiveSpeedRatio
			{
				get
				{
					return this._interactiveSpeedRatio;
				}
				set
				{
					this._interactiveSpeedRatio = value;
				}
			}

			// Token: 0x17000F8A RID: 3978
			// (get) Token: 0x060048D1 RID: 18641 RVA: 0x001794D9 File Offset: 0x00177AD9
			// (set) Token: 0x060048D2 RID: 18642 RVA: 0x001794E1 File Offset: 0x00177AE1
			internal TimeSpan LastAdjustedGlobalTime
			{
				get
				{
					return this._lastAdjustedGlobalTime;
				}
				set
				{
					this._lastAdjustedGlobalTime = value;
				}
			}

			// Token: 0x17000F8B RID: 3979
			// (get) Token: 0x060048D3 RID: 18643 RVA: 0x001794EA File Offset: 0x00177AEA
			// (set) Token: 0x060048D4 RID: 18644 RVA: 0x001794F2 File Offset: 0x00177AF2
			internal TimeSpan? PendingSeekDestination
			{
				get
				{
					return this._pendingSeekDestination;
				}
				set
				{
					this._pendingSeekDestination = value;
				}
			}

			// Token: 0x17000F8C RID: 3980
			// (get) Token: 0x060048D5 RID: 18645 RVA: 0x001794FB File Offset: 0x00177AFB
			// (set) Token: 0x060048D6 RID: 18646 RVA: 0x00179503 File Offset: 0x00177B03
			internal double? PendingSpeedRatio
			{
				get
				{
					return this._pendingSpeedRatio;
				}
				set
				{
					this._pendingSpeedRatio = value;
				}
			}

			// Token: 0x04002D6F RID: 11631
			private int _desiredFrameRate;

			// Token: 0x04002D70 RID: 11632
			private double _interactiveSpeedRatio = 1.0;

			// Token: 0x04002D71 RID: 11633
			private double? _pendingSpeedRatio;

			// Token: 0x04002D72 RID: 11634
			private TimeSpan _currentAdjustedGlobalTime;

			// Token: 0x04002D73 RID: 11635
			private TimeSpan _lastAdjustedGlobalTime;

			// Token: 0x04002D74 RID: 11636
			private TimeSpan? _pendingSeekDestination;
		}
	}
}
