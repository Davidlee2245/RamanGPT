using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200083C RID: 2108
	public class SplinePointKeyFrame : PointKeyFrame
	{
		// Token: 0x060052C9 RID: 21193 RVA: 0x00184FAB File Offset: 0x001835AB
		public SplinePointKeyFrame()
		{
		}

		// Token: 0x060052CA RID: 21194 RVA: 0x00196BE5 File Offset: 0x001951E5
		public SplinePointKeyFrame(Point value) : this()
		{
			base.Value = value;
		}

		// Token: 0x060052CB RID: 21195 RVA: 0x00196BF4 File Offset: 0x001951F4
		public SplinePointKeyFrame(Point value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x060052CC RID: 21196 RVA: 0x00196C0A File Offset: 0x0019520A
		public SplinePointKeyFrame(Point value, KeyTime keyTime, KeySpline keySpline) : this()
		{
			if (keySpline == null)
			{
				throw new ArgumentNullException("keySpline");
			}
			base.Value = value;
			base.KeyTime = keyTime;
			this.KeySpline = keySpline;
		}

		// Token: 0x060052CD RID: 21197 RVA: 0x00196C35 File Offset: 0x00195235
		protected override Freezable CreateInstanceCore()
		{
			return new SplinePointKeyFrame();
		}

		// Token: 0x060052CE RID: 21198 RVA: 0x00196C3C File Offset: 0x0019523C
		protected override Point InterpolateValueCore(Point baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolatePoint(baseValue, base.Value, splineProgress);
		}

		// Token: 0x17001171 RID: 4465
		// (get) Token: 0x060052CF RID: 21199 RVA: 0x00196C84 File Offset: 0x00195284
		// (set) Token: 0x060052D0 RID: 21200 RVA: 0x00196C96 File Offset: 0x00195296
		public KeySpline KeySpline
		{
			get
			{
				return (KeySpline)base.GetValue(SplinePointKeyFrame.KeySplineProperty);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.SetValue(SplinePointKeyFrame.KeySplineProperty, value);
			}
		}

		// Token: 0x04002EFB RID: 12027
		public static readonly DependencyProperty KeySplineProperty = DependencyProperty.Register("KeySpline", typeof(KeySpline), typeof(SplinePointKeyFrame), new PropertyMetadata(new KeySpline()));
	}
}
