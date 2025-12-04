using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200082B RID: 2091
	public abstract class SingleAnimationBase : AnimationTimeline
	{
		// Token: 0x060051E7 RID: 20967 RVA: 0x00194102 File Offset: 0x00192702
		public new SingleAnimationBase Clone()
		{
			return (SingleAnimationBase)base.Clone();
		}

		// Token: 0x060051E8 RID: 20968 RVA: 0x0019410F File Offset: 0x0019270F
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
			return this.GetCurrentValue((float)defaultOriginValue, (float)defaultDestinationValue, animationClock);
		}

		// Token: 0x17001148 RID: 4424
		// (get) Token: 0x060051E9 RID: 20969 RVA: 0x00194145 File Offset: 0x00192745
		public sealed override Type TargetPropertyType
		{
			get
			{
				base.ReadPreamble();
				return typeof(float);
			}
		}

		// Token: 0x060051EA RID: 20970 RVA: 0x00194157 File Offset: 0x00192757
		public float GetCurrentValue(float defaultOriginValue, float defaultDestinationValue, AnimationClock animationClock)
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

		// Token: 0x060051EB RID: 20971
		protected abstract float GetCurrentValueCore(float defaultOriginValue, float defaultDestinationValue, AnimationClock animationClock);
	}
}
