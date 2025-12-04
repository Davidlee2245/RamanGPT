using System;
using System.Windows.Media.Media3D;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007E9 RID: 2025
	public class EasingVector3DKeyFrame : Vector3DKeyFrame
	{
		// Token: 0x06004E31 RID: 20017 RVA: 0x00185A73 File Offset: 0x00184073
		public EasingVector3DKeyFrame()
		{
		}

		// Token: 0x06004E32 RID: 20018 RVA: 0x00187C13 File Offset: 0x00186213
		public EasingVector3DKeyFrame(Vector3D value) : this()
		{
			base.Value = value;
		}

		// Token: 0x06004E33 RID: 20019 RVA: 0x00187C22 File Offset: 0x00186222
		public EasingVector3DKeyFrame(Vector3D value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x06004E34 RID: 20020 RVA: 0x00187C38 File Offset: 0x00186238
		public EasingVector3DKeyFrame(Vector3D value, KeyTime keyTime, IEasingFunction easingFunction) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
			this.EasingFunction = easingFunction;
		}

		// Token: 0x06004E35 RID: 20021 RVA: 0x00187C55 File Offset: 0x00186255
		protected override Freezable CreateInstanceCore()
		{
			return new EasingVector3DKeyFrame();
		}

		// Token: 0x06004E36 RID: 20022 RVA: 0x00187C5C File Offset: 0x0018625C
		protected override Vector3D InterpolateValueCore(Vector3D baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateVector3D(baseValue, base.Value, keyFrameProgress);
		}

		// Token: 0x17001092 RID: 4242
		// (get) Token: 0x06004E37 RID: 20023 RVA: 0x00187CAA File Offset: 0x001862AA
		// (set) Token: 0x06004E38 RID: 20024 RVA: 0x00187CBC File Offset: 0x001862BC
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(EasingVector3DKeyFrame.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(EasingVector3DKeyFrame.EasingFunctionProperty, value);
			}
		}

		// Token: 0x04002E4E RID: 11854
		public static readonly DependencyProperty EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeof(EasingVector3DKeyFrame));
	}
}
