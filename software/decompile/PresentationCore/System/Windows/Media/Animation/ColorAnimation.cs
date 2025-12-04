using System;
using System.Globalization;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007A5 RID: 1957
	public class ColorAnimation : ColorAnimationBase
	{
		// Token: 0x06004B6A RID: 19306 RVA: 0x00181A60 File Offset: 0x00180060
		static ColorAnimation()
		{
			Type typeFromHandle = typeof(Color?);
			Type typeFromHandle2 = typeof(ColorAnimation);
			PropertyChangedCallback propertyChangedCallback = new PropertyChangedCallback(ColorAnimation.AnimationFunction_Changed);
			ValidateValueCallback validateValueCallback = new ValidateValueCallback(ColorAnimation.ValidateFromToOrByValue);
			ColorAnimation.FromProperty = DependencyProperty.Register("From", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			ColorAnimation.ToProperty = DependencyProperty.Register("To", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			ColorAnimation.ByProperty = DependencyProperty.Register("By", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			ColorAnimation.EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeFromHandle2);
		}

		// Token: 0x06004B6B RID: 19307 RVA: 0x00181B02 File Offset: 0x00180102
		public ColorAnimation()
		{
		}

		// Token: 0x06004B6C RID: 19308 RVA: 0x00181B0A File Offset: 0x0018010A
		public ColorAnimation(Color toValue, Duration duration) : this()
		{
			this.To = new Color?(toValue);
			base.Duration = duration;
		}

		// Token: 0x06004B6D RID: 19309 RVA: 0x00181B25 File Offset: 0x00180125
		public ColorAnimation(Color toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.To = new Color?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06004B6E RID: 19310 RVA: 0x00181B47 File Offset: 0x00180147
		public ColorAnimation(Color fromValue, Color toValue, Duration duration) : this()
		{
			this.From = new Color?(fromValue);
			this.To = new Color?(toValue);
			base.Duration = duration;
		}

		// Token: 0x06004B6F RID: 19311 RVA: 0x00181B6E File Offset: 0x0018016E
		public ColorAnimation(Color fromValue, Color toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.From = new Color?(fromValue);
			this.To = new Color?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06004B70 RID: 19312 RVA: 0x00181B9D File Offset: 0x0018019D
		public new ColorAnimation Clone()
		{
			return (ColorAnimation)base.Clone();
		}

		// Token: 0x06004B71 RID: 19313 RVA: 0x00181BAA File Offset: 0x001801AA
		protected override Freezable CreateInstanceCore()
		{
			return new ColorAnimation();
		}

		// Token: 0x06004B72 RID: 19314 RVA: 0x00181BB4 File Offset: 0x001801B4
		protected override Color GetCurrentValueCore(Color defaultOriginValue, Color defaultDestinationValue, AnimationClock animationClock)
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
			Color color = default(Color);
			Color color2 = default(Color);
			Color value = default(Color);
			Color value2 = default(Color);
			bool flag = false;
			bool flag2 = false;
			switch (this._animationType)
			{
			case AnimationType.Automatic:
				color = defaultOriginValue;
				color2 = defaultDestinationValue;
				flag = true;
				flag2 = true;
				break;
			case AnimationType.From:
				color = this._keyValues[0];
				color2 = defaultDestinationValue;
				flag2 = true;
				break;
			case AnimationType.To:
				color = defaultOriginValue;
				color2 = this._keyValues[0];
				flag = true;
				break;
			case AnimationType.By:
				color2 = this._keyValues[0];
				value2 = defaultOriginValue;
				flag = true;
				break;
			case AnimationType.FromTo:
				color = this._keyValues[0];
				color2 = this._keyValues[1];
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			case AnimationType.FromBy:
				color = this._keyValues[0];
				color2 = AnimatedTypeHelpers.AddColor(this._keyValues[0], this._keyValues[1]);
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			}
			if (flag && !AnimatedTypeHelpers.IsValidAnimationValueColor(defaultOriginValue))
			{
				throw new InvalidOperationException(SR.Get("Animation_Invalid_DefaultValue", new object[]
				{
					base.GetType(),
					"origin",
					defaultOriginValue.ToString(CultureInfo.InvariantCulture)
				}));
			}
			if (flag2 && !AnimatedTypeHelpers.IsValidAnimationValueColor(defaultDestinationValue))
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
				double num2 = (double)(animationClock.CurrentIteration - 1).Value;
				if (num2 > 0.0)
				{
					value = AnimatedTypeHelpers.ScaleColor(AnimatedTypeHelpers.SubtractColor(color2, color), num2);
				}
			}
			return AnimatedTypeHelpers.AddColor(value2, AnimatedTypeHelpers.AddColor(value, AnimatedTypeHelpers.InterpolateColor(color, color2, num)));
		}

		// Token: 0x06004B73 RID: 19315 RVA: 0x00181DEC File Offset: 0x001803EC
		private void ValidateAnimationFunction()
		{
			this._animationType = AnimationType.Automatic;
			this._keyValues = null;
			if (this.From != null)
			{
				if (this.To != null)
				{
					this._animationType = AnimationType.FromTo;
					this._keyValues = new Color[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.To.Value;
				}
				else if (this.By != null)
				{
					this._animationType = AnimationType.FromBy;
					this._keyValues = new Color[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.By.Value;
				}
				else
				{
					this._animationType = AnimationType.From;
					this._keyValues = new Color[1];
					this._keyValues[0] = this.From.Value;
				}
			}
			else if (this.To != null)
			{
				this._animationType = AnimationType.To;
				this._keyValues = new Color[1];
				this._keyValues[0] = this.To.Value;
			}
			else if (this.By != null)
			{
				this._animationType = AnimationType.By;
				this._keyValues = new Color[1];
				this._keyValues[0] = this.By.Value;
			}
			this._isAnimationFunctionValid = true;
		}

		// Token: 0x06004B74 RID: 19316 RVA: 0x00181F84 File Offset: 0x00180584
		private static void AnimationFunction_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ColorAnimation colorAnimation = (ColorAnimation)d;
			colorAnimation._isAnimationFunctionValid = false;
			colorAnimation.PropertyChanged(e.Property);
		}

		// Token: 0x06004B75 RID: 19317 RVA: 0x00181FA0 File Offset: 0x001805A0
		private static bool ValidateFromToOrByValue(object value)
		{
			Color? color = (Color?)value;
			return color == null || AnimatedTypeHelpers.IsValidAnimationValueColor(color.Value);
		}

		// Token: 0x17001016 RID: 4118
		// (get) Token: 0x06004B76 RID: 19318 RVA: 0x00181FCB File Offset: 0x001805CB
		// (set) Token: 0x06004B77 RID: 19319 RVA: 0x00181FDD File Offset: 0x001805DD
		public Color? From
		{
			get
			{
				return (Color?)base.GetValue(ColorAnimation.FromProperty);
			}
			set
			{
				base.SetValueInternal(ColorAnimation.FromProperty, value);
			}
		}

		// Token: 0x17001017 RID: 4119
		// (get) Token: 0x06004B78 RID: 19320 RVA: 0x00181FF0 File Offset: 0x001805F0
		// (set) Token: 0x06004B79 RID: 19321 RVA: 0x00182002 File Offset: 0x00180602
		public Color? To
		{
			get
			{
				return (Color?)base.GetValue(ColorAnimation.ToProperty);
			}
			set
			{
				base.SetValueInternal(ColorAnimation.ToProperty, value);
			}
		}

		// Token: 0x17001018 RID: 4120
		// (get) Token: 0x06004B7A RID: 19322 RVA: 0x00182015 File Offset: 0x00180615
		// (set) Token: 0x06004B7B RID: 19323 RVA: 0x00182027 File Offset: 0x00180627
		public Color? By
		{
			get
			{
				return (Color?)base.GetValue(ColorAnimation.ByProperty);
			}
			set
			{
				base.SetValueInternal(ColorAnimation.ByProperty, value);
			}
		}

		// Token: 0x17001019 RID: 4121
		// (get) Token: 0x06004B7C RID: 19324 RVA: 0x0018203A File Offset: 0x0018063A
		// (set) Token: 0x06004B7D RID: 19325 RVA: 0x0018204C File Offset: 0x0018064C
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(ColorAnimation.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(ColorAnimation.EasingFunctionProperty, value);
			}
		}

		// Token: 0x1700101A RID: 4122
		// (get) Token: 0x06004B7E RID: 19326 RVA: 0x0017C9AC File Offset: 0x0017AFAC
		// (set) Token: 0x06004B7F RID: 19327 RVA: 0x0017DD9A File Offset: 0x0017C39A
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

		// Token: 0x1700101B RID: 4123
		// (get) Token: 0x06004B80 RID: 19328 RVA: 0x0017C9CC File Offset: 0x0017AFCC
		// (set) Token: 0x06004B81 RID: 19329 RVA: 0x0017DDAD File Offset: 0x0017C3AD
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

		// Token: 0x04002DEE RID: 11758
		private Color[] _keyValues;

		// Token: 0x04002DEF RID: 11759
		private AnimationType _animationType;

		// Token: 0x04002DF0 RID: 11760
		private bool _isAnimationFunctionValid;

		// Token: 0x04002DF1 RID: 11761
		public static readonly DependencyProperty FromProperty;

		// Token: 0x04002DF2 RID: 11762
		public static readonly DependencyProperty ToProperty;

		// Token: 0x04002DF3 RID: 11763
		public static readonly DependencyProperty ByProperty;

		// Token: 0x04002DF4 RID: 11764
		public static readonly DependencyProperty EasingFunctionProperty;
	}
}
