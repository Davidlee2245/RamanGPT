using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007FD RID: 2045
	public class LinearInt16KeyFrame : Int16KeyFrame
	{
		// Token: 0x06004F68 RID: 20328 RVA: 0x00184907 File Offset: 0x00182F07
		public LinearInt16KeyFrame()
		{
		}

		// Token: 0x06004F69 RID: 20329 RVA: 0x0018490F File Offset: 0x00182F0F
		public LinearInt16KeyFrame(short value) : base(value)
		{
		}

		// Token: 0x06004F6A RID: 20330 RVA: 0x00184918 File Offset: 0x00182F18
		public LinearInt16KeyFrame(short value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004F6B RID: 20331 RVA: 0x0018BBC6 File Offset: 0x0018A1C6
		protected override Freezable CreateInstanceCore()
		{
			return new LinearInt16KeyFrame();
		}

		// Token: 0x06004F6C RID: 20332 RVA: 0x0018BBCD File Offset: 0x0018A1CD
		protected override short InterpolateValueCore(short baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress == 0.0)
			{
				return baseValue;
			}
			if (keyFrameProgress == 1.0)
			{
				return base.Value;
			}
			return AnimatedTypeHelpers.InterpolateInt16(baseValue, base.Value, keyFrameProgress);
		}
	}
}
