using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007FF RID: 2047
	public class LinearInt64KeyFrame : Int64KeyFrame
	{
		// Token: 0x06004F72 RID: 20338 RVA: 0x00184BB7 File Offset: 0x001831B7
		public LinearInt64KeyFrame()
		{
		}

		// Token: 0x06004F73 RID: 20339 RVA: 0x00184BBF File Offset: 0x001831BF
		public LinearInt64KeyFrame(long value) : base(value)
		{
		}

		// Token: 0x06004F74 RID: 20340 RVA: 0x00184BC8 File Offset: 0x001831C8
		public LinearInt64KeyFrame(long value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004F75 RID: 20341 RVA: 0x0018BC34 File Offset: 0x0018A234
		protected override Freezable CreateInstanceCore()
		{
			return new LinearInt64KeyFrame();
		}

		// Token: 0x06004F76 RID: 20342 RVA: 0x0018BC3B File Offset: 0x0018A23B
		protected override long InterpolateValueCore(long baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress == 0.0)
			{
				return baseValue;
			}
			if (keyFrameProgress == 1.0)
			{
				return base.Value;
			}
			return AnimatedTypeHelpers.InterpolateInt64(baseValue, base.Value, keyFrameProgress);
		}
	}
}
