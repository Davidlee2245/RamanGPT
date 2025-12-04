using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007BF RID: 1983
	public class DiscreteMatrixKeyFrame : MatrixKeyFrame
	{
		// Token: 0x06004C9B RID: 19611 RVA: 0x00184D0F File Offset: 0x0018330F
		public DiscreteMatrixKeyFrame()
		{
		}

		// Token: 0x06004C9C RID: 19612 RVA: 0x00184D17 File Offset: 0x00183317
		public DiscreteMatrixKeyFrame(Matrix value) : base(value)
		{
		}

		// Token: 0x06004C9D RID: 19613 RVA: 0x00184D20 File Offset: 0x00183320
		public DiscreteMatrixKeyFrame(Matrix value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004C9E RID: 19614 RVA: 0x00184D2A File Offset: 0x0018332A
		protected override Freezable CreateInstanceCore()
		{
			return new DiscreteMatrixKeyFrame();
		}

		// Token: 0x06004C9F RID: 19615 RVA: 0x00184D31 File Offset: 0x00183331
		protected override Matrix InterpolateValueCore(Matrix baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 1.0)
			{
				return baseValue;
			}
			return base.Value;
		}
	}
}
