using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007A6 RID: 1958
	public abstract class ColorAnimationBase : AnimationTimeline
	{
		// Token: 0x06004B83 RID: 19331 RVA: 0x0018205A File Offset: 0x0018065A
		public new ColorAnimationBase Clone()
		{
			return (ColorAnimationBase)base.Clone();
		}

		// Token: 0x06004B84 RID: 19332 RVA: 0x00182067 File Offset: 0x00180667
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
			return this.GetCurrentValue((Color)defaultOriginValue, (Color)defaultDestinationValue, animationClock);
		}

		// Token: 0x1700101C RID: 4124
		// (get) Token: 0x06004B85 RID: 19333 RVA: 0x0018209D File Offset: 0x0018069D
		public sealed override Type TargetPropertyType
		{
			get
			{
				base.ReadPreamble();
				return typeof(Color);
			}
		}

		// Token: 0x06004B86 RID: 19334 RVA: 0x001820AF File Offset: 0x001806AF
		public Color GetCurrentValue(Color defaultOriginValue, Color defaultDestinationValue, AnimationClock animationClock)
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

		// Token: 0x06004B87 RID: 19335
		protected abstract Color GetCurrentValueCore(Color defaultOriginValue, Color defaultDestinationValue, AnimationClock animationClock);
	}
}
