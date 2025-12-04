using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007DE RID: 2014
	public class EasingDoubleKeyFrame : DoubleKeyFrame
	{
		// Token: 0x06004DCE RID: 19918 RVA: 0x001847AF File Offset: 0x00182DAF
		public EasingDoubleKeyFrame()
		{
		}

		// Token: 0x06004DCF RID: 19919 RVA: 0x0018729F File Offset: 0x0018589F
		public EasingDoubleKeyFrame(double value) : this()
		{
			base.Value = value;
		}

		// Token: 0x06004DD0 RID: 19920 RVA: 0x001872AE File Offset: 0x001858AE
		public EasingDoubleKeyFrame(double value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x06004DD1 RID: 19921 RVA: 0x001872C4 File Offset: 0x001858C4
		public EasingDoubleKeyFrame(double value, KeyTime keyTime, IEasingFunction easingFunction) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
			this.EasingFunction = easingFunction;
		}

		// Token: 0x06004DD2 RID: 19922 RVA: 0x001872E1 File Offset: 0x001858E1
		protected override Freezable CreateInstanceCore()
		{
			return new EasingDoubleKeyFrame();
		}

		// Token: 0x06004DD3 RID: 19923 RVA: 0x001872E8 File Offset: 0x001858E8
		protected override double InterpolateValueCore(double baseValue, double keyFrameProgress)
		{
			IEasingFunction easingFunction = this.EasingFunction;
			if (easingFunction != null)
			{
				keyFrameProgress = easingFunction.Ease(keyFrameProgress);
			}
			if (keyFrameProgress == 0.0)
			{
				return baseValue;
			}
			if (keyFrameProgress == 1.0)
			{
				return base.Value;
			}
			return AnimatedTypeHelpers.InterpolateDouble(baseValue, base.Value, keyFrameProgress);
		}

		// Token: 0x17001087 RID: 4231
		// (get) Token: 0x06004DD4 RID: 19924 RVA: 0x00187336 File Offset: 0x00185936
		// (set) Token: 0x06004DD5 RID: 19925 RVA: 0x00187348 File Offset: 0x00185948
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(EasingDoubleKeyFrame.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(EasingDoubleKeyFrame.EasingFunctionProperty, value);
			}
		}

		// Token: 0x04002E43 RID: 11843
		public static readonly DependencyProperty EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeof(EasingDoubleKeyFrame));
	}
}
