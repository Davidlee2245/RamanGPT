using System;
using System.Windows.Media.Media3D;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007C8 RID: 1992
	public class DiscreteRotation3DKeyFrame : Rotation3DKeyFrame
	{
		// Token: 0x06004CE4 RID: 19684 RVA: 0x00185278 File Offset: 0x00183878
		public DiscreteRotation3DKeyFrame()
		{
		}

		// Token: 0x06004CE5 RID: 19685 RVA: 0x00185280 File Offset: 0x00183880
		public DiscreteRotation3DKeyFrame(Rotation3D value) : base(value)
		{
		}

		// Token: 0x06004CE6 RID: 19686 RVA: 0x00185289 File Offset: 0x00183889
		public DiscreteRotation3DKeyFrame(Rotation3D value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004CE7 RID: 19687 RVA: 0x00185293 File Offset: 0x00183893
		protected override Freezable CreateInstanceCore()
		{
			return new DiscreteRotation3DKeyFrame();
		}

		// Token: 0x06004CE8 RID: 19688 RVA: 0x0018529A File Offset: 0x0018389A
		protected override Rotation3D InterpolateValueCore(Rotation3D baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 1.0)
			{
				return baseValue;
			}
			return base.Value;
		}
	}
}
