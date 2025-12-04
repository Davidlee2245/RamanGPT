using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000761 RID: 1889
	public abstract class EasingFunctionBase : Freezable, IEasingFunction
	{
		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x060048A7 RID: 18599 RVA: 0x00178FF5 File Offset: 0x001775F5
		// (set) Token: 0x060048A8 RID: 18600 RVA: 0x00179007 File Offset: 0x00177607
		public EasingMode EasingMode
		{
			get
			{
				return (EasingMode)base.GetValue(EasingFunctionBase.EasingModeProperty);
			}
			set
			{
				base.SetValueInternal(EasingFunctionBase.EasingModeProperty, value);
			}
		}

		// Token: 0x060048A9 RID: 18601 RVA: 0x0017901C File Offset: 0x0017761C
		public double Ease(double normalizedTime)
		{
			switch (this.EasingMode)
			{
			case EasingMode.EaseIn:
				return this.EaseInCore(normalizedTime);
			case EasingMode.EaseOut:
				return 1.0 - this.EaseInCore(1.0 - normalizedTime);
			}
			if (normalizedTime >= 0.5)
			{
				return (1.0 - this.EaseInCore((1.0 - normalizedTime) * 2.0)) * 0.5 + 0.5;
			}
			return this.EaseInCore(normalizedTime * 2.0) * 0.5;
		}

		// Token: 0x060048AA RID: 18602
		protected abstract double EaseInCore(double normalizedTime);

		// Token: 0x04002D42 RID: 11586
		public static readonly DependencyProperty EasingModeProperty = DependencyProperty.Register("EasingMode", typeof(EasingMode), typeof(EasingFunctionBase), new PropertyMetadata(EasingMode.EaseOut));
	}
}
