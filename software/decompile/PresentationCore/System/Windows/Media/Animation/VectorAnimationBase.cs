using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000850 RID: 2128
	public abstract class VectorAnimationBase : AnimationTimeline
	{
		// Token: 0x060053D0 RID: 21456 RVA: 0x00199E4A File Offset: 0x0019844A
		public new VectorAnimationBase Clone()
		{
			return (VectorAnimationBase)base.Clone();
		}

		// Token: 0x060053D1 RID: 21457 RVA: 0x00199E57 File Offset: 0x00198457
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
			return this.GetCurrentValue((Vector)defaultOriginValue, (Vector)defaultDestinationValue, animationClock);
		}

		// Token: 0x170011A1 RID: 4513
		// (get) Token: 0x060053D2 RID: 21458 RVA: 0x00199E8D File Offset: 0x0019848D
		public sealed override Type TargetPropertyType
		{
			get
			{
				base.ReadPreamble();
				return typeof(Vector);
			}
		}

		// Token: 0x060053D3 RID: 21459 RVA: 0x00199E9F File Offset: 0x0019849F
		public Vector GetCurrentValue(Vector defaultOriginValue, Vector defaultDestinationValue, AnimationClock animationClock)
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

		// Token: 0x060053D4 RID: 21460
		protected abstract Vector GetCurrentValueCore(Vector defaultOriginValue, Vector defaultDestinationValue, AnimationClock animationClock);
	}
}
