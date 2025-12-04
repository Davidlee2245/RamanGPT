using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007D2 RID: 2002
	public class DiscreteVectorKeyFrame : VectorKeyFrame
	{
		// Token: 0x06004D39 RID: 19769 RVA: 0x0018591B File Offset: 0x00183F1B
		public DiscreteVectorKeyFrame()
		{
		}

		// Token: 0x06004D3A RID: 19770 RVA: 0x00185923 File Offset: 0x00183F23
		public DiscreteVectorKeyFrame(Vector value) : base(value)
		{
		}

		// Token: 0x06004D3B RID: 19771 RVA: 0x0018592C File Offset: 0x00183F2C
		public DiscreteVectorKeyFrame(Vector value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004D3C RID: 19772 RVA: 0x00185936 File Offset: 0x00183F36
		protected override Freezable CreateInstanceCore()
		{
			return new DiscreteVectorKeyFrame();
		}

		// Token: 0x06004D3D RID: 19773 RVA: 0x0018593D File Offset: 0x00183F3D
		protected override Vector InterpolateValueCore(Vector baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 1.0)
			{
				return baseValue;
			}
			return base.Value;
		}
	}
}
