using System;
using System.Windows.Media.Media3D;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000826 RID: 2086
	public abstract class Rotation3DAnimationBase : AnimationTimeline
	{
		// Token: 0x06005189 RID: 20873 RVA: 0x00192C6B File Offset: 0x0019126B
		public new Rotation3DAnimationBase Clone()
		{
			return (Rotation3DAnimationBase)base.Clone();
		}

		// Token: 0x0600518A RID: 20874 RVA: 0x00192C78 File Offset: 0x00191278
		public sealed override object GetCurrentValue(object defaultOriginValue, object defaultDestinationValue, AnimationClock animationClock)
		{
			return this.GetCurrentValue((Rotation3D)defaultOriginValue, (Rotation3D)defaultDestinationValue, animationClock);
		}

		// Token: 0x17001134 RID: 4404
		// (get) Token: 0x0600518B RID: 20875 RVA: 0x00192C8D File Offset: 0x0019128D
		public sealed override Type TargetPropertyType
		{
			get
			{
				base.ReadPreamble();
				return typeof(Rotation3D);
			}
		}

		// Token: 0x0600518C RID: 20876 RVA: 0x00192C9F File Offset: 0x0019129F
		public Rotation3D GetCurrentValue(Rotation3D defaultOriginValue, Rotation3D defaultDestinationValue, AnimationClock animationClock)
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

		// Token: 0x0600518D RID: 20877
		protected abstract Rotation3D GetCurrentValueCore(Rotation3D defaultOriginValue, Rotation3D defaultDestinationValue, AnimationClock animationClock);
	}
}
