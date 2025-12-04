using System;
using System.Globalization;
using System.Windows.Media.Media3D;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000810 RID: 2064
	public class Point3DAnimation : Point3DAnimationBase
	{
		// Token: 0x0600501C RID: 20508 RVA: 0x0018DA6C File Offset: 0x0018C06C
		static Point3DAnimation()
		{
			Type typeFromHandle = typeof(Point3D?);
			Type typeFromHandle2 = typeof(Point3DAnimation);
			PropertyChangedCallback propertyChangedCallback = new PropertyChangedCallback(Point3DAnimation.AnimationFunction_Changed);
			ValidateValueCallback validateValueCallback = new ValidateValueCallback(Point3DAnimation.ValidateFromToOrByValue);
			Point3DAnimation.FromProperty = DependencyProperty.Register("From", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			Point3DAnimation.ToProperty = DependencyProperty.Register("To", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			Point3DAnimation.ByProperty = DependencyProperty.Register("By", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			Point3DAnimation.EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeFromHandle2);
		}

		// Token: 0x0600501D RID: 20509 RVA: 0x0018DB0E File Offset: 0x0018C10E
		public Point3DAnimation()
		{
		}

		// Token: 0x0600501E RID: 20510 RVA: 0x0018DB16 File Offset: 0x0018C116
		public Point3DAnimation(Point3D toValue, Duration duration) : this()
		{
			this.To = new Point3D?(toValue);
			base.Duration = duration;
		}

		// Token: 0x0600501F RID: 20511 RVA: 0x0018DB31 File Offset: 0x0018C131
		public Point3DAnimation(Point3D toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.To = new Point3D?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06005020 RID: 20512 RVA: 0x0018DB53 File Offset: 0x0018C153
		public Point3DAnimation(Point3D fromValue, Point3D toValue, Duration duration) : this()
		{
			this.From = new Point3D?(fromValue);
			this.To = new Point3D?(toValue);
			base.Duration = duration;
		}

		// Token: 0x06005021 RID: 20513 RVA: 0x0018DB7A File Offset: 0x0018C17A
		public Point3DAnimation(Point3D fromValue, Point3D toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.From = new Point3D?(fromValue);
			this.To = new Point3D?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06005022 RID: 20514 RVA: 0x0018DBA9 File Offset: 0x0018C1A9
		public new Point3DAnimation Clone()
		{
			return (Point3DAnimation)base.Clone();
		}

		// Token: 0x06005023 RID: 20515 RVA: 0x0018DBB6 File Offset: 0x0018C1B6
		protected override Freezable CreateInstanceCore()
		{
			return new Point3DAnimation();
		}

		// Token: 0x06005024 RID: 20516 RVA: 0x0018DBC0 File Offset: 0x0018C1C0
		protected override Point3D GetCurrentValueCore(Point3D defaultOriginValue, Point3D defaultDestinationValue, AnimationClock animationClock)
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
			Point3D point3D = default(Point3D);
			Point3D point3D2 = default(Point3D);
			Point3D value = default(Point3D);
			Point3D value2 = default(Point3D);
			bool flag = false;
			bool flag2 = false;
			switch (this._animationType)
			{
			case AnimationType.Automatic:
				point3D = defaultOriginValue;
				point3D2 = defaultDestinationValue;
				flag = true;
				flag2 = true;
				break;
			case AnimationType.From:
				point3D = this._keyValues[0];
				point3D2 = defaultDestinationValue;
				flag2 = true;
				break;
			case AnimationType.To:
				point3D = defaultOriginValue;
				point3D2 = this._keyValues[0];
				flag = true;
				break;
			case AnimationType.By:
				point3D2 = this._keyValues[0];
				value2 = defaultOriginValue;
				flag = true;
				break;
			case AnimationType.FromTo:
				point3D = this._keyValues[0];
				point3D2 = this._keyValues[1];
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			case AnimationType.FromBy:
				point3D = this._keyValues[0];
				point3D2 = AnimatedTypeHelpers.AddPoint3D(this._keyValues[0], this._keyValues[1]);
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			}
			if (flag && !AnimatedTypeHelpers.IsValidAnimationValuePoint3D(defaultOriginValue))
			{
				throw new InvalidOperationException(SR.Get("Animation_Invalid_DefaultValue", new object[]
				{
					base.GetType(),
					"origin",
					defaultOriginValue.ToString(CultureInfo.InvariantCulture)
				}));
			}
			if (flag2 && !AnimatedTypeHelpers.IsValidAnimationValuePoint3D(defaultDestinationValue))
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
					value = AnimatedTypeHelpers.ScalePoint3D(AnimatedTypeHelpers.SubtractPoint3D(point3D2, point3D), num2);
				}
			}
			return AnimatedTypeHelpers.AddPoint3D(value2, AnimatedTypeHelpers.AddPoint3D(value, AnimatedTypeHelpers.InterpolatePoint3D(point3D, point3D2, num)));
		}

		// Token: 0x06005025 RID: 20517 RVA: 0x0018DDF8 File Offset: 0x0018C3F8
		private void ValidateAnimationFunction()
		{
			this._animationType = AnimationType.Automatic;
			this._keyValues = null;
			if (this.From != null)
			{
				if (this.To != null)
				{
					this._animationType = AnimationType.FromTo;
					this._keyValues = new Point3D[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.To.Value;
				}
				else if (this.By != null)
				{
					this._animationType = AnimationType.FromBy;
					this._keyValues = new Point3D[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.By.Value;
				}
				else
				{
					this._animationType = AnimationType.From;
					this._keyValues = new Point3D[1];
					this._keyValues[0] = this.From.Value;
				}
			}
			else if (this.To != null)
			{
				this._animationType = AnimationType.To;
				this._keyValues = new Point3D[1];
				this._keyValues[0] = this.To.Value;
			}
			else if (this.By != null)
			{
				this._animationType = AnimationType.By;
				this._keyValues = new Point3D[1];
				this._keyValues[0] = this.By.Value;
			}
			this._isAnimationFunctionValid = true;
		}

		// Token: 0x06005026 RID: 20518 RVA: 0x0018DF90 File Offset: 0x0018C590
		private static void AnimationFunction_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			Point3DAnimation point3DAnimation = (Point3DAnimation)d;
			point3DAnimation._isAnimationFunctionValid = false;
			point3DAnimation.PropertyChanged(e.Property);
		}

		// Token: 0x06005027 RID: 20519 RVA: 0x0018DFAC File Offset: 0x0018C5AC
		private static bool ValidateFromToOrByValue(object value)
		{
			Point3D? point3D = (Point3D?)value;
			return point3D == null || AnimatedTypeHelpers.IsValidAnimationValuePoint3D(point3D.Value);
		}

		// Token: 0x170010E6 RID: 4326
		// (get) Token: 0x06005028 RID: 20520 RVA: 0x0018DFD7 File Offset: 0x0018C5D7
		// (set) Token: 0x06005029 RID: 20521 RVA: 0x0018DFE9 File Offset: 0x0018C5E9
		public Point3D? From
		{
			get
			{
				return (Point3D?)base.GetValue(Point3DAnimation.FromProperty);
			}
			set
			{
				base.SetValueInternal(Point3DAnimation.FromProperty, value);
			}
		}

		// Token: 0x170010E7 RID: 4327
		// (get) Token: 0x0600502A RID: 20522 RVA: 0x0018DFFC File Offset: 0x0018C5FC
		// (set) Token: 0x0600502B RID: 20523 RVA: 0x0018E00E File Offset: 0x0018C60E
		public Point3D? To
		{
			get
			{
				return (Point3D?)base.GetValue(Point3DAnimation.ToProperty);
			}
			set
			{
				base.SetValueInternal(Point3DAnimation.ToProperty, value);
			}
		}

		// Token: 0x170010E8 RID: 4328
		// (get) Token: 0x0600502C RID: 20524 RVA: 0x0018E021 File Offset: 0x0018C621
		// (set) Token: 0x0600502D RID: 20525 RVA: 0x0018E033 File Offset: 0x0018C633
		public Point3D? By
		{
			get
			{
				return (Point3D?)base.GetValue(Point3DAnimation.ByProperty);
			}
			set
			{
				base.SetValueInternal(Point3DAnimation.ByProperty, value);
			}
		}

		// Token: 0x170010E9 RID: 4329
		// (get) Token: 0x0600502E RID: 20526 RVA: 0x0018E046 File Offset: 0x0018C646
		// (set) Token: 0x0600502F RID: 20527 RVA: 0x0018E058 File Offset: 0x0018C658
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(Point3DAnimation.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(Point3DAnimation.EasingFunctionProperty, value);
			}
		}

		// Token: 0x170010EA RID: 4330
		// (get) Token: 0x06005030 RID: 20528 RVA: 0x0017C9AC File Offset: 0x0017AFAC
		// (set) Token: 0x06005031 RID: 20529 RVA: 0x0017DD9A File Offset: 0x0017C39A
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

		// Token: 0x170010EB RID: 4331
		// (get) Token: 0x06005032 RID: 20530 RVA: 0x0017C9CC File Offset: 0x0017AFCC
		// (set) Token: 0x06005033 RID: 20531 RVA: 0x0017DDAD File Offset: 0x0017C3AD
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

		// Token: 0x04002E8A RID: 11914
		private Point3D[] _keyValues;

		// Token: 0x04002E8B RID: 11915
		private AnimationType _animationType;

		// Token: 0x04002E8C RID: 11916
		private bool _isAnimationFunctionValid;

		// Token: 0x04002E8D RID: 11917
		public static readonly DependencyProperty FromProperty;

		// Token: 0x04002E8E RID: 11918
		public static readonly DependencyProperty ToProperty;

		// Token: 0x04002E8F RID: 11919
		public static readonly DependencyProperty ByProperty;

		// Token: 0x04002E90 RID: 11920
		public static readonly DependencyProperty EasingFunctionProperty;
	}
}
