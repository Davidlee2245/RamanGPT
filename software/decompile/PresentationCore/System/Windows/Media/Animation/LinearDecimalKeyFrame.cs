using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007FB RID: 2043
	public class LinearDecimalKeyFrame : DecimalKeyFrame
	{
		// Token: 0x06004F5E RID: 20318 RVA: 0x00184777 File Offset: 0x00182D77
		public LinearDecimalKeyFrame()
		{
		}

		// Token: 0x06004F5F RID: 20319 RVA: 0x0018477F File Offset: 0x00182D7F
		public LinearDecimalKeyFrame(decimal value) : base(value)
		{
		}

		// Token: 0x06004F60 RID: 20320 RVA: 0x00184788 File Offset: 0x00182D88
		public LinearDecimalKeyFrame(decimal value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004F61 RID: 20321 RVA: 0x0018BB58 File Offset: 0x0018A158
		protected override Freezable CreateInstanceCore()
		{
			return new LinearDecimalKeyFrame();
		}

		// Token: 0x06004F62 RID: 20322 RVA: 0x0018BB5F File Offset: 0x0018A15F
		protected override decimal InterpolateValueCore(decimal baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress == 0.0)
			{
				return baseValue;
			}
			if (keyFrameProgress == 1.0)
			{
				return base.Value;
			}
			return AnimatedTypeHelpers.InterpolateDecimal(baseValue, base.Value, keyFrameProgress);
		}
	}
}
