using System;
using System.Windows.Media.Media3D;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000788 RID: 1928
	public abstract class QuaternionAnimationBase : AnimationTimeline
	{
		// Token: 0x06004A35 RID: 18997 RVA: 0x0017DDC0 File Offset: 0x0017C3C0
		public new QuaternionAnimationBase Clone()
		{
			return (QuaternionAnimationBase)base.Clone();
		}

		// Token: 0x06004A36 RID: 18998 RVA: 0x0017DDCD File Offset: 0x0017C3CD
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
			return this.GetCurrentValue((Quaternion)defaultOriginValue, (Quaternion)defaultDestinationValue, animationClock);
		}

		// Token: 0x17000FD8 RID: 4056
		// (get) Token: 0x06004A37 RID: 18999 RVA: 0x0017DE03 File Offset: 0x0017C403
		public sealed override Type TargetPropertyType
		{
			get
			{
				base.ReadPreamble();
				return typeof(Quaternion);
			}
		}

		// Token: 0x06004A38 RID: 19000 RVA: 0x0017DE15 File Offset: 0x0017C415
		public Quaternion GetCurrentValue(Quaternion defaultOriginValue, Quaternion defaultDestinationValue, AnimationClock animationClock)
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

		// Token: 0x06004A39 RID: 19001
		protected abstract Quaternion GetCurrentValueCore(Quaternion defaultOriginValue, Quaternion defaultDestinationValue, AnimationClock animationClock);
	}
}
