using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007EB RID: 2027
	public abstract class Int16AnimationBase : AnimationTimeline
	{
		// Token: 0x06004E53 RID: 20051 RVA: 0x00188296 File Offset: 0x00186896
		public new Int16AnimationBase Clone()
		{
			return (Int16AnimationBase)base.Clone();
		}

		// Token: 0x06004E54 RID: 20052 RVA: 0x001882A3 File Offset: 0x001868A3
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
			return this.GetCurrentValue((short)defaultOriginValue, (short)defaultDestinationValue, animationClock);
		}

		// Token: 0x17001099 RID: 4249
		// (get) Token: 0x06004E55 RID: 20053 RVA: 0x001882D9 File Offset: 0x001868D9
		public sealed override Type TargetPropertyType
		{
			get
			{
				base.ReadPreamble();
				return typeof(short);
			}
		}

		// Token: 0x06004E56 RID: 20054 RVA: 0x001882EB File Offset: 0x001868EB
		public short GetCurrentValue(short defaultOriginValue, short defaultDestinationValue, AnimationClock animationClock)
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

		// Token: 0x06004E57 RID: 20055
		protected abstract short GetCurrentValueCore(short defaultOriginValue, short defaultDestinationValue, AnimationClock animationClock);
	}
}
