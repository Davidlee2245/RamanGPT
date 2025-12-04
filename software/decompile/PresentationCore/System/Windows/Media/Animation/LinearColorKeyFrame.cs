using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007FA RID: 2042
	public class LinearColorKeyFrame : ColorKeyFrame
	{
		// Token: 0x06004F59 RID: 20313 RVA: 0x0018473F File Offset: 0x00182D3F
		public LinearColorKeyFrame()
		{
		}

		// Token: 0x06004F5A RID: 20314 RVA: 0x00184747 File Offset: 0x00182D47
		public LinearColorKeyFrame(Color value) : base(value)
		{
		}

		// Token: 0x06004F5B RID: 20315 RVA: 0x00184750 File Offset: 0x00182D50
		public LinearColorKeyFrame(Color value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004F5C RID: 20316 RVA: 0x0018BB21 File Offset: 0x0018A121
		protected override Freezable CreateInstanceCore()
		{
			return new LinearColorKeyFrame();
		}

		// Token: 0x06004F5D RID: 20317 RVA: 0x0018BB28 File Offset: 0x0018A128
		protected override Color InterpolateValueCore(Color baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress == 0.0)
			{
				return baseValue;
			}
			if (keyFrameProgress == 1.0)
			{
				return base.Value;
			}
			return AnimatedTypeHelpers.InterpolateColor(baseValue, base.Value, keyFrameProgress);
		}
	}
}
