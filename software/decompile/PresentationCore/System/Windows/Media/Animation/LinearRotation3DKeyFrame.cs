using System;
using System.Windows.Media.Media3D;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000802 RID: 2050
	public class LinearRotation3DKeyFrame : Rotation3DKeyFrame
	{
		// Token: 0x06004F81 RID: 20353 RVA: 0x00185278 File Offset: 0x00183878
		public LinearRotation3DKeyFrame()
		{
		}

		// Token: 0x06004F82 RID: 20354 RVA: 0x00185280 File Offset: 0x00183880
		public LinearRotation3DKeyFrame(Rotation3D value) : base(value)
		{
		}

		// Token: 0x06004F83 RID: 20355 RVA: 0x00185289 File Offset: 0x00183889
		public LinearRotation3DKeyFrame(Rotation3D value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004F84 RID: 20356 RVA: 0x0018BCD9 File Offset: 0x0018A2D9
		protected override Freezable CreateInstanceCore()
		{
			return new LinearRotation3DKeyFrame();
		}

		// Token: 0x06004F85 RID: 20357 RVA: 0x0018BCE0 File Offset: 0x0018A2E0
		protected override Rotation3D InterpolateValueCore(Rotation3D baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress == 0.0)
			{
				return baseValue;
			}
			if (keyFrameProgress == 1.0)
			{
				return base.Value;
			}
			return AnimatedTypeHelpers.InterpolateRotation3D(baseValue, base.Value, keyFrameProgress);
		}
	}
}
