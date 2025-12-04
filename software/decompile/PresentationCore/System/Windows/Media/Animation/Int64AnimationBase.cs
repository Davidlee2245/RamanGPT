using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007F5 RID: 2037
	public abstract class Int64AnimationBase : AnimationTimeline
	{
		// Token: 0x06004F0F RID: 20239 RVA: 0x0018ABEA File Offset: 0x001891EA
		public new Int64AnimationBase Clone()
		{
			return (Int64AnimationBase)base.Clone();
		}

		// Token: 0x06004F10 RID: 20240 RVA: 0x0018ABF7 File Offset: 0x001891F7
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
			return this.GetCurrentValue((long)defaultOriginValue, (long)defaultDestinationValue, animationClock);
		}

		// Token: 0x170010C1 RID: 4289
		// (get) Token: 0x06004F11 RID: 20241 RVA: 0x0018AC2D File Offset: 0x0018922D
		public sealed override Type TargetPropertyType
		{
			get
			{
				base.ReadPreamble();
				return typeof(long);
			}
		}

		// Token: 0x06004F12 RID: 20242 RVA: 0x0018AC3F File Offset: 0x0018923F
		public long GetCurrentValue(long defaultOriginValue, long defaultDestinationValue, AnimationClock animationClock)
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

		// Token: 0x06004F13 RID: 20243
		protected abstract long GetCurrentValueCore(long defaultOriginValue, long defaultDestinationValue, AnimationClock animationClock);
	}
}
