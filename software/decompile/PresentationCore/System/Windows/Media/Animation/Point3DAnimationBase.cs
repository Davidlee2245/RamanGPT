using System;
using System.Windows.Media.Media3D;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000811 RID: 2065
	public abstract class Point3DAnimationBase : AnimationTimeline
	{
		// Token: 0x06005035 RID: 20533 RVA: 0x0018E066 File Offset: 0x0018C666
		public new Point3DAnimationBase Clone()
		{
			return (Point3DAnimationBase)base.Clone();
		}

		// Token: 0x06005036 RID: 20534 RVA: 0x0018E073 File Offset: 0x0018C673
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
			return this.GetCurrentValue((Point3D)defaultOriginValue, (Point3D)defaultDestinationValue, animationClock);
		}

		// Token: 0x170010EC RID: 4332
		// (get) Token: 0x06005037 RID: 20535 RVA: 0x0018E0A9 File Offset: 0x0018C6A9
		public sealed override Type TargetPropertyType
		{
			get
			{
				base.ReadPreamble();
				return typeof(Point3D);
			}
		}

		// Token: 0x06005038 RID: 20536 RVA: 0x0018E0BB File Offset: 0x0018C6BB
		public Point3D GetCurrentValue(Point3D defaultOriginValue, Point3D defaultDestinationValue, AnimationClock animationClock)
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

		// Token: 0x06005039 RID: 20537
		protected abstract Point3D GetCurrentValueCore(Point3D defaultOriginValue, Point3D defaultDestinationValue, AnimationClock animationClock);
	}
}
