using System;
using MS.Internal;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200077A RID: 1914
	public class ElasticEase : EasingFunctionBase
	{
		// Token: 0x17000FBF RID: 4031
		// (get) Token: 0x060049C8 RID: 18888 RVA: 0x0017CE33 File Offset: 0x0017B433
		// (set) Token: 0x060049C9 RID: 18889 RVA: 0x0017CE45 File Offset: 0x0017B445
		public int Oscillations
		{
			get
			{
				return (int)base.GetValue(ElasticEase.OscillationsProperty);
			}
			set
			{
				base.SetValueInternal(ElasticEase.OscillationsProperty, value);
			}
		}

		// Token: 0x17000FC0 RID: 4032
		// (get) Token: 0x060049CA RID: 18890 RVA: 0x0017CE58 File Offset: 0x0017B458
		// (set) Token: 0x060049CB RID: 18891 RVA: 0x0017CE6A File Offset: 0x0017B46A
		public double Springiness
		{
			get
			{
				return (double)base.GetValue(ElasticEase.SpringinessProperty);
			}
			set
			{
				base.SetValueInternal(ElasticEase.SpringinessProperty, value);
			}
		}

		// Token: 0x060049CC RID: 18892 RVA: 0x0017CE80 File Offset: 0x0017B480
		protected override double EaseInCore(double normalizedTime)
		{
			double num = Math.Max(0.0, (double)this.Oscillations);
			double num2 = Math.Max(0.0, this.Springiness);
			double num3;
			if (DoubleUtil.IsZero(num2))
			{
				num3 = normalizedTime;
			}
			else
			{
				num3 = (Math.Exp(num2 * normalizedTime) - 1.0) / (Math.Exp(num2) - 1.0);
			}
			return num3 * Math.Sin((6.283185307179586 * num + 1.5707963267948966) * normalizedTime);
		}

		// Token: 0x060049CD RID: 18893 RVA: 0x0017CF06 File Offset: 0x0017B506
		protected override Freezable CreateInstanceCore()
		{
			return new ElasticEase();
		}

		// Token: 0x04002D9F RID: 11679
		public static readonly DependencyProperty OscillationsProperty = DependencyProperty.Register("Oscillations", typeof(int), typeof(ElasticEase), new PropertyMetadata(3));

		// Token: 0x04002DA0 RID: 11680
		public static readonly DependencyProperty SpringinessProperty = DependencyProperty.Register("Springiness", typeof(double), typeof(ElasticEase), new PropertyMetadata(3.0));
	}
}
