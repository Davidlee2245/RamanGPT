using System;
using System.Globalization;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200082A RID: 2090
	public class SingleAnimation : SingleAnimationBase
	{
		// Token: 0x060051CE RID: 20942 RVA: 0x00193B4C File Offset: 0x0019214C
		static SingleAnimation()
		{
			Type typeFromHandle = typeof(float?);
			Type typeFromHandle2 = typeof(SingleAnimation);
			PropertyChangedCallback propertyChangedCallback = new PropertyChangedCallback(SingleAnimation.AnimationFunction_Changed);
			ValidateValueCallback validateValueCallback = new ValidateValueCallback(SingleAnimation.ValidateFromToOrByValue);
			SingleAnimation.FromProperty = DependencyProperty.Register("From", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			SingleAnimation.ToProperty = DependencyProperty.Register("To", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			SingleAnimation.ByProperty = DependencyProperty.Register("By", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			SingleAnimation.EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeFromHandle2);
		}

		// Token: 0x060051CF RID: 20943 RVA: 0x00193BEE File Offset: 0x001921EE
		public SingleAnimation()
		{
		}

		// Token: 0x060051D0 RID: 20944 RVA: 0x00193BF6 File Offset: 0x001921F6
		public SingleAnimation(float toValue, Duration duration) : this()
		{
			this.To = new float?(toValue);
			base.Duration = duration;
		}

		// Token: 0x060051D1 RID: 20945 RVA: 0x00193C11 File Offset: 0x00192211
		public SingleAnimation(float toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.To = new float?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x060051D2 RID: 20946 RVA: 0x00193C33 File Offset: 0x00192233
		public SingleAnimation(float fromValue, float toValue, Duration duration) : this()
		{
			this.From = new float?(fromValue);
			this.To = new float?(toValue);
			base.Duration = duration;
		}

		// Token: 0x060051D3 RID: 20947 RVA: 0x00193C5A File Offset: 0x0019225A
		public SingleAnimation(float fromValue, float toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.From = new float?(fromValue);
			this.To = new float?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x060051D4 RID: 20948 RVA: 0x00193C89 File Offset: 0x00192289
		public new SingleAnimation Clone()
		{
			return (SingleAnimation)base.Clone();
		}

		// Token: 0x060051D5 RID: 20949 RVA: 0x00193C96 File Offset: 0x00192296
		protected override Freezable CreateInstanceCore()
		{
			return new SingleAnimation();
		}

		// Token: 0x060051D6 RID: 20950 RVA: 0x00193CA0 File Offset: 0x001922A0
		protected override float GetCurrentValueCore(float defaultOriginValue, float defaultDestinationValue, AnimationClock animationClock)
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
			float num2 = 0f;
			float num3 = 0f;
			float value = 0f;
			float value2 = 0f;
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
				num3 = AnimatedTypeHelpers.AddSingle(this._keyValues[0], this._keyValues[1]);
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			}
			if (flag && !AnimatedTypeHelpers.IsValidAnimationValueSingle(defaultOriginValue))
			{
				throw new InvalidOperationException(SR.Get("Animation_Invalid_DefaultValue", new object[]
				{
					base.GetType(),
					"origin",
					defaultOriginValue.ToString(CultureInfo.InvariantCulture)
				}));
			}
			if (flag2 && !AnimatedTypeHelpers.IsValidAnimationValueSingle(defaultDestinationValue))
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
					value = AnimatedTypeHelpers.ScaleSingle(AnimatedTypeHelpers.SubtractSingle(num3, num2), num4);
				}
			}
			return AnimatedTypeHelpers.AddSingle(value2, AnimatedTypeHelpers.AddSingle(value, AnimatedTypeHelpers.InterpolateSingle(num2, num3, num)));
		}

		// Token: 0x060051D7 RID: 20951 RVA: 0x00193EB0 File Offset: 0x001924B0
		private void ValidateAnimationFunction()
		{
			this._animationType = AnimationType.Automatic;
			this._keyValues = null;
			if (this.From != null)
			{
				if (this.To != null)
				{
					this._animationType = AnimationType.FromTo;
					this._keyValues = new float[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.To.Value;
				}
				else if (this.By != null)
				{
					this._animationType = AnimationType.FromBy;
					this._keyValues = new float[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.By.Value;
				}
				else
				{
					this._animationType = AnimationType.From;
					this._keyValues = new float[1];
					this._keyValues[0] = this.From.Value;
				}
			}
			else if (this.To != null)
			{
				this._animationType = AnimationType.To;
				this._keyValues = new float[1];
				this._keyValues[0] = this.To.Value;
			}
			else if (this.By != null)
			{
				this._animationType = AnimationType.By;
				this._keyValues = new float[1];
				this._keyValues[0] = this.By.Value;
			}
			this._isAnimationFunctionValid = true;
		}

		// Token: 0x060051D8 RID: 20952 RVA: 0x0019402C File Offset: 0x0019262C
		private static void AnimationFunction_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			SingleAnimation singleAnimation = (SingleAnimation)d;
			singleAnimation._isAnimationFunctionValid = false;
			singleAnimation.PropertyChanged(e.Property);
		}

		// Token: 0x060051D9 RID: 20953 RVA: 0x00194048 File Offset: 0x00192648
		private static bool ValidateFromToOrByValue(object value)
		{
			float? num = (float?)value;
			return num == null || AnimatedTypeHelpers.IsValidAnimationValueSingle(num.Value);
		}

		// Token: 0x17001142 RID: 4418
		// (get) Token: 0x060051DA RID: 20954 RVA: 0x00194073 File Offset: 0x00192673
		// (set) Token: 0x060051DB RID: 20955 RVA: 0x00194085 File Offset: 0x00192685
		public float? From
		{
			get
			{
				return (float?)base.GetValue(SingleAnimation.FromProperty);
			}
			set
			{
				base.SetValueInternal(SingleAnimation.FromProperty, value);
			}
		}

		// Token: 0x17001143 RID: 4419
		// (get) Token: 0x060051DC RID: 20956 RVA: 0x00194098 File Offset: 0x00192698
		// (set) Token: 0x060051DD RID: 20957 RVA: 0x001940AA File Offset: 0x001926AA
		public float? To
		{
			get
			{
				return (float?)base.GetValue(SingleAnimation.ToProperty);
			}
			set
			{
				base.SetValueInternal(SingleAnimation.ToProperty, value);
			}
		}

		// Token: 0x17001144 RID: 4420
		// (get) Token: 0x060051DE RID: 20958 RVA: 0x001940BD File Offset: 0x001926BD
		// (set) Token: 0x060051DF RID: 20959 RVA: 0x001940CF File Offset: 0x001926CF
		public float? By
		{
			get
			{
				return (float?)base.GetValue(SingleAnimation.ByProperty);
			}
			set
			{
				base.SetValueInternal(SingleAnimation.ByProperty, value);
			}
		}

		// Token: 0x17001145 RID: 4421
		// (get) Token: 0x060051E0 RID: 20960 RVA: 0x001940E2 File Offset: 0x001926E2
		// (set) Token: 0x060051E1 RID: 20961 RVA: 0x001940F4 File Offset: 0x001926F4
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(SingleAnimation.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(SingleAnimation.EasingFunctionProperty, value);
			}
		}

		// Token: 0x17001146 RID: 4422
		// (get) Token: 0x060051E2 RID: 20962 RVA: 0x0017C9AC File Offset: 0x0017AFAC
		// (set) Token: 0x060051E3 RID: 20963 RVA: 0x0017DD9A File Offset: 0x0017C39A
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

		// Token: 0x17001147 RID: 4423
		// (get) Token: 0x060051E4 RID: 20964 RVA: 0x0017C9CC File Offset: 0x0017AFCC
		// (set) Token: 0x060051E5 RID: 20965 RVA: 0x0017DDAD File Offset: 0x0017C3AD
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

		// Token: 0x04002ED5 RID: 11989
		private float[] _keyValues;

		// Token: 0x04002ED6 RID: 11990
		private AnimationType _animationType;

		// Token: 0x04002ED7 RID: 11991
		private bool _isAnimationFunctionValid;

		// Token: 0x04002ED8 RID: 11992
		public static readonly DependencyProperty FromProperty;

		// Token: 0x04002ED9 RID: 11993
		public static readonly DependencyProperty ToProperty;

		// Token: 0x04002EDA RID: 11994
		public static readonly DependencyProperty ByProperty;

		// Token: 0x04002EDB RID: 11995
		public static readonly DependencyProperty EasingFunctionProperty;
	}
}
