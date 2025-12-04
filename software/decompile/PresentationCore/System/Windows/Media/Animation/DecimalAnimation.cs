using System;
using System.Globalization;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007AC RID: 1964
	public class DecimalAnimation : DecimalAnimationBase
	{
		// Token: 0x06004BD4 RID: 19412 RVA: 0x0018307C File Offset: 0x0018167C
		static DecimalAnimation()
		{
			Type typeFromHandle = typeof(decimal?);
			Type typeFromHandle2 = typeof(DecimalAnimation);
			PropertyChangedCallback propertyChangedCallback = new PropertyChangedCallback(DecimalAnimation.AnimationFunction_Changed);
			ValidateValueCallback validateValueCallback = new ValidateValueCallback(DecimalAnimation.ValidateFromToOrByValue);
			DecimalAnimation.FromProperty = DependencyProperty.Register("From", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			DecimalAnimation.ToProperty = DependencyProperty.Register("To", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			DecimalAnimation.ByProperty = DependencyProperty.Register("By", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			DecimalAnimation.EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeFromHandle2);
		}

		// Token: 0x06004BD5 RID: 19413 RVA: 0x0018311E File Offset: 0x0018171E
		public DecimalAnimation()
		{
		}

		// Token: 0x06004BD6 RID: 19414 RVA: 0x00183126 File Offset: 0x00181726
		public DecimalAnimation(decimal toValue, Duration duration) : this()
		{
			this.To = new decimal?(toValue);
			base.Duration = duration;
		}

		// Token: 0x06004BD7 RID: 19415 RVA: 0x00183141 File Offset: 0x00181741
		public DecimalAnimation(decimal toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.To = new decimal?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06004BD8 RID: 19416 RVA: 0x00183163 File Offset: 0x00181763
		public DecimalAnimation(decimal fromValue, decimal toValue, Duration duration) : this()
		{
			this.From = new decimal?(fromValue);
			this.To = new decimal?(toValue);
			base.Duration = duration;
		}

		// Token: 0x06004BD9 RID: 19417 RVA: 0x0018318A File Offset: 0x0018178A
		public DecimalAnimation(decimal fromValue, decimal toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.From = new decimal?(fromValue);
			this.To = new decimal?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06004BDA RID: 19418 RVA: 0x001831B9 File Offset: 0x001817B9
		public new DecimalAnimation Clone()
		{
			return (DecimalAnimation)base.Clone();
		}

		// Token: 0x06004BDB RID: 19419 RVA: 0x001831C6 File Offset: 0x001817C6
		protected override Freezable CreateInstanceCore()
		{
			return new DecimalAnimation();
		}

		// Token: 0x06004BDC RID: 19420 RVA: 0x001831D0 File Offset: 0x001817D0
		protected override decimal GetCurrentValueCore(decimal defaultOriginValue, decimal defaultDestinationValue, AnimationClock animationClock)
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
			decimal num2 = 0m;
			decimal num3 = 0m;
			decimal value = 0m;
			decimal value2 = 0m;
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
				num3 = AnimatedTypeHelpers.AddDecimal(this._keyValues[0], this._keyValues[1]);
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			}
			if (flag && !AnimatedTypeHelpers.IsValidAnimationValueDecimal(defaultOriginValue))
			{
				throw new InvalidOperationException(SR.Get("Animation_Invalid_DefaultValue", new object[]
				{
					base.GetType(),
					"origin",
					defaultOriginValue.ToString(CultureInfo.InvariantCulture)
				}));
			}
			if (flag2 && !AnimatedTypeHelpers.IsValidAnimationValueDecimal(defaultDestinationValue))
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
					value = AnimatedTypeHelpers.ScaleDecimal(AnimatedTypeHelpers.SubtractDecimal(num3, num2), num4);
				}
			}
			return AnimatedTypeHelpers.AddDecimal(value2, AnimatedTypeHelpers.AddDecimal(value, AnimatedTypeHelpers.InterpolateDecimal(num2, num3, num)));
		}

		// Token: 0x06004BDD RID: 19421 RVA: 0x00183408 File Offset: 0x00181A08
		private void ValidateAnimationFunction()
		{
			this._animationType = AnimationType.Automatic;
			this._keyValues = null;
			if (this.From != null)
			{
				if (this.To != null)
				{
					this._animationType = AnimationType.FromTo;
					this._keyValues = new decimal[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.To.Value;
				}
				else if (this.By != null)
				{
					this._animationType = AnimationType.FromBy;
					this._keyValues = new decimal[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.By.Value;
				}
				else
				{
					this._animationType = AnimationType.From;
					this._keyValues = new decimal[1];
					this._keyValues[0] = this.From.Value;
				}
			}
			else if (this.To != null)
			{
				this._animationType = AnimationType.To;
				this._keyValues = new decimal[1];
				this._keyValues[0] = this.To.Value;
			}
			else if (this.By != null)
			{
				this._animationType = AnimationType.By;
				this._keyValues = new decimal[1];
				this._keyValues[0] = this.By.Value;
			}
			this._isAnimationFunctionValid = true;
		}

		// Token: 0x06004BDE RID: 19422 RVA: 0x001835A0 File Offset: 0x00181BA0
		private static void AnimationFunction_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			DecimalAnimation decimalAnimation = (DecimalAnimation)d;
			decimalAnimation._isAnimationFunctionValid = false;
			decimalAnimation.PropertyChanged(e.Property);
		}

		// Token: 0x06004BDF RID: 19423 RVA: 0x001835BC File Offset: 0x00181BBC
		private static bool ValidateFromToOrByValue(object value)
		{
			decimal? num = (decimal?)value;
			return num == null || AnimatedTypeHelpers.IsValidAnimationValueDecimal(num.Value);
		}

		// Token: 0x1700102D RID: 4141
		// (get) Token: 0x06004BE0 RID: 19424 RVA: 0x001835E7 File Offset: 0x00181BE7
		// (set) Token: 0x06004BE1 RID: 19425 RVA: 0x001835F9 File Offset: 0x00181BF9
		public decimal? From
		{
			get
			{
				return (decimal?)base.GetValue(DecimalAnimation.FromProperty);
			}
			set
			{
				base.SetValueInternal(DecimalAnimation.FromProperty, value);
			}
		}

		// Token: 0x1700102E RID: 4142
		// (get) Token: 0x06004BE2 RID: 19426 RVA: 0x0018360C File Offset: 0x00181C0C
		// (set) Token: 0x06004BE3 RID: 19427 RVA: 0x0018361E File Offset: 0x00181C1E
		public decimal? To
		{
			get
			{
				return (decimal?)base.GetValue(DecimalAnimation.ToProperty);
			}
			set
			{
				base.SetValueInternal(DecimalAnimation.ToProperty, value);
			}
		}

		// Token: 0x1700102F RID: 4143
		// (get) Token: 0x06004BE4 RID: 19428 RVA: 0x00183631 File Offset: 0x00181C31
		// (set) Token: 0x06004BE5 RID: 19429 RVA: 0x00183643 File Offset: 0x00181C43
		public decimal? By
		{
			get
			{
				return (decimal?)base.GetValue(DecimalAnimation.ByProperty);
			}
			set
			{
				base.SetValueInternal(DecimalAnimation.ByProperty, value);
			}
		}

		// Token: 0x17001030 RID: 4144
		// (get) Token: 0x06004BE6 RID: 19430 RVA: 0x00183656 File Offset: 0x00181C56
		// (set) Token: 0x06004BE7 RID: 19431 RVA: 0x00183668 File Offset: 0x00181C68
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(DecimalAnimation.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(DecimalAnimation.EasingFunctionProperty, value);
			}
		}

		// Token: 0x17001031 RID: 4145
		// (get) Token: 0x06004BE8 RID: 19432 RVA: 0x0017C9AC File Offset: 0x0017AFAC
		// (set) Token: 0x06004BE9 RID: 19433 RVA: 0x0017DD9A File Offset: 0x0017C39A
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

		// Token: 0x17001032 RID: 4146
		// (get) Token: 0x06004BEA RID: 19434 RVA: 0x0017C9CC File Offset: 0x0017AFCC
		// (set) Token: 0x06004BEB RID: 19435 RVA: 0x0017DDAD File Offset: 0x0017C3AD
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

		// Token: 0x04002E01 RID: 11777
		private decimal[] _keyValues;

		// Token: 0x04002E02 RID: 11778
		private AnimationType _animationType;

		// Token: 0x04002E03 RID: 11779
		private bool _isAnimationFunctionValid;

		// Token: 0x04002E04 RID: 11780
		public static readonly DependencyProperty FromProperty;

		// Token: 0x04002E05 RID: 11781
		public static readonly DependencyProperty ToProperty;

		// Token: 0x04002E06 RID: 11782
		public static readonly DependencyProperty ByProperty;

		// Token: 0x04002E07 RID: 11783
		public static readonly DependencyProperty EasingFunctionProperty;
	}
}
