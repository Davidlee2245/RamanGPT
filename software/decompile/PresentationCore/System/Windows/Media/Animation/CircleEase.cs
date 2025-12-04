using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000763 RID: 1891
	public class CircleEase : EasingFunctionBase
	{
		// Token: 0x060048B5 RID: 18613 RVA: 0x001792E1 File Offset: 0x001778E1
		protected override double EaseInCore(double normalizedTime)
		{
			normalizedTime = Math.Max(0.0, Math.Min(1.0, normalizedTime));
			return 1.0 - Math.Sqrt(1.0 - normalizedTime * normalizedTime);
		}

		// Token: 0x060048B6 RID: 18614 RVA: 0x0017931E File Offset: 0x0017791E
		protected override Freezable CreateInstanceCore()
		{
			return new CircleEase();
		}
	}
}
