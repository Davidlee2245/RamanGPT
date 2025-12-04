using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000840 RID: 2112
	public class SplineSingleKeyFrame : SingleKeyFrame
	{
		// Token: 0x060052ED RID: 21229 RVA: 0x0018551F File Offset: 0x00183B1F
		public SplineSingleKeyFrame()
		{
		}

		// Token: 0x060052EE RID: 21230 RVA: 0x00196FD5 File Offset: 0x001955D5
		public SplineSingleKeyFrame(float value) : this()
		{
			base.Value = value;
		}

		// Token: 0x060052EF RID: 21231 RVA: 0x00196FE4 File Offset: 0x001955E4
		public SplineSingleKeyFrame(float value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x060052F0 RID: 21232 RVA: 0x00196FFA File Offset: 0x001955FA
		public SplineSingleKeyFrame(float value, KeyTime keyTime, KeySpline keySpline) : this()
		{
			if (keySpline == null)
			{
				throw new ArgumentNullException("keySpline");
			}
			base.Value = value;
			base.KeyTime = keyTime;
			this.KeySpline = keySpline;
		}

		// Token: 0x060052F1 RID: 21233 RVA: 0x00197025 File Offset: 0x00195625
		protected override Freezable CreateInstanceCore()
		{
			return new SplineSingleKeyFrame();
		}

		// Token: 0x060052F2 RID: 21234 RVA: 0x0019702C File Offset: 0x0019562C
		protected override float InterpolateValueCore(float baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateSingle(baseValue, base.Value, splineProgress);
		}

		// Token: 0x17001175 RID: 4469
		// (get) Token: 0x060052F3 RID: 21235 RVA: 0x00197074 File Offset: 0x00195674
		// (set) Token: 0x060052F4 RID: 21236 RVA: 0x00197086 File Offset: 0x00195686
		public KeySpline KeySpline
		{
			get
			{
				return (KeySpline)base.GetValue(SplineSingleKeyFrame.KeySplineProperty);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.SetValue(SplineSingleKeyFrame.KeySplineProperty, value);
			}
		}

		// Token: 0x04002EFF RID: 12031
		public static readonly DependencyProperty KeySplineProperty = DependencyProperty.Register("KeySpline", typeof(KeySpline), typeof(SplineSingleKeyFrame), new PropertyMetadata(new KeySpline()));
	}
}
