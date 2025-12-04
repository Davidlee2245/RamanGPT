using System;
using System.Windows.Media.Media3D;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000843 RID: 2115
	public class SplineVector3DKeyFrame : Vector3DKeyFrame
	{
		// Token: 0x06005308 RID: 21256 RVA: 0x00185A73 File Offset: 0x00184073
		public SplineVector3DKeyFrame()
		{
		}

		// Token: 0x06005309 RID: 21257 RVA: 0x001972C9 File Offset: 0x001958C9
		public SplineVector3DKeyFrame(Vector3D value) : this()
		{
			base.Value = value;
		}

		// Token: 0x0600530A RID: 21258 RVA: 0x001972D8 File Offset: 0x001958D8
		public SplineVector3DKeyFrame(Vector3D value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x0600530B RID: 21259 RVA: 0x001972EE File Offset: 0x001958EE
		public SplineVector3DKeyFrame(Vector3D value, KeyTime keyTime, KeySpline keySpline) : this()
		{
			if (keySpline == null)
			{
				throw new ArgumentNullException("keySpline");
			}
			base.Value = value;
			base.KeyTime = keyTime;
			this.KeySpline = keySpline;
		}

		// Token: 0x0600530C RID: 21260 RVA: 0x00197319 File Offset: 0x00195919
		protected override Freezable CreateInstanceCore()
		{
			return new SplineVector3DKeyFrame();
		}

		// Token: 0x0600530D RID: 21261 RVA: 0x00197320 File Offset: 0x00195920
		protected override Vector3D InterpolateValueCore(Vector3D baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateVector3D(baseValue, base.Value, splineProgress);
		}

		// Token: 0x17001178 RID: 4472
		// (get) Token: 0x0600530E RID: 21262 RVA: 0x00197368 File Offset: 0x00195968
		// (set) Token: 0x0600530F RID: 21263 RVA: 0x0019737A File Offset: 0x0019597A
		public KeySpline KeySpline
		{
			get
			{
				return (KeySpline)base.GetValue(SplineVector3DKeyFrame.KeySplineProperty);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.SetValue(SplineVector3DKeyFrame.KeySplineProperty, value);
			}
		}

		// Token: 0x04002F02 RID: 12034
		public static readonly DependencyProperty KeySplineProperty = DependencyProperty.Register("KeySpline", typeof(KeySpline), typeof(SplineVector3DKeyFrame), new PropertyMetadata(new KeySpline()));
	}
}
