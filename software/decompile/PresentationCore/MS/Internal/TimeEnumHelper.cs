using System;
using System.Windows.Media.Animation;

namespace MS.Internal
{
	// Token: 0x02000129 RID: 297
	internal static class TimeEnumHelper
	{
		// Token: 0x06000F9B RID: 3995 RVA: 0x000AE234 File Offset: 0x000AC834
		internal static bool IsValidFillBehavior(FillBehavior value)
		{
			return FillBehavior.HoldEnd <= value && value <= FillBehavior.Stop;
		}

		// Token: 0x06000F9C RID: 3996 RVA: 0x000AE234 File Offset: 0x000AC834
		internal static bool IsValidSlipBehavior(SlipBehavior value)
		{
			return SlipBehavior.Grow <= value && value <= SlipBehavior.Slip;
		}

		// Token: 0x06000F9D RID: 3997 RVA: 0x000AE234 File Offset: 0x000AC834
		internal static bool IsValidTimeSeekOrigin(TimeSeekOrigin value)
		{
			return TimeSeekOrigin.BeginTime <= value && value <= TimeSeekOrigin.Duration;
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x000AE243 File Offset: 0x000AC843
		internal static bool IsValidPathAnimationSource(PathAnimationSource value)
		{
			return PathAnimationSource.X <= value && value <= PathAnimationSource.Angle;
		}

		// Token: 0x04000B44 RID: 2884
		private const int c_maxFillBehavior = 1;

		// Token: 0x04000B45 RID: 2885
		private const int c_maxSlipBehavior = 1;

		// Token: 0x04000B46 RID: 2886
		private const int _maxTimeSeekOrigin = 1;

		// Token: 0x04000B47 RID: 2887
		private const byte _maxPathAnimationSource = 2;
	}
}
