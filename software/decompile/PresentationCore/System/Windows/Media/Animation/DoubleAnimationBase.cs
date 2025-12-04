using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000775 RID: 1909
	public abstract class DoubleAnimationBase : AnimationTimeline
	{
		// Token: 0x060049AA RID: 18858 RVA: 0x0017CB54 File Offset: 0x0017B154
		public new DoubleAnimationBase Clone()
		{
			return (DoubleAnimationBase)base.Clone();
		}

		// Token: 0x060049AB RID: 18859 RVA: 0x0017CB61 File Offset: 0x0017B161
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
			return this.GetCurrentValue((double)defaultOriginValue, (double)defaultDestinationValue, animationClock);
		}

		// Token: 0x17000FB9 RID: 4025
		// (get) Token: 0x060049AC RID: 18860 RVA: 0x0017CB97 File Offset: 0x0017B197
		public sealed override Type TargetPropertyType
		{
			get
			{
				base.ReadPreamble();
				return typeof(double);
			}
		}

		// Token: 0x060049AD RID: 18861 RVA: 0x0017CBA9 File Offset: 0x0017B1A9
		public double GetCurrentValue(double defaultOriginValue, double defaultDestinationValue, AnimationClock animationClock)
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

		// Token: 0x060049AE RID: 18862
		protected abstract double GetCurrentValueCore(double defaultOriginValue, double defaultDestinationValue, AnimationClock animationClock);
	}
}
