using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000805 RID: 2053
	public class LinearSizeKeyFrame : SizeKeyFrame
	{
		// Token: 0x06004F90 RID: 20368 RVA: 0x00185677 File Offset: 0x00183C77
		public LinearSizeKeyFrame()
		{
		}

		// Token: 0x06004F91 RID: 20369 RVA: 0x0018567F File Offset: 0x00183C7F
		public LinearSizeKeyFrame(Size value) : base(value)
		{
		}

		// Token: 0x06004F92 RID: 20370 RVA: 0x00185688 File Offset: 0x00183C88
		public LinearSizeKeyFrame(Size value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004F93 RID: 20371 RVA: 0x0018BD7E File Offset: 0x0018A37E
		protected override Freezable CreateInstanceCore()
		{
			return new LinearSizeKeyFrame();
		}

		// Token: 0x06004F94 RID: 20372 RVA: 0x0018BD85 File Offset: 0x0018A385
		protected override Size InterpolateValueCore(Size baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress == 0.0)
			{
				return baseValue;
			}
			if (keyFrameProgress == 1.0)
			{
				return base.Value;
			}
			return AnimatedTypeHelpers.InterpolateSize(baseValue, base.Value, keyFrameProgress);
		}
	}
}
