using System;
using System.Globalization;
using System.Windows.Media.Media3D;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000849 RID: 2121
	public class Vector3DAnimation : Vector3DAnimationBase
	{
		// Token: 0x06005359 RID: 21337 RVA: 0x00198354 File Offset: 0x00196954
		static Vector3DAnimation()
		{
			Type typeFromHandle = typeof(Vector3D?);
			Type typeFromHandle2 = typeof(Vector3DAnimation);
			PropertyChangedCallback propertyChangedCallback = new PropertyChangedCallback(Vector3DAnimation.AnimationFunction_Changed);
			ValidateValueCallback validateValueCallback = new ValidateValueCallback(Vector3DAnimation.ValidateFromToOrByValue);
			Vector3DAnimation.FromProperty = DependencyProperty.Register("From", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			Vector3DAnimation.ToProperty = DependencyProperty.Register("To", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			Vector3DAnimation.ByProperty = DependencyProperty.Register("By", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			Vector3DAnimation.EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeFromHandle2);
		}

		// Token: 0x0600535A RID: 21338 RVA: 0x001983F6 File Offset: 0x001969F6
		public Vector3DAnimation()
		{
		}

		// Token: 0x0600535B RID: 21339 RVA: 0x001983FE File Offset: 0x001969FE
		public Vector3DAnimation(Vector3D toValue, Duration duration) : this()
		{
			this.To = new Vector3D?(toValue);
			base.Duration = duration;
		}

		// Token: 0x0600535C RID: 21340 RVA: 0x00198419 File Offset: 0x00196A19
		public Vector3DAnimation(Vector3D toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.To = new Vector3D?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x0600535D RID: 21341 RVA: 0x0019843B File Offset: 0x00196A3B
		public Vector3DAnimation(Vector3D fromValue, Vector3D toValue, Duration duration) : this()
		{
			this.From = new Vector3D?(fromValue);
			this.To = new Vector3D?(toValue);
			base.Duration = duration;
		}

		// Token: 0x0600535E RID: 21342 RVA: 0x00198462 File Offset: 0x00196A62
		public Vector3DAnimation(Vector3D fromValue, Vector3D toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.From = new Vector3D?(fromValue);
			this.To = new Vector3D?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x0600535F RID: 21343 RVA: 0x00198491 File Offset: 0x00196A91
		public new Vector3DAnimation Clone()
		{
			return (Vector3DAnimation)base.Clone();
		}

		// Token: 0x06005360 RID: 21344 RVA: 0x0019849E File Offset: 0x00196A9E
		protected override Freezable CreateInstanceCore()
		{
			return new Vector3DAnimation();
		}

		// Token: 0x06005361 RID: 21345 RVA: 0x001984A8 File Offset: 0x00196AA8
		protected override Vector3D GetCurrentValueCore(Vector3D defaultOriginValue, Vector3D defaultDestinationValue, AnimationClock animationClock)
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
			Vector3D vector3D = default(Vector3D);
			Vector3D vector3D2 = default(Vector3D);
			Vector3D value = default(Vector3D);
			Vector3D value2 = default(Vector3D);
			bool flag = false;
			bool flag2 = false;
			switch (this._animationType)
			{
			case AnimationType.Automatic:
				vector3D = defaultOriginValue;
				vector3D2 = defaultDestinationValue;
				flag = true;
				flag2 = true;
				break;
			case AnimationType.From:
				vector3D = this._keyValues[0];
				vector3D2 = defaultDestinationValue;
				flag2 = true;
				break;
			case AnimationType.To:
				vector3D = defaultOriginValue;
				vector3D2 = this._keyValues[0];
				flag = true;
				break;
			case AnimationType.By:
				vector3D2 = this._keyValues[0];
				value2 = defaultOriginValue;
				flag = true;
				break;
			case AnimationType.FromTo:
				vector3D = this._keyValues[0];
				vector3D2 = this._keyValues[1];
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			case AnimationType.FromBy:
				vector3D = this._keyValues[0];
				vector3D2 = AnimatedTypeHelpers.AddVector3D(this._keyValues[0], this._keyValues[1]);
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			}
			if (flag && !AnimatedTypeHelpers.IsValidAnimationValueVector3D(defaultOriginValue))
			{
				throw new InvalidOperationException(SR.Get("Animation_Invalid_DefaultValue", new object[]
				{
					base.GetType(),
					"origin",
					defaultOriginValue.ToString(CultureInfo.InvariantCulture)
				}));
			}
			if (flag2 && !AnimatedTypeHelpers.IsValidAnimationValueVector3D(defaultDestinationValue))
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
					value = AnimatedTypeHelpers.ScaleVector3D(AnimatedTypeHelpers.SubtractVector3D(vector3D2, vector3D), num2);
				}
			}
			return AnimatedTypeHelpers.AddVector3D(value2, AnimatedTypeHelpers.AddVector3D(value, AnimatedTypeHelpers.InterpolateVector3D(vector3D, vector3D2, num)));
		}

		// Token: 0x06005362 RID: 21346 RVA: 0x001986E0 File Offset: 0x00196CE0
		private void ValidateAnimationFunction()
		{
			this._animationType = AnimationType.Automatic;
			this._keyValues = null;
			if (this.From != null)
			{
				if (this.To != null)
				{
					this._animationType = AnimationType.FromTo;
					this._keyValues = new Vector3D[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.To.Value;
				}
				else if (this.By != null)
				{
					this._animationType = AnimationType.FromBy;
					this._keyValues = new Vector3D[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.By.Value;
				}
				else
				{
					this._animationType = AnimationType.From;
					this._keyValues = new Vector3D[1];
					this._keyValues[0] = this.From.Value;
				}
			}
			else if (this.To != null)
			{
				this._animationType = AnimationType.To;
				this._keyValues = new Vector3D[1];
				this._keyValues[0] = this.To.Value;
			}
			else if (this.By != null)
			{
				this._animationType = AnimationType.By;
				this._keyValues = new Vector3D[1];
				this._keyValues[0] = this.By.Value;
			}
			this._isAnimationFunctionValid = true;
		}

		// Token: 0x06005363 RID: 21347 RVA: 0x00198878 File Offset: 0x00196E78
		private static void AnimationFunction_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			Vector3DAnimation vector3DAnimation = (Vector3DAnimation)d;
			vector3DAnimation._isAnimationFunctionValid = false;
			vector3DAnimation.PropertyChanged(e.Property);
		}

		// Token: 0x06005364 RID: 21348 RVA: 0x00198894 File Offset: 0x00196E94
		private static bool ValidateFromToOrByValue(object value)
		{
			Vector3D? vector3D = (Vector3D?)value;
			return vector3D == null || AnimatedTypeHelpers.IsValidAnimationValueVector3D(vector3D.Value);
		}

		// Token: 0x17001187 RID: 4487
		// (get) Token: 0x06005365 RID: 21349 RVA: 0x001988BF File Offset: 0x00196EBF
		// (set) Token: 0x06005366 RID: 21350 RVA: 0x001988D1 File Offset: 0x00196ED1
		public Vector3D? From
		{
			get
			{
				return (Vector3D?)base.GetValue(Vector3DAnimation.FromProperty);
			}
			set
			{
				base.SetValueInternal(Vector3DAnimation.FromProperty, value);
			}
		}

		// Token: 0x17001188 RID: 4488
		// (get) Token: 0x06005367 RID: 21351 RVA: 0x001988E4 File Offset: 0x00196EE4
		// (set) Token: 0x06005368 RID: 21352 RVA: 0x001988F6 File Offset: 0x00196EF6
		public Vector3D? To
		{
			get
			{
				return (Vector3D?)base.GetValue(Vector3DAnimation.ToProperty);
			}
			set
			{
				base.SetValueInternal(Vector3DAnimation.ToProperty, value);
			}
		}

		// Token: 0x17001189 RID: 4489
		// (get) Token: 0x06005369 RID: 21353 RVA: 0x00198909 File Offset: 0x00196F09
		// (set) Token: 0x0600536A RID: 21354 RVA: 0x0019891B File Offset: 0x00196F1B
		public Vector3D? By
		{
			get
			{
				return (Vector3D?)base.GetValue(Vector3DAnimation.ByProperty);
			}
			set
			{
				base.SetValueInternal(Vector3DAnimation.ByProperty, value);
			}
		}

		// Token: 0x1700118A RID: 4490
		// (get) Token: 0x0600536B RID: 21355 RVA: 0x0019892E File Offset: 0x00196F2E
		// (set) Token: 0x0600536C RID: 21356 RVA: 0x00198940 File Offset: 0x00196F40
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(Vector3DAnimation.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(Vector3DAnimation.EasingFunctionProperty, value);
			}
		}

		// Token: 0x1700118B RID: 4491
		// (get) Token: 0x0600536D RID: 21357 RVA: 0x0017C9AC File Offset: 0x0017AFAC
		// (set) Token: 0x0600536E RID: 21358 RVA: 0x0017DD9A File Offset: 0x0017C39A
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

		// Token: 0x1700118C RID: 4492
		// (get) Token: 0x0600536F RID: 21359 RVA: 0x0017C9CC File Offset: 0x0017AFCC
		// (set) Token: 0x06005370 RID: 21360 RVA: 0x0017DDAD File Offset: 0x0017C3AD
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

		// Token: 0x04002F0E RID: 12046
		private Vector3D[] _keyValues;

		// Token: 0x04002F0F RID: 12047
		private AnimationType _animationType;

		// Token: 0x04002F10 RID: 12048
		private bool _isAnimationFunctionValid;

		// Token: 0x04002F11 RID: 12049
		public static readonly DependencyProperty FromProperty;

		// Token: 0x04002F12 RID: 12050
		public static readonly DependencyProperty ToProperty;

		// Token: 0x04002F13 RID: 12051
		public static readonly DependencyProperty ByProperty;

		// Token: 0x04002F14 RID: 12052
		public static readonly DependencyProperty EasingFunctionProperty;
	}
}
