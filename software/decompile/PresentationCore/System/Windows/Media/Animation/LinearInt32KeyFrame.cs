using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007FE RID: 2046
	public class LinearInt32KeyFrame : Int32KeyFrame
	{
		// Token: 0x06004F6D RID: 20333 RVA: 0x00184A5F File Offset: 0x0018305F
		public LinearInt32KeyFrame()
		{
		}

		// Token: 0x06004F6E RID: 20334 RVA: 0x00184A67 File Offset: 0x00183067
		public LinearInt32KeyFrame(int value) : base(value)
		{
		}

		// Token: 0x06004F6F RID: 20335 RVA: 0x00184A70 File Offset: 0x00183070
		public LinearInt32KeyFrame(int value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004F70 RID: 20336 RVA: 0x0018BBFD File Offset: 0x0018A1FD
		protected override Freezable CreateInstanceCore()
		{
			return new LinearInt32KeyFrame();
		}

		// Token: 0x06004F71 RID: 20337 RVA: 0x0018BC04 File Offset: 0x0018A204
		protected override int InterpolateValueCore(int baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress == 0.0)
			{
				return baseValue;
			}
			if (keyFrameProgress == 1.0)
			{
				return base.Value;
			}
			return AnimatedTypeHelpers.InterpolateInt32(baseValue, base.Value, keyFrameProgress);
		}
	}
}
