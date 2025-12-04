using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000844 RID: 2116
	public abstract class StringAnimationBase : AnimationTimeline
	{
		// Token: 0x06005312 RID: 21266 RVA: 0x001973C5 File Offset: 0x001959C5
		public new StringAnimationBase Clone()
		{
			return (StringAnimationBase)base.Clone();
		}

		// Token: 0x06005313 RID: 21267 RVA: 0x001973D2 File Offset: 0x001959D2
		public sealed override object GetCurrentValue(object defaultOriginValue, object defaultDestinationValue, AnimationClock animationClock)
		{
			return this.GetCurrentValue((string)defaultOriginValue, (string)defaultDestinationValue, animationClock);
		}

		// Token: 0x17001179 RID: 4473
		// (get) Token: 0x06005314 RID: 21268 RVA: 0x001973E7 File Offset: 0x001959E7
		public sealed override Type TargetPropertyType
		{
			get
			{
				base.ReadPreamble();
				return typeof(string);
			}
		}

		// Token: 0x06005315 RID: 21269 RVA: 0x001973F9 File Offset: 0x001959F9
		public string GetCurrentValue(string defaultOriginValue, string defaultDestinationValue, AnimationClock animationClock)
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

		// Token: 0x06005316 RID: 21270
		protected abstract string GetCurrentValueCore(string defaultOriginValue, string defaultDestinationValue, AnimationClock animationClock);
	}
}
