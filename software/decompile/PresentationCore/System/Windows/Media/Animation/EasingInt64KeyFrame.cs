using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007E1 RID: 2017
	public class EasingInt64KeyFrame : Int64KeyFrame
	{
		// Token: 0x06004DE9 RID: 19945 RVA: 0x00184BB7 File Offset: 0x001831B7
		public EasingInt64KeyFrame()
		{
		}

		// Token: 0x06004DEA RID: 19946 RVA: 0x00187533 File Offset: 0x00185B33
		public EasingInt64KeyFrame(long value) : this()
		{
			base.Value = value;
		}

		// Token: 0x06004DEB RID: 19947 RVA: 0x00187542 File Offset: 0x00185B42
		public EasingInt64KeyFrame(long value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x06004DEC RID: 19948 RVA: 0x00187558 File Offset: 0x00185B58
		public EasingInt64KeyFrame(long value, KeyTime keyTime, IEasingFunction easingFunction) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
			this.EasingFunction = easingFunction;
		}

		// Token: 0x06004DED RID: 19949 RVA: 0x00187575 File Offset: 0x00185B75
		protected override Freezable CreateInstanceCore()
		{
			return new EasingInt64KeyFrame();
		}

		// Token: 0x06004DEE RID: 19950 RVA: 0x0018757C File Offset: 0x00185B7C
		protected override long InterpolateValueCore(long baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateInt64(baseValue, base.Value, keyFrameProgress);
		}

		// Token: 0x1700108A RID: 4234
		// (get) Token: 0x06004DEF RID: 19951 RVA: 0x001875CA File Offset: 0x00185BCA
		// (set) Token: 0x06004DF0 RID: 19952 RVA: 0x001875DC File Offset: 0x00185BDC
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(EasingInt64KeyFrame.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(EasingInt64KeyFrame.EasingFunctionProperty, value);
			}
		}

		// Token: 0x04002E46 RID: 11846
		public static readonly DependencyProperty EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeof(EasingInt64KeyFrame));
	}
}
