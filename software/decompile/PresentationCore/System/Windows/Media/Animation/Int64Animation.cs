using System;
using System.Globalization;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007F4 RID: 2036
	public class Int64Animation : Int64AnimationBase
	{
		// Token: 0x06004EF6 RID: 20214 RVA: 0x0018A640 File Offset: 0x00188C40
		static Int64Animation()
		{
			Type typeFromHandle = typeof(long?);
			Type typeFromHandle2 = typeof(Int64Animation);
			PropertyChangedCallback propertyChangedCallback = new PropertyChangedCallback(Int64Animation.AnimationFunction_Changed);
			ValidateValueCallback validateValueCallback = new ValidateValueCallback(Int64Animation.ValidateFromToOrByValue);
			Int64Animation.FromProperty = DependencyProperty.Register("From", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			Int64Animation.ToProperty = DependencyProperty.Register("To", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			Int64Animation.ByProperty = DependencyProperty.Register("By", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			Int64Animation.EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeFromHandle2);
		}

		// Token: 0x06004EF7 RID: 20215 RVA: 0x0018A6E2 File Offset: 0x00188CE2
		public Int64Animation()
		{
		}

		// Token: 0x06004EF8 RID: 20216 RVA: 0x0018A6EA File Offset: 0x00188CEA
		public Int64Animation(long toValue, Duration duration) : this()
		{
			this.To = new long?(toValue);
			base.Duration = duration;
		}

		// Token: 0x06004EF9 RID: 20217 RVA: 0x0018A705 File Offset: 0x00188D05
		public Int64Animation(long toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.To = new long?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06004EFA RID: 20218 RVA: 0x0018A727 File Offset: 0x00188D27
		public Int64Animation(long fromValue, long toValue, Duration duration) : this()
		{
			this.From = new long?(fromValue);
			this.To = new long?(toValue);
			base.Duration = duration;
		}

		// Token: 0x06004EFB RID: 20219 RVA: 0x0018A74E File Offset: 0x00188D4E
		public Int64Animation(long fromValue, long toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.From = new long?(fromValue);
			this.To = new long?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06004EFC RID: 20220 RVA: 0x0018A77D File Offset: 0x00188D7D
		public new Int64Animation Clone()
		{
			return (Int64Animation)base.Clone();
		}

		// Token: 0x06004EFD RID: 20221 RVA: 0x0018A78A File Offset: 0x00188D8A
		protected override Freezable CreateInstanceCore()
		{
			return new Int64Animation();
		}

		// Token: 0x06004EFE RID: 20222 RVA: 0x0018A794 File Offset: 0x00188D94
		protected override long GetCurrentValueCore(long defaultOriginValue, long defaultDestinationValue, AnimationClock animationClock)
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
			long num2 = 0L;
			long num3 = 0L;
			long value = 0L;
			long value2 = 0L;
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
				num3 = AnimatedTypeHelpers.AddInt64(this._keyValues[0], this._keyValues[1]);
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			}
			if (flag && !AnimatedTypeHelpers.IsValidAnimationValueInt64(defaultOriginValue))
			{
				throw new InvalidOperationException(SR.Get("Animation_Invalid_DefaultValue", new object[]
				{
					base.GetType(),
					"origin",
					defaultOriginValue.ToString(CultureInfo.InvariantCulture)
				}));
			}
			if (flag2 && !AnimatedTypeHelpers.IsValidAnimationValueInt64(defaultDestinationValue))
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
					value = AnimatedTypeHelpers.ScaleInt64(AnimatedTypeHelpers.SubtractInt64(num3, num2), num4);
				}
			}
			return AnimatedTypeHelpers.AddInt64(value2, AnimatedTypeHelpers.AddInt64(value, AnimatedTypeHelpers.InterpolateInt64(num2, num3, num)));
		}

		// Token: 0x06004EFF RID: 20223 RVA: 0x0018A998 File Offset: 0x00188F98
		private void ValidateAnimationFunction()
		{
			this._animationType = AnimationType.Automatic;
			this._keyValues = null;
			if (this.From != null)
			{
				if (this.To != null)
				{
					this._animationType = AnimationType.FromTo;
					this._keyValues = new long[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.To.Value;
				}
				else if (this.By != null)
				{
					this._animationType = AnimationType.FromBy;
					this._keyValues = new long[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.By.Value;
				}
				else
				{
					this._animationType = AnimationType.From;
					this._keyValues = new long[1];
					this._keyValues[0] = this.From.Value;
				}
			}
			else if (this.To != null)
			{
				this._animationType = AnimationType.To;
				this._keyValues = new long[1];
				this._keyValues[0] = this.To.Value;
			}
			else if (this.By != null)
			{
				this._animationType = AnimationType.By;
				this._keyValues = new long[1];
				this._keyValues[0] = this.By.Value;
			}
			this._isAnimationFunctionValid = true;
		}

		// Token: 0x06004F00 RID: 20224 RVA: 0x0018AB14 File Offset: 0x00189114
		private static void AnimationFunction_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			Int64Animation int64Animation = (Int64Animation)d;
			int64Animation._isAnimationFunctionValid = false;
			int64Animation.PropertyChanged(e.Property);
		}

		// Token: 0x06004F01 RID: 20225 RVA: 0x0018AB30 File Offset: 0x00189130
		private static bool ValidateFromToOrByValue(object value)
		{
			long? num = (long?)value;
			return num == null || AnimatedTypeHelpers.IsValidAnimationValueInt64(num.Value);
		}

		// Token: 0x170010BB RID: 4283
		// (get) Token: 0x06004F02 RID: 20226 RVA: 0x0018AB5B File Offset: 0x0018915B
		// (set) Token: 0x06004F03 RID: 20227 RVA: 0x0018AB6D File Offset: 0x0018916D
		public long? From
		{
			get
			{
				return (long?)base.GetValue(Int64Animation.FromProperty);
			}
			set
			{
				base.SetValueInternal(Int64Animation.FromProperty, value);
			}
		}

		// Token: 0x170010BC RID: 4284
		// (get) Token: 0x06004F04 RID: 20228 RVA: 0x0018AB80 File Offset: 0x00189180
		// (set) Token: 0x06004F05 RID: 20229 RVA: 0x0018AB92 File Offset: 0x00189192
		public long? To
		{
			get
			{
				return (long?)base.GetValue(Int64Animation.ToProperty);
			}
			set
			{
				base.SetValueInternal(Int64Animation.ToProperty, value);
			}
		}

		// Token: 0x170010BD RID: 4285
		// (get) Token: 0x06004F06 RID: 20230 RVA: 0x0018ABA5 File Offset: 0x001891A5
		// (set) Token: 0x06004F07 RID: 20231 RVA: 0x0018ABB7 File Offset: 0x001891B7
		public long? By
		{
			get
			{
				return (long?)base.GetValue(Int64Animation.ByProperty);
			}
			set
			{
				base.SetValueInternal(Int64Animation.ByProperty, value);
			}
		}

		// Token: 0x170010BE RID: 4286
		// (get) Token: 0x06004F08 RID: 20232 RVA: 0x0018ABCA File Offset: 0x001891CA
		// (set) Token: 0x06004F09 RID: 20233 RVA: 0x0018ABDC File Offset: 0x001891DC
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(Int64Animation.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(Int64Animation.EasingFunctionProperty, value);
			}
		}

		// Token: 0x170010BF RID: 4287
		// (get) Token: 0x06004F0A RID: 20234 RVA: 0x0017C9AC File Offset: 0x0017AFAC
		// (set) Token: 0x06004F0B RID: 20235 RVA: 0x0017DD9A File Offset: 0x0017C39A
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

		// Token: 0x170010C0 RID: 4288
		// (get) Token: 0x06004F0C RID: 20236 RVA: 0x0017C9CC File Offset: 0x0017AFCC
		// (set) Token: 0x06004F0D RID: 20237 RVA: 0x0017DDAD File Offset: 0x0017C3AD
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

		// Token: 0x04002E6B RID: 11883
		private long[] _keyValues;

		// Token: 0x04002E6C RID: 11884
		private AnimationType _animationType;

		// Token: 0x04002E6D RID: 11885
		private bool _isAnimationFunctionValid;

		// Token: 0x04002E6E RID: 11886
		public static readonly DependencyProperty FromProperty;

		// Token: 0x04002E6F RID: 11887
		public static readonly DependencyProperty ToProperty;

		// Token: 0x04002E70 RID: 11888
		public static readonly DependencyProperty ByProperty;

		// Token: 0x04002E71 RID: 11889
		public static readonly DependencyProperty EasingFunctionProperty;
	}
}
