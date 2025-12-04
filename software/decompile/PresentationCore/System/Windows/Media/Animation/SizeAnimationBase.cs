using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000830 RID: 2096
	public abstract class SizeAnimationBase : AnimationTimeline
	{
		// Token: 0x06005245 RID: 21061 RVA: 0x001955FE File Offset: 0x00193BFE
		public new SizeAnimationBase Clone()
		{
			return (SizeAnimationBase)base.Clone();
		}

		// Token: 0x06005246 RID: 21062 RVA: 0x0019560B File Offset: 0x00193C0B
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
			return this.GetCurrentValue((Size)defaultOriginValue, (Size)defaultDestinationValue, animationClock);
		}

		// Token: 0x1700115C RID: 4444
		// (get) Token: 0x06005247 RID: 21063 RVA: 0x00195641 File Offset: 0x00193C41
		public sealed override Type TargetPropertyType
		{
			get
			{
				base.ReadPreamble();
				return typeof(Size);
			}
		}

		// Token: 0x06005248 RID: 21064 RVA: 0x00195653 File Offset: 0x00193C53
		public Size GetCurrentValue(Size defaultOriginValue, Size defaultDestinationValue, AnimationClock animationClock)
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

		// Token: 0x06005249 RID: 21065
		protected abstract Size GetCurrentValueCore(Size defaultOriginValue, Size defaultDestinationValue, AnimationClock animationClock);
	}
}
