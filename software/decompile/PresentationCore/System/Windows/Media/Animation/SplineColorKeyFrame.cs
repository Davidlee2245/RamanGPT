using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000836 RID: 2102
	public class SplineColorKeyFrame : ColorKeyFrame
	{
		// Token: 0x06005293 RID: 21139 RVA: 0x0018473F File Offset: 0x00182D3F
		public SplineColorKeyFrame()
		{
		}

		// Token: 0x06005294 RID: 21140 RVA: 0x001965FD File Offset: 0x00194BFD
		public SplineColorKeyFrame(Color value) : this()
		{
			base.Value = value;
		}

		// Token: 0x06005295 RID: 21141 RVA: 0x0019660C File Offset: 0x00194C0C
		public SplineColorKeyFrame(Color value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x06005296 RID: 21142 RVA: 0x00196622 File Offset: 0x00194C22
		public SplineColorKeyFrame(Color value, KeyTime keyTime, KeySpline keySpline) : this()
		{
			if (keySpline == null)
			{
				throw new ArgumentNullException("keySpline");
			}
			base.Value = value;
			base.KeyTime = keyTime;
			this.KeySpline = keySpline;
		}

		// Token: 0x06005297 RID: 21143 RVA: 0x0019664D File Offset: 0x00194C4D
		protected override Freezable CreateInstanceCore()
		{
			return new SplineColorKeyFrame();
		}

		// Token: 0x06005298 RID: 21144 RVA: 0x00196654 File Offset: 0x00194C54
		protected override Color InterpolateValueCore(Color baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateColor(baseValue, base.Value, splineProgress);
		}

		// Token: 0x1700116B RID: 4459
		// (get) Token: 0x06005299 RID: 21145 RVA: 0x0019669C File Offset: 0x00194C9C
		// (set) Token: 0x0600529A RID: 21146 RVA: 0x001966AE File Offset: 0x00194CAE
		public KeySpline KeySpline
		{
			get
			{
				return (KeySpline)base.GetValue(SplineColorKeyFrame.KeySplineProperty);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.SetValue(SplineColorKeyFrame.KeySplineProperty, value);
			}
		}

		// Token: 0x04002EF5 RID: 12021
		public static readonly DependencyProperty KeySplineProperty = DependencyProperty.Register("KeySpline", typeof(KeySpline), typeof(SplineColorKeyFrame), new PropertyMetadata(new KeySpline()));
	}
}
