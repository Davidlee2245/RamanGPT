using System;
using System.Windows.Media.Media3D;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007C7 RID: 1991
	public class DiscreteQuaternionKeyFrame : QuaternionKeyFrame
	{
		// Token: 0x06004CDF RID: 19679 RVA: 0x0017CBF3 File Offset: 0x0017B1F3
		public DiscreteQuaternionKeyFrame()
		{
		}

		// Token: 0x06004CE0 RID: 19680 RVA: 0x0017D048 File Offset: 0x0017B648
		public DiscreteQuaternionKeyFrame(Quaternion value) : base(value)
		{
		}

		// Token: 0x06004CE1 RID: 19681 RVA: 0x0017D051 File Offset: 0x0017B651
		public DiscreteQuaternionKeyFrame(Quaternion value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004CE2 RID: 19682 RVA: 0x0018525B File Offset: 0x0018385B
		protected override Freezable CreateInstanceCore()
		{
			return new DiscreteQuaternionKeyFrame();
		}

		// Token: 0x06004CE3 RID: 19683 RVA: 0x00185262 File Offset: 0x00183862
		protected override Quaternion InterpolateValueCore(Quaternion baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 1.0)
			{
				return baseValue;
			}
			return base.Value;
		}
	}
}
