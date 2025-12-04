using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007E5 RID: 2021
	public class EasingRectKeyFrame : RectKeyFrame
	{
		// Token: 0x06004E0D RID: 19981 RVA: 0x001853C7 File Offset: 0x001839C7
		public EasingRectKeyFrame()
		{
		}

		// Token: 0x06004E0E RID: 19982 RVA: 0x001878A3 File Offset: 0x00185EA3
		public EasingRectKeyFrame(Rect value) : this()
		{
			base.Value = value;
		}

		// Token: 0x06004E0F RID: 19983 RVA: 0x001878B2 File Offset: 0x00185EB2
		public EasingRectKeyFrame(Rect value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x06004E10 RID: 19984 RVA: 0x001878C8 File Offset: 0x00185EC8
		public EasingRectKeyFrame(Rect value, KeyTime keyTime, IEasingFunction easingFunction) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
			this.EasingFunction = easingFunction;
		}

		// Token: 0x06004E11 RID: 19985 RVA: 0x001878E5 File Offset: 0x00185EE5
		protected override Freezable CreateInstanceCore()
		{
			return new EasingRectKeyFrame();
		}

		// Token: 0x06004E12 RID: 19986 RVA: 0x001878EC File Offset: 0x00185EEC
		protected override Rect InterpolateValueCore(Rect baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateRect(baseValue, base.Value, keyFrameProgress);
		}

		// Token: 0x1700108E RID: 4238
		// (get) Token: 0x06004E13 RID: 19987 RVA: 0x0018793A File Offset: 0x00185F3A
		// (set) Token: 0x06004E14 RID: 19988 RVA: 0x0018794C File Offset: 0x00185F4C
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(EasingRectKeyFrame.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(EasingRectKeyFrame.EasingFunctionProperty, value);
			}
		}

		// Token: 0x04002E4A RID: 11850
		public static readonly DependencyProperty EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeof(EasingRectKeyFrame));
	}
}
