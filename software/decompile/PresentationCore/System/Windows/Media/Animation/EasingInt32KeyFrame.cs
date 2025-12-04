using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007E0 RID: 2016
	public class EasingInt32KeyFrame : Int32KeyFrame
	{
		// Token: 0x06004DE0 RID: 19936 RVA: 0x00184A5F File Offset: 0x0018305F
		public EasingInt32KeyFrame()
		{
		}

		// Token: 0x06004DE1 RID: 19937 RVA: 0x00187457 File Offset: 0x00185A57
		public EasingInt32KeyFrame(int value) : this()
		{
			base.Value = value;
		}

		// Token: 0x06004DE2 RID: 19938 RVA: 0x00187466 File Offset: 0x00185A66
		public EasingInt32KeyFrame(int value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x06004DE3 RID: 19939 RVA: 0x0018747C File Offset: 0x00185A7C
		public EasingInt32KeyFrame(int value, KeyTime keyTime, IEasingFunction easingFunction) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
			this.EasingFunction = easingFunction;
		}

		// Token: 0x06004DE4 RID: 19940 RVA: 0x00187499 File Offset: 0x00185A99
		protected override Freezable CreateInstanceCore()
		{
			return new EasingInt32KeyFrame();
		}

		// Token: 0x06004DE5 RID: 19941 RVA: 0x001874A0 File Offset: 0x00185AA0
		protected override int InterpolateValueCore(int baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateInt32(baseValue, base.Value, keyFrameProgress);
		}

		// Token: 0x17001089 RID: 4233
		// (get) Token: 0x06004DE6 RID: 19942 RVA: 0x001874EE File Offset: 0x00185AEE
		// (set) Token: 0x06004DE7 RID: 19943 RVA: 0x00187500 File Offset: 0x00185B00
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(EasingInt32KeyFrame.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(EasingInt32KeyFrame.EasingFunctionProperty, value);
			}
		}

		// Token: 0x04002E45 RID: 11845
		public static readonly DependencyProperty EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeof(EasingInt32KeyFrame));
	}
}
