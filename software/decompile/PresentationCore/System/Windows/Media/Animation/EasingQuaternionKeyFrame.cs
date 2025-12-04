using System;
using System.Windows.Media.Media3D;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000778 RID: 1912
	public class EasingQuaternionKeyFrame : QuaternionKeyFrame
	{
		// Token: 0x17000FBA RID: 4026
		// (get) Token: 0x060049B0 RID: 18864 RVA: 0x0017CBD3 File Offset: 0x0017B1D3
		// (set) Token: 0x060049B1 RID: 18865 RVA: 0x0017CBE5 File Offset: 0x0017B1E5
		public bool UseShortestPath
		{
			get
			{
				return (bool)base.GetValue(EasingQuaternionKeyFrame.UseShortestPathProperty);
			}
			set
			{
				base.SetValue(EasingQuaternionKeyFrame.UseShortestPathProperty, value);
			}
		}

		// Token: 0x060049B2 RID: 18866 RVA: 0x0017CBF3 File Offset: 0x0017B1F3
		public EasingQuaternionKeyFrame()
		{
		}

		// Token: 0x060049B3 RID: 18867 RVA: 0x0017CBFB File Offset: 0x0017B1FB
		public EasingQuaternionKeyFrame(Quaternion value) : this()
		{
			base.Value = value;
		}

		// Token: 0x060049B4 RID: 18868 RVA: 0x0017CC0A File Offset: 0x0017B20A
		public EasingQuaternionKeyFrame(Quaternion value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x060049B5 RID: 18869 RVA: 0x0017CC20 File Offset: 0x0017B220
		public EasingQuaternionKeyFrame(Quaternion value, KeyTime keyTime, IEasingFunction easingFunction) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
			this.EasingFunction = easingFunction;
		}

		// Token: 0x060049B6 RID: 18870 RVA: 0x0017CC3D File Offset: 0x0017B23D
		protected override Freezable CreateInstanceCore()
		{
			return new EasingQuaternionKeyFrame();
		}

		// Token: 0x060049B7 RID: 18871 RVA: 0x0017CC44 File Offset: 0x0017B244
		protected override Quaternion InterpolateValueCore(Quaternion baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateQuaternion(baseValue, base.Value, keyFrameProgress, this.UseShortestPath);
		}

		// Token: 0x17000FBB RID: 4027
		// (get) Token: 0x060049B8 RID: 18872 RVA: 0x0017CC98 File Offset: 0x0017B298
		// (set) Token: 0x060049B9 RID: 18873 RVA: 0x0017CCAA File Offset: 0x0017B2AA
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(EasingQuaternionKeyFrame.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(EasingQuaternionKeyFrame.EasingFunctionProperty, value);
			}
		}

		// Token: 0x04002D9B RID: 11675
		public static readonly DependencyProperty UseShortestPathProperty = DependencyProperty.Register("UseShortestPath", typeof(bool), typeof(EasingQuaternionKeyFrame), new PropertyMetadata(BooleanBoxes.TrueBox));

		// Token: 0x04002D9C RID: 11676
		public static readonly DependencyProperty EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeof(EasingQuaternionKeyFrame));
	}
}
