using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007F9 RID: 2041
	public class LinearByteKeyFrame : ByteKeyFrame
	{
		// Token: 0x06004F54 RID: 20308 RVA: 0x001846CF File Offset: 0x00182CCF
		public LinearByteKeyFrame()
		{
		}

		// Token: 0x06004F55 RID: 20309 RVA: 0x001846D7 File Offset: 0x00182CD7
		public LinearByteKeyFrame(byte value) : base(value)
		{
		}

		// Token: 0x06004F56 RID: 20310 RVA: 0x001846E0 File Offset: 0x00182CE0
		public LinearByteKeyFrame(byte value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004F57 RID: 20311 RVA: 0x0018BAEA File Offset: 0x0018A0EA
		protected override Freezable CreateInstanceCore()
		{
			return new LinearByteKeyFrame();
		}

		// Token: 0x06004F58 RID: 20312 RVA: 0x0018BAF1 File Offset: 0x0018A0F1
		protected override byte InterpolateValueCore(byte baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress == 0.0)
			{
				return baseValue;
			}
			if (keyFrameProgress == 1.0)
			{
				return base.Value;
			}
			return AnimatedTypeHelpers.InterpolateByte(baseValue, base.Value, keyFrameProgress);
		}
	}
}
