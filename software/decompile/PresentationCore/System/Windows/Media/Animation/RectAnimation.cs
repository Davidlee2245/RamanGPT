using System;
using System.Globalization;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200081F RID: 2079
	public class RectAnimation : RectAnimationBase
	{
		// Token: 0x06005112 RID: 20754 RVA: 0x0019125C File Offset: 0x0018F85C
		static RectAnimation()
		{
			Type typeFromHandle = typeof(Rect?);
			Type typeFromHandle2 = typeof(RectAnimation);
			PropertyChangedCallback propertyChangedCallback = new PropertyChangedCallback(RectAnimation.AnimationFunction_Changed);
			ValidateValueCallback validateValueCallback = new ValidateValueCallback(RectAnimation.ValidateFromToOrByValue);
			RectAnimation.FromProperty = DependencyProperty.Register("From", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			RectAnimation.ToProperty = DependencyProperty.Register("To", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			RectAnimation.ByProperty = DependencyProperty.Register("By", typeFromHandle, typeFromHandle2, new PropertyMetadata(null, propertyChangedCallback), validateValueCallback);
			RectAnimation.EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeFromHandle2);
		}

		// Token: 0x06005113 RID: 20755 RVA: 0x001912FE File Offset: 0x0018F8FE
		public RectAnimation()
		{
		}

		// Token: 0x06005114 RID: 20756 RVA: 0x00191306 File Offset: 0x0018F906
		public RectAnimation(Rect toValue, Duration duration) : this()
		{
			this.To = new Rect?(toValue);
			base.Duration = duration;
		}

		// Token: 0x06005115 RID: 20757 RVA: 0x00191321 File Offset: 0x0018F921
		public RectAnimation(Rect toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.To = new Rect?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06005116 RID: 20758 RVA: 0x00191343 File Offset: 0x0018F943
		public RectAnimation(Rect fromValue, Rect toValue, Duration duration) : this()
		{
			this.From = new Rect?(fromValue);
			this.To = new Rect?(toValue);
			base.Duration = duration;
		}

		// Token: 0x06005117 RID: 20759 RVA: 0x0019136A File Offset: 0x0018F96A
		public RectAnimation(Rect fromValue, Rect toValue, Duration duration, FillBehavior fillBehavior) : this()
		{
			this.From = new Rect?(fromValue);
			this.To = new Rect?(toValue);
			base.Duration = duration;
			base.FillBehavior = fillBehavior;
		}

		// Token: 0x06005118 RID: 20760 RVA: 0x00191399 File Offset: 0x0018F999
		public new RectAnimation Clone()
		{
			return (RectAnimation)base.Clone();
		}

		// Token: 0x06005119 RID: 20761 RVA: 0x001913A6 File Offset: 0x0018F9A6
		protected override Freezable CreateInstanceCore()
		{
			return new RectAnimation();
		}

		// Token: 0x0600511A RID: 20762 RVA: 0x001913B0 File Offset: 0x0018F9B0
		protected override Rect GetCurrentValueCore(Rect defaultOriginValue, Rect defaultDestinationValue, AnimationClock animationClock)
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
			Rect rect = default(Rect);
			Rect rect2 = default(Rect);
			Rect value = default(Rect);
			Rect value2 = default(Rect);
			bool flag = false;
			bool flag2 = false;
			switch (this._animationType)
			{
			case AnimationType.Automatic:
				rect = defaultOriginValue;
				rect2 = defaultDestinationValue;
				flag = true;
				flag2 = true;
				break;
			case AnimationType.From:
				rect = this._keyValues[0];
				rect2 = defaultDestinationValue;
				flag2 = true;
				break;
			case AnimationType.To:
				rect = defaultOriginValue;
				rect2 = this._keyValues[0];
				flag = true;
				break;
			case AnimationType.By:
				rect2 = this._keyValues[0];
				value2 = defaultOriginValue;
				flag = true;
				break;
			case AnimationType.FromTo:
				rect = this._keyValues[0];
				rect2 = this._keyValues[1];
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			case AnimationType.FromBy:
				rect = this._keyValues[0];
				rect2 = AnimatedTypeHelpers.AddRect(this._keyValues[0], this._keyValues[1]);
				if (this.IsAdditive)
				{
					value2 = defaultOriginValue;
					flag = true;
				}
				break;
			}
			if (flag && !AnimatedTypeHelpers.IsValidAnimationValueRect(defaultOriginValue))
			{
				throw new InvalidOperationException(SR.Get("Animation_Invalid_DefaultValue", new object[]
				{
					base.GetType(),
					"origin",
					defaultOriginValue.ToString(CultureInfo.InvariantCulture)
				}));
			}
			if (flag2 && !AnimatedTypeHelpers.IsValidAnimationValueRect(defaultDestinationValue))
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
					value = AnimatedTypeHelpers.ScaleRect(AnimatedTypeHelpers.SubtractRect(rect2, rect), num2);
				}
			}
			return AnimatedTypeHelpers.AddRect(value2, AnimatedTypeHelpers.AddRect(value, AnimatedTypeHelpers.InterpolateRect(rect, rect2, num)));
		}

		// Token: 0x0600511B RID: 20763 RVA: 0x001915E8 File Offset: 0x0018FBE8
		private void ValidateAnimationFunction()
		{
			this._animationType = AnimationType.Automatic;
			this._keyValues = null;
			if (this.From != null)
			{
				if (this.To != null)
				{
					this._animationType = AnimationType.FromTo;
					this._keyValues = new Rect[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.To.Value;
				}
				else if (this.By != null)
				{
					this._animationType = AnimationType.FromBy;
					this._keyValues = new Rect[2];
					this._keyValues[0] = this.From.Value;
					this._keyValues[1] = this.By.Value;
				}
				else
				{
					this._animationType = AnimationType.From;
					this._keyValues = new Rect[1];
					this._keyValues[0] = this.From.Value;
				}
			}
			else if (this.To != null)
			{
				this._animationType = AnimationType.To;
				this._keyValues = new Rect[1];
				this._keyValues[0] = this.To.Value;
			}
			else if (this.By != null)
			{
				this._animationType = AnimationType.By;
				this._keyValues = new Rect[1];
				this._keyValues[0] = this.By.Value;
			}
			this._isAnimationFunctionValid = true;
		}

		// Token: 0x0600511C RID: 20764 RVA: 0x00191780 File Offset: 0x0018FD80
		private static void AnimationFunction_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			RectAnimation rectAnimation = (RectAnimation)d;
			rectAnimation._isAnimationFunctionValid = false;
			rectAnimation.PropertyChanged(e.Property);
		}

		// Token: 0x0600511D RID: 20765 RVA: 0x0019179C File Offset: 0x0018FD9C
		private static bool ValidateFromToOrByValue(object value)
		{
			Rect? rect = (Rect?)value;
			return rect == null || AnimatedTypeHelpers.IsValidAnimationValueRect(rect.Value);
		}

		// Token: 0x1700111A RID: 4378
		// (get) Token: 0x0600511E RID: 20766 RVA: 0x001917C7 File Offset: 0x0018FDC7
		// (set) Token: 0x0600511F RID: 20767 RVA: 0x001917D9 File Offset: 0x0018FDD9
		public Rect? From
		{
			get
			{
				return (Rect?)base.GetValue(RectAnimation.FromProperty);
			}
			set
			{
				base.SetValueInternal(RectAnimation.FromProperty, value);
			}
		}

		// Token: 0x1700111B RID: 4379
		// (get) Token: 0x06005120 RID: 20768 RVA: 0x001917EC File Offset: 0x0018FDEC
		// (set) Token: 0x06005121 RID: 20769 RVA: 0x001917FE File Offset: 0x0018FDFE
		public Rect? To
		{
			get
			{
				return (Rect?)base.GetValue(RectAnimation.ToProperty);
			}
			set
			{
				base.SetValueInternal(RectAnimation.ToProperty, value);
			}
		}

		// Token: 0x1700111C RID: 4380
		// (get) Token: 0x06005122 RID: 20770 RVA: 0x00191811 File Offset: 0x0018FE11
		// (set) Token: 0x06005123 RID: 20771 RVA: 0x00191823 File Offset: 0x0018FE23
		public Rect? By
		{
			get
			{
				return (Rect?)base.GetValue(RectAnimation.ByProperty);
			}
			set
			{
				base.SetValueInternal(RectAnimation.ByProperty, value);
			}
		}

		// Token: 0x1700111D RID: 4381
		// (get) Token: 0x06005124 RID: 20772 RVA: 0x00191836 File Offset: 0x0018FE36
		// (set) Token: 0x06005125 RID: 20773 RVA: 0x00191848 File Offset: 0x0018FE48
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(RectAnimation.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(RectAnimation.EasingFunctionProperty, value);
			}
		}

		// Token: 0x1700111E RID: 4382
		// (get) Token: 0x06005126 RID: 20774 RVA: 0x0017C9AC File Offset: 0x0017AFAC
		// (set) Token: 0x06005127 RID: 20775 RVA: 0x0017DD9A File Offset: 0x0017C39A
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

		// Token: 0x1700111F RID: 4383
		// (get) Token: 0x06005128 RID: 20776 RVA: 0x0017C9CC File Offset: 0x0017AFCC
		// (set) Token: 0x06005129 RID: 20777 RVA: 0x0017DDAD File Offset: 0x0017C3AD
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

		// Token: 0x04002EB6 RID: 11958
		private Rect[] _keyValues;

		// Token: 0x04002EB7 RID: 11959
		private AnimationType _animationType;

		// Token: 0x04002EB8 RID: 11960
		private bool _isAnimationFunctionValid;

		// Token: 0x04002EB9 RID: 11961
		public static readonly DependencyProperty FromProperty;

		// Token: 0x04002EBA RID: 11962
		public static readonly DependencyProperty ToProperty;

		// Token: 0x04002EBB RID: 11963
		public static readonly DependencyProperty ByProperty;

		// Token: 0x04002EBC RID: 11964
		public static readonly DependencyProperty EasingFunctionProperty;
	}
}
