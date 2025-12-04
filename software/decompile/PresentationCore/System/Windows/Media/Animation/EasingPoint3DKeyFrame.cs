using System;
using System.Windows.Media.Media3D;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007E3 RID: 2019
	public class EasingPoint3DKeyFrame : Point3DKeyFrame
	{
		// Token: 0x06004DFB RID: 19963 RVA: 0x00185103 File Offset: 0x00183703
		public EasingPoint3DKeyFrame()
		{
		}

		// Token: 0x06004DFC RID: 19964 RVA: 0x001876EB File Offset: 0x00185CEB
		public EasingPoint3DKeyFrame(Point3D value) : this()
		{
			base.Value = value;
		}

		// Token: 0x06004DFD RID: 19965 RVA: 0x001876FA File Offset: 0x00185CFA
		public EasingPoint3DKeyFrame(Point3D value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x06004DFE RID: 19966 RVA: 0x00187710 File Offset: 0x00185D10
		public EasingPoint3DKeyFrame(Point3D value, KeyTime keyTime, IEasingFunction easingFunction) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
			this.EasingFunction = easingFunction;
		}

		// Token: 0x06004DFF RID: 19967 RVA: 0x0018772D File Offset: 0x00185D2D
		protected override Freezable CreateInstanceCore()
		{
			return new EasingPoint3DKeyFrame();
		}

		// Token: 0x06004E00 RID: 19968 RVA: 0x00187734 File Offset: 0x00185D34
		protected override Point3D InterpolateValueCore(Point3D baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolatePoint3D(baseValue, base.Value, keyFrameProgress);
		}

		// Token: 0x1700108C RID: 4236
		// (get) Token: 0x06004E01 RID: 19969 RVA: 0x00187782 File Offset: 0x00185D82
		// (set) Token: 0x06004E02 RID: 19970 RVA: 0x00187794 File Offset: 0x00185D94
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(EasingPoint3DKeyFrame.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(EasingPoint3DKeyFrame.EasingFunctionProperty, value);
			}
		}

		// Token: 0x04002E48 RID: 11848
		public static readonly DependencyProperty EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeof(EasingPoint3DKeyFrame));
	}
}
