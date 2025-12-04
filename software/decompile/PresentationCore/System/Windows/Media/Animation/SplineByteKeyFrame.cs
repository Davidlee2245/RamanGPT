using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000835 RID: 2101
	public class SplineByteKeyFrame : ByteKeyFrame
	{
		// Token: 0x0600528A RID: 21130 RVA: 0x001846CF File Offset: 0x00182CCF
		public SplineByteKeyFrame()
		{
		}

		// Token: 0x0600528B RID: 21131 RVA: 0x001964FE File Offset: 0x00194AFE
		public SplineByteKeyFrame(byte value) : this()
		{
			base.Value = value;
		}

		// Token: 0x0600528C RID: 21132 RVA: 0x0019650D File Offset: 0x00194B0D
		public SplineByteKeyFrame(byte value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x0600528D RID: 21133 RVA: 0x00196523 File Offset: 0x00194B23
		public SplineByteKeyFrame(byte value, KeyTime keyTime, KeySpline keySpline) : this()
		{
			if (keySpline == null)
			{
				throw new ArgumentNullException("keySpline");
			}
			base.Value = value;
			base.KeyTime = keyTime;
			this.KeySpline = keySpline;
		}

		// Token: 0x0600528E RID: 21134 RVA: 0x0019654E File Offset: 0x00194B4E
		protected override Freezable CreateInstanceCore()
		{
			return new SplineByteKeyFrame();
		}

		// Token: 0x0600528F RID: 21135 RVA: 0x00196558 File Offset: 0x00194B58
		protected override byte InterpolateValueCore(byte baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateByte(baseValue, base.Value, splineProgress);
		}

		// Token: 0x1700116A RID: 4458
		// (get) Token: 0x06005290 RID: 21136 RVA: 0x001965A0 File Offset: 0x00194BA0
		// (set) Token: 0x06005291 RID: 21137 RVA: 0x001965B2 File Offset: 0x00194BB2
		public KeySpline KeySpline
		{
			get
			{
				return (KeySpline)base.GetValue(SplineByteKeyFrame.KeySplineProperty);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.SetValue(SplineByteKeyFrame.KeySplineProperty, value);
			}
		}

		// Token: 0x04002EF4 RID: 12020
		public static readonly DependencyProperty KeySplineProperty = DependencyProperty.Register("KeySpline", typeof(KeySpline), typeof(SplineByteKeyFrame), new PropertyMetadata(new KeySpline()));
	}
}
