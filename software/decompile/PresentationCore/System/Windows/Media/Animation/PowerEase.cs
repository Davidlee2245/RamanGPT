using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000784 RID: 1924
	public class PowerEase : EasingFunctionBase
	{
		// Token: 0x17000FD0 RID: 4048
		// (get) Token: 0x06004A0F RID: 18959 RVA: 0x0017D6A9 File Offset: 0x0017BCA9
		// (set) Token: 0x06004A10 RID: 18960 RVA: 0x0017D6BB File Offset: 0x0017BCBB
		public double Power
		{
			get
			{
				return (double)base.GetValue(PowerEase.PowerProperty);
			}
			set
			{
				base.SetValueInternal(PowerEase.PowerProperty, value);
			}
		}

		// Token: 0x06004A11 RID: 18961 RVA: 0x0017D6D0 File Offset: 0x0017BCD0
		protected override double EaseInCore(double normalizedTime)
		{
			double y = Math.Max(0.0, this.Power);
			return Math.Pow(normalizedTime, y);
		}

		// Token: 0x06004A12 RID: 18962 RVA: 0x0017D6F9 File Offset: 0x0017BCF9
		protected override Freezable CreateInstanceCore()
		{
			return new PowerEase();
		}

		// Token: 0x04002DAD RID: 11693
		public static readonly DependencyProperty PowerProperty = DependencyProperty.Register("Power", typeof(double), typeof(PowerEase), new PropertyMetadata(2.0));
	}
}
