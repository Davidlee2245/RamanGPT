using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007FC RID: 2044
	public class LinearDoubleKeyFrame : DoubleKeyFrame
	{
		// Token: 0x06004F63 RID: 20323 RVA: 0x001847AF File Offset: 0x00182DAF
		public LinearDoubleKeyFrame()
		{
		}

		// Token: 0x06004F64 RID: 20324 RVA: 0x001847B7 File Offset: 0x00182DB7
		public LinearDoubleKeyFrame(double value) : base(value)
		{
		}

		// Token: 0x06004F65 RID: 20325 RVA: 0x001847C0 File Offset: 0x00182DC0
		public LinearDoubleKeyFrame(double value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004F66 RID: 20326 RVA: 0x0018BB8F File Offset: 0x0018A18F
		protected override Freezable CreateInstanceCore()
		{
			return new LinearDoubleKeyFrame();
		}

		// Token: 0x06004F67 RID: 20327 RVA: 0x0018BB96 File Offset: 0x0018A196
		protected override double InterpolateValueCore(double baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress == 0.0)
			{
				return baseValue;
			}
			if (keyFrameProgress == 1.0)
			{
				return base.Value;
			}
			return AnimatedTypeHelpers.InterpolateDouble(baseValue, base.Value, keyFrameProgress);
		}
	}
}
