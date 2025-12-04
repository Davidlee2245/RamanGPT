using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007B3 RID: 1971
	public class DiscreteByteKeyFrame : ByteKeyFrame
	{
		// Token: 0x06004C43 RID: 19523 RVA: 0x001846CF File Offset: 0x00182CCF
		public DiscreteByteKeyFrame()
		{
		}

		// Token: 0x06004C44 RID: 19524 RVA: 0x001846D7 File Offset: 0x00182CD7
		public DiscreteByteKeyFrame(byte value) : base(value)
		{
		}

		// Token: 0x06004C45 RID: 19525 RVA: 0x001846E0 File Offset: 0x00182CE0
		public DiscreteByteKeyFrame(byte value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004C46 RID: 19526 RVA: 0x001846EA File Offset: 0x00182CEA
		protected override Freezable CreateInstanceCore()
		{
			return new DiscreteByteKeyFrame();
		}

		// Token: 0x06004C47 RID: 19527 RVA: 0x001846F1 File Offset: 0x00182CF1
		protected override byte InterpolateValueCore(byte baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 1.0)
			{
				return baseValue;
			}
			return base.Value;
		}
	}
}
