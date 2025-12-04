using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007B7 RID: 1975
	public class DiscreteDoubleKeyFrame : DoubleKeyFrame
	{
		// Token: 0x06004C57 RID: 19543 RVA: 0x001847AF File Offset: 0x00182DAF
		public DiscreteDoubleKeyFrame()
		{
		}

		// Token: 0x06004C58 RID: 19544 RVA: 0x001847B7 File Offset: 0x00182DB7
		public DiscreteDoubleKeyFrame(double value) : base(value)
		{
		}

		// Token: 0x06004C59 RID: 19545 RVA: 0x001847C0 File Offset: 0x00182DC0
		public DiscreteDoubleKeyFrame(double value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004C5A RID: 19546 RVA: 0x001847CA File Offset: 0x00182DCA
		protected override Freezable CreateInstanceCore()
		{
			return new DiscreteDoubleKeyFrame();
		}

		// Token: 0x06004C5B RID: 19547 RVA: 0x001847D1 File Offset: 0x00182DD1
		protected override double InterpolateValueCore(double baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 1.0)
			{
				return baseValue;
			}
			return base.Value;
		}
	}
}
