using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007C1 RID: 1985
	public class DiscreteObjectKeyFrame : ObjectKeyFrame
	{
		// Token: 0x06004CAC RID: 19628 RVA: 0x00184E67 File Offset: 0x00183467
		public DiscreteObjectKeyFrame()
		{
		}

		// Token: 0x06004CAD RID: 19629 RVA: 0x00184E6F File Offset: 0x0018346F
		public DiscreteObjectKeyFrame(object value) : base(value)
		{
		}

		// Token: 0x06004CAE RID: 19630 RVA: 0x00184E78 File Offset: 0x00183478
		public DiscreteObjectKeyFrame(object value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004CAF RID: 19631 RVA: 0x00184E82 File Offset: 0x00183482
		protected override Freezable CreateInstanceCore()
		{
			return new DiscreteObjectKeyFrame();
		}

		// Token: 0x06004CB0 RID: 19632 RVA: 0x00184E89 File Offset: 0x00183489
		protected override object InterpolateValueCore(object baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 1.0)
			{
				return baseValue;
			}
			return base.Value;
		}
	}
}
