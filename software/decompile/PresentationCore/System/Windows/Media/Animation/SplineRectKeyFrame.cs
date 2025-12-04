using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200083F RID: 2111
	public class SplineRectKeyFrame : RectKeyFrame
	{
		// Token: 0x060052E4 RID: 21220 RVA: 0x001853C7 File Offset: 0x001839C7
		public SplineRectKeyFrame()
		{
		}

		// Token: 0x060052E5 RID: 21221 RVA: 0x00196ED9 File Offset: 0x001954D9
		public SplineRectKeyFrame(Rect value) : this()
		{
			base.Value = value;
		}

		// Token: 0x060052E6 RID: 21222 RVA: 0x00196EE8 File Offset: 0x001954E8
		public SplineRectKeyFrame(Rect value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x060052E7 RID: 21223 RVA: 0x00196EFE File Offset: 0x001954FE
		public SplineRectKeyFrame(Rect value, KeyTime keyTime, KeySpline keySpline) : this()
		{
			if (keySpline == null)
			{
				throw new ArgumentNullException("keySpline");
			}
			base.Value = value;
			base.KeyTime = keyTime;
			this.KeySpline = keySpline;
		}

		// Token: 0x060052E8 RID: 21224 RVA: 0x00196F29 File Offset: 0x00195529
		protected override Freezable CreateInstanceCore()
		{
			return new SplineRectKeyFrame();
		}

		// Token: 0x060052E9 RID: 21225 RVA: 0x00196F30 File Offset: 0x00195530
		protected override Rect InterpolateValueCore(Rect baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateRect(baseValue, base.Value, splineProgress);
		}

		// Token: 0x17001174 RID: 4468
		// (get) Token: 0x060052EA RID: 21226 RVA: 0x00196F78 File Offset: 0x00195578
		// (set) Token: 0x060052EB RID: 21227 RVA: 0x00196F8A File Offset: 0x0019558A
		public KeySpline KeySpline
		{
			get
			{
				return (KeySpline)base.GetValue(SplineRectKeyFrame.KeySplineProperty);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.SetValue(SplineRectKeyFrame.KeySplineProperty, value);
			}
		}

		// Token: 0x04002EFE RID: 12030
		public static readonly DependencyProperty KeySplineProperty = DependencyProperty.Register("KeySpline", typeof(KeySpline), typeof(SplineRectKeyFrame), new PropertyMetadata(new KeySpline()));
	}
}
