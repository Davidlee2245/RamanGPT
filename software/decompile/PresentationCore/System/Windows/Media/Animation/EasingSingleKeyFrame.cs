using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007E6 RID: 2022
	public class EasingSingleKeyFrame : SingleKeyFrame
	{
		// Token: 0x06004E16 RID: 19990 RVA: 0x0018551F File Offset: 0x00183B1F
		public EasingSingleKeyFrame()
		{
		}

		// Token: 0x06004E17 RID: 19991 RVA: 0x0018797F File Offset: 0x00185F7F
		public EasingSingleKeyFrame(float value) : this()
		{
			base.Value = value;
		}

		// Token: 0x06004E18 RID: 19992 RVA: 0x0018798E File Offset: 0x00185F8E
		public EasingSingleKeyFrame(float value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x06004E19 RID: 19993 RVA: 0x001879A4 File Offset: 0x00185FA4
		public EasingSingleKeyFrame(float value, KeyTime keyTime, IEasingFunction easingFunction) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
			this.EasingFunction = easingFunction;
		}

		// Token: 0x06004E1A RID: 19994 RVA: 0x001879C1 File Offset: 0x00185FC1
		protected override Freezable CreateInstanceCore()
		{
			return new EasingSingleKeyFrame();
		}

		// Token: 0x06004E1B RID: 19995 RVA: 0x001879C8 File Offset: 0x00185FC8
		protected override float InterpolateValueCore(float baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateSingle(baseValue, base.Value, keyFrameProgress);
		}

		// Token: 0x1700108F RID: 4239
		// (get) Token: 0x06004E1C RID: 19996 RVA: 0x00187A16 File Offset: 0x00186016
		// (set) Token: 0x06004E1D RID: 19997 RVA: 0x00187A28 File Offset: 0x00186028
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(EasingSingleKeyFrame.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(EasingSingleKeyFrame.EasingFunctionProperty, value);
			}
		}

		// Token: 0x04002E4B RID: 11851
		public static readonly DependencyProperty EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeof(EasingSingleKeyFrame));
	}
}
