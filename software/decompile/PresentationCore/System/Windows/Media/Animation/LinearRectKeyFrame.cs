using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000803 RID: 2051
	public class LinearRectKeyFrame : RectKeyFrame
	{
		// Token: 0x06004F86 RID: 20358 RVA: 0x001853C7 File Offset: 0x001839C7
		public LinearRectKeyFrame()
		{
		}

		// Token: 0x06004F87 RID: 20359 RVA: 0x001853CF File Offset: 0x001839CF
		public LinearRectKeyFrame(Rect value) : base(value)
		{
		}

		// Token: 0x06004F88 RID: 20360 RVA: 0x001853D8 File Offset: 0x001839D8
		public LinearRectKeyFrame(Rect value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004F89 RID: 20361 RVA: 0x0018BD10 File Offset: 0x0018A310
		protected override Freezable CreateInstanceCore()
		{
			return new LinearRectKeyFrame();
		}

		// Token: 0x06004F8A RID: 20362 RVA: 0x0018BD17 File Offset: 0x0018A317
		protected override Rect InterpolateValueCore(Rect baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress == 0.0)
			{
				return baseValue;
			}
			if (keyFrameProgress == 1.0)
			{
				return base.Value;
			}
			return AnimatedTypeHelpers.InterpolateRect(baseValue, base.Value, keyFrameProgress);
		}
	}
}
