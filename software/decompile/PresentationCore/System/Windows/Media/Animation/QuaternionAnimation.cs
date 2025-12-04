using System;
using System.Globalization;
using System.Windows.Media.Media3D;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000787 RID: 1927
	public class QuaternionAnimation : QuaternionAnimationBase
	{
		// Token: 0x17000FD1 RID: 4049
		// (get) Token: 0x06004A1A RID: 18970 RVA: 0x0017D754 File Offset: 0x0017BD54
		// (set) Token: 0x06004A1B RID: 18971 RVA: 0x0017D766 File Offset: 0x0017BD66
		public bool UseShortestPath
		{
			get
			{
				return (bool)base.GetValue(QuaternionAnimation.UseShortestPathProperty);
			}
			set
			{
				base.SetValue(QuaternionAnimation.UseShortestPathProperty, value);
			}
		}

		// Token: 0x06004A1C RID: 18972 RVA: 0x0017D774 File Offset: 0x0017BD74
		static QuaternionAnimation()
		{
			Type typeFromHandle = typeof(Quaternion?);
			Type typeFromHandle2 = typeof(QuaternionAnimation);
			PropertyChangedCallback propertyChangedCallback = new PropertyChangedCallback(QuaternionAnimation.AnimationFunction_Changed);
			ValidateValueCallback validateValueCallback = new ValidateValueCallback(QuaternionAnimation.ValidateFromToOrByValue);
			QuaternionAnimation.FromProperty = DependencyProperty.Register("From", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			QuaternionAnimation.ToProperty = DependencyProperty.Register("To", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			QuaternionAnimation.ByProperty = DependencyProperty.Register("By", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			QuaternionAnimation.EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeFromHandle2);
		}

		// Token: 0x06004A1D RID: 18973 RVA: 0x0017D843 File Offset: 0x0017BE43
		public QuaternionAnimation()
		{
		}

		// Token: 0x06004A1E RID: 18974 RVA: 0x0017D84B File Offset: 0x0017BE4B
		public QuaternionAnimation(Quaternion toValue, Duration duration) : this()
		{
			this.To = new Quaternion?(toValue);
			base.Duration = duration;
		}

		// Token: 0x06004A1F RID: 18975 RVA: 0x0017D866 File Offset: 0x0017BE66
		public QuaternionAnimation(Quaternion toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.To = new Quaternion?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06004A20 RID: 18976 RVA: 0x0017D888 File Offset: 0x0017BE88
		public QuaternionAnimation(Quaternion fromValue, Quaternion toValue, Duration duration) : this()
		{
			this.From = new Quaternion?(fromValue);
			this.To = new Quaternion?(toValue);
			base.Duration = duration;
		}

		// Token: 0x06004A21 RID: 18977 RVA: 0x0017D8AF File Offset: 0x0017BEAF
		public QuaternionAnimation(Quaternion fromValue, Quaternion toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.From = new Quaternion?(fromValue);
			this.To = new Quaternion?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06004A22 RID: 18978 RVA: 0x0017D8DE File Offset: 0x0017BEDE
		public new QuaternionAnimation Clone()
		{
			return (QuaternionAnimation)base.Clone();
		}

		// Token: 0x06004A23 RID: 18979 RVA: 0x0017D8EB File Offset: 0x0017BEEB
		protected override Freezable CreateInstanceCore()
		{
			return new QuaternionAnimation();
		}

		// Token: 0x06004A24 RID: 18980 RVA: 0x0017D8F4 File Offset: 0x0017BEF4
		protected override Quaternion GetCurrentValueCore(Quaternion defaultOriginValue, Quaternion defaultDestinationValue, AnimationClock animationClock)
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
			Quaternion quaternion = Quaternion.Identity;
			Quaternion quaternion2 = Quaternion.Identity;
			Quaternion value = Quaternion.Identity;
			Quaternion value2 = Quaternion.Identity;
			bool flag = false;
			bool flag2 = false;
			switch (this._animationType)
			{
			case AnimationType.Automatic:
				quaternion = defaultOriginValue;
				quaternion2 = defaultDestinationValue;
				flag = true;
				flag2 = true;
				break;
			case AnimationType.From:
				quaternion = this._keyValues[0];
				quaternion2 = defaultDestinationValue;
				flag2 = true;
				break;
			case AnimationType.To:
				quaternion = defaultOriginValue;
				quaternion2 = this._keyValues[0];
				flag = true;
				break;
			case AnimationType.By:
				quaternion2 = this._keyValues[0];
				value2 = defaultOriginValue;
				flag = true;
				break;
			case AnimationType.FromTo:
				quaternion = this._keyValues[0];
				quaternion2 = this._keyValues[1];
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			case AnimationType.FromBy:
				quaternion = this._keyValues[0];
				quaternion2 = AnimatedTypeHelpers.AddQuaternion(this._keyValues[0], this._keyValues[1]);
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			}
			if (flag && !AnimatedTypeHelpers.IsValidAnimationValueQuaternion(defaultOriginValue))
			{
				throw new InvalidOperationException(SR.Get("Animation_Invalid_DefaultValue", new object[]
				{
					base.GetType(),
					"origin",
					defaultOriginValue.ToString(CultureInfo.InvariantCulture)
				}));
			}
			if (flag2 && !AnimatedTypeHelpers.IsValidAnimationValueQuaternion(defaultDestinationValue))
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
					value = AnimatedTypeHelpers.ScaleQuaternion(AnimatedTypeHelpers.SubtractQuaternion(quaternion2, quaternion), num2);
				}
			}
			return AnimatedTypeHelpers.AddQuaternion(value2, AnimatedTypeHelpers.AddQuaternion(value, AnimatedTypeHelpers.InterpolateQuaternion(quaternion, quaternion2, num, this.UseShortestPath)));
		}

		// Token: 0x06004A25 RID: 18981 RVA: 0x0017DB2C File Offset: 0x0017C12C
		private void ValidateAnimationFunction()
		{
			this._animationType = AnimationType.Automatic;
			this._keyValues = null;
			if (this.From != null)
			{
				if (this.To != null)
				{
					this._animationType = AnimationType.FromTo;
					this._keyValues = new Quaternion[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.To.Value;
				}
				else if (this.By != null)
				{
					this._animationType = AnimationType.FromBy;
					this._keyValues = new Quaternion[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.By.Value;
				}
				else
				{
					this._animationType = AnimationType.From;
					this._keyValues = new Quaternion[1];
					this._keyValues[0] = this.From.Value;
				}
			}
			else if (this.To != null)
			{
				this._animationType = AnimationType.To;
				this._keyValues = new Quaternion[1];
				this._keyValues[0] = this.To.Value;
			}
			else if (this.By != null)
			{
				this._animationType = AnimationType.By;
				this._keyValues = new Quaternion[1];
				this._keyValues[0] = this.By.Value;
			}
			this._isAnimationFunctionValid = true;
		}

		// Token: 0x06004A26 RID: 18982 RVA: 0x0017DCC4 File Offset: 0x0017C2C4
		private static void AnimationFunction_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			QuaternionAnimation quaternionAnimation = (QuaternionAnimation)d;
			quaternionAnimation._isAnimationFunctionValid = false;
			quaternionAnimation.PropertyChanged(e.Property);
		}

		// Token: 0x06004A27 RID: 18983 RVA: 0x0017DCE0 File Offset: 0x0017C2E0
		private static bool ValidateFromToOrByValue(object value)
		{
			Quaternion? quaternion = (Quaternion?)value;
			return quaternion == null || AnimatedTypeHelpers.IsValidAnimationValueQuaternion(quaternion.Value);
		}

		// Token: 0x17000FD2 RID: 4050
		// (get) Token: 0x06004A28 RID: 18984 RVA: 0x0017DD0B File Offset: 0x0017C30B
		// (set) Token: 0x06004A29 RID: 18985 RVA: 0x0017DD1D File Offset: 0x0017C31D
		public Quaternion? From
		{
			get
			{
				return (Quaternion?)base.GetValue(QuaternionAnimation.FromProperty);
			}
			set
			{
				base.SetValueInternal(QuaternionAnimation.FromProperty, value);
			}
		}

		// Token: 0x17000FD3 RID: 4051
		// (get) Token: 0x06004A2A RID: 18986 RVA: 0x0017DD30 File Offset: 0x0017C330
		// (set) Token: 0x06004A2B RID: 18987 RVA: 0x0017DD42 File Offset: 0x0017C342
		public Quaternion? To
		{
			get
			{
				return (Quaternion?)base.GetValue(QuaternionAnimation.ToProperty);
			}
			set
			{
				base.SetValueInternal(QuaternionAnimation.ToProperty, value);
			}
		}

		// Token: 0x17000FD4 RID: 4052
		// (get) Token: 0x06004A2C RID: 18988 RVA: 0x0017DD55 File Offset: 0x0017C355
		// (set) Token: 0x06004A2D RID: 18989 RVA: 0x0017DD67 File Offset: 0x0017C367
		public Quaternion? By
		{
			get
			{
				return (Quaternion?)base.GetValue(QuaternionAnimation.ByProperty);
			}
			set
			{
				base.SetValueInternal(QuaternionAnimation.ByProperty, value);
			}
		}

		// Token: 0x17000FD5 RID: 4053
		// (get) Token: 0x06004A2E RID: 18990 RVA: 0x0017DD7A File Offset: 0x0017C37A
		// (set) Token: 0x06004A2F RID: 18991 RVA: 0x0017DD8C File Offset: 0x0017C38C
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(QuaternionAnimation.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(QuaternionAnimation.EasingFunctionProperty, value);
			}
		}

		// Token: 0x17000FD6 RID: 4054
		// (get) Token: 0x06004A30 RID: 18992 RVA: 0x0017C9AC File Offset: 0x0017AFAC
		// (set) Token: 0x06004A31 RID: 18993 RVA: 0x0017DD9A File Offset: 0x0017C39A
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

		// Token: 0x17000FD7 RID: 4055
		// (get) Token: 0x06004A32 RID: 18994 RVA: 0x0017C9CC File Offset: 0x0017AFCC
		// (set) Token: 0x06004A33 RID: 18995 RVA: 0x0017DDAD File Offset: 0x0017C3AD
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

		// Token: 0x04002DAE RID: 11694
		public static readonly DependencyProperty UseShortestPathProperty = DependencyProperty.Register("UseShortestPath", typeof(bool), typeof(QuaternionAnimation), new PropertyMetadata(BooleanBoxes.TrueBox));

		// Token: 0x04002DAF RID: 11695
		private Quaternion[] _keyValues;

		// Token: 0x04002DB0 RID: 11696
		private AnimationType _animationType;

		// Token: 0x04002DB1 RID: 11697
		private bool _isAnimationFunctionValid;

		// Token: 0x04002DB2 RID: 11698
		public static readonly DependencyProperty FromProperty;

		// Token: 0x04002DB3 RID: 11699
		public static readonly DependencyProperty ToProperty;

		// Token: 0x04002DB4 RID: 11700
		public static readonly DependencyProperty ByProperty;

		// Token: 0x04002DB5 RID: 11701
		public static readonly DependencyProperty EasingFunctionProperty;
	}
}
