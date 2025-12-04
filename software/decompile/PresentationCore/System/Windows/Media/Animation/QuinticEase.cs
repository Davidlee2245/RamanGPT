using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000789 RID: 1929
	public class QuinticEase : EasingFunctionBase
	{
		// Token: 0x06004A3A RID: 19002 RVA: 0x0017DE3F File Offset: 0x0017C43F
		protected override double EaseInCore(double normalizedTime)
		{
			return normalizedTime * normalizedTime * normalizedTime * normalizedTime * normalizedTime;
		}

		// Token: 0x06004A3B RID: 19003 RVA: 0x0017DE4A File Offset: 0x0017C44A
		protected override Freezable CreateInstanceCore()
		{
			return new QuinticEase();
		}
	}
}
