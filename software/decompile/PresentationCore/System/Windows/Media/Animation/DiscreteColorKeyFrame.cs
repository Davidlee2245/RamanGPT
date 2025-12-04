using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007B5 RID: 1973
	public class DiscreteColorKeyFrame : ColorKeyFrame
	{
		// Token: 0x06004C4D RID: 19533 RVA: 0x0018473F File Offset: 0x00182D3F
		public DiscreteColorKeyFrame()
		{
		}

		// Token: 0x06004C4E RID: 19534 RVA: 0x00184747 File Offset: 0x00182D47
		public DiscreteColorKeyFrame(Color value) : base(value)
		{
		}

		// Token: 0x06004C4F RID: 19535 RVA: 0x00184750 File Offset: 0x00182D50
		public DiscreteColorKeyFrame(Color value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004C50 RID: 19536 RVA: 0x0018475A File Offset: 0x00182D5A
		protected override Freezable CreateInstanceCore()
		{
			return new DiscreteColorKeyFrame();
		}

		// Token: 0x06004C51 RID: 19537 RVA: 0x00184761 File Offset: 0x00182D61
		protected override Color InterpolateValueCore(Color baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 1.0)
			{
				return baseValue;
			}
			return base.Value;
		}
	}
}
