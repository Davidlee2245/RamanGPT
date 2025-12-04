using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000800 RID: 2048
	public class LinearPointKeyFrame : PointKeyFrame
	{
		// Token: 0x06004F77 RID: 20343 RVA: 0x00184FAB File Offset: 0x001835AB
		public LinearPointKeyFrame()
		{
		}

		// Token: 0x06004F78 RID: 20344 RVA: 0x00184FB3 File Offset: 0x001835B3
		public LinearPointKeyFrame(Point value) : base(value)
		{
		}

		// Token: 0x06004F79 RID: 20345 RVA: 0x00184FBC File Offset: 0x001835BC
		public LinearPointKeyFrame(Point value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004F7A RID: 20346 RVA: 0x0018BC6B File Offset: 0x0018A26B
		protected override Freezable CreateInstanceCore()
		{
			return new LinearPointKeyFrame();
		}

		// Token: 0x06004F7B RID: 20347 RVA: 0x0018BC72 File Offset: 0x0018A272
		protected override Point InterpolateValueCore(Point baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress == 0.0)
			{
				return baseValue;
			}
			if (keyFrameProgress == 1.0)
			{
				return base.Value;
			}
			return AnimatedTypeHelpers.InterpolatePoint(baseValue, base.Value, keyFrameProgress);
		}
	}
}
