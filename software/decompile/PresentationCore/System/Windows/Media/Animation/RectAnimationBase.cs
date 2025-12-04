using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000820 RID: 2080
	public abstract class RectAnimationBase : AnimationTimeline
	{
		// Token: 0x0600512B RID: 20779 RVA: 0x00191856 File Offset: 0x0018FE56
		public new RectAnimationBase Clone()
		{
			return (RectAnimationBase)base.Clone();
		}

		// Token: 0x0600512C RID: 20780 RVA: 0x00191863 File Offset: 0x0018FE63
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
			return this.GetCurrentValue((Rect)defaultOriginValue, (Rect)defaultDestinationValue, animationClock);
		}

		// Token: 0x17001120 RID: 4384
		// (get) Token: 0x0600512D RID: 20781 RVA: 0x00191899 File Offset: 0x0018FE99
		public sealed override Type TargetPropertyType
		{
			get
			{
				base.ReadPreamble();
				return typeof(Rect);
			}
		}

		// Token: 0x0600512E RID: 20782 RVA: 0x001918AB File Offset: 0x0018FEAB
		public Rect GetCurrentValue(Rect defaultOriginValue, Rect defaultDestinationValue, AnimationClock animationClock)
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

		// Token: 0x0600512F RID: 20783
		protected abstract Rect GetCurrentValueCore(Rect defaultOriginValue, Rect defaultDestinationValue, AnimationClock animationClock);
	}
}
