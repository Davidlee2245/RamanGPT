using System;
using System.Windows.Media.Media3D;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200083E RID: 2110
	public class SplineRotation3DKeyFrame : Rotation3DKeyFrame
	{
		// Token: 0x060052DB RID: 21211 RVA: 0x00185278 File Offset: 0x00183878
		public SplineRotation3DKeyFrame()
		{
		}

		// Token: 0x060052DC RID: 21212 RVA: 0x00196DDD File Offset: 0x001953DD
		public SplineRotation3DKeyFrame(Rotation3D value) : this()
		{
			base.Value = value;
		}

		// Token: 0x060052DD RID: 21213 RVA: 0x00196DEC File Offset: 0x001953EC
		public SplineRotation3DKeyFrame(Rotation3D value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x060052DE RID: 21214 RVA: 0x00196E02 File Offset: 0x00195402
		public SplineRotation3DKeyFrame(Rotation3D value, KeyTime keyTime, KeySpline keySpline) : this()
		{
			if (keySpline == null)
			{
				throw new ArgumentNullException("keySpline");
			}
			base.Value = value;
			base.KeyTime = keyTime;
			this.KeySpline = keySpline;
		}

		// Token: 0x060052DF RID: 21215 RVA: 0x00196E2D File Offset: 0x0019542D
		protected override Freezable CreateInstanceCore()
		{
			return new SplineRotation3DKeyFrame();
		}

		// Token: 0x060052E0 RID: 21216 RVA: 0x00196E34 File Offset: 0x00195434
		protected override Rotation3D InterpolateValueCore(Rotation3D baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress == 0.0)
			{
				return baseValue;
			}
			if (keyFrameProgress == 1.0)
			{
				return base.Value;
			}
			double splineProgress = this.KeySpline.GetSplineProgress(keyFrameProgress);
			return AnimatedTypeHelpers.InterpolateRotation3D(baseValue, base.Value, splineProgress);
		}

		// Token: 0x17001173 RID: 4467
		// (get) Token: 0x060052E1 RID: 21217 RVA: 0x00196E7C File Offset: 0x0019547C
		// (set) Token: 0x060052E2 RID: 21218 RVA: 0x00196E8E File Offset: 0x0019548E
		public KeySpline KeySpline
		{
			get
			{
				return (KeySpline)base.GetValue(SplineRotation3DKeyFrame.KeySplineProperty);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.SetValue(SplineRotation3DKeyFrame.KeySplineProperty, value);
			}
		}

		// Token: 0x04002EFD RID: 12029
		public static readonly DependencyProperty KeySplineProperty = DependencyProperty.Register("KeySpline", typeof(KeySpline), typeof(SplineRotation3DKeyFrame), new PropertyMetadata(new KeySpline()));
	}
}
