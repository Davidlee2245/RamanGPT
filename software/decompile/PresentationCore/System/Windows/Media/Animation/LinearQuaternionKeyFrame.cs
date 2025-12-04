using System;
using System.Windows.Media.Media3D;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200077F RID: 1919
	public class LinearQuaternionKeyFrame : QuaternionKeyFrame
	{
		// Token: 0x17000FC5 RID: 4037
		// (get) Token: 0x060049DC RID: 18908 RVA: 0x0017D028 File Offset: 0x0017B628
		// (set) Token: 0x060049DD RID: 18909 RVA: 0x0017D03A File Offset: 0x0017B63A
		public bool UseShortestPath
		{
			get
			{
				return (bool)base.GetValue(LinearQuaternionKeyFrame.UseShortestPathProperty);
			}
			set
			{
				base.SetValue(LinearQuaternionKeyFrame.UseShortestPathProperty, value);
			}
		}

		// Token: 0x060049DE RID: 18910 RVA: 0x0017CBF3 File Offset: 0x0017B1F3
		public LinearQuaternionKeyFrame()
		{
		}

		// Token: 0x060049DF RID: 18911 RVA: 0x0017D048 File Offset: 0x0017B648
		public LinearQuaternionKeyFrame(Quaternion value) : base(value)
		{
		}

		// Token: 0x060049E0 RID: 18912 RVA: 0x0017D051 File Offset: 0x0017B651
		public LinearQuaternionKeyFrame(Quaternion value, KeyTime keyTime) : base(value, keyTime)
		{
		}

		// Token: 0x060049E1 RID: 18913 RVA: 0x0017D05B File Offset: 0x0017B65B
		protected override Freezable CreateInstanceCore()
		{
			return new LinearQuaternionKeyFrame();
		}

		// Token: 0x060049E2 RID: 18914 RVA: 0x0017D062 File Offset: 0x0017B662
		protected override Quaternion InterpolateValueCore(Quaternion baseValue, double keyFrameProgress)
		{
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

		// Token: 0x04002DA2 RID: 11682
		public static readonly DependencyProperty UseShortestPathProperty = DependencyProperty.Register("UseShortestPath", typeof(bool), typeof(LinearQuaternionKeyFrame), new PropertyMetadata(BooleanBoxes.TrueBox));
	}
}
