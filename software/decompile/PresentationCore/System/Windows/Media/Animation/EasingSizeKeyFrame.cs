using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007E7 RID: 2023
	public class EasingSizeKeyFrame : SizeKeyFrame
	{
		// Token: 0x06004E1F RID: 19999 RVA: 0x00185677 File Offset: 0x00183C77
		public EasingSizeKeyFrame()
		{
		}

		// Token: 0x06004E20 RID: 20000 RVA: 0x00187A5B File Offset: 0x0018605B
		public EasingSizeKeyFrame(Size value) : this()
		{
			base.Value = value;
		}

		// Token: 0x06004E21 RID: 20001 RVA: 0x00187A6A File Offset: 0x0018606A
		public EasingSizeKeyFrame(Size value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x06004E22 RID: 20002 RVA: 0x00187A80 File Offset: 0x00186080
		public EasingSizeKeyFrame(Size value, KeyTime keyTime, IEasingFunction easingFunction) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
			this.EasingFunction = easingFunction;
		}

		// Token: 0x06004E23 RID: 20003 RVA: 0x00187A9D File Offset: 0x0018609D
		protected override Freezable CreateInstanceCore()
		{
			return new EasingSizeKeyFrame();
		}

		// Token: 0x06004E24 RID: 20004 RVA: 0x00187AA4 File Offset: 0x001860A4
		protected override Size InterpolateValueCore(Size baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateSize(baseValue, base.Value, keyFrameProgress);
		}

		// Token: 0x17001090 RID: 4240
		// (get) Token: 0x06004E25 RID: 20005 RVA: 0x00187AF2 File Offset: 0x001860F2
		// (set) Token: 0x06004E26 RID: 20006 RVA: 0x00187B04 File Offset: 0x00186104
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(EasingSizeKeyFrame.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(EasingSizeKeyFrame.EasingFunctionProperty, value);
			}
		}

		// Token: 0x04002E4C RID: 11852
		public static readonly DependencyProperty EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeof(EasingSizeKeyFrame));
	}
}
