using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200076B RID: 1899
	internal struct TimeIntervalCollection
	{
		// Token: 0x060048FC RID: 18684 RVA: 0x00179FEE File Offset: 0x001785EE
		private TimeIntervalCollection(bool containsNullPoint)
		{
			this._containsNullPoint = containsNullPoint;
			this._count = 0;
			this._current = 0;
			this._invertCollection = false;
			this._nodeTime = null;
			this._nodeIsPoint = null;
			this._nodeIsInterval = null;
		}

		// Token: 0x060048FD RID: 18685 RVA: 0x0017A021 File Offset: 0x00178621
		private TimeIntervalCollection(TimeSpan point)
		{
			this = new TimeIntervalCollection(false);
			this.InitializePoint(point);
		}

		// Token: 0x060048FE RID: 18686 RVA: 0x0017A031 File Offset: 0x00178631
		private void InitializePoint(TimeSpan point)
		{
			this.EnsureAllocatedCapacity(4);
			this._nodeTime[0] = point;
			this._nodeIsPoint[0] = true;
			this._nodeIsInterval[0] = false;
			this._count = 1;
		}

		// Token: 0x060048FF RID: 18687 RVA: 0x0017A060 File Offset: 0x00178660
		private TimeIntervalCollection(TimeSpan point, bool includePoint)
		{
			this = new TimeIntervalCollection(false);
			this.InitializePoint(point);
			this._nodeIsPoint[0] = includePoint;
			this._nodeIsInterval[0] = true;
		}

		// Token: 0x06004900 RID: 18688 RVA: 0x0017A084 File Offset: 0x00178684
		private TimeIntervalCollection(TimeSpan from, bool includeFrom, TimeSpan to, bool includeTo)
		{
			this = new TimeIntervalCollection(false);
			this.EnsureAllocatedCapacity(4);
			this._nodeTime[0] = from;
			if (from == to)
			{
				if (includeFrom || includeTo)
				{
					this._nodeIsPoint[0] = true;
					this._count = 1;
					return;
				}
			}
			else
			{
				if (from < to)
				{
					this._nodeIsPoint[0] = includeFrom;
					this._nodeIsInterval[0] = true;
					this._nodeTime[1] = to;
					this._nodeIsPoint[1] = includeTo;
				}
				else
				{
					this._nodeTime[0] = to;
					this._nodeIsPoint[0] = includeTo;
					this._nodeIsInterval[0] = true;
					this._nodeTime[1] = from;
					this._nodeIsPoint[1] = includeFrom;
				}
				this._count = 2;
			}
		}

		// Token: 0x06004901 RID: 18689 RVA: 0x0017A140 File Offset: 0x00178740
		internal void Clear()
		{
			if (this._nodeTime != null && this._nodeTime.Length > 4)
			{
				this._nodeTime = null;
				this._nodeIsPoint = null;
				this._nodeIsInterval = null;
			}
			this._containsNullPoint = false;
			this._count = 0;
			this._current = 0;
			this._invertCollection = false;
		}

		// Token: 0x17000F97 RID: 3991
		// (get) Token: 0x06004902 RID: 18690 RVA: 0x0017A191 File Offset: 0x00178791
		internal bool IsSingleInterval
		{
			get
			{
				return this._count < 2 || (this._count == 2 && this._nodeIsInterval[0]);
			}
		}

		// Token: 0x17000F98 RID: 3992
		// (get) Token: 0x06004903 RID: 18691 RVA: 0x0017A1B1 File Offset: 0x001787B1
		internal TimeSpan FirstNodeTime
		{
			get
			{
				return this._nodeTime[0];
			}
		}

		// Token: 0x06004904 RID: 18692 RVA: 0x0017A1C0 File Offset: 0x001787C0
		internal TimeIntervalCollection SlipBeginningOfConnectedInterval(TimeSpan slipTime)
		{
			if (slipTime == TimeSpan.Zero)
			{
				return this;
			}
			TimeIntervalCollection empty;
			if (this._count < 2 || slipTime > this._nodeTime[1] - this._nodeTime[0])
			{
				empty = TimeIntervalCollection.Empty;
			}
			else
			{
				empty = new TimeIntervalCollection(this._nodeTime[0] + slipTime, this._nodeIsPoint[0], this._nodeTime[1], this._nodeIsPoint[1]);
			}
			if (this.ContainsNullPoint)
			{
				empty.AddNullPoint();
			}
			return empty;
		}

		// Token: 0x06004905 RID: 18693 RVA: 0x0017A25C File Offset: 0x0017885C
		internal TimeIntervalCollection SetBeginningOfConnectedInterval(TimeSpan beginTime)
		{
			if (this._count == 1)
			{
				return new TimeIntervalCollection(this._nodeTime[0], this._nodeIsPoint[0], beginTime, true);
			}
			return new TimeIntervalCollection(beginTime, false, this._nodeTime[1], this._nodeIsPoint[1]);
		}

		// Token: 0x06004906 RID: 18694 RVA: 0x0017A2A9 File Offset: 0x001788A9
		internal static TimeIntervalCollection CreatePoint(TimeSpan time)
		{
			return new TimeIntervalCollection(time);
		}

		// Token: 0x06004907 RID: 18695 RVA: 0x0017A2B1 File Offset: 0x001788B1
		internal static TimeIntervalCollection CreateClosedOpenInterval(TimeSpan from, TimeSpan to)
		{
			return new TimeIntervalCollection(from, true, to, false);
		}

		// Token: 0x06004908 RID: 18696 RVA: 0x0017A2BC File Offset: 0x001788BC
		internal static TimeIntervalCollection CreateOpenClosedInterval(TimeSpan from, TimeSpan to)
		{
			return new TimeIntervalCollection(from, false, to, true);
		}

		// Token: 0x06004909 RID: 18697 RVA: 0x0017A2C7 File Offset: 0x001788C7
		internal static TimeIntervalCollection CreateInfiniteClosedInterval(TimeSpan from)
		{
			return new TimeIntervalCollection(from, true);
		}

		// Token: 0x17000F99 RID: 3993
		// (get) Token: 0x0600490A RID: 18698 RVA: 0x0017A2D0 File Offset: 0x001788D0
		internal static TimeIntervalCollection Empty
		{
			get
			{
				return default(TimeIntervalCollection);
			}
		}

		// Token: 0x0600490B RID: 18699 RVA: 0x0017A2E6 File Offset: 0x001788E6
		internal static TimeIntervalCollection CreateNullPoint()
		{
			return new TimeIntervalCollection(true);
		}

		// Token: 0x0600490C RID: 18700 RVA: 0x0017A2EE File Offset: 0x001788EE
		internal void AddNullPoint()
		{
			this._containsNullPoint = true;
		}

		// Token: 0x0600490D RID: 18701 RVA: 0x0017A2F8 File Offset: 0x001788F8
		internal bool Contains(TimeSpan time)
		{
			int num = this.Locate(time);
			if (num < 0)
			{
				return false;
			}
			if (this._nodeTime[num] == time)
			{
				return this._nodeIsPoint[num];
			}
			return this._nodeIsInterval[num];
		}

		// Token: 0x0600490E RID: 18702 RVA: 0x0017A338 File Offset: 0x00178938
		internal bool Intersects(TimeSpan from, TimeSpan to)
		{
			if (from == to)
			{
				return false;
			}
			if (from > to)
			{
				TimeSpan timeSpan = from;
				from = to;
				to = timeSpan;
			}
			int num = this.Locate(from);
			int num2 = this.Locate(to);
			if (num == num2)
			{
				return num2 >= 0 && this._nodeIsInterval[num2];
			}
			return num + 1 != num2 || to > this._nodeTime[num2] || (num >= 0 && this._nodeIsInterval[num]);
		}

		// Token: 0x0600490F RID: 18703 RVA: 0x0017A3AE File Offset: 0x001789AE
		internal bool Intersects(TimeIntervalCollection other)
		{
			return (this.ContainsNullPoint && other.ContainsNullPoint) || (!this.IsEmptyOfRealPoints && !other.IsEmptyOfRealPoints && this.IntersectsHelper(other));
		}

		// Token: 0x06004910 RID: 18704 RVA: 0x0017A3E0 File Offset: 0x001789E0
		private bool IntersectsHelper(TimeIntervalCollection other)
		{
			TimeIntervalCollection.IntersectsHelperPrepareIndexers(ref this, ref other);
			bool result = false;
			while (!(this.CurrentNodeTime < other.CurrentNodeTime) || !TimeIntervalCollection.IntersectsHelperUnequalCase(ref this, ref other, ref result))
			{
				if (this.CurrentNodeTime > other.CurrentNodeTime && TimeIntervalCollection.IntersectsHelperUnequalCase(ref other, ref this, ref result))
				{
					return result;
				}
				while (this.CurrentNodeTime == other.CurrentNodeTime)
				{
					if (TimeIntervalCollection.IntersectsHelperEqualCase(ref this, ref other, ref result))
					{
						return result;
					}
				}
			}
			return result;
		}

		// Token: 0x06004911 RID: 18705 RVA: 0x0017A460 File Offset: 0x00178A60
		private static void IntersectsHelperPrepareIndexers(ref TimeIntervalCollection tic1, ref TimeIntervalCollection tic2)
		{
			tic1.MoveFirst();
			tic2.MoveFirst();
			if (tic1.CurrentNodeTime < tic2.CurrentNodeTime)
			{
				while (!tic1.CurrentIsAtLastNode)
				{
					if (!(tic1.NextNodeTime <= tic2.CurrentNodeTime))
					{
						return;
					}
					tic1.MoveNext();
				}
			}
			else if (tic2.CurrentNodeTime < tic1.CurrentNodeTime)
			{
				while (!tic2.CurrentIsAtLastNode && tic2.NextNodeTime <= tic1.CurrentNodeTime)
				{
					tic2.MoveNext();
				}
			}
		}

		// Token: 0x06004912 RID: 18706 RVA: 0x0017A4E8 File Offset: 0x00178AE8
		private static bool IntersectsHelperUnequalCase(ref TimeIntervalCollection tic1, ref TimeIntervalCollection tic2, ref bool intersectionFound)
		{
			if (tic1.CurrentNodeIsInterval)
			{
				intersectionFound = true;
				return true;
			}
			if (tic1.CurrentIsAtLastNode)
			{
				intersectionFound = false;
				return true;
			}
			while (!tic2.CurrentIsAtLastNode && tic2.NextNodeTime <= tic1.NextNodeTime)
			{
				tic2.MoveNext();
			}
			tic1.MoveNext();
			return false;
		}

		// Token: 0x06004913 RID: 18707 RVA: 0x0017A538 File Offset: 0x00178B38
		private static bool IntersectsHelperEqualCase(ref TimeIntervalCollection tic1, ref TimeIntervalCollection tic2, ref bool intersectionFound)
		{
			if ((tic1.CurrentNodeIsPoint && tic2.CurrentNodeIsPoint) || (tic1.CurrentNodeIsInterval && tic2.CurrentNodeIsInterval))
			{
				intersectionFound = true;
				return true;
			}
			if (!tic1.CurrentIsAtLastNode && (tic2.CurrentIsAtLastNode || tic1.NextNodeTime < tic2.NextNodeTime))
			{
				tic1.MoveNext();
			}
			else if (!tic2.CurrentIsAtLastNode && (tic1.CurrentIsAtLastNode || tic2.NextNodeTime < tic1.NextNodeTime))
			{
				tic2.MoveNext();
			}
			else
			{
				if (tic1.CurrentIsAtLastNode || tic2.CurrentIsAtLastNode)
				{
					intersectionFound = false;
					return true;
				}
				tic1.MoveNext();
				tic2.MoveNext();
			}
			return false;
		}

		// Token: 0x06004914 RID: 18708 RVA: 0x0017A5E4 File Offset: 0x00178BE4
		internal bool IntersectsInverseOf(TimeIntervalCollection other)
		{
			if (this.ContainsNullPoint && !other.ContainsNullPoint)
			{
				return true;
			}
			if (this.IsEmptyOfRealPoints)
			{
				return false;
			}
			if (other.IsEmptyOfRealPoints || this._nodeTime[0] < other._nodeTime[0])
			{
				return true;
			}
			other.SetInvertedMode(true);
			bool result = this.IntersectsHelper(other);
			other.SetInvertedMode(false);
			return result;
		}

		// Token: 0x06004915 RID: 18709 RVA: 0x0017A650 File Offset: 0x00178C50
		internal bool IntersectsPeriodicCollection(TimeSpan beginTime, Duration period, double appliedSpeedRatio, double accelRatio, double decelRatio, bool isAutoReversed)
		{
			if (this.IsEmptyOfRealPoints || period == TimeSpan.Zero || (accelRatio == 0.0 && decelRatio == 0.0 && !isAutoReversed) || !period.HasTimeSpan || appliedSpeedRatio > (double)period.TimeSpan.Ticks)
			{
				return false;
			}
			this.MoveFirst();
			long ticks = beginTime.Ticks;
			long num = (long)((double)period.TimeSpan.Ticks / appliedSpeedRatio);
			if (num < 0L)
			{
				num = 4611686018427387903L;
			}
			long num2 = 2L * num;
			long num3 = (long)(accelRatio * (double)num);
			long num4 = (long)((1.0 - decelRatio) * (double)num);
			while (this._current < this._count)
			{
				bool flag = false;
				long num5;
				if (isAutoReversed)
				{
					num5 = (this.CurrentNodeTime.Ticks - ticks) % num2;
					if (num5 >= num)
					{
						num5 = num2 - num5;
						flag = true;
					}
				}
				else
				{
					num5 = (this.CurrentNodeTime.Ticks - ticks) % num;
				}
				if ((0L < num5 && num5 < num3) || num4 < num5)
				{
					return true;
				}
				if ((num5 == 0L || num5 == num4) && this.CurrentNodeIsPoint)
				{
					return true;
				}
				if (this.CurrentNodeIsInterval)
				{
					if ((num5 == 0L && num3 > 0L) || (num5 == num4 && num4 < num))
					{
						return true;
					}
					long num6;
					if (flag)
					{
						num6 = num5 - num3;
					}
					else
					{
						num6 = num4 - num5;
					}
					if (this.CurrentIsAtLastNode || this.NextNodeTime.Ticks - this.CurrentNodeTime.Ticks >= num6)
					{
						return true;
					}
				}
				this.MoveNext();
			}
			return false;
		}

		// Token: 0x06004916 RID: 18710 RVA: 0x0017A7E8 File Offset: 0x00178DE8
		internal bool IntersectsMultiplePeriods(TimeSpan beginTime, Duration period, double appliedSpeedRatio)
		{
			if (this._count < 2 || period == TimeSpan.Zero || !period.HasTimeSpan || appliedSpeedRatio > (double)period.TimeSpan.Ticks)
			{
				return false;
			}
			long num = (long)((double)period.TimeSpan.Ticks / appliedSpeedRatio);
			if (num <= 0L)
			{
				return false;
			}
			long num2 = (this.FirstNodeTime - beginTime).Ticks / num;
			long num3 = (this._nodeTime[this._count - 1] - beginTime).Ticks / num;
			return num2 != num3;
		}

		// Token: 0x06004917 RID: 18711 RVA: 0x0017A88C File Offset: 0x00178E8C
		internal void ProjectPostFillZone(ref TimeIntervalCollection projection, TimeSpan beginTime, TimeSpan endTime, Duration period, double appliedSpeedRatio, double accelRatio, double decelRatio, bool isAutoReversed)
		{
			long num;
			if (beginTime == endTime)
			{
				num = 0L;
			}
			else
			{
				num = (long)(appliedSpeedRatio * (double)(endTime - beginTime).Ticks);
				if (period.HasTimeSpan)
				{
					long ticks = period.TimeSpan.Ticks;
					if (isAutoReversed)
					{
						long num2 = ticks << 1;
						num %= num2;
						if (num > ticks)
						{
							num = num2 - num;
						}
					}
					else
					{
						num %= ticks;
						if (num == 0L)
						{
							num = ticks;
						}
					}
					if (accelRatio + decelRatio > 0.0)
					{
						double num3 = (double)ticks;
						double num4 = 1.0 / num3;
						double num5 = 1.0 / (2.0 - accelRatio - decelRatio);
						long num6 = (long)(num3 * accelRatio);
						long num7 = ticks - (long)(num3 * decelRatio);
						if (num < num6)
						{
							double num8 = (double)num;
							num = (long)(num5 * num4 * num8 * num8 / accelRatio);
						}
						else if (num <= num7)
						{
							double num8 = (double)num;
							num = (long)(num5 * (2.0 * num8 - accelRatio));
						}
						else
						{
							double num8 = (double)(ticks - num);
							num = ticks - (long)(num5 * num4 * num8 * num8 / decelRatio);
						}
					}
				}
			}
			projection.InitializePoint(TimeSpan.FromTicks(num));
		}

		// Token: 0x06004918 RID: 18712 RVA: 0x0017A9AC File Offset: 0x00178FAC
		internal void ProjectOntoPeriodicFunction(ref TimeIntervalCollection projection, TimeSpan beginTime, TimeSpan? endTime, Duration fillDuration, Duration period, double appliedSpeedRatio, double accelRatio, double decelRatio, bool isAutoReversed)
		{
			bool containsNullPoint = this._containsNullPoint || this._nodeTime[0] < beginTime || (endTime != null && fillDuration.HasTimeSpan && (this._nodeTime[this._count - 1] > endTime.Value + fillDuration.TimeSpan || (this._nodeTime[this._count - 1] == endTime.Value + fillDuration.TimeSpan && this._nodeIsPoint[this._count - 1] && (endTime > beginTime || fillDuration.TimeSpan > TimeSpan.Zero))));
			if (endTime != null && beginTime == endTime)
			{
				projection.InitializePoint(TimeSpan.Zero);
			}
			else
			{
				bool flag = !fillDuration.HasTimeSpan || fillDuration.TimeSpan > TimeSpan.Zero;
				if (period.HasTimeSpan)
				{
					TimeIntervalCollection timeIntervalCollection = default(TimeIntervalCollection);
					this.ProjectionNormalize(ref timeIntervalCollection, beginTime, endTime, flag, appliedSpeedRatio);
					long ticks = period.TimeSpan.Ticks;
					TimeSpan? activeDuration;
					bool includeMaxPoint;
					if (endTime != null)
					{
						activeDuration = new TimeSpan?(endTime.Value - beginTime);
						includeMaxPoint = (flag && activeDuration.Value.Ticks % ticks == 0L);
					}
					else
					{
						activeDuration = null;
						includeMaxPoint = false;
					}
					projection.EnsureAllocatedCapacity(4);
					timeIntervalCollection.ProjectionFold(ref projection, activeDuration, ticks, isAutoReversed, includeMaxPoint);
					if (accelRatio + decelRatio > 0.0)
					{
						projection.ProjectionWarp(ticks, accelRatio, decelRatio);
					}
				}
				else
				{
					this.ProjectionNormalize(ref projection, beginTime, endTime, flag, appliedSpeedRatio);
				}
			}
			projection._containsNullPoint = containsNullPoint;
		}

		// Token: 0x06004919 RID: 18713 RVA: 0x0017ABB8 File Offset: 0x001791B8
		private void ProjectionNormalize(ref TimeIntervalCollection projection, TimeSpan beginTime, TimeSpan? endTime, bool includeFillPeriod, double speedRatio)
		{
			projection.EnsureAllocatedCapacity(this._nodeTime.Length);
			this.MoveFirst();
			projection.MoveFirst();
			while (!this.CurrentIsAtLastNode && this.NextNodeTime <= beginTime)
			{
				this.MoveNext();
			}
			if (this.CurrentNodeTime < beginTime)
			{
				if (this.CurrentNodeIsInterval)
				{
					projection._count++;
					projection.CurrentNodeTime = TimeSpan.Zero;
					projection.CurrentNodeIsPoint = true;
					projection.CurrentNodeIsInterval = true;
					projection.MoveNext();
				}
				this.MoveNext();
			}
			while (this._current < this._count && (endTime == null || this.CurrentNodeTime < endTime))
			{
				double num = (double)(this.CurrentNodeTime - beginTime).Ticks;
				projection._count++;
				projection.CurrentNodeTime = TimeSpan.FromTicks((long)(speedRatio * num));
				projection.CurrentNodeIsPoint = this.CurrentNodeIsPoint;
				projection.CurrentNodeIsInterval = this.CurrentNodeIsInterval;
				projection.MoveNext();
				this.MoveNext();
			}
			if (this._current < this._count && (this._nodeIsInterval[this._current - 1] || (this.CurrentNodeTime == endTime.Value && this.CurrentNodeIsPoint && includeFillPeriod)))
			{
				double num2 = (double)(endTime.Value - beginTime).Ticks;
				projection._count++;
				projection.CurrentNodeTime = TimeSpan.FromTicks((long)(speedRatio * num2));
				projection.CurrentNodeIsPoint = (includeFillPeriod && (this.CurrentNodeTime > endTime.Value || this.CurrentNodeIsPoint));
				projection.CurrentNodeIsInterval = false;
			}
		}

		// Token: 0x0600491A RID: 18714 RVA: 0x0017AD84 File Offset: 0x00179384
		private void ProjectionFold(ref TimeIntervalCollection projection, TimeSpan? activeDuration, long periodInTicks, bool isAutoReversed, bool includeMaxPoint)
		{
			this.MoveFirst();
			bool flag = false;
			do
			{
				if (this.CurrentNodeIsInterval)
				{
					flag = this.ProjectionFoldInterval(ref projection, activeDuration, periodInTicks, isAutoReversed, includeMaxPoint);
					this._current += (this.NextNodeIsInterval ? 1 : 2);
				}
				else
				{
					this.ProjectionFoldPoint(ref projection, activeDuration, periodInTicks, isAutoReversed, includeMaxPoint);
					this._current++;
				}
			}
			while (!flag && this._current < this._count);
		}

		// Token: 0x0600491B RID: 18715 RVA: 0x0017ADF8 File Offset: 0x001793F8
		private void ProjectionFoldPoint(ref TimeIntervalCollection projection, TimeSpan? activeDuration, long periodInTicks, bool isAutoReversed, bool includeMaxPoint)
		{
			long num2;
			if (isAutoReversed)
			{
				long num = periodInTicks << 1;
				num2 = this.CurrentNodeTime.Ticks % num;
				if (num2 > periodInTicks)
				{
					num2 = num - num2;
				}
			}
			else if (includeMaxPoint && activeDuration != null && this.CurrentNodeTime == activeDuration)
			{
				num2 = periodInTicks;
			}
			else
			{
				num2 = this.CurrentNodeTime.Ticks % periodInTicks;
			}
			projection.MergePoint(TimeSpan.FromTicks(num2));
		}

		// Token: 0x0600491C RID: 18716 RVA: 0x0017AE7C File Offset: 0x0017947C
		private bool ProjectionFoldInterval(ref TimeIntervalCollection projection, TimeSpan? activeDuration, long periodInTicks, bool isAutoReversed, bool includeMaxPoint)
		{
			long ticks = (this.NextNodeTime - this.CurrentNodeTime).Ticks;
			if (isAutoReversed)
			{
				long num = periodInTicks << 1;
				long num2 = this.CurrentNodeTime.Ticks % num;
				bool flag;
				long num3;
				if (num2 < periodInTicks)
				{
					flag = false;
					num3 = periodInTicks - num2;
				}
				else
				{
					flag = true;
					num2 = num - num2;
					num3 = num2;
				}
				long num4 = ticks - num3;
				if (num4 > 0L)
				{
					bool result;
					if (num3 >= num4)
					{
						bool flag2 = this.CurrentNodeIsPoint;
						if (num3 == num4)
						{
							flag2 = (flag2 || this.NextNodeIsPoint);
						}
						if (flag)
						{
							projection.MergeInterval(TimeSpan.Zero, true, TimeSpan.FromTicks(num2), flag2);
							result = (flag2 && num2 == periodInTicks);
						}
						else
						{
							projection.MergeInterval(TimeSpan.FromTicks(num2), flag2, TimeSpan.FromTicks(periodInTicks), true);
							result = (flag2 && num2 == 0L);
						}
					}
					else if (flag)
					{
						long num5 = (num4 < periodInTicks) ? num4 : periodInTicks;
						projection.MergeInterval(TimeSpan.Zero, true, TimeSpan.FromTicks(num5), this.NextNodeIsPoint);
						result = (this.NextNodeIsPoint && num5 == periodInTicks);
					}
					else
					{
						long num6 = (num4 < periodInTicks) ? (periodInTicks - num4) : 0L;
						projection.MergeInterval(TimeSpan.FromTicks(num6), this.NextNodeIsPoint, TimeSpan.FromTicks(periodInTicks), true);
						result = (this.NextNodeIsPoint && num6 == 0L);
					}
					return result;
				}
				if (flag)
				{
					projection.MergeInterval(TimeSpan.FromTicks(num2 - ticks), this.NextNodeIsPoint, TimeSpan.FromTicks(num2), this.CurrentNodeIsPoint);
				}
				else
				{
					projection.MergeInterval(TimeSpan.FromTicks(num2), this.CurrentNodeIsPoint, TimeSpan.FromTicks(num2 + ticks), this.NextNodeIsPoint);
				}
				return false;
			}
			else
			{
				long num2 = this.CurrentNodeTime.Ticks % periodInTicks;
				long num3 = periodInTicks - num2;
				if (ticks > periodInTicks)
				{
					projection._nodeTime[0] = TimeSpan.Zero;
					projection._nodeIsPoint[0] = true;
					projection._nodeIsInterval[0] = true;
					projection._nodeTime[1] = TimeSpan.FromTicks(periodInTicks);
					projection._nodeIsPoint[1] = includeMaxPoint;
					projection._nodeIsInterval[1] = false;
					this._count = 2;
					return true;
				}
				if (ticks >= num3)
				{
					projection.MergeInterval(TimeSpan.FromTicks(num2), this.CurrentNodeIsPoint, TimeSpan.FromTicks(periodInTicks), false);
					if (ticks > num3)
					{
						projection.MergeInterval(TimeSpan.Zero, true, TimeSpan.FromTicks(ticks - num3), this.NextNodeIsPoint);
					}
					else if (this.NextNodeIsPoint)
					{
						if (includeMaxPoint && activeDuration != null && this.NextNodeTime == activeDuration)
						{
							projection.MergePoint(TimeSpan.FromTicks(periodInTicks));
						}
						else
						{
							projection.MergePoint(TimeSpan.Zero);
						}
					}
					return false;
				}
				projection.MergeInterval(TimeSpan.FromTicks(num2), this.CurrentNodeIsPoint, TimeSpan.FromTicks(num2 + ticks), this.NextNodeIsPoint);
				return false;
			}
		}

		// Token: 0x0600491D RID: 18717 RVA: 0x0017B13C File Offset: 0x0017973C
		private void MergePoint(TimeSpan point)
		{
			int num = this.Locate(point);
			if (num >= 0 && this._nodeTime[num] == point)
			{
				if (!this._nodeIsPoint[num])
				{
					if (num == 0 || !this._nodeIsInterval[num - 1] || !this._nodeIsInterval[num])
					{
						this._nodeIsPoint[num] = true;
						return;
					}
					int num2 = num;
					while (num2 + 1 < this._count)
					{
						this._nodeTime[num2] = this._nodeTime[num2 + 1];
						this._nodeIsPoint[num2] = this._nodeIsPoint[num2 + 1];
						this._nodeIsInterval[num2] = this._nodeIsInterval[num2 + 1];
						num2++;
					}
					this._count--;
					return;
				}
			}
			else if (num == -1 || !this._nodeIsInterval[num])
			{
				this.EnsureAllocatedCapacity(this._count + 1);
				for (int i = this._count - 1; i > num; i--)
				{
					this._nodeTime[i + 1] = this._nodeTime[i];
					this._nodeIsPoint[i + 1] = this._nodeIsPoint[i];
					this._nodeIsInterval[i + 1] = this._nodeIsInterval[i];
				}
				this._nodeTime[num + 1] = point;
				this._nodeIsPoint[num + 1] = true;
				this._nodeIsInterval[num + 1] = false;
				this._count++;
			}
		}

		// Token: 0x0600491E RID: 18718 RVA: 0x0017B2A4 File Offset: 0x001798A4
		private void MergeInterval(TimeSpan from, bool includeFrom, TimeSpan to, bool includeTo)
		{
			if (this.IsEmptyOfRealPoints)
			{
				this._nodeTime[0] = from;
				this._nodeIsPoint[0] = includeFrom;
				this._nodeIsInterval[0] = true;
				this._nodeTime[1] = to;
				this._nodeIsPoint[1] = includeTo;
				this._nodeIsInterval[1] = false;
				this._count = 2;
				return;
			}
			int num = this.Locate(from);
			int num2 = this.Locate(to);
			bool flag = false;
			bool flag2 = false;
			int num3 = num - num2;
			int num4 = num + 1;
			int num5 = num2;
			if (num == -1 || this._nodeTime[num] < from)
			{
				if (num == -1 || !this._nodeIsInterval[num])
				{
					flag = true;
					num3++;
				}
			}
			else if (num > 0 && this._nodeIsInterval[num - 1] && (includeFrom || this._nodeIsPoint[num]))
			{
				num3--;
				num4--;
			}
			else
			{
				this._nodeIsPoint[num] = (includeFrom || this._nodeIsPoint[num]);
			}
			if (num2 == -1 || this._nodeTime[num2] < to)
			{
				if (num2 == -1 || !this._nodeIsInterval[num2])
				{
					flag2 = true;
					num3++;
				}
			}
			else if (!this._nodeIsInterval[num2] || (!includeTo && !this._nodeIsPoint[num2]))
			{
				num3++;
				num5--;
				this._nodeIsPoint[num2] = (includeTo || this._nodeIsPoint[num2]);
			}
			if (num3 > 0)
			{
				this.EnsureAllocatedCapacity(this._count + num3);
				for (int i = this._count - 1; i > num5; i--)
				{
					this._nodeTime[i + num3] = this._nodeTime[i];
					this._nodeIsPoint[i + num3] = this._nodeIsPoint[i];
					this._nodeIsInterval[i + num3] = this._nodeIsInterval[i];
				}
			}
			else if (num3 < 0)
			{
				for (int j = num5 + 1; j < this._count; j++)
				{
					this._nodeTime[j + num3] = this._nodeTime[j];
					this._nodeIsPoint[j + num3] = this._nodeIsPoint[j];
					this._nodeIsInterval[j + num3] = this._nodeIsInterval[j];
				}
			}
			this._count += num3;
			if (flag)
			{
				this._nodeTime[num4] = from;
				this._nodeIsPoint[num4] = includeFrom;
				this._nodeIsInterval[num4] = true;
				num4++;
			}
			if (flag2)
			{
				this._nodeTime[num4] = to;
				this._nodeIsPoint[num4] = includeTo;
				this._nodeIsInterval[num4] = false;
			}
		}

		// Token: 0x0600491F RID: 18719 RVA: 0x0017B538 File Offset: 0x00179B38
		private void EnsureAllocatedCapacity(int requiredCapacity)
		{
			if (this._nodeTime == null)
			{
				this._nodeTime = new TimeSpan[requiredCapacity];
				this._nodeIsPoint = new bool[requiredCapacity];
				this._nodeIsInterval = new bool[requiredCapacity];
				return;
			}
			if (this._nodeTime.Length < requiredCapacity)
			{
				int num = this._nodeTime.Length << 1;
				TimeSpan[] array = new TimeSpan[num];
				bool[] array2 = new bool[num];
				bool[] array3 = new bool[num];
				for (int i = 0; i < this._count; i++)
				{
					array[i] = this._nodeTime[i];
					array2[i] = this._nodeIsPoint[i];
					array3[i] = this._nodeIsInterval[i];
				}
				this._nodeTime = array;
				this._nodeIsPoint = array2;
				this._nodeIsInterval = array3;
			}
		}

		// Token: 0x06004920 RID: 18720 RVA: 0x0017B5EC File Offset: 0x00179BEC
		private void ProjectionWarp(long periodInTicks, double accelRatio, double decelRatio)
		{
			double num = (double)periodInTicks;
			double num2 = 1.0 / num;
			double num3 = 1.0 / (2.0 - accelRatio - decelRatio);
			TimeSpan t = TimeSpan.FromTicks((long)(num * accelRatio));
			TimeSpan t2 = TimeSpan.FromTicks(periodInTicks - (long)(num * decelRatio));
			this.MoveFirst();
			while (this._current < this._count)
			{
				if (!(this.CurrentNodeTime < t))
				{
					break;
				}
				double num4 = (double)this._nodeTime[this._current].Ticks;
				this._nodeTime[this._current] = TimeSpan.FromTicks((long)(num3 * num2 * num4 * num4 / accelRatio));
				this.MoveNext();
			}
			while (this._current < this._count)
			{
				if (!(this.CurrentNodeTime <= t2))
				{
					break;
				}
				double num4 = (double)this._nodeTime[this._current].Ticks;
				this._nodeTime[this._current] = TimeSpan.FromTicks((long)(num3 * (2.0 * num4 - accelRatio * num)));
				this.MoveNext();
			}
			while (this._current < this._count)
			{
				double num4 = (double)(periodInTicks - this._nodeTime[this._current].Ticks);
				this._nodeTime[this._current] = TimeSpan.FromTicks(periodInTicks - (long)(num3 * num2 * num4 * num4 / decelRatio));
				this.MoveNext();
			}
		}

		// Token: 0x06004921 RID: 18721 RVA: 0x0017B758 File Offset: 0x00179D58
		private int Locate(TimeSpan time)
		{
			if (this._count == 0 || time < this._nodeTime[0])
			{
				return -1;
			}
			int num = 0;
			int num2 = this._count - 1;
			while (num + 1 < num2)
			{
				int num3 = num + num2 >> 1;
				if (time < this._nodeTime[num3])
				{
					num2 = num3;
				}
				else
				{
					num = num3;
				}
			}
			if (time < this._nodeTime[num2])
			{
				return num;
			}
			return num2;
		}

		// Token: 0x17000F9A RID: 3994
		// (get) Token: 0x06004922 RID: 18722 RVA: 0x0017B7CD File Offset: 0x00179DCD
		internal bool IsEmptyOfRealPoints
		{
			get
			{
				return this._count == 0;
			}
		}

		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x06004923 RID: 18723 RVA: 0x0017B7D8 File Offset: 0x00179DD8
		internal bool IsEmpty
		{
			get
			{
				return this._count == 0 && !this._containsNullPoint;
			}
		}

		// Token: 0x06004924 RID: 18724 RVA: 0x0017B7ED File Offset: 0x00179DED
		private void MoveFirst()
		{
			this._current = 0;
		}

		// Token: 0x06004925 RID: 18725 RVA: 0x0017B7F6 File Offset: 0x00179DF6
		private void MoveNext()
		{
			this._current++;
		}

		// Token: 0x17000F9C RID: 3996
		// (get) Token: 0x06004926 RID: 18726 RVA: 0x0017B806 File Offset: 0x00179E06
		private bool CurrentIsAtLastNode
		{
			get
			{
				return this._current + 1 == this._count;
			}
		}

		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x06004927 RID: 18727 RVA: 0x0017B818 File Offset: 0x00179E18
		// (set) Token: 0x06004928 RID: 18728 RVA: 0x0017B82B File Offset: 0x00179E2B
		private TimeSpan CurrentNodeTime
		{
			get
			{
				return this._nodeTime[this._current];
			}
			set
			{
				this._nodeTime[this._current] = value;
			}
		}

		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x06004929 RID: 18729 RVA: 0x0017B83F File Offset: 0x00179E3F
		// (set) Token: 0x0600492A RID: 18730 RVA: 0x0017B855 File Offset: 0x00179E55
		private bool CurrentNodeIsPoint
		{
			get
			{
				return this._nodeIsPoint[this._current] ^ this._invertCollection;
			}
			set
			{
				this._nodeIsPoint[this._current] = value;
			}
		}

		// Token: 0x17000F9F RID: 3999
		// (get) Token: 0x0600492B RID: 18731 RVA: 0x0017B865 File Offset: 0x00179E65
		// (set) Token: 0x0600492C RID: 18732 RVA: 0x0017B87B File Offset: 0x00179E7B
		private bool CurrentNodeIsInterval
		{
			get
			{
				return this._nodeIsInterval[this._current] ^ this._invertCollection;
			}
			set
			{
				this._nodeIsInterval[this._current] = value;
			}
		}

		// Token: 0x17000FA0 RID: 4000
		// (get) Token: 0x0600492D RID: 18733 RVA: 0x0017B88B File Offset: 0x00179E8B
		private TimeSpan NextNodeTime
		{
			get
			{
				return this._nodeTime[this._current + 1];
			}
		}

		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x0600492E RID: 18734 RVA: 0x0017B8A0 File Offset: 0x00179EA0
		private bool NextNodeIsPoint
		{
			get
			{
				return this._nodeIsPoint[this._current + 1] ^ this._invertCollection;
			}
		}

		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x0600492F RID: 18735 RVA: 0x0017B8B8 File Offset: 0x00179EB8
		private bool NextNodeIsInterval
		{
			get
			{
				return this._nodeIsInterval[this._current + 1] ^ this._invertCollection;
			}
		}

		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x06004930 RID: 18736 RVA: 0x0017B8D0 File Offset: 0x00179ED0
		internal bool ContainsNullPoint
		{
			get
			{
				return this._containsNullPoint ^ this._invertCollection;
			}
		}

		// Token: 0x06004931 RID: 18737 RVA: 0x0017B8DF File Offset: 0x00179EDF
		private void SetInvertedMode(bool mode)
		{
			this._invertCollection = mode;
		}

		// Token: 0x04002D79 RID: 11641
		private TimeSpan[] _nodeTime;

		// Token: 0x04002D7A RID: 11642
		private bool[] _nodeIsPoint;

		// Token: 0x04002D7B RID: 11643
		private bool[] _nodeIsInterval;

		// Token: 0x04002D7C RID: 11644
		private bool _containsNullPoint;

		// Token: 0x04002D7D RID: 11645
		private int _count;

		// Token: 0x04002D7E RID: 11646
		private int _current;

		// Token: 0x04002D7F RID: 11647
		private bool _invertCollection;

		// Token: 0x04002D80 RID: 11648
		private const int _minimumCapacity = 4;
	}
}
