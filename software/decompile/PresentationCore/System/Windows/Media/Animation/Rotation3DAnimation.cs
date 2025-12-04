using System;
using System.Globalization;
using System.Windows.Media.Media3D;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000825 RID: 2085
	public class Rotation3DAnimation : Rotation3DAnimationBase
	{
		// Token: 0x06005170 RID: 20848 RVA: 0x00192758 File Offset: 0x00190D58
		static Rotation3DAnimation()
		{
			Type typeFromHandle = typeof(Rotation3D);
			Type typeFromHandle2 = typeof(Rotation3DAnimation);
			PropertyChangedCallback propertyChangedCallback = new PropertyChangedCallback(Rotation3DAnimation.AnimationFunction_Changed);
			ValidateValueCallback validateValueCallback = new ValidateValueCallback(Rotation3DAnimation.ValidateFromToOrByValue);
			Rotation3DAnimation.FromProperty = DependencyProperty.Register("From", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			Rotation3DAnimation.ToProperty = DependencyProperty.Register("To", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			Rotation3DAnimation.ByProperty = DependencyProperty.Register("By", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			Rotation3DAnimation.EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeFromHandle2);
		}

		// Token: 0x06005171 RID: 20849 RVA: 0x001927FA File Offset: 0x00190DFA
		public Rotation3DAnimation()
		{
		}

		// Token: 0x06005172 RID: 20850 RVA: 0x00192802 File Offset: 0x00190E02
		public Rotation3DAnimation(Rotation3D toValue, Duration duration) : this()
		{
			this.To = toValue;
			base.Duration = duration;
		}

		// Token: 0x06005173 RID: 20851 RVA: 0x00192818 File Offset: 0x00190E18
		public Rotation3DAnimation(Rotation3D toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.To = toValue;
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06005174 RID: 20852 RVA: 0x00192835 File Offset: 0x00190E35
		public Rotation3DAnimation(Rotation3D fromValue, Rotation3D toValue, Duration duration) : this()
		{
			this.From = fromValue;
			this.To = toValue;
			base.Duration = duration;
		}

		// Token: 0x06005175 RID: 20853 RVA: 0x00192852 File Offset: 0x00190E52
		public Rotation3DAnimation(Rotation3D fromValue, Rotation3D toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.From = fromValue;
			this.To = toValue;
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06005176 RID: 20854 RVA: 0x00192877 File Offset: 0x00190E77
		public new Rotation3DAnimation Clone()
		{
			return (Rotation3DAnimation)base.Clone();
		}

		// Token: 0x06005177 RID: 20855 RVA: 0x00192884 File Offset: 0x00190E84
		protected override Freezable CreateInstanceCore()
		{
			return new Rotation3DAnimation();
		}

		// Token: 0x06005178 RID: 20856 RVA: 0x0019288C File Offset: 0x00190E8C
		protected override Rotation3D GetCurrentValueCore(Rotation3D defaultOriginValue, Rotation3D defaultDestinationValue, AnimationClock animationClock)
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
			Rotation3D rotation3D = Rotation3D.Identity;
			Rotation3D rotation3D2 = Rotation3D.Identity;
			Rotation3D value = Rotation3D.Identity;
			Rotation3D value2 = Rotation3D.Identity;
			bool flag = false;
			bool flag2 = false;
			switch (this._animationType)
			{
			case AnimationType.Automatic:
				rotation3D = defaultOriginValue;
				rotation3D2 = defaultDestinationValue;
				flag = true;
				flag2 = true;
				break;
			case AnimationType.From:
				rotation3D = this._keyValues[0];
				rotation3D2 = defaultDestinationValue;
				flag2 = true;
				break;
			case AnimationType.To:
				rotation3D = defaultOriginValue;
				rotation3D2 = this._keyValues[0];
				flag = true;
				break;
			case AnimationType.By:
				rotation3D2 = this._keyValues[0];
				value2 = defaultOriginValue;
				flag = true;
				break;
			case AnimationType.FromTo:
				rotation3D = this._keyValues[0];
				rotation3D2 = this._keyValues[1];
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			case AnimationType.FromBy:
				rotation3D = this._keyValues[0];
				rotation3D2 = AnimatedTypeHelpers.AddRotation3D(this._keyValues[0], this._keyValues[1]);
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			}
			if (flag && !AnimatedTypeHelpers.IsValidAnimationValueRotation3D(defaultOriginValue))
			{
				throw new InvalidOperationException(SR.Get("Animation_Invalid_DefaultValue", new object[]
				{
					base.GetType(),
					"origin",
					defaultOriginValue.ToString(CultureInfo.InvariantCulture)
				}));
			}
			if (flag2 && !AnimatedTypeHelpers.IsValidAnimationValueRotation3D(defaultDestinationValue))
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
					value = AnimatedTypeHelpers.ScaleRotation3D(AnimatedTypeHelpers.SubtractRotation3D(rotation3D2, rotation3D), num2);
				}
			}
			return AnimatedTypeHelpers.AddRotation3D(value2, AnimatedTypeHelpers.AddRotation3D(value, AnimatedTypeHelpers.InterpolateRotation3D(rotation3D, rotation3D2, num)));
		}

		// Token: 0x06005179 RID: 20857 RVA: 0x00192A98 File Offset: 0x00191098
		private void ValidateAnimationFunction()
		{
			this._animationType = AnimationType.Automatic;
			this._keyValues = null;
			if (this.From != null)
			{
				if (this.To != null)
				{
					this._animationType = AnimationType.FromTo;
					this._keyValues = new Rotation3D[2];
					this._keyValues[0] = this.From;
					this._keyValues[1] = this.To;
				}
				else if (this.By != null)
				{
					this._animationType = AnimationType.FromBy;
					this._keyValues = new Rotation3D[2];
					this._keyValues[0] = this.From;
					this._keyValues[1] = this.By;
				}
				else
				{
					this._animationType = AnimationType.From;
					this._keyValues = new Rotation3D[1];
					this._keyValues[0] = this.From;
				}
			}
			else if (this.To != null)
			{
				this._animationType = AnimationType.To;
				this._keyValues = new Rotation3D[1];
				this._keyValues[0] = this.To;
			}
			else if (this.By != null)
			{
				this._animationType = AnimationType.By;
				this._keyValues = new Rotation3D[1];
				this._keyValues[0] = this.By;
			}
			this._isAnimationFunctionValid = true;
		}

		// Token: 0x0600517A RID: 20858 RVA: 0x00192BB1 File Offset: 0x001911B1
		private static void AnimationFunction_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			Rotation3DAnimation rotation3DAnimation = (Rotation3DAnimation)d;
			rotation3DAnimation._isAnimationFunctionValid = false;
			rotation3DAnimation.PropertyChanged(e.Property);
		}

		// Token: 0x0600517B RID: 20859 RVA: 0x00192BCC File Offset: 0x001911CC
		private static bool ValidateFromToOrByValue(object value)
		{
			Rotation3D rotation3D = (Rotation3D)value;
			return rotation3D == null || AnimatedTypeHelpers.IsValidAnimationValueRotation3D(rotation3D);
		}

		// Token: 0x1700112E RID: 4398
		// (get) Token: 0x0600517C RID: 20860 RVA: 0x00192BEB File Offset: 0x001911EB
		// (set) Token: 0x0600517D RID: 20861 RVA: 0x00192BFD File Offset: 0x001911FD
		public Rotation3D From
		{
			get
			{
				return (Rotation3D)base.GetValue(Rotation3DAnimation.FromProperty);
			}
			set
			{
				base.SetValueInternal(Rotation3DAnimation.FromProperty, value);
			}
		}

		// Token: 0x1700112F RID: 4399
		// (get) Token: 0x0600517E RID: 20862 RVA: 0x00192C0B File Offset: 0x0019120B
		// (set) Token: 0x0600517F RID: 20863 RVA: 0x00192C1D File Offset: 0x0019121D
		public Rotation3D To
		{
			get
			{
				return (Rotation3D)base.GetValue(Rotation3DAnimation.ToProperty);
			}
			set
			{
				base.SetValueInternal(Rotation3DAnimation.ToProperty, value);
			}
		}

		// Token: 0x17001130 RID: 4400
		// (get) Token: 0x06005180 RID: 20864 RVA: 0x00192C2B File Offset: 0x0019122B
		// (set) Token: 0x06005181 RID: 20865 RVA: 0x00192C3D File Offset: 0x0019123D
		public Rotation3D By
		{
			get
			{
				return (Rotation3D)base.GetValue(Rotation3DAnimation.ByProperty);
			}
			set
			{
				base.SetValueInternal(Rotation3DAnimation.ByProperty, value);
			}
		}

		// Token: 0x17001131 RID: 4401
		// (get) Token: 0x06005182 RID: 20866 RVA: 0x00192C4B File Offset: 0x0019124B
		// (set) Token: 0x06005183 RID: 20867 RVA: 0x00192C5D File Offset: 0x0019125D
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(Rotation3DAnimation.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(Rotation3DAnimation.EasingFunctionProperty, value);
			}
		}

		// Token: 0x17001132 RID: 4402
		// (get) Token: 0x06005184 RID: 20868 RVA: 0x0017C9AC File Offset: 0x0017AFAC
		// (set) Token: 0x06005185 RID: 20869 RVA: 0x0017DD9A File Offset: 0x0017C39A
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

		// Token: 0x17001133 RID: 4403
		// (get) Token: 0x06005186 RID: 20870 RVA: 0x0017C9CC File Offset: 0x0017AFCC
		// (set) Token: 0x06005187 RID: 20871 RVA: 0x0017DDAD File Offset: 0x0017C3AD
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

		// Token: 0x04002EC7 RID: 11975
		private Rotation3D[] _keyValues;

		// Token: 0x04002EC8 RID: 11976
		private AnimationType _animationType;

		// Token: 0x04002EC9 RID: 11977
		private bool _isAnimationFunctionValid;

		// Token: 0x04002ECA RID: 11978
		public static readonly DependencyProperty FromProperty;

		// Token: 0x04002ECB RID: 11979
		public static readonly DependencyProperty ToProperty;

		// Token: 0x04002ECC RID: 11980
		public static readonly DependencyProperty ByProperty;

		// Token: 0x04002ECD RID: 11981
		public static readonly DependencyProperty EasingFunctionProperty;
	}
}
