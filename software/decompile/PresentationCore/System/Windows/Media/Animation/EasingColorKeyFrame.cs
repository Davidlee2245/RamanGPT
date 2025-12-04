using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007DC RID: 2012
	public class EasingColorKeyFrame : ColorKeyFrame
	{
		// Token: 0x06004DBC RID: 19900 RVA: 0x0018473F File Offset: 0x00182D3F
		public EasingColorKeyFrame()
		{
		}

		// Token: 0x06004DBD RID: 19901 RVA: 0x001870E7 File Offset: 0x001856E7
		public EasingColorKeyFrame(Color value) : this()
		{
			base.Value = value;
		}

		// Token: 0x06004DBE RID: 19902 RVA: 0x001870F6 File Offset: 0x001856F6
		public EasingColorKeyFrame(Color value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x06004DBF RID: 19903 RVA: 0x0018710C File Offset: 0x0018570C
		public EasingColorKeyFrame(Color value, KeyTime keyTime, IEasingFunction easingFunction) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
			this.EasingFunction = easingFunction;
		}

		// Token: 0x06004DC0 RID: 19904 RVA: 0x00187129 File Offset: 0x00185729
		protected override Freezable CreateInstanceCore()
		{
			return new EasingColorKeyFrame();
		}

		// Token: 0x06004DC1 RID: 19905 RVA: 0x00187130 File Offset: 0x00185730
		protected override Color InterpolateValueCore(Color baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateColor(baseValue, base.Value, keyFrameProgress);
		}

		// Token: 0x17001085 RID: 4229
		// (get) Token: 0x06004DC2 RID: 19906 RVA: 0x0018717E File Offset: 0x0018577E
		// (set) Token: 0x06004DC3 RID: 19907 RVA: 0x00187190 File Offset: 0x00185790
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(EasingColorKeyFrame.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(EasingColorKeyFrame.EasingFunctionProperty, value);
			}
		}

		// Token: 0x04002E41 RID: 11841
		public static readonly DependencyProperty EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeof(EasingColorKeyFrame));
	}
}
