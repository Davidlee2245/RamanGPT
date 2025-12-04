using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007DB RID: 2011
	public class EasingByteKeyFrame : ByteKeyFrame
	{
		// Token: 0x06004DB3 RID: 19891 RVA: 0x001846CF File Offset: 0x00182CCF
		public EasingByteKeyFrame()
		{
		}

		// Token: 0x06004DB4 RID: 19892 RVA: 0x0018700A File Offset: 0x0018560A
		public EasingByteKeyFrame(byte value) : this()
		{
			base.Value = value;
		}

		// Token: 0x06004DB5 RID: 19893 RVA: 0x00187019 File Offset: 0x00185619
		public EasingByteKeyFrame(byte value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x06004DB6 RID: 19894 RVA: 0x0018702F File Offset: 0x0018562F
		public EasingByteKeyFrame(byte value, KeyTime keyTime, IEasingFunction easingFunction) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
			this.EasingFunction = easingFunction;
		}

		// Token: 0x06004DB7 RID: 19895 RVA: 0x0018704C File Offset: 0x0018564C
		protected override Freezable CreateInstanceCore()
		{
			return new EasingByteKeyFrame();
		}

		// Token: 0x06004DB8 RID: 19896 RVA: 0x00187054 File Offset: 0x00185654
		protected override byte InterpolateValueCore(byte baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateByte(baseValue, base.Value, keyFrameProgress);
		}

		// Token: 0x17001084 RID: 4228
		// (get) Token: 0x06004DB9 RID: 19897 RVA: 0x001870A2 File Offset: 0x001856A2
		// (set) Token: 0x06004DBA RID: 19898 RVA: 0x001870B4 File Offset: 0x001856B4
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(EasingByteKeyFrame.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(EasingByteKeyFrame.EasingFunctionProperty, value);
			}
		}

		// Token: 0x04002E40 RID: 11840
		public static readonly DependencyProperty EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeof(EasingByteKeyFrame));
	}
}
