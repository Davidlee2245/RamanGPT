using System;
using System.Collections.Generic;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000769 RID: 1897
	public class ClockGroup : Clock
	{
		// Token: 0x060048D7 RID: 18647 RVA: 0x0010B0CD File Offset: 0x001096CD
		protected internal ClockGroup(TimelineGroup timelineGroup) : base(timelineGroup)
		{
		}

		// Token: 0x17000F8D RID: 3981
		// (get) Token: 0x060048D8 RID: 18648 RVA: 0x0017950C File Offset: 0x00177B0C
		public new TimelineGroup Timeline
		{
			get
			{
				return (TimelineGroup)base.Timeline;
			}
		}

		// Token: 0x17000F8E RID: 3982
		// (get) Token: 0x060048D9 RID: 18649 RVA: 0x00179519 File Offset: 0x00177B19
		public ClockCollection Children
		{
			get
			{
				return new ClockCollection(this);
			}
		}

		// Token: 0x17000F8F RID: 3983
		// (get) Token: 0x060048DA RID: 18650 RVA: 0x00179521 File Offset: 0x00177B21
		internal List<Clock> InternalChildren
		{
			get
			{
				return this._children;
			}
		}

		// Token: 0x17000F90 RID: 3984
		// (get) Token: 0x060048DB RID: 18651 RVA: 0x00179529 File Offset: 0x00177B29
		internal List<WeakReference> InternalRootChildren
		{
			get
			{
				return this._rootChildren;
			}
		}

		// Token: 0x060048DC RID: 18652 RVA: 0x00179534 File Offset: 0x00177B34
		internal override void BuildClockSubTreeFromTimeline(Timeline timeline, bool hasControllableRoot)
		{
			TimelineCollection children = (timeline as TimelineGroup).Children;
			if (children != null && children.Count > 0)
			{
				this._children = new List<Clock>();
				for (int i = 0; i < children.Count; i++)
				{
					Clock clock = Clock.AllocateClock(children[i], hasControllableRoot);
					clock._parent = this;
					clock.BuildClockSubTreeFromTimeline(children[i], hasControllableRoot);
					this._children.Add(clock);
					clock._childIndex = i;
				}
				if (this._timeline is ParallelTimeline && ((ParallelTimeline)this._timeline).SlipBehavior == SlipBehavior.Slip)
				{
					if (!base.IsRoot || this._timeline.RepeatBehavior.HasDuration || this._timeline.AutoReverse || this._timeline.AccelerationRatio > 0.0 || this._timeline.DecelerationRatio > 0.0)
					{
						throw new NotSupportedException(SR.Get("Timing_SlipBehavior_SlipOnlyOnSimpleTimelines"));
					}
					int j = 0;
					while (j < this._children.Count)
					{
						Clock clock2 = this._children[j];
						if (clock2.CanSlip)
						{
							Duration resolvedDuration = clock2.ResolvedDuration;
							if ((!resolvedDuration.HasTimeSpan || resolvedDuration.TimeSpan > TimeSpan.Zero) && clock2._timeline.BeginTime != null)
							{
								this._syncData = new Clock.SyncData(clock2);
								clock2._syncData = null;
								return;
							}
							break;
						}
						else
						{
							j++;
						}
					}
				}
			}
		}

		// Token: 0x17000F91 RID: 3985
		// (get) Token: 0x060048DD RID: 18653 RVA: 0x001796C4 File Offset: 0x00177CC4
		internal override Clock FirstChild
		{
			get
			{
				Clock result = null;
				List<Clock> children = this._children;
				if (children != null)
				{
					result = children[0];
				}
				return result;
			}
		}

		// Token: 0x060048DE RID: 18654 RVA: 0x001796E8 File Offset: 0x00177CE8
		internal int GetMaxDesiredFrameRate()
		{
			int num = 0;
			WeakRefEnumerator<Clock> weakRefEnumerator = new WeakRefEnumerator<Clock>(this._rootChildren);
			while (weakRefEnumerator.MoveNext())
			{
				Clock clock = weakRefEnumerator.Current;
				if (clock != null && clock.CurrentState == ClockState.Active)
				{
					int? desiredFrameRate = clock.DesiredFrameRate;
					if (desiredFrameRate != null)
					{
						num = Math.Max(num, desiredFrameRate.Value);
					}
				}
			}
			return num;
		}

		// Token: 0x060048DF RID: 18655 RVA: 0x00179744 File Offset: 0x00177D44
		internal void ComputeTreeState()
		{
			WeakRefEnumerator<Clock> weakRefEnumerator = new WeakRefEnumerator<Clock>(this._rootChildren);
			while (weakRefEnumerator.MoveNext())
			{
				Clock root = weakRefEnumerator.Current;
				PrefixSubtreeEnumerator prefixSubtreeEnumerator = new PrefixSubtreeEnumerator(root, true);
				while (prefixSubtreeEnumerator.MoveNext())
				{
					Clock clock = prefixSubtreeEnumerator.Current;
					if (base.CurrentGlobalTime >= clock.InternalNextTickNeededTime)
					{
						clock.ApplyDesiredFrameRateToGlobalTime();
						clock.ComputeLocalState();
						clock.ClipNextTickByParent();
						clock.NeedsPostfixTraversal = (clock is ClockGroup || clock.IsRoot);
					}
					else
					{
						prefixSubtreeEnumerator.SkipSubtree();
					}
				}
			}
			this.ComputeTreeStateRoot();
		}

		// Token: 0x060048E0 RID: 18656 RVA: 0x001797F0 File Offset: 0x00177DF0
		internal void ComputeTreeStateRoot()
		{
			TimeSpan? internalNextTickNeededTime = base.InternalNextTickNeededTime;
			base.InternalNextTickNeededTime = null;
			WeakRefEnumerator<Clock> weakRefEnumerator = new WeakRefEnumerator<Clock>(this._rootChildren);
			while (weakRefEnumerator.MoveNext())
			{
				Clock clock = weakRefEnumerator.Current;
				if (clock.NeedsPostfixTraversal)
				{
					if (clock is ClockGroup)
					{
						((ClockGroup)clock).ComputeTreeStatePostfix();
					}
					clock.ApplyDesiredFrameRateToNextTick();
					clock.NeedsPostfixTraversal = false;
				}
				if (base.InternalNextTickNeededTime == null || (weakRefEnumerator.Current.InternalNextTickNeededTime != null && weakRefEnumerator.Current.InternalNextTickNeededTime < base.InternalNextTickNeededTime))
				{
					base.InternalNextTickNeededTime = weakRefEnumerator.Current.InternalNextTickNeededTime;
				}
			}
			if (base.InternalNextTickNeededTime != null && (internalNextTickNeededTime == null || internalNextTickNeededTime > base.InternalNextTickNeededTime))
			{
				this._timeManager.NotifyNewEarliestFutureActivity();
			}
		}

		// Token: 0x060048E1 RID: 18657 RVA: 0x00179930 File Offset: 0x00177F30
		private void ComputeTreeStatePostfix()
		{
			if (this._children != null)
			{
				for (int i = 0; i < this._children.Count; i++)
				{
					if (this._children[i].NeedsPostfixTraversal)
					{
						(this._children[i] as ClockGroup).ComputeTreeStatePostfix();
					}
				}
				this.ClipNextTickByChildren();
			}
		}

		// Token: 0x060048E2 RID: 18658 RVA: 0x0017998C File Offset: 0x00177F8C
		private void ClipNextTickByChildren()
		{
			for (int i = 0; i < this._children.Count; i++)
			{
				if (base.InternalNextTickNeededTime == null || (this._children[i].InternalNextTickNeededTime != null && this._children[i].InternalNextTickNeededTime < base.InternalNextTickNeededTime))
				{
					base.InternalNextTickNeededTime = this._children[i].InternalNextTickNeededTime;
				}
			}
		}

		// Token: 0x17000F92 RID: 3986
		// (get) Token: 0x060048E3 RID: 18659 RVA: 0x00179A3C File Offset: 0x0017803C
		internal override Duration CurrentDuration
		{
			get
			{
				Duration duration = this._timeline.Duration;
				if (duration != Duration.Automatic)
				{
					return duration;
				}
				Duration duration2 = TimeSpan.Zero;
				if (this._children != null)
				{
					bool flag = false;
					bool flag2 = this._syncData != null && this._syncData.IsInSyncPeriod && !this._syncData.SyncClockHasReachedEffectiveDuration;
					for (int i = 0; i < this._children.Count; i++)
					{
						Duration duration3 = this._children[i].EndOfActivePeriod;
						if (duration3 == Duration.Forever)
						{
							return Duration.Forever;
						}
						if (duration3 == Duration.Automatic)
						{
							flag = true;
						}
						else
						{
							if (flag2 && this._syncData.SyncClock == this)
							{
								duration3 += TimeSpan.FromMilliseconds(50.0);
								flag2 = false;
							}
							if (duration3 > duration2)
							{
								duration2 = duration3;
							}
						}
					}
					if (flag)
					{
						return Duration.Automatic;
					}
				}
				return duration2;
			}
		}

		// Token: 0x060048E4 RID: 18660 RVA: 0x00179B40 File Offset: 0x00178140
		internal void MakeRoot(TimeManager timeManager)
		{
			base.IsTimeManager = true;
			this._rootChildren = new List<WeakReference>();
			this._timeManager = timeManager;
			this._depth = 0;
			base.InternalCurrentIteration = new int?(1);
			base.InternalCurrentProgress = new double?(0.0);
			base.InternalCurrentGlobalSpeed = new double?((double)1);
			base.InternalCurrentClockState = ClockState.Active;
		}

		// Token: 0x060048E5 RID: 18661 RVA: 0x00179BA4 File Offset: 0x001781A4
		internal override void ResetNodesWithSlip()
		{
			if (this._children != null)
			{
				for (int i = 0; i < this._children.Count; i++)
				{
					Clock clock = this._children[i];
					if (clock._syncData != null)
					{
						clock._beginTime = clock._timeline.BeginTime;
						clock._syncData.IsInSyncPeriod = false;
						clock._syncData.UpdateClockBeginTime();
					}
				}
			}
			base.ResetNodesWithSlip();
		}

		// Token: 0x060048E6 RID: 18662 RVA: 0x00179C14 File Offset: 0x00178214
		internal void RootActivate()
		{
			TimeIntervalCollection internalCurrentIntervals = TimeIntervalCollection.CreatePoint(this._timeManager.InternalCurrentGlobalTime);
			internalCurrentIntervals.AddNullPoint();
			this._timeManager.InternalCurrentIntervals = internalCurrentIntervals;
			this.ComputeTreeState();
		}

		// Token: 0x060048E7 RID: 18663 RVA: 0x00179C4C File Offset: 0x0017824C
		internal void RootCleanChildren()
		{
			WeakRefEnumerator<Clock> weakRefEnumerator = new WeakRefEnumerator<Clock>(this._rootChildren);
			while (weakRefEnumerator.MoveNext())
			{
			}
		}

		// Token: 0x17000F93 RID: 3987
		// (get) Token: 0x060048E8 RID: 18664 RVA: 0x00179C6F File Offset: 0x0017826F
		internal bool RootHasChildren
		{
			get
			{
				return this._rootChildren.Count > 0;
			}
		}

		// Token: 0x060048E9 RID: 18665 RVA: 0x00179C80 File Offset: 0x00178280
		internal void RootDisable()
		{
			WeakRefEnumerator<Clock> weakRefEnumerator = new WeakRefEnumerator<Clock>(this._rootChildren);
			while (weakRefEnumerator.MoveNext())
			{
				Clock root = weakRefEnumerator.Current;
				PrefixSubtreeEnumerator prefixSubtreeEnumerator = new PrefixSubtreeEnumerator(root, true);
				while (prefixSubtreeEnumerator.MoveNext())
				{
					if (prefixSubtreeEnumerator.Current.InternalCurrentClockState != ClockState.Stopped)
					{
						prefixSubtreeEnumerator.Current.ResetCachedStateToStopped();
						prefixSubtreeEnumerator.Current.RaiseCurrentStateInvalidated();
						prefixSubtreeEnumerator.Current.RaiseCurrentTimeInvalidated();
						prefixSubtreeEnumerator.Current.RaiseCurrentGlobalSpeedInvalidated();
					}
					else
					{
						prefixSubtreeEnumerator.SkipSubtree();
					}
				}
			}
		}

		// Token: 0x060048EA RID: 18666 RVA: 0x00179D08 File Offset: 0x00178308
		internal override void UpdateDescendantsWithUnresolvedDuration()
		{
			if (!base.HasDescendantsWithUnresolvedDuration || !base.HasResolvedDuration)
			{
				return;
			}
			if (this._children != null)
			{
				for (int i = 0; i < this._children.Count; i++)
				{
					this._children[i].UpdateDescendantsWithUnresolvedDuration();
					if (this._children[i].HasDescendantsWithUnresolvedDuration)
					{
						return;
					}
				}
			}
			base.HasDescendantsWithUnresolvedDuration = false;
		}

		// Token: 0x060048EB RID: 18667 RVA: 0x00179D70 File Offset: 0x00178370
		internal override void ClearCurrentIntervalsToNull()
		{
			this._currentIntervals.Clear();
			this._currentIntervals.AddNullPoint();
		}

		// Token: 0x060048EC RID: 18668 RVA: 0x00179D88 File Offset: 0x00178388
		internal override void AddNullPointToCurrentIntervals()
		{
			this._currentIntervals.AddNullPoint();
		}

		// Token: 0x060048ED RID: 18669 RVA: 0x00179D98 File Offset: 0x00178398
		internal override void ComputeCurrentIntervals(TimeIntervalCollection parentIntervalCollection, TimeSpan beginTime, TimeSpan? endTime, Duration fillDuration, Duration period, double appliedSpeedRatio, double accelRatio, double decelRatio, bool isAutoReversed)
		{
			this._currentIntervals.Clear();
			parentIntervalCollection.ProjectOntoPeriodicFunction(ref this._currentIntervals, beginTime, endTime, fillDuration, period, appliedSpeedRatio, accelRatio, decelRatio, isAutoReversed);
		}

		// Token: 0x060048EE RID: 18670 RVA: 0x00179DCC File Offset: 0x001783CC
		internal override void ComputeCurrentFillInterval(TimeIntervalCollection parentIntervalCollection, TimeSpan beginTime, TimeSpan endTime, Duration period, double appliedSpeedRatio, double accelRatio, double decelRatio, bool isAutoReversed)
		{
			this._currentIntervals.Clear();
			parentIntervalCollection.ProjectPostFillZone(ref this._currentIntervals, beginTime, endTime, period, appliedSpeedRatio, accelRatio, decelRatio, isAutoReversed);
		}

		// Token: 0x17000F94 RID: 3988
		// (get) Token: 0x060048EF RID: 18671 RVA: 0x00179DFD File Offset: 0x001783FD
		internal TimeIntervalCollection CurrentIntervals
		{
			get
			{
				return this._currentIntervals;
			}
		}

		// Token: 0x04002D75 RID: 11637
		private List<Clock> _children;

		// Token: 0x04002D76 RID: 11638
		private List<WeakReference> _rootChildren;

		// Token: 0x04002D77 RID: 11639
		private TimeIntervalCollection _currentIntervals;
	}
}
