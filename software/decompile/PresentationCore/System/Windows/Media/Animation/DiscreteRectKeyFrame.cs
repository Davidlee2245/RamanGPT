using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007CA RID: 1994
	public class DiscreteRectKeyFrame : RectKeyFrame
	{
		// Token: 0x06004CF5 RID: 19701 RVA: 0x001853C7 File Offset: 0x001839C7
		public DiscreteRectKeyFrame()
		{
		}

		// Token: 0x06004CF6 RID: 19702 RVA: 0x001853CF File Offset: 0x001839CF
		public DiscreteRectKeyFrame(Rect value) : base(value)
		{
		}

		// Token: 0x06004CF7 RID: 19703 RVA: 0x001853D8 File Offset: 0x001839D8
		public DiscreteRectKeyFrame(Rect value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004CF8 RID: 19704 RVA: 0x001853E2 File Offset: 0x001839E2
		protected override Freezable CreateInstanceCore()
		{
			return new DiscreteRectKeyFrame();
		}

		// Token: 0x06004CF9 RID: 19705 RVA: 0x001853E9 File Offset: 0x001839E9
		protected override Rect InterpolateValueCore(Rect baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 1.0)
			{
				return baseValue;
			}
			return base.Value;
		}
	}
}
