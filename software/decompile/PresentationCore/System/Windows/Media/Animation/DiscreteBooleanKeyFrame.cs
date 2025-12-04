using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007B2 RID: 1970
	public class DiscreteBooleanKeyFrame : BooleanKeyFrame
	{
		// Token: 0x06004C3E RID: 19518 RVA: 0x00184697 File Offset: 0x00182C97
		public DiscreteBooleanKeyFrame()
		{
		}

		// Token: 0x06004C3F RID: 19519 RVA: 0x0018469F File Offset: 0x00182C9F
		public DiscreteBooleanKeyFrame(bool value) : base(value)
		{
		}

		// Token: 0x06004C40 RID: 19520 RVA: 0x001846A8 File Offset: 0x00182CA8
		public DiscreteBooleanKeyFrame(bool value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004C41 RID: 19521 RVA: 0x001846B2 File Offset: 0x00182CB2
		protected override Freezable CreateInstanceCore()
		{
			return new DiscreteBooleanKeyFrame();
		}

		// Token: 0x06004C42 RID: 19522 RVA: 0x001846B9 File Offset: 0x00182CB9
		protected override bool InterpolateValueCore(bool baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 1.0)
			{
				return baseValue;
			}
			return base.Value;
		}
	}
}
