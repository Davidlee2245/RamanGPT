using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000783 RID: 1923
	public abstract class PointAnimationBase : AnimationTimeline
	{
		// Token: 0x06004A09 RID: 18953 RVA: 0x0017D62A File Offset: 0x0017BC2A
		public new PointAnimationBase Clone()
		{
			return (PointAnimationBase)base.Clone();
		}

		// Token: 0x06004A0A RID: 18954 RVA: 0x0017D637 File Offset: 0x0017BC37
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
			return this.GetCurrentValue((Point)defaultOriginValue, (Point)defaultDestinationValue, animationClock);
		}

		// Token: 0x17000FCF RID: 4047
		// (get) Token: 0x06004A0B RID: 18955 RVA: 0x0017D66D File Offset: 0x0017BC6D
		public sealed override Type TargetPropertyType
		{
			get
			{
				base.ReadPreamble();
				return typeof(Point);
			}
		}

		// Token: 0x06004A0C RID: 18956 RVA: 0x0017D67F File Offset: 0x0017BC7F
		public Point GetCurrentValue(Point defaultOriginValue, Point defaultDestinationValue, AnimationClock animationClock)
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

		// Token: 0x06004A0D RID: 18957
		protected abstract Point GetCurrentValueCore(Point defaultOriginValue, Point defaultDestinationValue, AnimationClock animationClock);
	}
}
