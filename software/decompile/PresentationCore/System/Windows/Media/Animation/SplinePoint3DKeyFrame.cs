using System;
using System.Windows.Media.Media3D;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200083D RID: 2109
	public class SplinePoint3DKeyFrame : Point3DKeyFrame
	{
		// Token: 0x060052D2 RID: 21202 RVA: 0x00185103 File Offset: 0x00183703
		public SplinePoint3DKeyFrame()
		{
		}

		// Token: 0x060052D3 RID: 21203 RVA: 0x00196CE1 File Offset: 0x001952E1
		public SplinePoint3DKeyFrame(Point3D value) : this()
		{
			base.Value = value;
		}

		// Token: 0x060052D4 RID: 21204 RVA: 0x00196CF0 File Offset: 0x001952F0
		public SplinePoint3DKeyFrame(Point3D value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x060052D5 RID: 21205 RVA: 0x00196D06 File Offset: 0x00195306
		public SplinePoint3DKeyFrame(Point3D value, KeyTime keyTime, KeySpline keySpline) : this()
		{
			if (keySpline == null)
			{
				throw new ArgumentNullException("keySpline");
			}
			base.Value = value;
			base.KeyTime = keyTime;
			this.KeySpline = keySpline;
		}

		// Token: 0x060052D6 RID: 21206 RVA: 0x00196D31 File Offset: 0x00195331
		protected override Freezable CreateInstanceCore()
		{
			return new SplinePoint3DKeyFrame();
		}

		// Token: 0x060052D7 RID: 21207 RVA: 0x00196D38 File Offset: 0x00195338
		protected override Point3D InterpolateValueCore(Point3D baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolatePoint3D(baseValue, base.Value, splineProgress);
		}

		// Token: 0x17001172 RID: 4466
		// (get) Token: 0x060052D8 RID: 21208 RVA: 0x00196D80 File Offset: 0x00195380
		// (set) Token: 0x060052D9 RID: 21209 RVA: 0x00196D92 File Offset: 0x00195392
		public KeySpline KeySpline
		{
			get
			{
				return (KeySpline)base.GetValue(SplinePoint3DKeyFrame.KeySplineProperty);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.SetValue(SplinePoint3DKeyFrame.KeySplineProperty, value);
			}
		}

		// Token: 0x04002EFC RID: 12028
		public static readonly DependencyProperty KeySplineProperty = DependencyProperty.Register("KeySpline", typeof(KeySpline), typeof(SplinePoint3DKeyFrame), new PropertyMetadata(new KeySpline()));
	}
}
