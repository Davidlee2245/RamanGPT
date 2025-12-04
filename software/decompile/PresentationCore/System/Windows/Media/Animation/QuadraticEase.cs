using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000785 RID: 1925
	public class QuadraticEase : EasingFunctionBase
	{
		// Token: 0x06004A14 RID: 18964 RVA: 0x0017D738 File Offset: 0x0017BD38
		protected override double EaseInCore(double normalizedTime)
		{
			return normalizedTime * normalizedTime;
		}

		// Token: 0x06004A15 RID: 18965 RVA: 0x0017D73D File Offset: 0x0017BD3D
		protected override Freezable CreateInstanceCore()
		{
			return new QuadraticEase();
		}
	}
}
