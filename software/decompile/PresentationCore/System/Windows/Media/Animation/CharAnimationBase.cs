using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007A0 RID: 1952
	public abstract class CharAnimationBase : AnimationTimeline
	{
		// Token: 0x06004B1D RID: 19229 RVA: 0x00180ABF File Offset: 0x0017F0BF
		public new CharAnimationBase Clone()
		{
			return (CharAnimationBase)base.Clone();
		}

		// Token: 0x06004B1E RID: 19230 RVA: 0x00180ACC File Offset: 0x0017F0CC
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
			return this.GetCurrentValue((char)defaultOriginValue, (char)defaultDestinationValue, animationClock);
		}

		// Token: 0x17001007 RID: 4103
		// (get) Token: 0x06004B1F RID: 19231 RVA: 0x00180B02 File Offset: 0x0017F102
		public sealed override Type TargetPropertyType
		{
			get
			{
				base.ReadPreamble();
				return typeof(char);
			}
		}

		// Token: 0x06004B20 RID: 19232 RVA: 0x00180B14 File Offset: 0x0017F114
		public char GetCurrentValue(char defaultOriginValue, char defaultDestinationValue, AnimationClock animationClock)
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

		// Token: 0x06004B21 RID: 19233
		protected abstract char GetCurrentValueCore(char defaultOriginValue, char defaultDestinationValue, AnimationClock animationClock);
	}
}
