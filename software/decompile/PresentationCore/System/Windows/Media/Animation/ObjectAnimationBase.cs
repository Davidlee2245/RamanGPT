using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200080C RID: 2060
	public abstract class ObjectAnimationBase : AnimationTimeline
	{
		// Token: 0x06004FDC RID: 20444 RVA: 0x0018CC22 File Offset: 0x0018B222
		public new ObjectAnimationBase Clone()
		{
			return (ObjectAnimationBase)base.Clone();
		}

		// Token: 0x06004FDD RID: 20445 RVA: 0x0018CC2F File Offset: 0x0018B22F
		public sealed override object GetCurrentValue(object defaultOriginValue, object defaultDestinationValue, AnimationClock animationClock)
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

		// Token: 0x170010DA RID: 4314
		// (get) Token: 0x06004FDE RID: 20446 RVA: 0x0018CC59 File Offset: 0x0018B259
		public sealed override Type TargetPropertyType
		{
			get
			{
				base.ReadPreamble();
				return typeof(object);
			}
		}

		// Token: 0x06004FDF RID: 20447
		protected abstract object GetCurrentValueCore(object defaultOriginValue, object defaultDestinationValue, AnimationClock animationClock);
	}
}
