using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000804 RID: 2052
	public class LinearSingleKeyFrame : SingleKeyFrame
	{
		// Token: 0x06004F8B RID: 20363 RVA: 0x0018551F File Offset: 0x00183B1F
		public LinearSingleKeyFrame()
		{
		}

		// Token: 0x06004F8C RID: 20364 RVA: 0x00185527 File Offset: 0x00183B27
		public LinearSingleKeyFrame(float value) : base(value)
		{
		}

		// Token: 0x06004F8D RID: 20365 RVA: 0x00185530 File Offset: 0x00183B30
		public LinearSingleKeyFrame(float value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004F8E RID: 20366 RVA: 0x0018BD47 File Offset: 0x0018A347
		protected override Freezable CreateInstanceCore()
		{
			return new LinearSingleKeyFrame();
		}

		// Token: 0x06004F8F RID: 20367 RVA: 0x0018BD4E File Offset: 0x0018A34E
		protected override float InterpolateValueCore(float baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress == 0.0)
			{
				return baseValue;
			}
			if (keyFrameProgress == 1.0)
			{
				return base.Value;
			}
			return AnimatedTypeHelpers.InterpolateSingle(baseValue, base.Value, keyFrameProgress);
		}
	}
}
