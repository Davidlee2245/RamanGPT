using System;
using System.Windows.Media.Media3D;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007E4 RID: 2020
	public class EasingRotation3DKeyFrame : Rotation3DKeyFrame
	{
		// Token: 0x06004E04 RID: 19972 RVA: 0x00185278 File Offset: 0x00183878
		public EasingRotation3DKeyFrame()
		{
		}

		// Token: 0x06004E05 RID: 19973 RVA: 0x001877C7 File Offset: 0x00185DC7
		public EasingRotation3DKeyFrame(Rotation3D value) : this()
		{
			base.Value = value;
		}

		// Token: 0x06004E06 RID: 19974 RVA: 0x001877D6 File Offset: 0x00185DD6
		public EasingRotation3DKeyFrame(Rotation3D value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x06004E07 RID: 19975 RVA: 0x001877EC File Offset: 0x00185DEC
		public EasingRotation3DKeyFrame(Rotation3D value, KeyTime keyTime, IEasingFunction easingFunction) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
			this.EasingFunction = easingFunction;
		}

		// Token: 0x06004E08 RID: 19976 RVA: 0x00187809 File Offset: 0x00185E09
		protected override Freezable CreateInstanceCore()
		{
			return new EasingRotation3DKeyFrame();
		}

		// Token: 0x06004E09 RID: 19977 RVA: 0x00187810 File Offset: 0x00185E10
		protected override Rotation3D InterpolateValueCore(Rotation3D baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateRotation3D(baseValue, base.Value, keyFrameProgress);
		}

		// Token: 0x1700108D RID: 4237
		// (get) Token: 0x06004E0A RID: 19978 RVA: 0x0018785E File Offset: 0x00185E5E
		// (set) Token: 0x06004E0B RID: 19979 RVA: 0x00187870 File Offset: 0x00185E70
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(EasingRotation3DKeyFrame.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(EasingRotation3DKeyFrame.EasingFunctionProperty, value);
			}
		}

		// Token: 0x04002E49 RID: 11849
		public static readonly DependencyProperty EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeof(EasingRotation3DKeyFrame));
	}
}
