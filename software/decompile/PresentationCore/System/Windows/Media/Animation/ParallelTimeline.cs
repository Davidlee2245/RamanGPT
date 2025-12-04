using System;
using System.Collections.Generic;
using System.ComponentModel;
using MS.Internal;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000771 RID: 1905
	public class ParallelTimeline : TimelineGroup
	{
		// Token: 0x06004984 RID: 18820 RVA: 0x0017C588 File Offset: 0x0017AB88
		public ParallelTimeline()
		{
		}

		// Token: 0x06004985 RID: 18821 RVA: 0x0017C590 File Offset: 0x0017AB90
		public ParallelTimeline(TimeSpan? beginTime) : base(beginTime)
		{
		}

		// Token: 0x06004986 RID: 18822 RVA: 0x0017C599 File Offset: 0x0017AB99
		public ParallelTimeline(TimeSpan? beginTime, Duration duration) : base(beginTime, duration)
		{
		}

		// Token: 0x06004987 RID: 18823 RVA: 0x0017C5A3 File Offset: 0x0017ABA3
		public ParallelTimeline(TimeSpan? beginTime, Duration duration, RepeatBehavior repeatBehavior) : base(beginTime, duration, repeatBehavior)
		{
		}

		// Token: 0x06004988 RID: 18824 RVA: 0x0017C5B0 File Offset: 0x0017ABB0
		protected override Duration GetNaturalDurationCore(Clock clock)
		{
			Duration duration = TimeSpan.Zero;
			ClockGroup clockGroup = clock as ClockGroup;
			if (clockGroup != null)
			{
				List<Clock> internalChildren = clockGroup.InternalChildren;
				if (internalChildren != null)
				{
					bool flag = false;
					for (int i = 0; i < internalChildren.Count; i++)
					{
						Duration endOfActivePeriod = internalChildren[i].EndOfActivePeriod;
						if (endOfActivePeriod == Duration.Forever)
						{
							return Duration.Forever;
						}
						if (endOfActivePeriod == Duration.Automatic)
						{
							flag = true;
						}
						else if (endOfActivePeriod > duration)
						{
							duration = endOfActivePeriod;
						}
					}
					if (flag)
					{
						return Duration.Automatic;
					}
				}
			}
			return duration;
		}

		// Token: 0x06004989 RID: 18825 RVA: 0x0017C63F File Offset: 0x0017AC3F
		private static bool ValidateSlipBehavior(object value)
		{
			return TimeEnumHelper.IsValidSlipBehavior((SlipBehavior)value);
		}

		// Token: 0x17000FB2 RID: 4018
		// (get) Token: 0x0600498A RID: 18826 RVA: 0x0017C64C File Offset: 0x0017AC4C
		// (set) Token: 0x0600498B RID: 18827 RVA: 0x0017C65E File Offset: 0x0017AC5E
		[DefaultValue(SlipBehavior.Grow)]
		public SlipBehavior SlipBehavior
		{
			get
			{
				return (SlipBehavior)base.GetValue(ParallelTimeline.SlipBehaviorProperty);
			}
			set
			{
				base.SetValue(ParallelTimeline.SlipBehaviorProperty, value);
			}
		}

		// Token: 0x0600498C RID: 18828 RVA: 0x0017C671 File Offset: 0x0017AC71
		internal static void ParallelTimeline_PropertyChangedFunction(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ParallelTimeline)d).PropertyChanged(e.Property);
		}

		// Token: 0x0600498D RID: 18829 RVA: 0x0017C685 File Offset: 0x0017AC85
		public new ParallelTimeline Clone()
		{
			return (ParallelTimeline)base.Clone();
		}

		// Token: 0x0600498E RID: 18830 RVA: 0x0017C692 File Offset: 0x0017AC92
		public new ParallelTimeline CloneCurrentValue()
		{
			return (ParallelTimeline)base.CloneCurrentValue();
		}

		// Token: 0x0600498F RID: 18831 RVA: 0x0017C69F File Offset: 0x0017AC9F
		protected override Freezable CreateInstanceCore()
		{
			return new ParallelTimeline();
		}

		// Token: 0x04002D8E RID: 11662
		public static readonly DependencyProperty SlipBehaviorProperty = DependencyProperty.Register("SlipBehavior", typeof(SlipBehavior), typeof(ParallelTimeline), new PropertyMetadata(SlipBehavior.Grow, new PropertyChangedCallback(ParallelTimeline.ParallelTimeline_PropertyChangedFunction)), new ValidateValueCallback(ParallelTimeline.ValidateSlipBehavior));
	}
}
