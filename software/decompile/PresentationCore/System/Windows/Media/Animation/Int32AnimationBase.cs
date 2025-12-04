using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007F0 RID: 2032
	public abstract class Int32AnimationBase : AnimationTimeline
	{
		// Token: 0x06004EB1 RID: 20145 RVA: 0x0018973E File Offset: 0x00187D3E
		public new Int32AnimationBase Clone()
		{
			return (Int32AnimationBase)base.Clone();
		}

		// Token: 0x06004EB2 RID: 20146 RVA: 0x0018974B File Offset: 0x00187D4B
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
			return this.GetCurrentValue((int)defaultOriginValue, (int)defaultDestinationValue, animationClock);
		}

		// Token: 0x170010AD RID: 4269
		// (get) Token: 0x06004EB3 RID: 20147 RVA: 0x00189781 File Offset: 0x00187D81
		public sealed override Type TargetPropertyType
		{
			get
			{
				base.ReadPreamble();
				return typeof(int);
			}
		}

		// Token: 0x06004EB4 RID: 20148 RVA: 0x00189793 File Offset: 0x00187D93
		public int GetCurrentValue(int defaultOriginValue, int defaultDestinationValue, AnimationClock animationClock)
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

		// Token: 0x06004EB5 RID: 20149
		protected abstract int GetCurrentValueCore(int defaultOriginValue, int defaultDestinationValue, AnimationClock animationClock);
	}
}
