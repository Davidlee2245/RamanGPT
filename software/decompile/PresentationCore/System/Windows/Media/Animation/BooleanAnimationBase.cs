using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000795 RID: 1941
	public abstract class BooleanAnimationBase : AnimationTimeline
	{
		// Token: 0x06004A65 RID: 19045 RVA: 0x0017E544 File Offset: 0x0017CB44
		public new BooleanAnimationBase Clone()
		{
			return (BooleanAnimationBase)base.Clone();
		}

		// Token: 0x06004A66 RID: 19046 RVA: 0x0017E551 File Offset: 0x0017CB51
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
			return this.GetCurrentValue((bool)defaultOriginValue, (bool)defaultDestinationValue, animationClock);
		}

		// Token: 0x17000FE1 RID: 4065
		// (get) Token: 0x06004A67 RID: 19047 RVA: 0x0017E587 File Offset: 0x0017CB87
		public sealed override Type TargetPropertyType
		{
			get
			{
				base.ReadPreamble();
				return typeof(bool);
			}
		}

		// Token: 0x06004A68 RID: 19048 RVA: 0x0017E599 File Offset: 0x0017CB99
		public bool GetCurrentValue(bool defaultOriginValue, bool defaultDestinationValue, AnimationClock animationClock)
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

		// Token: 0x06004A69 RID: 19049
		protected abstract bool GetCurrentValueCore(bool defaultOriginValue, bool defaultDestinationValue, AnimationClock animationClock);
	}
}
