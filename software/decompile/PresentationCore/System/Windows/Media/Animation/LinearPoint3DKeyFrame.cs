using System;
using System.Windows.Media.Media3D;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000801 RID: 2049
	public class LinearPoint3DKeyFrame : Point3DKeyFrame
	{
		// Token: 0x06004F7C RID: 20348 RVA: 0x00185103 File Offset: 0x00183703
		public LinearPoint3DKeyFrame()
		{
		}

		// Token: 0x06004F7D RID: 20349 RVA: 0x0018510B File Offset: 0x0018370B
		public LinearPoint3DKeyFrame(Point3D value) : base(value)
		{
		}

		// Token: 0x06004F7E RID: 20350 RVA: 0x00185114 File Offset: 0x00183714
		public LinearPoint3DKeyFrame(Point3D value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004F7F RID: 20351 RVA: 0x0018BCA2 File Offset: 0x0018A2A2
		protected override Freezable CreateInstanceCore()
		{
			return new LinearPoint3DKeyFrame();
		}

		// Token: 0x06004F80 RID: 20352 RVA: 0x0018BCA9 File Offset: 0x0018A2A9
		protected override Point3D InterpolateValueCore(Point3D baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress == 0.0)
			{
				return baseValue;
			}
			if (keyFrameProgress == 1.0)
			{
				return base.Value;
			}
			return AnimatedTypeHelpers.InterpolatePoint3D(baseValue, base.Value, keyFrameProgress);
		}
	}
}
