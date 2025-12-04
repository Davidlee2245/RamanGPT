using System;
using System.Windows.Media.Media3D;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007D4 RID: 2004
	public class DiscreteVector3DKeyFrame : Vector3DKeyFrame
	{
		// Token: 0x06004D4A RID: 19786 RVA: 0x00185A73 File Offset: 0x00184073
		public DiscreteVector3DKeyFrame()
		{
		}

		// Token: 0x06004D4B RID: 19787 RVA: 0x00185A7B File Offset: 0x0018407B
		public DiscreteVector3DKeyFrame(Vector3D value) : base(value)
		{
		}

		// Token: 0x06004D4C RID: 19788 RVA: 0x00185A84 File Offset: 0x00184084
		public DiscreteVector3DKeyFrame(Vector3D value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004D4D RID: 19789 RVA: 0x00185A8E File Offset: 0x0018408E
		protected override Freezable CreateInstanceCore()
		{
			return new DiscreteVector3DKeyFrame();
		}

		// Token: 0x06004D4E RID: 19790 RVA: 0x00185A95 File Offset: 0x00184095
		protected override Vector3D InterpolateValueCore(Vector3D baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 1.0)
			{
				return baseValue;
			}
			return base.Value;
		}
	}
}
