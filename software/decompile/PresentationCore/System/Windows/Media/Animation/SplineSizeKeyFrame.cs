using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000841 RID: 2113
	public class SplineSizeKeyFrame : SizeKeyFrame
	{
		// Token: 0x060052F6 RID: 21238 RVA: 0x00185677 File Offset: 0x00183C77
		public SplineSizeKeyFrame()
		{
		}

		// Token: 0x060052F7 RID: 21239 RVA: 0x001970D1 File Offset: 0x001956D1
		public SplineSizeKeyFrame(Size value) : this()
		{
			base.Value = value;
		}

		// Token: 0x060052F8 RID: 21240 RVA: 0x001970E0 File Offset: 0x001956E0
		public SplineSizeKeyFrame(Size value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x060052F9 RID: 21241 RVA: 0x001970F6 File Offset: 0x001956F6
		public SplineSizeKeyFrame(Size value, KeyTime keyTime, KeySpline keySpline) : this()
		{
			if (keySpline == null)
			{
				throw new ArgumentNullException("keySpline");
			}
			base.Value = value;
			base.KeyTime = keyTime;
			this.KeySpline = keySpline;
		}

		// Token: 0x060052FA RID: 21242 RVA: 0x00197121 File Offset: 0x00195721
		protected override Freezable CreateInstanceCore()
		{
			return new SplineSizeKeyFrame();
		}

		// Token: 0x060052FB RID: 21243 RVA: 0x00197128 File Offset: 0x00195728
		protected override Size InterpolateValueCore(Size baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateSize(baseValue, base.Value, splineProgress);
		}

		// Token: 0x17001176 RID: 4470
		// (get) Token: 0x060052FC RID: 21244 RVA: 0x00197170 File Offset: 0x00195770
		// (set) Token: 0x060052FD RID: 21245 RVA: 0x00197182 File Offset: 0x00195782
		public KeySpline KeySpline
		{
			get
			{
				return (KeySpline)base.GetValue(SplineSizeKeyFrame.KeySplineProperty);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.SetValue(SplineSizeKeyFrame.KeySplineProperty, value);
			}
		}

		// Token: 0x04002F00 RID: 12032
		public static readonly DependencyProperty KeySplineProperty = DependencyProperty.Register("KeySpline", typeof(KeySpline), typeof(SplineSizeKeyFrame), new PropertyMetadata(new KeySpline()));
	}
}
