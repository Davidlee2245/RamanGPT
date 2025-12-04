using System;
using System.Globalization;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007EF RID: 2031
	public class Int32Animation : Int32AnimationBase
	{
		// Token: 0x06004E98 RID: 20120 RVA: 0x00189198 File Offset: 0x00187798
		static Int32Animation()
		{
			Type typeFromHandle = typeof(int?);
			Type typeFromHandle2 = typeof(Int32Animation);
			PropertyChangedCallback propertyChangedCallback = new PropertyChangedCallback(Int32Animation.AnimationFunction_Changed);
			ValidateValueCallback validateValueCallback = new ValidateValueCallback(Int32Animation.ValidateFromToOrByValue);
			Int32Animation.FromProperty = DependencyProperty.Register("From", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			Int32Animation.ToProperty = DependencyProperty.Register("To", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			Int32Animation.ByProperty = DependencyProperty.Register("By", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			Int32Animation.EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeFromHandle2);
		}

		// Token: 0x06004E99 RID: 20121 RVA: 0x0018923A File Offset: 0x0018783A
		public Int32Animation()
		{
		}

		// Token: 0x06004E9A RID: 20122 RVA: 0x00189242 File Offset: 0x00187842
		public Int32Animation(int toValue, Duration duration) : this()
		{
			this.To = new int?(toValue);
			base.Duration = duration;
		}

		// Token: 0x06004E9B RID: 20123 RVA: 0x0018925D File Offset: 0x0018785D
		public Int32Animation(int toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.To = new int?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06004E9C RID: 20124 RVA: 0x0018927F File Offset: 0x0018787F
		public Int32Animation(int fromValue, int toValue, Duration duration) : this()
		{
			this.From = new int?(fromValue);
			this.To = new int?(toValue);
			base.Duration = duration;
		}

		// Token: 0x06004E9D RID: 20125 RVA: 0x001892A6 File Offset: 0x001878A6
		public Int32Animation(int fromValue, int toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.From = new int?(fromValue);
			this.To = new int?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06004E9E RID: 20126 RVA: 0x001892D5 File Offset: 0x001878D5
		public new Int32Animation Clone()
		{
			return (Int32Animation)base.Clone();
		}

		// Token: 0x06004E9F RID: 20127 RVA: 0x001892E2 File Offset: 0x001878E2
		protected override Freezable CreateInstanceCore()
		{
			return new Int32Animation();
		}

		// Token: 0x06004EA0 RID: 20128 RVA: 0x001892EC File Offset: 0x001878EC
		protected override int GetCurrentValueCore(int defaultOriginValue, int defaultDestinationValue, AnimationClock animationClock)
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
			int num2 = 0;
			int num3 = 0;
			int value = 0;
			int value2 = 0;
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
				num3 = AnimatedTypeHelpers.AddInt32(this._keyValues[0], this._keyValues[1]);
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			}
			if (flag && !AnimatedTypeHelpers.IsValidAnimationValueInt32(defaultOriginValue))
			{
				throw new InvalidOperationException(SR.Get("Animation_Invalid_DefaultValue", new object[]
				{
					base.GetType(),
					"origin",
					defaultOriginValue.ToString(CultureInfo.InvariantCulture)
				}));
			}
			if (flag2 && !AnimatedTypeHelpers.IsValidAnimationValueInt32(defaultDestinationValue))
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
					value = AnimatedTypeHelpers.ScaleInt32(AnimatedTypeHelpers.SubtractInt32(num3, num2), num4);
				}
			}
			return AnimatedTypeHelpers.AddInt32(value2, AnimatedTypeHelpers.AddInt32(value, AnimatedTypeHelpers.InterpolateInt32(num2, num3, num)));
		}

		// Token: 0x06004EA1 RID: 20129 RVA: 0x001894EC File Offset: 0x00187AEC
		private void ValidateAnimationFunction()
		{
			this._animationType = AnimationType.Automatic;
			this._keyValues = null;
			if (this.From != null)
			{
				if (this.To != null)
				{
					this._animationType = AnimationType.FromTo;
					this._keyValues = new int[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.To.Value;
				}
				else if (this.By != null)
				{
					this._animationType = AnimationType.FromBy;
					this._keyValues = new int[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.By.Value;
				}
				else
				{
					this._animationType = AnimationType.From;
					this._keyValues = new int[1];
					this._keyValues[0] = this.From.Value;
				}
			}
			else if (this.To != null)
			{
				this._animationType = AnimationType.To;
				this._keyValues = new int[1];
				this._keyValues[0] = this.To.Value;
			}
			else if (this.By != null)
			{
				this._animationType = AnimationType.By;
				this._keyValues = new int[1];
				this._keyValues[0] = this.By.Value;
			}
			this._isAnimationFunctionValid = true;
		}

		// Token: 0x06004EA2 RID: 20130 RVA: 0x00189668 File Offset: 0x00187C68
		private static void AnimationFunction_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			Int32Animation int32Animation = (Int32Animation)d;
			int32Animation._isAnimationFunctionValid = false;
			int32Animation.PropertyChanged(e.Property);
		}

		// Token: 0x06004EA3 RID: 20131 RVA: 0x00189684 File Offset: 0x00187C84
		private static bool ValidateFromToOrByValue(object value)
		{
			int? num = (int?)value;
			return num == null || AnimatedTypeHelpers.IsValidAnimationValueInt32(num.Value);
		}

		// Token: 0x170010A7 RID: 4263
		// (get) Token: 0x06004EA4 RID: 20132 RVA: 0x001896AF File Offset: 0x00187CAF
		// (set) Token: 0x06004EA5 RID: 20133 RVA: 0x001896C1 File Offset: 0x00187CC1
		public int? From
		{
			get
			{
				return (int?)base.GetValue(Int32Animation.FromProperty);
			}
			set
			{
				base.SetValueInternal(Int32Animation.FromProperty, value);
			}
		}

		// Token: 0x170010A8 RID: 4264
		// (get) Token: 0x06004EA6 RID: 20134 RVA: 0x001896D4 File Offset: 0x00187CD4
		// (set) Token: 0x06004EA7 RID: 20135 RVA: 0x001896E6 File Offset: 0x00187CE6
		public int? To
		{
			get
			{
				return (int?)base.GetValue(Int32Animation.ToProperty);
			}
			set
			{
				base.SetValueInternal(Int32Animation.ToProperty, value);
			}
		}

		// Token: 0x170010A9 RID: 4265
		// (get) Token: 0x06004EA8 RID: 20136 RVA: 0x001896F9 File Offset: 0x00187CF9
		// (set) Token: 0x06004EA9 RID: 20137 RVA: 0x0018970B File Offset: 0x00187D0B
		public int? By
		{
			get
			{
				return (int?)base.GetValue(Int32Animation.ByProperty);
			}
			set
			{
				base.SetValueInternal(Int32Animation.ByProperty, value);
			}
		}

		// Token: 0x170010AA RID: 4266
		// (get) Token: 0x06004EAA RID: 20138 RVA: 0x0018971E File Offset: 0x00187D1E
		// (set) Token: 0x06004EAB RID: 20139 RVA: 0x00189730 File Offset: 0x00187D30
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(Int32Animation.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(Int32Animation.EasingFunctionProperty, value);
			}
		}

		// Token: 0x170010AB RID: 4267
		// (get) Token: 0x06004EAC RID: 20140 RVA: 0x0017C9AC File Offset: 0x0017AFAC
		// (set) Token: 0x06004EAD RID: 20141 RVA: 0x0017DD9A File Offset: 0x0017C39A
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

		// Token: 0x170010AC RID: 4268
		// (get) Token: 0x06004EAE RID: 20142 RVA: 0x0017C9CC File Offset: 0x0017AFCC
		// (set) Token: 0x06004EAF RID: 20143 RVA: 0x0017DDAD File Offset: 0x0017C3AD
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

		// Token: 0x04002E5D RID: 11869
		private int[] _keyValues;

		// Token: 0x04002E5E RID: 11870
		private AnimationType _animationType;

		// Token: 0x04002E5F RID: 11871
		private bool _isAnimationFunctionValid;

		// Token: 0x04002E60 RID: 11872
		public static readonly DependencyProperty FromProperty;

		// Token: 0x04002E61 RID: 11873
		public static readonly DependencyProperty ToProperty;

		// Token: 0x04002E62 RID: 11874
		public static readonly DependencyProperty ByProperty;

		// Token: 0x04002E63 RID: 11875
		public static readonly DependencyProperty EasingFunctionProperty;
	}
}
