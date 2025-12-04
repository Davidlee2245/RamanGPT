using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020003A1 RID: 929
	public class AnimationClock : Clock
	{
		// Token: 0x0600268E RID: 9870 RVA: 0x0010B0CD File Offset: 0x001096CD
		protected internal AnimationClock(AnimationTimeline animation) : base(animation)
		{
		}

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x0600268F RID: 9871 RVA: 0x0010B0D6 File Offset: 0x001096D6
		public new AnimationTimeline Timeline
		{
			get
			{
				return (AnimationTimeline)base.Timeline;
			}
		}

		// Token: 0x06002690 RID: 9872 RVA: 0x0010B0E3 File Offset: 0x001096E3
		public object GetCurrentValue(object defaultOriginValue, object defaultDestinationValue)
		{
			return ((AnimationTimeline)base.Timeline).GetCurrentValue(defaultOriginValue, defaultDestinationValue, this);
		}

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06002691 RID: 9873 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override bool NeedsTicksWhenActive
		{
			get
			{
				return true;
			}
		}
	}
}
