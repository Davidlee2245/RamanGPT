using System;
using System.Globalization;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200084F RID: 2127
	public class VectorAnimation : VectorAnimationBase
	{
		// Token: 0x060053B7 RID: 21431 RVA: 0x00199850 File Offset: 0x00197E50
		static VectorAnimation()
		{
			Type typeFromHandle = typeof(Vector?);
			Type typeFromHandle2 = typeof(VectorAnimation);
			PropertyChangedCallback propertyChangedCallback = new PropertyChangedCallback(VectorAnimation.AnimationFunction_Changed);
			ValidateValueCallback validateValueCallback = new ValidateValueCallback(VectorAnimation.ValidateFromToOrByValue);
			VectorAnimation.FromProperty = DependencyProperty.Register("From", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			VectorAnimation.ToProperty = DependencyProperty.Register("To", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			VectorAnimation.ByProperty = DependencyProperty.Register("By", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			VectorAnimation.EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeFromHandle2);
		}

		// Token: 0x060053B8 RID: 21432 RVA: 0x001998F2 File Offset: 0x00197EF2
		public VectorAnimation()
		{
		}

		// Token: 0x060053B9 RID: 21433 RVA: 0x001998FA File Offset: 0x00197EFA
		public VectorAnimation(Vector toValue, Duration duration) : this()
		{
			this.To = new Vector?(toValue);
			base.Duration = duration;
		}

		// Token: 0x060053BA RID: 21434 RVA: 0x00199915 File Offset: 0x00197F15
		public VectorAnimation(Vector toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.To = new Vector?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x060053BB RID: 21435 RVA: 0x00199937 File Offset: 0x00197F37
		public VectorAnimation(Vector fromValue, Vector toValue, Duration duration) : this()
		{
			this.From = new Vector?(fromValue);
			this.To = new Vector?(toValue);
			base.Duration = duration;
		}

		// Token: 0x060053BC RID: 21436 RVA: 0x0019995E File Offset: 0x00197F5E
		public VectorAnimation(Vector fromValue, Vector toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.From = new Vector?(fromValue);
			this.To = new Vector?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x060053BD RID: 21437 RVA: 0x0019998D File Offset: 0x00197F8D
		public new VectorAnimation Clone()
		{
			return (VectorAnimation)base.Clone();
		}

		// Token: 0x060053BE RID: 21438 RVA: 0x0019999A File Offset: 0x00197F9A
		protected override Freezable CreateInstanceCore()
		{
			return new VectorAnimation();
		}

		// Token: 0x060053BF RID: 21439 RVA: 0x001999A4 File Offset: 0x00197FA4
		protected override Vector GetCurrentValueCore(Vector defaultOriginValue, Vector defaultDestinationValue, AnimationClock animationClock)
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
			Vector vector = default(Vector);
			Vector vector2 = default(Vector);
			Vector value = default(Vector);
			Vector value2 = default(Vector);
			bool flag = false;
			bool flag2 = false;
			switch (this._animationType)
			{
			case AnimationType.Automatic:
				vector = defaultOriginValue;
				vector2 = defaultDestinationValue;
				flag = true;
				flag2 = true;
				break;
			case AnimationType.From:
				vector = this._keyValues[0];
				vector2 = defaultDestinationValue;
				flag2 = true;
				break;
			case AnimationType.To:
				vector = defaultOriginValue;
				vector2 = this._keyValues[0];
				flag = true;
				break;
			case AnimationType.By:
				vector2 = this._keyValues[0];
				value2 = defaultOriginValue;
				flag = true;
				break;
			case AnimationType.FromTo:
				vector = this._keyValues[0];
				vector2 = this._keyValues[1];
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			case AnimationType.FromBy:
				vector = this._keyValues[0];
				vector2 = AnimatedTypeHelpers.AddVector(this._keyValues[0], this._keyValues[1]);
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			}
			if (flag && !AnimatedTypeHelpers.IsValidAnimationValueVector(defaultOriginValue))
			{
				throw new InvalidOperationException(SR.Get("Animation_Invalid_DefaultValue", new object[]
				{
					base.GetType(),
					"origin",
					defaultOriginValue.ToString(CultureInfo.InvariantCulture)
				}));
			}
			if (flag2 && !AnimatedTypeHelpers.IsValidAnimationValueVector(defaultDestinationValue))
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
					value = AnimatedTypeHelpers.ScaleVector(AnimatedTypeHelpers.SubtractVector(vector2, vector), num2);
				}
			}
			return AnimatedTypeHelpers.AddVector(value2, AnimatedTypeHelpers.AddVector(value, AnimatedTypeHelpers.InterpolateVector(vector, vector2, num)));
		}

		// Token: 0x060053C0 RID: 21440 RVA: 0x00199BDC File Offset: 0x001981DC
		private void ValidateAnimationFunction()
		{
			this._animationType = AnimationType.Automatic;
			this._keyValues = null;
			if (this.From != null)
			{
				if (this.To != null)
				{
					this._animationType = AnimationType.FromTo;
					this._keyValues = new Vector[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.To.Value;
				}
				else if (this.By != null)
				{
					this._animationType = AnimationType.FromBy;
					this._keyValues = new Vector[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.By.Value;
				}
				else
				{
					this._animationType = AnimationType.From;
					this._keyValues = new Vector[1];
					this._keyValues[0] = this.From.Value;
				}
			}
			else if (this.To != null)
			{
				this._animationType = AnimationType.To;
				this._keyValues = new Vector[1];
				this._keyValues[0] = this.To.Value;
			}
			else if (this.By != null)
			{
				this._animationType = AnimationType.By;
				this._keyValues = new Vector[1];
				this._keyValues[0] = this.By.Value;
			}
			this._isAnimationFunctionValid = true;
		}

		// Token: 0x060053C1 RID: 21441 RVA: 0x00199D74 File Offset: 0x00198374
		private static void AnimationFunction_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			VectorAnimation vectorAnimation = (VectorAnimation)d;
			vectorAnimation._isAnimationFunctionValid = false;
			vectorAnimation.PropertyChanged(e.Property);
		}

		// Token: 0x060053C2 RID: 21442 RVA: 0x00199D90 File Offset: 0x00198390
		private static bool ValidateFromToOrByValue(object value)
		{
			Vector? vector = (Vector?)value;
			return vector == null || AnimatedTypeHelpers.IsValidAnimationValueVector(vector.Value);
		}

		// Token: 0x1700119B RID: 4507
		// (get) Token: 0x060053C3 RID: 21443 RVA: 0x00199DBB File Offset: 0x001983BB
		// (set) Token: 0x060053C4 RID: 21444 RVA: 0x00199DCD File Offset: 0x001983CD
		public Vector? From
		{
			get
			{
				return (Vector?)base.GetValue(VectorAnimation.FromProperty);
			}
			set
			{
				base.SetValueInternal(VectorAnimation.FromProperty, value);
			}
		}

		// Token: 0x1700119C RID: 4508
		// (get) Token: 0x060053C5 RID: 21445 RVA: 0x00199DE0 File Offset: 0x001983E0
		// (set) Token: 0x060053C6 RID: 21446 RVA: 0x00199DF2 File Offset: 0x001983F2
		public Vector? To
		{
			get
			{
				return (Vector?)base.GetValue(VectorAnimation.ToProperty);
			}
			set
			{
				base.SetValueInternal(VectorAnimation.ToProperty, value);
			}
		}

		// Token: 0x1700119D RID: 4509
		// (get) Token: 0x060053C7 RID: 21447 RVA: 0x00199E05 File Offset: 0x00198405
		// (set) Token: 0x060053C8 RID: 21448 RVA: 0x00199E17 File Offset: 0x00198417
		public Vector? By
		{
			get
			{
				return (Vector?)base.GetValue(VectorAnimation.ByProperty);
			}
			set
			{
				base.SetValueInternal(VectorAnimation.ByProperty, value);
			}
		}

		// Token: 0x1700119E RID: 4510
		// (get) Token: 0x060053C9 RID: 21449 RVA: 0x00199E2A File Offset: 0x0019842A
		// (set) Token: 0x060053CA RID: 21450 RVA: 0x00199E3C File Offset: 0x0019843C
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(VectorAnimation.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(VectorAnimation.EasingFunctionProperty, value);
			}
		}

		// Token: 0x1700119F RID: 4511
		// (get) Token: 0x060053CB RID: 21451 RVA: 0x0017C9AC File Offset: 0x0017AFAC
		// (set) Token: 0x060053CC RID: 21452 RVA: 0x0017DD9A File Offset: 0x0017C39A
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

		// Token: 0x170011A0 RID: 4512
		// (get) Token: 0x060053CD RID: 21453 RVA: 0x0017C9CC File Offset: 0x0017AFCC
		// (set) Token: 0x060053CE RID: 21454 RVA: 0x0017DDAD File Offset: 0x0017C3AD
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

		// Token: 0x04002F1F RID: 12063
		private Vector[] _keyValues;

		// Token: 0x04002F20 RID: 12064
		private AnimationType _animationType;

		// Token: 0x04002F21 RID: 12065
		private bool _isAnimationFunctionValid;

		// Token: 0x04002F22 RID: 12066
		public static readonly DependencyProperty FromProperty;

		// Token: 0x04002F23 RID: 12067
		public static readonly DependencyProperty ToProperty;

		// Token: 0x04002F24 RID: 12068
		public static readonly DependencyProperty ByProperty;

		// Token: 0x04002F25 RID: 12069
		public static readonly DependencyProperty EasingFunctionProperty;
	}
}
