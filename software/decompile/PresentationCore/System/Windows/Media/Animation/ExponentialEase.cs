using System;
using MS.Internal;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200077B RID: 1915
	public class ExponentialEase : EasingFunctionBase
	{
		// Token: 0x17000FC1 RID: 4033
		// (get) Token: 0x060049D0 RID: 18896 RVA: 0x0017CF81 File Offset: 0x0017B581
		// (set) Token: 0x060049D1 RID: 18897 RVA: 0x0017CF93 File Offset: 0x0017B593
		public double Exponent
		{
			get
			{
				return (double)base.GetValue(ExponentialEase.ExponentProperty);
			}
			set
			{
				base.SetValueInternal(ExponentialEase.ExponentProperty, value);
			}
		}

		// Token: 0x060049D2 RID: 18898 RVA: 0x0017CFA8 File Offset: 0x0017B5A8
		protected override double EaseInCore(double normalizedTime)
		{
			double exponent = this.Exponent;
			if (DoubleUtil.IsZero(exponent))
			{
				return normalizedTime;
			}
			return (Math.Exp(exponent * normalizedTime) - 1.0) / (Math.Exp(exponent) - 1.0);
		}

		// Token: 0x060049D3 RID: 18899 RVA: 0x0017CFE9 File Offset: 0x0017B5E9
		protected override Freezable CreateInstanceCore()
		{
			return new ExponentialEase();
		}

		// Token: 0x04002DA1 RID: 11681
		public static readonly DependencyProperty ExponentProperty = DependencyProperty.Register("Exponent", typeof(double), typeof(ExponentialEase), new PropertyMetadata(2.0));
	}
}
