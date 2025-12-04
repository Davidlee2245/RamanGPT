using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007B4 RID: 1972
	public class DiscreteCharKeyFrame : CharKeyFrame
	{
		// Token: 0x06004C48 RID: 19528 RVA: 0x00184707 File Offset: 0x00182D07
		public DiscreteCharKeyFrame()
		{
		}

		// Token: 0x06004C49 RID: 19529 RVA: 0x0018470F File Offset: 0x00182D0F
		public DiscreteCharKeyFrame(char value) : base(value)
		{
		}

		// Token: 0x06004C4A RID: 19530 RVA: 0x00184718 File Offset: 0x00182D18
		public DiscreteCharKeyFrame(char value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004C4B RID: 19531 RVA: 0x00184722 File Offset: 0x00182D22
		protected override Freezable CreateInstanceCore()
		{
			return new DiscreteCharKeyFrame();
		}

		// Token: 0x06004C4C RID: 19532 RVA: 0x00184729 File Offset: 0x00182D29
		protected override char InterpolateValueCore(char baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 1.0)
			{
				return baseValue;
			}
			return base.Value;
		}
	}
}
