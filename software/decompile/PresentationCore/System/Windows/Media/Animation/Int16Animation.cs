using System;
using System.Globalization;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007EA RID: 2026
	public class Int16Animation : Int16AnimationBase
	{
		// Token: 0x06004E3A RID: 20026 RVA: 0x00187CF0 File Offset: 0x001862F0
		static Int16Animation()
		{
			Type typeFromHandle = typeof(short?);
			Type typeFromHandle2 = typeof(Int16Animation);
			PropertyChangedCallback propertyChangedCallback = new PropertyChangedCallback(Int16Animation.AnimationFunction_Changed);
			ValidateValueCallback validateValueCallback = new ValidateValueCallback(Int16Animation.ValidateFromToOrByValue);
			Int16Animation.FromProperty = DependencyProperty.Register("From", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			Int16Animation.ToProperty = DependencyProperty.Register("To", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			Int16Animation.ByProperty = DependencyProperty.Register("By", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			Int16Animation.EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeFromHandle2);
		}

		// Token: 0x06004E3B RID: 20027 RVA: 0x00187D92 File Offset: 0x00186392
		public Int16Animation()
		{
		}

		// Token: 0x06004E3C RID: 20028 RVA: 0x00187D9A File Offset: 0x0018639A
		public Int16Animation(short toValue, Duration duration) : this()
		{
			this.To = new short?(toValue);
			base.Duration = duration;
		}

		// Token: 0x06004E3D RID: 20029 RVA: 0x00187DB5 File Offset: 0x001863B5
		public Int16Animation(short toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.To = new short?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06004E3E RID: 20030 RVA: 0x00187DD7 File Offset: 0x001863D7
		public Int16Animation(short fromValue, short toValue, Duration duration) : this()
		{
			this.From = new short?(fromValue);
			this.To = new short?(toValue);
			base.Duration = duration;
		}

		// Token: 0x06004E3F RID: 20031 RVA: 0x00187DFE File Offset: 0x001863FE
		public Int16Animation(short fromValue, short toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.From = new short?(fromValue);
			this.To = new short?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06004E40 RID: 20032 RVA: 0x00187E2D File Offset: 0x0018642D
		public new Int16Animation Clone()
		{
			return (Int16Animation)base.Clone();
		}

		// Token: 0x06004E41 RID: 20033 RVA: 0x00187E3A File Offset: 0x0018643A
		protected override Freezable CreateInstanceCore()
		{
			return new Int16Animation();
		}

		// Token: 0x06004E42 RID: 20034 RVA: 0x00187E44 File Offset: 0x00186444
		protected override short GetCurrentValueCore(short defaultOriginValue, short defaultDestinationValue, AnimationClock animationClock)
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
			short num2 = 0;
			short num3 = 0;
			short value = 0;
			short value2 = 0;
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
				num3 = AnimatedTypeHelpers.AddInt16(this._keyValues[0], this._keyValues[1]);
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			}
			if (flag && !AnimatedTypeHelpers.IsValidAnimationValueInt16(defaultOriginValue))
			{
				throw new InvalidOperationException(SR.Get("Animation_Invalid_DefaultValue", new object[]
				{
					base.GetType(),
					"origin",
					defaultOriginValue.ToString(CultureInfo.InvariantCulture)
				}));
			}
			if (flag2 && !AnimatedTypeHelpers.IsValidAnimationValueInt16(defaultDestinationValue))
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
					value = AnimatedTypeHelpers.ScaleInt16(AnimatedTypeHelpers.SubtractInt16(num3, num2), num4);
				}
			}
			return AnimatedTypeHelpers.AddInt16(value2, AnimatedTypeHelpers.AddInt16(value, AnimatedTypeHelpers.InterpolateInt16(num2, num3, num)));
		}

		// Token: 0x06004E43 RID: 20035 RVA: 0x00188044 File Offset: 0x00186644
		private void ValidateAnimationFunction()
		{
			this._animationType = AnimationType.Automatic;
			this._keyValues = null;
			if (this.From != null)
			{
				if (this.To != null)
				{
					this._animationType = AnimationType.FromTo;
					this._keyValues = new short[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.To.Value;
				}
				else if (this.By != null)
				{
					this._animationType = AnimationType.FromBy;
					this._keyValues = new short[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.By.Value;
				}
				else
				{
					this._animationType = AnimationType.From;
					this._keyValues = new short[1];
					this._keyValues[0] = this.From.Value;
				}
			}
			else if (this.To != null)
			{
				this._animationType = AnimationType.To;
				this._keyValues = new short[1];
				this._keyValues[0] = this.To.Value;
			}
			else if (this.By != null)
			{
				this._animationType = AnimationType.By;
				this._keyValues = new short[1];
				this._keyValues[0] = this.By.Value;
			}
			this._isAnimationFunctionValid = true;
		}

		// Token: 0x06004E44 RID: 20036 RVA: 0x001881C0 File Offset: 0x001867C0
		private static void AnimationFunction_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			Int16Animation int16Animation = (Int16Animation)d;
			int16Animation._isAnimationFunctionValid = false;
			int16Animation.PropertyChanged(e.Property);
		}

		// Token: 0x06004E45 RID: 20037 RVA: 0x001881DC File Offset: 0x001867DC
		private static bool ValidateFromToOrByValue(object value)
		{
			short? num = (short?)value;
			return num == null || AnimatedTypeHelpers.IsValidAnimationValueInt16(num.Value);
		}

		// Token: 0x17001093 RID: 4243
		// (get) Token: 0x06004E46 RID: 20038 RVA: 0x00188207 File Offset: 0x00186807
		// (set) Token: 0x06004E47 RID: 20039 RVA: 0x00188219 File Offset: 0x00186819
		public short? From
		{
			get
			{
				return (short?)base.GetValue(Int16Animation.FromProperty);
			}
			set
			{
				base.SetValueInternal(Int16Animation.FromProperty, value);
			}
		}

		// Token: 0x17001094 RID: 4244
		// (get) Token: 0x06004E48 RID: 20040 RVA: 0x0018822C File Offset: 0x0018682C
		// (set) Token: 0x06004E49 RID: 20041 RVA: 0x0018823E File Offset: 0x0018683E
		public short? To
		{
			get
			{
				return (short?)base.GetValue(Int16Animation.ToProperty);
			}
			set
			{
				base.SetValueInternal(Int16Animation.ToProperty, value);
			}
		}

		// Token: 0x17001095 RID: 4245
		// (get) Token: 0x06004E4A RID: 20042 RVA: 0x00188251 File Offset: 0x00186851
		// (set) Token: 0x06004E4B RID: 20043 RVA: 0x00188263 File Offset: 0x00186863
		public short? By
		{
			get
			{
				return (short?)base.GetValue(Int16Animation.ByProperty);
			}
			set
			{
				base.SetValueInternal(Int16Animation.ByProperty, value);
			}
		}

		// Token: 0x17001096 RID: 4246
		// (get) Token: 0x06004E4C RID: 20044 RVA: 0x00188276 File Offset: 0x00186876
		// (set) Token: 0x06004E4D RID: 20045 RVA: 0x00188288 File Offset: 0x00186888
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(Int16Animation.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(Int16Animation.EasingFunctionProperty, value);
			}
		}

		// Token: 0x17001097 RID: 4247
		// (get) Token: 0x06004E4E RID: 20046 RVA: 0x0017C9AC File Offset: 0x0017AFAC
		// (set) Token: 0x06004E4F RID: 20047 RVA: 0x0017DD9A File Offset: 0x0017C39A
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

		// Token: 0x17001098 RID: 4248
		// (get) Token: 0x06004E50 RID: 20048 RVA: 0x0017C9CC File Offset: 0x0017AFCC
		// (set) Token: 0x06004E51 RID: 20049 RVA: 0x0017DDAD File Offset: 0x0017C3AD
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

		// Token: 0x04002E4F RID: 11855
		private short[] _keyValues;

		// Token: 0x04002E50 RID: 11856
		private AnimationType _animationType;

		// Token: 0x04002E51 RID: 11857
		private bool _isAnimationFunctionValid;

		// Token: 0x04002E52 RID: 11858
		public static readonly DependencyProperty FromProperty;

		// Token: 0x04002E53 RID: 11859
		public static readonly DependencyProperty ToProperty;

		// Token: 0x04002E54 RID: 11860
		public static readonly DependencyProperty ByProperty;

		// Token: 0x04002E55 RID: 11861
		public static readonly DependencyProperty EasingFunctionProperty;
	}
}
