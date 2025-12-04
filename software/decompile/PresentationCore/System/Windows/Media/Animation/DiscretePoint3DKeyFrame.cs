using System;
using System.Windows.Media.Media3D;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007C5 RID: 1989
	public class DiscretePoint3DKeyFrame : Point3DKeyFrame
	{
		// Token: 0x06004CCE RID: 19662 RVA: 0x00185103 File Offset: 0x00183703
		public DiscretePoint3DKeyFrame()
		{
		}

		// Token: 0x06004CCF RID: 19663 RVA: 0x0018510B File Offset: 0x0018370B
		public DiscretePoint3DKeyFrame(Point3D value) : base(value)
		{
		}

		// Token: 0x06004CD0 RID: 19664 RVA: 0x00185114 File Offset: 0x00183714
		public DiscretePoint3DKeyFrame(Point3D value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004CD1 RID: 19665 RVA: 0x0018511E File Offset: 0x0018371E
		protected override Freezable CreateInstanceCore()
		{
			return new DiscretePoint3DKeyFrame();
		}

		// Token: 0x06004CD2 RID: 19666 RVA: 0x00185125 File Offset: 0x00183725
		protected override Point3D InterpolateValueCore(Point3D baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 1.0)
			{
				return baseValue;
			}
			return base.Value;
		}
	}
}
