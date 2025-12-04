using System;
using MS.Internal;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000762 RID: 1890
	public class BounceEase : EasingFunctionBase
	{
		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x060048AE RID: 18606 RVA: 0x001790F9 File Offset: 0x001776F9
		// (set) Token: 0x060048AF RID: 18607 RVA: 0x0017910B File Offset: 0x0017770B
		public int Bounces
		{
			get
			{
				return (int)base.GetValue(BounceEase.BouncesProperty);
			}
			set
			{
				base.SetValueInternal(BounceEase.BouncesProperty, value);
			}
		}

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x060048B0 RID: 18608 RVA: 0x0017911E File Offset: 0x0017771E
		// (set) Token: 0x060048B1 RID: 18609 RVA: 0x00179130 File Offset: 0x00177730
		public double Bounciness
		{
			get
			{
				return (double)base.GetValue(BounceEase.BouncinessProperty);
			}
			set
			{
				base.SetValueInternal(BounceEase.BouncinessProperty, value);
			}
		}

		// Token: 0x060048B2 RID: 18610 RVA: 0x00179144 File Offset: 0x00177744
		protected override double EaseInCore(double normalizedTime)
		{
			double num = Math.Max(0.0, (double)this.Bounces);
			double num2 = this.Bounciness;
			if (num2 < 1.0 || DoubleUtil.IsOne(num2))
			{
				num2 = 1.001;
			}
			double num3 = Math.Pow(num2, num);
			double num4 = 1.0 - num2;
			double num5 = (1.0 - num3) / num4 + num3 * 0.5;
			double num6 = Math.Floor(Math.Log(-(normalizedTime * num5) * (1.0 - num2) + 1.0, num2));
			double y = num6 + 1.0;
			double num7 = (1.0 - Math.Pow(num2, num6)) / (num4 * num5);
			double num8 = (1.0 - Math.Pow(num2, y)) / (num4 * num5);
			double num9 = (num7 + num8) * 0.5;
			double num10 = normalizedTime - num9;
			double num11 = num9 - num7;
			return -Math.Pow(1.0 / num2, num - num6) / (num11 * num11) * (num10 - num11) * (num10 + num11);
		}

		// Token: 0x060048B3 RID: 18611 RVA: 0x00179268 File Offset: 0x00177868
		protected override Freezable CreateInstanceCore()
		{
			return new BounceEase();
		}

		// Token: 0x04002D43 RID: 11587
		public static readonly DependencyProperty BouncesProperty = DependencyProperty.Register("Bounces", typeof(int), typeof(BounceEase), new PropertyMetadata(3));

		// Token: 0x04002D44 RID: 11588
		public static readonly DependencyProperty BouncinessProperty = DependencyProperty.Register("Bounciness", typeof(double), typeof(BounceEase), new PropertyMetadata(2.0));
	}
}
