using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007E8 RID: 2024
	public class EasingVectorKeyFrame : VectorKeyFrame
	{
		// Token: 0x06004E28 RID: 20008 RVA: 0x0018591B File Offset: 0x00183F1B
		public EasingVectorKeyFrame()
		{
		}

		// Token: 0x06004E29 RID: 20009 RVA: 0x00187B37 File Offset: 0x00186137
		public EasingVectorKeyFrame(Vector value) : this()
		{
			base.Value = value;
		}

		// Token: 0x06004E2A RID: 20010 RVA: 0x00187B46 File Offset: 0x00186146
		public EasingVectorKeyFrame(Vector value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x06004E2B RID: 20011 RVA: 0x00187B5C File Offset: 0x0018615C
		public EasingVectorKeyFrame(Vector value, KeyTime keyTime, IEasingFunction easingFunction) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
			this.EasingFunction = easingFunction;
		}

		// Token: 0x06004E2C RID: 20012 RVA: 0x00187B79 File Offset: 0x00186179
		protected override Freezable CreateInstanceCore()
		{
			return new EasingVectorKeyFrame();
		}

		// Token: 0x06004E2D RID: 20013 RVA: 0x00187B80 File Offset: 0x00186180
		protected override Vector InterpolateValueCore(Vector baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateVector(baseValue, base.Value, keyFrameProgress);
		}

		// Token: 0x17001091 RID: 4241
		// (get) Token: 0x06004E2E RID: 20014 RVA: 0x00187BCE File Offset: 0x001861CE
		// (set) Token: 0x06004E2F RID: 20015 RVA: 0x00187BE0 File Offset: 0x001861E0
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(EasingVectorKeyFrame.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(EasingVectorKeyFrame.EasingFunctionProperty, value);
			}
		}

		// Token: 0x04002E4D RID: 11853
		public static readonly DependencyProperty EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeof(EasingVectorKeyFrame));
	}
}
