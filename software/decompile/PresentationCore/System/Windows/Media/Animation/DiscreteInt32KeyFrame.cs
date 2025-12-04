using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007BB RID: 1979
	public class DiscreteInt32KeyFrame : Int32KeyFrame
	{
		// Token: 0x06004C79 RID: 19577 RVA: 0x00184A5F File Offset: 0x0018305F
		public DiscreteInt32KeyFrame()
		{
		}

		// Token: 0x06004C7A RID: 19578 RVA: 0x00184A67 File Offset: 0x00183067
		public DiscreteInt32KeyFrame(int value) : base(value)
		{
		}

		// Token: 0x06004C7B RID: 19579 RVA: 0x00184A70 File Offset: 0x00183070
		public DiscreteInt32KeyFrame(int value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004C7C RID: 19580 RVA: 0x00184A7A File Offset: 0x0018307A
		protected override Freezable CreateInstanceCore()
		{
			return new DiscreteInt32KeyFrame();
		}

		// Token: 0x06004C7D RID: 19581 RVA: 0x00184A81 File Offset: 0x00183081
		protected override int InterpolateValueCore(int baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 1.0)
			{
				return baseValue;
			}
			return base.Value;
		}
	}
}
