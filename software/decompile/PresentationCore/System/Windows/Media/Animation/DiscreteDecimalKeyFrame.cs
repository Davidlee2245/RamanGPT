using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007B6 RID: 1974
	public class DiscreteDecimalKeyFrame : DecimalKeyFrame
	{
		// Token: 0x06004C52 RID: 19538 RVA: 0x00184777 File Offset: 0x00182D77
		public DiscreteDecimalKeyFrame()
		{
		}

		// Token: 0x06004C53 RID: 19539 RVA: 0x0018477F File Offset: 0x00182D7F
		public DiscreteDecimalKeyFrame(decimal value) : base(value)
		{
		}

		// Token: 0x06004C54 RID: 19540 RVA: 0x00184788 File Offset: 0x00182D88
		public DiscreteDecimalKeyFrame(decimal value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004C55 RID: 19541 RVA: 0x00184792 File Offset: 0x00182D92
		protected override Freezable CreateInstanceCore()
		{
			return new DiscreteDecimalKeyFrame();
		}

		// Token: 0x06004C56 RID: 19542 RVA: 0x00184799 File Offset: 0x00182D99
		protected override decimal InterpolateValueCore(decimal baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 1.0)
			{
				return baseValue;
			}
			return base.Value;
		}
	}
}
