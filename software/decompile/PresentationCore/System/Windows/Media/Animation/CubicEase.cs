using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000773 RID: 1907
	public class CubicEase : EasingFunctionBase
	{
		// Token: 0x06004996 RID: 18838 RVA: 0x0017C838 File Offset: 0x0017AE38
		protected override double EaseInCore(double normalizedTime)
		{
			return normalizedTime * normalizedTime * normalizedTime;
		}

		// Token: 0x06004997 RID: 18839 RVA: 0x0017C83F File Offset: 0x0017AE3F
		protected override Freezable CreateInstanceCore()
		{
			return new CubicEase();
		}
	}
}
