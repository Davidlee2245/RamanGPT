using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007CE RID: 1998
	public class DiscreteSizeKeyFrame : SizeKeyFrame
	{
		// Token: 0x06004D17 RID: 19735 RVA: 0x00185677 File Offset: 0x00183C77
		public DiscreteSizeKeyFrame()
		{
		}

		// Token: 0x06004D18 RID: 19736 RVA: 0x0018567F File Offset: 0x00183C7F
		public DiscreteSizeKeyFrame(Size value) : base(value)
		{
		}

		// Token: 0x06004D19 RID: 19737 RVA: 0x00185688 File Offset: 0x00183C88
		public DiscreteSizeKeyFrame(Size value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004D1A RID: 19738 RVA: 0x00185692 File Offset: 0x00183C92
		protected override Freezable CreateInstanceCore()
		{
			return new DiscreteSizeKeyFrame();
		}

		// Token: 0x06004D1B RID: 19739 RVA: 0x00185699 File Offset: 0x00183C99
		protected override Size InterpolateValueCore(Size baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 1.0)
			{
				return baseValue;
			}
			return base.Value;
		}
	}
}
