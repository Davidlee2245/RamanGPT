using System;
using System.Windows.Media.Media3D;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000807 RID: 2055
	public class LinearVector3DKeyFrame : Vector3DKeyFrame
	{
		// Token: 0x06004F9A RID: 20378 RVA: 0x00185A73 File Offset: 0x00184073
		public LinearVector3DKeyFrame()
		{
		}

		// Token: 0x06004F9B RID: 20379 RVA: 0x00185A7B File Offset: 0x0018407B
		public LinearVector3DKeyFrame(Vector3D value) : base(value)
		{
		}

		// Token: 0x06004F9C RID: 20380 RVA: 0x00185A84 File Offset: 0x00184084
		public LinearVector3DKeyFrame(Vector3D value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004F9D RID: 20381 RVA: 0x0018BDEC File Offset: 0x0018A3EC
		protected override Freezable CreateInstanceCore()
		{
			return new LinearVector3DKeyFrame();
		}

		// Token: 0x06004F9E RID: 20382 RVA: 0x0018BDF3 File Offset: 0x0018A3F3
		protected override Vector3D InterpolateValueCore(Vector3D baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress == 0.0)
			{
				return baseValue;
			}
			if (keyFrameProgress == 1.0)
			{
				return base.Value;
			}
			return AnimatedTypeHelpers.InterpolateVector3D(baseValue, base.Value, keyFrameProgress);
		}
	}
}
