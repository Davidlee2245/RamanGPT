using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000760 RID: 1888
	public class BackEase : EasingFunctionBase
	{
		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x060048A2 RID: 18594 RVA: 0x00178F48 File Offset: 0x00177548
		// (set) Token: 0x060048A3 RID: 18595 RVA: 0x00178F5A File Offset: 0x0017755A
		public double Amplitude
		{
			get
			{
				return (double)base.GetValue(BackEase.AmplitudeProperty);
			}
			set
			{
				base.SetValueInternal(BackEase.AmplitudeProperty, value);
			}
		}

		// Token: 0x060048A4 RID: 18596 RVA: 0x00178F70 File Offset: 0x00177570
		protected override double EaseInCore(double normalizedTime)
		{
			double num = Math.Max(0.0, this.Amplitude);
			return Math.Pow(normalizedTime, 3.0) - normalizedTime * num * Math.Sin(3.141592653589793 * normalizedTime);
		}

		// Token: 0x060048A5 RID: 18597 RVA: 0x00178FB6 File Offset: 0x001775B6
		protected override Freezable CreateInstanceCore()
		{
			return new BackEase();
		}

		// Token: 0x04002D41 RID: 11585
		public static readonly DependencyProperty AmplitudeProperty = DependencyProperty.Register("Amplitude", typeof(double), typeof(BackEase), new PropertyMetadata(1.0));
	}
}
