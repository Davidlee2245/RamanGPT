using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200078D RID: 1933
	public class SineEase : EasingFunctionBase
	{
		// Token: 0x06004A44 RID: 19012 RVA: 0x0017E093 File Offset: 0x0017C693
		protected override double EaseInCore(double normalizedTime)
		{
			return 1.0 - Math.Sin(1.5707963267948966 * (1.0 - normalizedTime));
		}

		// Token: 0x06004A45 RID: 19013 RVA: 0x0017E0B9 File Offset: 0x0017C6B9
		protected override Freezable CreateInstanceCore()
		{
			return new SineEase();
		}
	}
}
