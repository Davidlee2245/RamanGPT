using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007DD RID: 2013
	public class EasingDecimalKeyFrame : DecimalKeyFrame
	{
		// Token: 0x06004DC5 RID: 19909 RVA: 0x00184777 File Offset: 0x00182D77
		public EasingDecimalKeyFrame()
		{
		}

		// Token: 0x06004DC6 RID: 19910 RVA: 0x001871C3 File Offset: 0x001857C3
		public EasingDecimalKeyFrame(decimal value) : this()
		{
			base.Value = value;
		}

		// Token: 0x06004DC7 RID: 19911 RVA: 0x001871D2 File Offset: 0x001857D2
		public EasingDecimalKeyFrame(decimal value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x06004DC8 RID: 19912 RVA: 0x001871E8 File Offset: 0x001857E8
		public EasingDecimalKeyFrame(decimal value, KeyTime keyTime, IEasingFunction easingFunction) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
			this.EasingFunction = easingFunction;
		}

		// Token: 0x06004DC9 RID: 19913 RVA: 0x00187205 File Offset: 0x00185805
		protected override Freezable CreateInstanceCore()
		{
			return new EasingDecimalKeyFrame();
		}

		// Token: 0x06004DCA RID: 19914 RVA: 0x0018720C File Offset: 0x0018580C
		protected override decimal InterpolateValueCore(decimal baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateDecimal(baseValue, base.Value, keyFrameProgress);
		}

		// Token: 0x17001086 RID: 4230
		// (get) Token: 0x06004DCB RID: 19915 RVA: 0x0018725A File Offset: 0x0018585A
		// (set) Token: 0x06004DCC RID: 19916 RVA: 0x0018726C File Offset: 0x0018586C
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(EasingDecimalKeyFrame.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(EasingDecimalKeyFrame.EasingFunctionProperty, value);
			}
		}

		// Token: 0x04002E42 RID: 11842
		public static readonly DependencyProperty EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeof(EasingDecimalKeyFrame));
	}
}
