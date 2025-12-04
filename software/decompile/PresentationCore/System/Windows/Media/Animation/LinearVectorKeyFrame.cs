using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000806 RID: 2054
	public class LinearVectorKeyFrame : VectorKeyFrame
	{
		// Token: 0x06004F95 RID: 20373 RVA: 0x0018591B File Offset: 0x00183F1B
		public LinearVectorKeyFrame()
		{
		}

		// Token: 0x06004F96 RID: 20374 RVA: 0x00185923 File Offset: 0x00183F23
		public LinearVectorKeyFrame(Vector value) : base(value)
		{
		}

		// Token: 0x06004F97 RID: 20375 RVA: 0x0018592C File Offset: 0x00183F2C
		public LinearVectorKeyFrame(Vector value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004F98 RID: 20376 RVA: 0x0018BDB5 File Offset: 0x0018A3B5
		protected override Freezable CreateInstanceCore()
		{
			return new LinearVectorKeyFrame();
		}

		// Token: 0x06004F99 RID: 20377 RVA: 0x0018BDBC File Offset: 0x0018A3BC
		protected override Vector InterpolateValueCore(Vector baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress == 0.0)
			{
				return baseValue;
			}
			if (keyFrameProgress == 1.0)
			{
				return base.Value;
			}
			return AnimatedTypeHelpers.InterpolateVector(baseValue, base.Value, keyFrameProgress);
		}
	}
}
