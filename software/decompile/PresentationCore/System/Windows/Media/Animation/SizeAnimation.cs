using System;
using System.Globalization;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200082F RID: 2095
	public class SizeAnimation : SizeAnimationBase
	{
		// Token: 0x0600522C RID: 21036 RVA: 0x00195004 File Offset: 0x00193604
		static SizeAnimation()
		{
			Type typeFromHandle = typeof(Size?);
			Type typeFromHandle2 = typeof(SizeAnimation);
			PropertyChangedCallback propertyChangedCallback = new PropertyChangedCallback(SizeAnimation.AnimationFunction_Changed);
			ValidateValueCallback validateValueCallback = new ValidateValueCallback(SizeAnimation.ValidateFromToOrByValue);
			SizeAnimation.FromProperty = DependencyProperty.Register("From", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			SizeAnimation.ToProperty = DependencyProperty.Register("To", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			SizeAnimation.ByProperty = DependencyProperty.Register("By", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			SizeAnimation.EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeFromHandle2);
		}

		// Token: 0x0600522D RID: 21037 RVA: 0x001950A6 File Offset: 0x001936A6
		public SizeAnimation()
		{
		}

		// Token: 0x0600522E RID: 21038 RVA: 0x001950AE File Offset: 0x001936AE
		public SizeAnimation(Size toValue, Duration duration) : this()
		{
			this.To = new Size?(toValue);
			base.Duration = duration;
		}

		// Token: 0x0600522F RID: 21039 RVA: 0x001950C9 File Offset: 0x001936C9
		public SizeAnimation(Size toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.To = new Size?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06005230 RID: 21040 RVA: 0x001950EB File Offset: 0x001936EB
		public SizeAnimation(Size fromValue, Size toValue, Duration duration) : this()
		{
			this.From = new Size?(fromValue);
			this.To = new Size?(toValue);
			base.Duration = duration;
		}

		// Token: 0x06005231 RID: 21041 RVA: 0x00195112 File Offset: 0x00193712
		public SizeAnimation(Size fromValue, Size toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.From = new Size?(fromValue);
			this.To = new Size?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06005232 RID: 21042 RVA: 0x00195141 File Offset: 0x00193741
		public new SizeAnimation Clone()
		{
			return (SizeAnimation)base.Clone();
		}

		// Token: 0x06005233 RID: 21043 RVA: 0x0019514E File Offset: 0x0019374E
		protected override Freezable CreateInstanceCore()
		{
			return new SizeAnimation();
		}

		// Token: 0x06005234 RID: 21044 RVA: 0x00195158 File Offset: 0x00193758
		protected override Size GetCurrentValueCore(Size defaultOriginValue, Size defaultDestinationValue, AnimationClock animationClock)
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
			Size size = default(Size);
			Size size2 = default(Size);
			Size value = default(Size);
			Size value2 = default(Size);
			bool flag = false;
			bool flag2 = false;
			switch (this._animationType)
			{
			case AnimationType.Automatic:
				size = defaultOriginValue;
				size2 = defaultDestinationValue;
				flag = true;
				flag2 = true;
				break;
			case AnimationType.From:
				size = this._keyValues[0];
				size2 = defaultDestinationValue;
				flag2 = true;
				break;
			case AnimationType.To:
				size = defaultOriginValue;
				size2 = this._keyValues[0];
				flag = true;
				break;
			case AnimationType.By:
				size2 = this._keyValues[0];
				value2 = defaultOriginValue;
				flag = true;
				break;
			case AnimationType.FromTo:
				size = this._keyValues[0];
				size2 = this._keyValues[1];
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			case AnimationType.FromBy:
				size = this._keyValues[0];
				size2 = AnimatedTypeHelpers.AddSize(this._keyValues[0], this._keyValues[1]);
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			}
			if (flag && !AnimatedTypeHelpers.IsValidAnimationValueSize(defaultOriginValue))
			{
				throw new InvalidOperationException(SR.Get("Animation_Invalid_DefaultValue", new object[]
				{
					base.GetType(),
					"origin",
					defaultOriginValue.ToString(CultureInfo.InvariantCulture)
				}));
			}
			if (flag2 && !AnimatedTypeHelpers.IsValidAnimationValueSize(defaultDestinationValue))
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
					value = AnimatedTypeHelpers.ScaleSize(AnimatedTypeHelpers.SubtractSize(size2, size), num2);
				}
			}
			return AnimatedTypeHelpers.AddSize(value2, AnimatedTypeHelpers.AddSize(value, AnimatedTypeHelpers.InterpolateSize(size, size2, num)));
		}

		// Token: 0x06005235 RID: 21045 RVA: 0x00195390 File Offset: 0x00193990
		private void ValidateAnimationFunction()
		{
			this._animationType = AnimationType.Automatic;
			this._keyValues = null;
			if (this.From != null)
			{
				if (this.To != null)
				{
					this._animationType = AnimationType.FromTo;
					this._keyValues = new Size[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.To.Value;
				}
				else if (this.By != null)
				{
					this._animationType = AnimationType.FromBy;
					this._keyValues = new Size[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.By.Value;
				}
				else
				{
					this._animationType = AnimationType.From;
					this._keyValues = new Size[1];
					this._keyValues[0] = this.From.Value;
				}
			}
			else if (this.To != null)
			{
				this._animationType = AnimationType.To;
				this._keyValues = new Size[1];
				this._keyValues[0] = this.To.Value;
			}
			else if (this.By != null)
			{
				this._animationType = AnimationType.By;
				this._keyValues = new Size[1];
				this._keyValues[0] = this.By.Value;
			}
			this._isAnimationFunctionValid = true;
		}

		// Token: 0x06005236 RID: 21046 RVA: 0x00195528 File Offset: 0x00193B28
		private static void AnimationFunction_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			SizeAnimation sizeAnimation = (SizeAnimation)d;
			sizeAnimation._isAnimationFunctionValid = false;
			sizeAnimation.PropertyChanged(e.Property);
		}

		// Token: 0x06005237 RID: 21047 RVA: 0x00195544 File Offset: 0x00193B44
		private static bool ValidateFromToOrByValue(object value)
		{
			Size? size = (Size?)value;
			return size == null || AnimatedTypeHelpers.IsValidAnimationValueSize(size.Value);
		}

		// Token: 0x17001156 RID: 4438
		// (get) Token: 0x06005238 RID: 21048 RVA: 0x0019556F File Offset: 0x00193B6F
		// (set) Token: 0x06005239 RID: 21049 RVA: 0x00195581 File Offset: 0x00193B81
		public Size? From
		{
			get
			{
				return (Size?)base.GetValue(SizeAnimation.FromProperty);
			}
			set
			{
				base.SetValueInternal(SizeAnimation.FromProperty, value);
			}
		}

		// Token: 0x17001157 RID: 4439
		// (get) Token: 0x0600523A RID: 21050 RVA: 0x00195594 File Offset: 0x00193B94
		// (set) Token: 0x0600523B RID: 21051 RVA: 0x001955A6 File Offset: 0x00193BA6
		public Size? To
		{
			get
			{
				return (Size?)base.GetValue(SizeAnimation.ToProperty);
			}
			set
			{
				base.SetValueInternal(SizeAnimation.ToProperty, value);
			}
		}

		// Token: 0x17001158 RID: 4440
		// (get) Token: 0x0600523C RID: 21052 RVA: 0x001955B9 File Offset: 0x00193BB9
		// (set) Token: 0x0600523D RID: 21053 RVA: 0x001955CB File Offset: 0x00193BCB
		public Size? By
		{
			get
			{
				return (Size?)base.GetValue(SizeAnimation.ByProperty);
			}
			set
			{
				base.SetValueInternal(SizeAnimation.ByProperty, value);
			}
		}

		// Token: 0x17001159 RID: 4441
		// (get) Token: 0x0600523E RID: 21054 RVA: 0x001955DE File Offset: 0x00193BDE
		// (set) Token: 0x0600523F RID: 21055 RVA: 0x001955F0 File Offset: 0x00193BF0
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(SizeAnimation.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(SizeAnimation.EasingFunctionProperty, value);
			}
		}

		// Token: 0x1700115A RID: 4442
		// (get) Token: 0x06005240 RID: 21056 RVA: 0x0017C9AC File Offset: 0x0017AFAC
		// (set) Token: 0x06005241 RID: 21057 RVA: 0x0017DD9A File Offset: 0x0017C39A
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

		// Token: 0x1700115B RID: 4443
		// (get) Token: 0x06005242 RID: 21058 RVA: 0x0017C9CC File Offset: 0x0017AFCC
		// (set) Token: 0x06005243 RID: 21059 RVA: 0x0017DDAD File Offset: 0x0017C3AD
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

		// Token: 0x04002EE3 RID: 12003
		private Size[] _keyValues;

		// Token: 0x04002EE4 RID: 12004
		private AnimationType _animationType;

		// Token: 0x04002EE5 RID: 12005
		private bool _isAnimationFunctionValid;

		// Token: 0x04002EE6 RID: 12006
		public static readonly DependencyProperty FromProperty;

		// Token: 0x04002EE7 RID: 12007
		public static readonly DependencyProperty ToProperty;

		// Token: 0x04002EE8 RID: 12008
		public static readonly DependencyProperty ByProperty;

		// Token: 0x04002EE9 RID: 12009
		public static readonly DependencyProperty EasingFunctionProperty;
	}
}
