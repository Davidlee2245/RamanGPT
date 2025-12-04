using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000786 RID: 1926
	public class QuarticEase : EasingFunctionBase
	{
		// Token: 0x06004A17 RID: 18967 RVA: 0x0017D744 File Offset: 0x0017BD44
		protected override double EaseInCore(double normalizedTime)
		{
			return normalizedTime * normalizedTime * normalizedTime * normalizedTime;
		}

		// Token: 0x06004A18 RID: 18968 RVA: 0x0017D74D File Offset: 0x0017BD4D
		protected override Freezable CreateInstanceCore()
		{
			return new QuarticEase();
		}
	}
}
