using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007AD RID: 1965
	public abstract class DecimalAnimationBase : AnimationTimeline
	{
		// Token: 0x06004BED RID: 19437 RVA: 0x00183676 File Offset: 0x00181C76
		public new DecimalAnimationBase Clone()
		{
			return (DecimalAnimationBase)base.Clone();
		}

		// Token: 0x06004BEE RID: 19438 RVA: 0x00183683 File Offset: 0x00181C83
		public sealed override object GetCurrentValue(object defaultOriginValue, object defaultDestinationValue, AnimationClock animationClock)
		{
			if (defaultOriginValue == null)
			{
				throw new ArgumentNullException("defaultOriginValue");
			}
			if (defaultDestinationValue == null)
			{
				throw new ArgumentNullException("defaultDestinationValue");
			}
			return this.GetCurrentValue((decimal)defaultOriginValue, (decimal)defaultDestinationValue, animationClock);
		}

		// Token: 0x17001033 RID: 4147
		// (get) Token: 0x06004BEF RID: 19439 RVA: 0x001836B9 File Offset: 0x00181CB9
		public sealed override Type TargetPropertyType
		{
			get
			{
				base.ReadPreamble();
				return typeof(decimal);
			}
		}

		// Token: 0x06004BF0 RID: 19440 RVA: 0x001836CB File Offset: 0x00181CCB
		public decimal GetCurrentValue(decimal defaultOriginValue, decimal defaultDestinationValue, AnimationClock animationClock)
		{
			base.ReadPreamble();
			if (animationClock == null)
			{
				throw new ArgumentNullException("animationClock");
			}
			if (animationClock.CurrentState == ClockState.Stopped)
			{
				return defaultDestinationValue;
			}
			return this.GetCurrentValueCore(defaultOriginValue, defaultDestinationValue, animationClock);
		}

		// Token: 0x06004BF1 RID: 19441
		protected abstract decimal GetCurrentValueCore(decimal defaultOriginValue, decimal defaultDestinationValue, AnimationClock animationClock);
	}
}
