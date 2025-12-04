using System;
using System.Globalization;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007D6 RID: 2006
	public class DoubleAnimation : DoubleAnimationBase
	{
		// Token: 0x06004D5B RID: 19803 RVA: 0x00185BCC File Offset: 0x001841CC
		static DoubleAnimation()
		{
			Type typeFromHandle = typeof(double?);
			Type typeFromHandle2 = typeof(DoubleAnimation);
			PropertyChangedCallback propertyChangedCallback = new PropertyChangedCallback(DoubleAnimation.AnimationFunction_Changed);
			ValidateValueCallback validateValueCallback = new ValidateValueCallback(DoubleAnimation.ValidateFromToOrByValue);
			DoubleAnimation.FromProperty = DependencyProperty.Register("From", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			DoubleAnimation.ToProperty = DependencyProperty.Register("To", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			DoubleAnimation.ByProperty = DependencyProperty.Register("By", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			DoubleAnimation.EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeFromHandle2);
		}

		// Token: 0x06004D5C RID: 19804 RVA: 0x0017C846 File Offset: 0x0017AE46
		public DoubleAnimation()
		{
		}

		// Token: 0x06004D5D RID: 19805 RVA: 0x00185C6E File Offset: 0x0018426E
		public DoubleAnimation(double toValue, Duration duration) : this()
		{
			this.To = new double?(toValue);
			base.Duration = duration;
		}

		// Token: 0x06004D5E RID: 19806 RVA: 0x00185C89 File Offset: 0x00184289
		public DoubleAnimation(double toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.To = new double?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06004D5F RID: 19807 RVA: 0x00185CAB File Offset: 0x001842AB
		public DoubleAnimation(double fromValue, double toValue, Duration duration) : this()
		{
			this.From = new double?(fromValue);
			this.To = new double?(toValue);
			base.Duration = duration;
		}

		// Token: 0x06004D60 RID: 19808 RVA: 0x00185CD2 File Offset: 0x001842D2
		public DoubleAnimation(double fromValue, double toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.From = new double?(fromValue);
			this.To = new double?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06004D61 RID: 19809 RVA: 0x00185D01 File Offset: 0x00184301
		public new DoubleAnimation Clone()
		{
			return (DoubleAnimation)base.Clone();
		}

		// Token: 0x06004D62 RID: 19810 RVA: 0x00185D0E File Offset: 0x0018430E
		protected override Freezable CreateInstanceCore()
		{
			return new DoubleAnimation();
		}

		// Token: 0x06004D63 RID: 19811 RVA: 0x00185D18 File Offset: 0x00184318
		protected override double GetCurrentValueCore(double defaultOriginValue, double defaultDestinationValue, AnimationClock animationClock)
		{
			if (!this._isAnimationFunctionValid)
			{
				this.ValidateAnimationFunction();
			}
			double num = animationClock.CurrentProgress.Value;
			IEasingFunction easingFunction = this.EasingFunction;
			if (easingFunction != null)
			{
				num = easingFunction.Ease(num);
			}
			double num2 = 0.0;
			double num3 = 0.0;
			double value = 0.0;
			double value2 = 0.0;
			bool flag = false;
			bool flag2 = false;
			switch (this._animationType)
			{
			case AnimationType.Automatic:
				num2 = defaultOriginValue;
				num3 = defaultDestinationValue;
				flag = true;
				flag2 = true;
				break;
			case AnimationType.From:
				num2 = this._keyValues[0];
				num3 = defaultDestinationValue;
				flag2 = true;
				break;
			case AnimationType.To:
				num2 = defaultOriginValue;
				num3 = this._keyValues[0];
				flag = true;
				break;
			case AnimationType.By:
				num3 = this._keyValues[0];
				value2 = defaultOriginValue;
				flag = true;
				break;
			case AnimationType.FromTo:
				num2 = this._keyValues[0];
				num3 = this._keyValues[1];
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			case AnimationType.FromBy:
				num2 = this._keyValues[0];
				num3 = AnimatedTypeHelpers.AddDouble(this._keyValues[0], this._keyValues[1]);
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			}
			if (flag && !AnimatedTypeHelpers.IsValidAnimationValueDouble(defaultOriginValue))
			{
				throw new InvalidOperationException(SR.Get("Animation_Invalid_DefaultValue", new object[]
				{
					base.GetType(),
					"origin",
					defaultOriginValue.ToString(CultureInfo.InvariantCulture)
				}));
			}
			if (flag2 && !AnimatedTypeHelpers.IsValidAnimationValueDouble(defaultDestinationValue))
			{
				throw new InvalidOperationException(SR.Get("Animation_Invalid_DefaultValue", new object[]
				{
					base.GetType(),
					"destination",
					defaultDestinationValue.ToString(CultureInfo.InvariantCulture)
				}));
			}
			if (this.IsCumulative)
			{
				double num4 = (double)(animationClock.CurrentIteration - 1).Value;
				if (num4 > 0.0)
				{
					value = AnimatedTypeHelpers.ScaleDouble(AnimatedTypeHelpers.SubtractDouble(num3, num2), num4);
				}
			}
			return AnimatedTypeHelpers.AddDouble(value2, AnimatedTypeHelpers.AddDouble(value, AnimatedTypeHelpers.InterpolateDouble(num2, num3, num)));
		}

		// Token: 0x06004D64 RID: 19812 RVA: 0x00185F38 File Offset: 0x00184538
		private void ValidateAnimationFunction()
		{
			this._animationType = AnimationType.Automatic;
			this._keyValues = null;
			if (this.From != null)
			{
				if (this.To != null)
				{
					this._animationType = AnimationType.FromTo;
					this._keyValues = new double[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.To.Value;
				}
				else if (this.By != null)
				{
					this._animationType = AnimationType.FromBy;
					this._keyValues = new double[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.By.Value;
				}
				else
				{
					this._animationType = AnimationType.From;
					this._keyValues = new double[1];
					this._keyValues[0] = this.From.Value;
				}
			}
			else if (this.To != null)
			{
				this._animationType = AnimationType.To;
				this._keyValues = new double[1];
				this._keyValues[0] = this.To.Value;
			}
			else if (this.By != null)
			{
				this._animationType = AnimationType.By;
				this._keyValues = new double[1];
				this._keyValues[0] = this.By.Value;
			}
			this._isAnimationFunctionValid = true;
		}

		// Token: 0x06004D65 RID: 19813 RVA: 0x001860B4 File Offset: 0x001846B4
		private static void AnimationFunction_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			DoubleAnimation doubleAnimation = (DoubleAnimation)d;
			doubleAnimation._isAnimationFunctionValid = false;
			doubleAnimation.PropertyChanged(e.Property);
		}

		// Token: 0x06004D66 RID: 19814 RVA: 0x001860D0 File Offset: 0x001846D0
		private static bool ValidateFromToOrByValue(object value)
		{
			double? num = (double?)value;
			return num == null || AnimatedTypeHelpers.IsValidAnimationValueDouble(num.Value);
		}

		// Token: 0x17001071 RID: 4209
		// (get) Token: 0x06004D67 RID: 19815 RVA: 0x001860FB File Offset: 0x001846FB
		// (set) Token: 0x06004D68 RID: 19816 RVA: 0x0018610D File Offset: 0x0018470D
		public double? From
		{
			get
			{
				return (double?)base.GetValue(DoubleAnimation.FromProperty);
			}
			set
			{
				base.SetValueInternal(DoubleAnimation.FromProperty, value);
			}
		}

		// Token: 0x17001072 RID: 4210
		// (get) Token: 0x06004D69 RID: 19817 RVA: 0x00186120 File Offset: 0x00184720
		// (set) Token: 0x06004D6A RID: 19818 RVA: 0x00186132 File Offset: 0x00184732
		public double? To
		{
			get
			{
				return (double?)base.GetValue(DoubleAnimation.ToProperty);
			}
			set
			{
				base.SetValueInternal(DoubleAnimation.ToProperty, value);
			}
		}

		// Token: 0x17001073 RID: 4211
		// (get) Token: 0x06004D6B RID: 19819 RVA: 0x00186145 File Offset: 0x00184745
		// (set) Token: 0x06004D6C RID: 19820 RVA: 0x00186157 File Offset: 0x00184757
		public double? By
		{
			get
			{
				return (double?)base.GetValue(DoubleAnimation.ByProperty);
			}
			set
			{
				base.SetValueInternal(DoubleAnimation.ByProperty, value);
			}
		}

		// Token: 0x17001074 RID: 4212
		// (get) Token: 0x06004D6D RID: 19821 RVA: 0x0018616A File Offset: 0x0018476A
		// (set) Token: 0x06004D6E RID: 19822 RVA: 0x0018617C File Offset: 0x0018477C
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(DoubleAnimation.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(DoubleAnimation.EasingFunctionProperty, value);
			}
		}

		// Token: 0x17001075 RID: 4213
		// (get) Token: 0x06004D6F RID: 19823 RVA: 0x0017C9AC File Offset: 0x0017AFAC
		// (set) Token: 0x06004D70 RID: 19824 RVA: 0x0017DD9A File Offset: 0x0017C39A
		public bool IsAdditive
		{
			get
			{
				return (bool)base.GetValue(AnimationTimeline.IsAdditiveProperty);
			}
			set
			{
				base.SetValueInternal(AnimationTimeline.IsAdditiveProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x17001076 RID: 4214
		// (get) Token: 0x06004D71 RID: 19825 RVA: 0x0017C9CC File Offset: 0x0017AFCC
		// (set) Token: 0x06004D72 RID: 19826 RVA: 0x0017DDAD File Offset: 0x0017C3AD
		public bool IsCumulative
		{
			get
			{
				return (bool)base.GetValue(AnimationTimeline.IsCumulativeProperty);
			}
			set
			{
				base.SetValueInternal(AnimationTimeline.IsCumulativeProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x04002E2F RID: 11823
		private double[] _keyValues;

		// Token: 0x04002E30 RID: 11824
		private AnimationType _animationType;

		// Token: 0x04002E31 RID: 11825
		private bool _isAnimationFunctionValid;

		// Token: 0x04002E32 RID: 11826
		public static readonly DependencyProperty FromProperty;

		// Token: 0x04002E33 RID: 11827
		public static readonly DependencyProperty ToProperty;

		// Token: 0x04002E34 RID: 11828
		public static readonly DependencyProperty ByProperty;

		// Token: 0x04002E35 RID: 11829
		public static readonly DependencyProperty EasingFunctionProperty;
	}
}
