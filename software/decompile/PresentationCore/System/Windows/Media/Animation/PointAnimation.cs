using System;
using System.Globalization;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000816 RID: 2070
	public class PointAnimation : PointAnimationBase
	{
		// Token: 0x0600507A RID: 20602 RVA: 0x0018EF68 File Offset: 0x0018D568
		static PointAnimation()
		{
			Type typeFromHandle = typeof(Point?);
			Type typeFromHandle2 = typeof(PointAnimation);
			PropertyChangedCallback propertyChangedCallback = new PropertyChangedCallback(PointAnimation.AnimationFunction_Changed);
			ValidateValueCallback validateValueCallback = new ValidateValueCallback(PointAnimation.ValidateFromToOrByValue);
			PointAnimation.FromProperty = DependencyProperty.Register("From", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			PointAnimation.ToProperty = DependencyProperty.Register("To", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			PointAnimation.ByProperty = DependencyProperty.Register("By", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			PointAnimation.EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeFromHandle2);
		}

		// Token: 0x0600507B RID: 20603 RVA: 0x0017D483 File Offset: 0x0017BA83
		public PointAnimation()
		{
		}

		// Token: 0x0600507C RID: 20604 RVA: 0x0018F00A File Offset: 0x0018D60A
		public PointAnimation(Point toValue, Duration duration) : this()
		{
			this.To = new Point?(toValue);
			base.Duration = duration;
		}

		// Token: 0x0600507D RID: 20605 RVA: 0x0018F025 File Offset: 0x0018D625
		public PointAnimation(Point toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.To = new Point?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x0600507E RID: 20606 RVA: 0x0018F047 File Offset: 0x0018D647
		public PointAnimation(Point fromValue, Point toValue, Duration duration) : this()
		{
			this.From = new Point?(fromValue);
			this.To = new Point?(toValue);
			base.Duration = duration;
		}

		// Token: 0x0600507F RID: 20607 RVA: 0x0018F06E File Offset: 0x0018D66E
		public PointAnimation(Point fromValue, Point toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.From = new Point?(fromValue);
			this.To = new Point?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06005080 RID: 20608 RVA: 0x0018F09D File Offset: 0x0018D69D
		public new PointAnimation Clone()
		{
			return (PointAnimation)base.Clone();
		}

		// Token: 0x06005081 RID: 20609 RVA: 0x0018F0AA File Offset: 0x0018D6AA
		protected override Freezable CreateInstanceCore()
		{
			return new PointAnimation();
		}

		// Token: 0x06005082 RID: 20610 RVA: 0x0018F0B4 File Offset: 0x0018D6B4
		protected override Point GetCurrentValueCore(Point defaultOriginValue, Point defaultDestinationValue, AnimationClock animationClock)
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
			Point point = default(Point);
			Point point2 = default(Point);
			Point value = default(Point);
			Point value2 = default(Point);
			bool flag = false;
			bool flag2 = false;
			switch (this._animationType)
			{
			case AnimationType.Automatic:
				point = defaultOriginValue;
				point2 = defaultDestinationValue;
				flag = true;
				flag2 = true;
				break;
			case AnimationType.From:
				point = this._keyValues[0];
				point2 = defaultDestinationValue;
				flag2 = true;
				break;
			case AnimationType.To:
				point = defaultOriginValue;
				point2 = this._keyValues[0];
				flag = true;
				break;
			case AnimationType.By:
				point2 = this._keyValues[0];
				value2 = defaultOriginValue;
				flag = true;
				break;
			case AnimationType.FromTo:
				point = this._keyValues[0];
				point2 = this._keyValues[1];
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			case AnimationType.FromBy:
				point = this._keyValues[0];
				point2 = AnimatedTypeHelpers.AddPoint(this._keyValues[0], this._keyValues[1]);
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			}
			if (flag && !AnimatedTypeHelpers.IsValidAnimationValuePoint(defaultOriginValue))
			{
				throw new InvalidOperationException(SR.Get("Animation_Invalid_DefaultValue", new object[]
				{
					base.GetType(),
					"origin",
					defaultOriginValue.ToString(CultureInfo.InvariantCulture)
				}));
			}
			if (flag2 && !AnimatedTypeHelpers.IsValidAnimationValuePoint(defaultDestinationValue))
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
					value = AnimatedTypeHelpers.ScalePoint(AnimatedTypeHelpers.SubtractPoint(point2, point), num2);
				}
			}
			return AnimatedTypeHelpers.AddPoint(value2, AnimatedTypeHelpers.AddPoint(value, AnimatedTypeHelpers.InterpolatePoint(point, point2, num)));
		}

		// Token: 0x06005083 RID: 20611 RVA: 0x0018F2EC File Offset: 0x0018D8EC
		private void ValidateAnimationFunction()
		{
			this._animationType = AnimationType.Automatic;
			this._keyValues = null;
			if (this.From != null)
			{
				if (this.To != null)
				{
					this._animationType = AnimationType.FromTo;
					this._keyValues = new Point[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.To.Value;
				}
				else if (this.By != null)
				{
					this._animationType = AnimationType.FromBy;
					this._keyValues = new Point[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.By.Value;
				}
				else
				{
					this._animationType = AnimationType.From;
					this._keyValues = new Point[1];
					this._keyValues[0] = this.From.Value;
				}
			}
			else if (this.To != null)
			{
				this._animationType = AnimationType.To;
				this._keyValues = new Point[1];
				this._keyValues[0] = this.To.Value;
			}
			else if (this.By != null)
			{
				this._animationType = AnimationType.By;
				this._keyValues = new Point[1];
				this._keyValues[0] = this.By.Value;
			}
			this._isAnimationFunctionValid = true;
		}

		// Token: 0x06005084 RID: 20612 RVA: 0x0018F484 File Offset: 0x0018DA84
		private static void AnimationFunction_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			PointAnimation pointAnimation = (PointAnimation)d;
			pointAnimation._isAnimationFunctionValid = false;
			pointAnimation.PropertyChanged(e.Property);
		}

		// Token: 0x06005085 RID: 20613 RVA: 0x0018F4A0 File Offset: 0x0018DAA0
		private static bool ValidateFromToOrByValue(object value)
		{
			Point? point = (Point?)value;
			return point == null || AnimatedTypeHelpers.IsValidAnimationValuePoint(point.Value);
		}

		// Token: 0x170010FA RID: 4346
		// (get) Token: 0x06005086 RID: 20614 RVA: 0x0018F4CB File Offset: 0x0018DACB
		// (set) Token: 0x06005087 RID: 20615 RVA: 0x0018F4DD File Offset: 0x0018DADD
		public Point? From
		{
			get
			{
				return (Point?)base.GetValue(PointAnimation.FromProperty);
			}
			set
			{
				base.SetValueInternal(PointAnimation.FromProperty, value);
			}
		}

		// Token: 0x170010FB RID: 4347
		// (get) Token: 0x06005088 RID: 20616 RVA: 0x0018F4F0 File Offset: 0x0018DAF0
		// (set) Token: 0x06005089 RID: 20617 RVA: 0x0018F502 File Offset: 0x0018DB02
		public Point? To
		{
			get
			{
				return (Point?)base.GetValue(PointAnimation.ToProperty);
			}
			set
			{
				base.SetValueInternal(PointAnimation.ToProperty, value);
			}
		}

		// Token: 0x170010FC RID: 4348
		// (get) Token: 0x0600508A RID: 20618 RVA: 0x0018F515 File Offset: 0x0018DB15
		// (set) Token: 0x0600508B RID: 20619 RVA: 0x0018F527 File Offset: 0x0018DB27
		public Point? By
		{
			get
			{
				return (Point?)base.GetValue(PointAnimation.ByProperty);
			}
			set
			{
				base.SetValueInternal(PointAnimation.ByProperty, value);
			}
		}

		// Token: 0x170010FD RID: 4349
		// (get) Token: 0x0600508C RID: 20620 RVA: 0x0018F53A File Offset: 0x0018DB3A
		// (set) Token: 0x0600508D RID: 20621 RVA: 0x0018F54C File Offset: 0x0018DB4C
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(PointAnimation.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(PointAnimation.EasingFunctionProperty, value);
			}
		}

		// Token: 0x170010FE RID: 4350
		// (get) Token: 0x0600508E RID: 20622 RVA: 0x0017C9AC File Offset: 0x0017AFAC
		// (set) Token: 0x0600508F RID: 20623 RVA: 0x0017DD9A File Offset: 0x0017C39A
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

		// Token: 0x170010FF RID: 4351
		// (get) Token: 0x06005090 RID: 20624 RVA: 0x0017C9CC File Offset: 0x0017AFCC
		// (set) Token: 0x06005091 RID: 20625 RVA: 0x0017DDAD File Offset: 0x0017C3AD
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

		// Token: 0x04002E9B RID: 11931
		private Point[] _keyValues;

		// Token: 0x04002E9C RID: 11932
		private AnimationType _animationType;

		// Token: 0x04002E9D RID: 11933
		private bool _isAnimationFunctionValid;

		// Token: 0x04002E9E RID: 11934
		public static readonly DependencyProperty FromProperty;

		// Token: 0x04002E9F RID: 11935
		public static readonly DependencyProperty ToProperty;

		// Token: 0x04002EA0 RID: 11936
		public static readonly DependencyProperty ByProperty;

		// Token: 0x04002EA1 RID: 11937
		public static readonly DependencyProperty EasingFunctionProperty;
	}
}
