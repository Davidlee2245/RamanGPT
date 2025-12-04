using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007BD RID: 1981
	public class DiscreteInt64KeyFrame : Int64KeyFrame
	{
		// Token: 0x06004C8A RID: 19594 RVA: 0x00184BB7 File Offset: 0x001831B7
		public DiscreteInt64KeyFrame()
		{
		}

		// Token: 0x06004C8B RID: 19595 RVA: 0x00184BBF File Offset: 0x001831BF
		public DiscreteInt64KeyFrame(long value) : base(value)
		{
		}

		// Token: 0x06004C8C RID: 19596 RVA: 0x00184BC8 File Offset: 0x001831C8
		public DiscreteInt64KeyFrame(long value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004C8D RID: 19597 RVA: 0x00184BD2 File Offset: 0x001831D2
		protected override Freezable CreateInstanceCore()
		{
			return new DiscreteInt64KeyFrame();
		}

		// Token: 0x06004C8E RID: 19598 RVA: 0x00184BD9 File Offset: 0x001831D9
		protected override long InterpolateValueCore(long baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 1.0)
			{
				return baseValue;
			}
			return base.Value;
		}
	}
}
