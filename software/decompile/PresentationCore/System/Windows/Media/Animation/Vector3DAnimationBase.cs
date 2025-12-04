using System;
using System.Windows.Media.Media3D;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200084A RID: 2122
	public abstract class Vector3DAnimationBase : AnimationTimeline
	{
		// Token: 0x06005372 RID: 21362 RVA: 0x0019894E File Offset: 0x00196F4E
		public new Vector3DAnimationBase Clone()
		{
			return (Vector3DAnimationBase)base.Clone();
		}

		// Token: 0x06005373 RID: 21363 RVA: 0x0019895B File Offset: 0x00196F5B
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
			return this.GetCurrentValue((Vector3D)defaultOriginValue, (Vector3D)defaultDestinationValue, animationClock);
		}

		// Token: 0x1700118D RID: 4493
		// (get) Token: 0x06005374 RID: 21364 RVA: 0x00198991 File Offset: 0x00196F91
		public sealed override Type TargetPropertyType
		{
			get
			{
				base.ReadPreamble();
				return typeof(Vector3D);
			}
		}

		// Token: 0x06005375 RID: 21365 RVA: 0x001989A3 File Offset: 0x00196FA3
		public Vector3D GetCurrentValue(Vector3D defaultOriginValue, Vector3D defaultDestinationValue, AnimationClock animationClock)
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

		// Token: 0x06005376 RID: 21366
		protected abstract Vector3D GetCurrentValueCore(Vector3D defaultOriginValue, Vector3D defaultDestinationValue, AnimationClock animationClock);
	}
}
