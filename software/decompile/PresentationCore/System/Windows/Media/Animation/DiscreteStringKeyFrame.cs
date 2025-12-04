using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007D0 RID: 2000
	public class DiscreteStringKeyFrame : StringKeyFrame
	{
		// Token: 0x06004D28 RID: 19752 RVA: 0x001857CF File Offset: 0x00183DCF
		public DiscreteStringKeyFrame()
		{
		}

		// Token: 0x06004D29 RID: 19753 RVA: 0x001857D7 File Offset: 0x00183DD7
		public DiscreteStringKeyFrame(string value) : base(value)
		{
		}

		// Token: 0x06004D2A RID: 19754 RVA: 0x001857E0 File Offset: 0x00183DE0
		public DiscreteStringKeyFrame(string value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x06004D2B RID: 19755 RVA: 0x001857EA File Offset: 0x00183DEA
		protected override Freezable CreateInstanceCore()
		{
			return new DiscreteStringKeyFrame();
		}

		// Token: 0x06004D2C RID: 19756 RVA: 0x001857F1 File Offset: 0x00183DF1
		protected override string InterpolateValueCore(string baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 1.0)
			{
				return baseValue;
			}
			return base.Value;
		}
	}
}
