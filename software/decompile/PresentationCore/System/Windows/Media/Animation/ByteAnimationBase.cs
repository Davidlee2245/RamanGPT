using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200079B RID: 1947
	public abstract class ByteAnimationBase : AnimationTimeline
	{
		// Token: 0x06004ACB RID: 19147 RVA: 0x0017FA9E File Offset: 0x0017E09E
		public new ByteAnimationBase Clone()
		{
			return (ByteAnimationBase)base.Clone();
		}

		// Token: 0x06004ACC RID: 19148 RVA: 0x0017FAAB File Offset: 0x0017E0AB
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
			return this.GetCurrentValue((byte)defaultOriginValue, (byte)defaultDestinationValue, animationClock);
		}

		// Token: 0x17000FF6 RID: 4086
		// (get) Token: 0x06004ACD RID: 19149 RVA: 0x0017FAE1 File Offset: 0x0017E0E1
		public sealed override Type TargetPropertyType
		{
			get
			{
				base.ReadPreamble();
				return typeof(byte);
			}
		}

		// Token: 0x06004ACE RID: 19150 RVA: 0x0017FAF3 File Offset: 0x0017E0F3
		public byte GetCurrentValue(byte defaultOriginValue, byte defaultDestinationValue, AnimationClock animationClock)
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

		// Token: 0x06004ACF RID: 19151
		protected abstract byte GetCurrentValueCore(byte defaultOriginValue, byte defaultDestinationValue, AnimationClock animationClock);
	}
}
