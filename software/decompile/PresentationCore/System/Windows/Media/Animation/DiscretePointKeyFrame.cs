using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007C3 RID: 1987
	public class DiscretePointKeyFrame : PointKeyFrame
	{
		// Token: 0x06004CBD RID: 19645 RVA: 0x00184FAB File Offset: 0x001835AB
		public DiscretePointKeyFrame()
		{
		}

		// Token: 0x06004CBE RID: 19646 RVA: 0x00184FB3 File Offset: 0x001835B3
		public DiscretePointKeyFrame(Point value) : base(value)
		{
		}

		// Token: 0x06004CBF RID: 19647 RVA: 0x00184FBC File Offset: 0x001835BC
		public DiscretePointKeyFrame(Point value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004CC0 RID: 19648 RVA: 0x00184FC6 File Offset: 0x001835C6
		protected override Freezable CreateInstanceCore()
		{
			return new DiscretePointKeyFrame();
		}

		// Token: 0x06004CC1 RID: 19649 RVA: 0x00184FCD File Offset: 0x001835CD
		protected override Point InterpolateValueCore(Point baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 1.0)
			{
				return baseValue;
			}
			return base.Value;
		}
	}
}
