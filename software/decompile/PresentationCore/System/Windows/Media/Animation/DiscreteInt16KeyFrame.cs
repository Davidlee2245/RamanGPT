using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007B9 RID: 1977
	public class DiscreteInt16KeyFrame : Int16KeyFrame
	{
		// Token: 0x06004C68 RID: 19560 RVA: 0x00184907 File Offset: 0x00182F07
		public DiscreteInt16KeyFrame()
		{
		}

		// Token: 0x06004C69 RID: 19561 RVA: 0x0018490F File Offset: 0x00182F0F
		public DiscreteInt16KeyFrame(short value) : base(value)
		{
		}

		// Token: 0x06004C6A RID: 19562 RVA: 0x00184918 File Offset: 0x00182F18
		public DiscreteInt16KeyFrame(short value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004C6B RID: 19563 RVA: 0x00184922 File Offset: 0x00182F22
		protected override Freezable CreateInstanceCore()
		{
			return new DiscreteInt16KeyFrame();
		}

		// Token: 0x06004C6C RID: 19564 RVA: 0x00184929 File Offset: 0x00182F29
		protected override short InterpolateValueCore(short baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 1.0)
			{
				return baseValue;
			}
			return base.Value;
		}
	}
}
