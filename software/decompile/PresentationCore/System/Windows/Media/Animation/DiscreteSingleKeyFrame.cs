using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007CC RID: 1996
	public class DiscreteSingleKeyFrame : SingleKeyFrame
	{
		// Token: 0x06004D06 RID: 19718 RVA: 0x0018551F File Offset: 0x00183B1F
		public DiscreteSingleKeyFrame()
		{
		}

		// Token: 0x06004D07 RID: 19719 RVA: 0x00185527 File Offset: 0x00183B27
		public DiscreteSingleKeyFrame(float value) : base(value)
		{
		}

		// Token: 0x06004D08 RID: 19720 RVA: 0x00185530 File Offset: 0x00183B30
		public DiscreteSingleKeyFrame(float value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004D09 RID: 19721 RVA: 0x0018553A File Offset: 0x00183B3A
		protected override Freezable CreateInstanceCore()
		{
			return new DiscreteSingleKeyFrame();
		}

		// Token: 0x06004D0A RID: 19722 RVA: 0x00185541 File Offset: 0x00183B41
		protected override float InterpolateValueCore(float baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 1.0)
			{
				return baseValue;
			}
			return base.Value;
		}
	}
}
