using System;
using System.Globalization;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200079A RID: 1946
	public class ByteAnimation : ByteAnimationBase
	{
		// Token: 0x06004AB2 RID: 19122 RVA: 0x0017F4F8 File Offset: 0x0017DAF8
		static ByteAnimation()
		{
			Type typeFromHandle = typeof(byte?);
			Type typeFromHandle2 = typeof(ByteAnimation);
			PropertyChangedCallback propertyChangedCallback = new PropertyChangedCallback(ByteAnimation.AnimationFunction_Changed);
			ValidateValueCallback validateValueCallback = new ValidateValueCallback(ByteAnimation.ValidateFromToOrByValue);
			ByteAnimation.FromProperty = DependencyProperty.Register("From", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			ByteAnimation.ToProperty = DependencyProperty.Register("To", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			ByteAnimation.ByProperty = DependencyProperty.Register("By", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			ByteAnimation.EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeFromHandle2);
		}

		// Token: 0x06004AB3 RID: 19123 RVA: 0x0017F59A File Offset: 0x0017DB9A
		public ByteAnimation()
		{
		}

		// Token: 0x06004AB4 RID: 19124 RVA: 0x0017F5A2 File Offset: 0x0017DBA2
		public ByteAnimation(byte toValue, Duration duration) : this()
		{
			this.To = new byte?(toValue);
			base.Duration = duration;
		}

		// Token: 0x06004AB5 RID: 19125 RVA: 0x0017F5BD File Offset: 0x0017DBBD
		public ByteAnimation(byte toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.To = new byte?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06004AB6 RID: 19126 RVA: 0x0017F5DF File Offset: 0x0017DBDF
		public ByteAnimation(byte fromValue, byte toValue, Duration duration) : this()
		{
			this.From = new byte?(fromValue);
			this.To = new byte?(toValue);
			base.Duration = duration;
		}

		// Token: 0x06004AB7 RID: 19127 RVA: 0x0017F606 File Offset: 0x0017DC06
		public ByteAnimation(byte fromValue, byte toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.From = new byte?(fromValue);
			this.To = new byte?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06004AB8 RID: 19128 RVA: 0x0017F635 File Offset: 0x0017DC35
		public new ByteAnimation Clone()
		{
			return (ByteAnimation)base.Clone();
		}

		// Token: 0x06004AB9 RID: 19129 RVA: 0x0017F642 File Offset: 0x0017DC42
		protected override Freezable CreateInstanceCore()
		{
			return new ByteAnimation();
		}

		// Token: 0x06004ABA RID: 19130 RVA: 0x0017F64C File Offset: 0x0017DC4C
		protected override byte GetCurrentValueCore(byte defaultOriginValue, byte defaultDestinationValue, AnimationClock animationClock)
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
			byte b = 0;
			byte b2 = 0;
			byte value = 0;
			byte value2 = 0;
			bool flag = false;
			bool flag2 = false;
			switch (this._animationType)
			{
			case AnimationType.Automatic:
				b = defaultOriginValue;
				b2 = defaultDestinationValue;
				flag = true;
				flag2 = true;
				break;
			case AnimationType.From:
				b = this._keyValues[0];
				b2 = defaultDestinationValue;
				flag2 = true;
				break;
			case AnimationType.To:
				b = defaultOriginValue;
				b2 = this._keyValues[0];
				flag = true;
				break;
			case AnimationType.By:
				b2 = this._keyValues[0];
				value2 = defaultOriginValue;
				flag = true;
				break;
			case AnimationType.FromTo:
				b = this._keyValues[0];
				b2 = this._keyValues[1];
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			case AnimationType.FromBy:
				b = this._keyValues[0];
				b2 = AnimatedTypeHelpers.AddByte(this._keyValues[0], this._keyValues[1]);
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			}
			if (flag && !AnimatedTypeHelpers.IsValidAnimationValueByte(defaultOriginValue))
			{
				throw new InvalidOperationException(SR.Get("Animation_Invalid_DefaultValue", new object[]
				{
					base.GetType(),
					"origin",
					defaultOriginValue.ToString(CultureInfo.InvariantCulture)
				}));
			}
			if (flag2 && !AnimatedTypeHelpers.IsValidAnimationValueByte(defaultDestinationValue))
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
					value = AnimatedTypeHelpers.ScaleByte(AnimatedTypeHelpers.SubtractByte(b2, b), num2);
				}
			}
			return AnimatedTypeHelpers.AddByte(value2, AnimatedTypeHelpers.AddByte(value, AnimatedTypeHelpers.InterpolateByte(b, b2, num)));
		}

		// Token: 0x06004ABB RID: 19131 RVA: 0x0017F84C File Offset: 0x0017DE4C
		private void ValidateAnimationFunction()
		{
			this._animationType = AnimationType.Automatic;
			this._keyValues = null;
			if (this.From != null)
			{
				if (this.To != null)
				{
					this._animationType = AnimationType.FromTo;
					this._keyValues = new byte[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.To.Value;
				}
				else if (this.By != null)
				{
					this._animationType = AnimationType.FromBy;
					this._keyValues = new byte[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.By.Value;
				}
				else
				{
					this._animationType = AnimationType.From;
					this._keyValues = new byte[1];
					this._keyValues[0] = this.From.Value;
				}
			}
			else if (this.To != null)
			{
				this._animationType = AnimationType.To;
				this._keyValues = new byte[1];
				this._keyValues[0] = this.To.Value;
			}
			else if (this.By != null)
			{
				this._animationType = AnimationType.By;
				this._keyValues = new byte[1];
				this._keyValues[0] = this.By.Value;
			}
			this._isAnimationFunctionValid = true;
		}

		// Token: 0x06004ABC RID: 19132 RVA: 0x0017F9C8 File Offset: 0x0017DFC8
		private static void AnimationFunction_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ByteAnimation byteAnimation = (ByteAnimation)d;
			byteAnimation._isAnimationFunctionValid = false;
			byteAnimation.PropertyChanged(e.Property);
		}

		// Token: 0x06004ABD RID: 19133 RVA: 0x0017F9E4 File Offset: 0x0017DFE4
		private static bool ValidateFromToOrByValue(object value)
		{
			byte? b = (byte?)value;
			return b == null || AnimatedTypeHelpers.IsValidAnimationValueByte(b.Value);
		}

		// Token: 0x17000FF0 RID: 4080
		// (get) Token: 0x06004ABE RID: 19134 RVA: 0x0017FA0F File Offset: 0x0017E00F
		// (set) Token: 0x06004ABF RID: 19135 RVA: 0x0017FA21 File Offset: 0x0017E021
		public byte? From
		{
			get
			{
				return (byte?)base.GetValue(ByteAnimation.FromProperty);
			}
			set
			{
				base.SetValueInternal(ByteAnimation.FromProperty, value);
			}
		}

		// Token: 0x17000FF1 RID: 4081
		// (get) Token: 0x06004AC0 RID: 19136 RVA: 0x0017FA34 File Offset: 0x0017E034
		// (set) Token: 0x06004AC1 RID: 19137 RVA: 0x0017FA46 File Offset: 0x0017E046
		public byte? To
		{
			get
			{
				return (byte?)base.GetValue(ByteAnimation.ToProperty);
			}
			set
			{
				base.SetValueInternal(ByteAnimation.ToProperty, value);
			}
		}

		// Token: 0x17000FF2 RID: 4082
		// (get) Token: 0x06004AC2 RID: 19138 RVA: 0x0017FA59 File Offset: 0x0017E059
		// (set) Token: 0x06004AC3 RID: 19139 RVA: 0x0017FA6B File Offset: 0x0017E06B
		public byte? By
		{
			get
			{
				return (byte?)base.GetValue(ByteAnimation.ByProperty);
			}
			set
			{
				base.SetValueInternal(ByteAnimation.ByProperty, value);
			}
		}

		// Token: 0x17000FF3 RID: 4083
		// (get) Token: 0x06004AC4 RID: 19140 RVA: 0x0017FA7E File Offset: 0x0017E07E
		// (set) Token: 0x06004AC5 RID: 19141 RVA: 0x0017FA90 File Offset: 0x0017E090
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(ByteAnimation.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(ByteAnimation.EasingFunctionProperty, value);
			}
		}

		// Token: 0x17000FF4 RID: 4084
		// (get) Token: 0x06004AC6 RID: 19142 RVA: 0x0017C9AC File Offset: 0x0017AFAC
		// (set) Token: 0x06004AC7 RID: 19143 RVA: 0x0017DD9A File Offset: 0x0017C39A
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

		// Token: 0x17000FF5 RID: 4085
		// (get) Token: 0x06004AC8 RID: 19144 RVA: 0x0017C9CC File Offset: 0x0017AFCC
		// (set) Token: 0x06004AC9 RID: 19145 RVA: 0x0017DDAD File Offset: 0x0017C3AD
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

		// Token: 0x04002DD5 RID: 11733
		private byte[] _keyValues;

		// Token: 0x04002DD6 RID: 11734
		private AnimationType _animationType;

		// Token: 0x04002DD7 RID: 11735
		private bool _isAnimationFunctionValid;

		// Token: 0x04002DD8 RID: 11736
		public static readonly DependencyProperty FromProperty;

		// Token: 0x04002DD9 RID: 11737
		public static readonly DependencyProperty ToProperty;

		// Token: 0x04002DDA RID: 11738
		public static readonly DependencyProperty ByProperty;

		// Token: 0x04002DDB RID: 11739
		public static readonly DependencyProperty EasingFunctionProperty;
	}
}
