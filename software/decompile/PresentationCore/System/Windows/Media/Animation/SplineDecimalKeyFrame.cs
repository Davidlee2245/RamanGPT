using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000837 RID: 2103
	public class SplineDecimalKeyFrame : DecimalKeyFrame
	{
		// Token: 0x0600529C RID: 21148 RVA: 0x00184777 File Offset: 0x00182D77
		public SplineDecimalKeyFrame()
		{
		}

		// Token: 0x0600529D RID: 21149 RVA: 0x001966F9 File Offset: 0x00194CF9
		public SplineDecimalKeyFrame(decimal value) : this()
		{
			base.Value = value;
		}

		// Token: 0x0600529E RID: 21150 RVA: 0x00196708 File Offset: 0x00194D08
		public SplineDecimalKeyFrame(decimal value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x0600529F RID: 21151 RVA: 0x0019671E File Offset: 0x00194D1E
		public SplineDecimalKeyFrame(decimal value, KeyTime keyTime, KeySpline keySpline) : this()
		{
			if (keySpline == null)
			{
				throw new ArgumentNullException("keySpline");
			}
			base.Value = value;
			base.KeyTime = keyTime;
			this.KeySpline = keySpline;
		}

		// Token: 0x060052A0 RID: 21152 RVA: 0x00196749 File Offset: 0x00194D49
		protected override Freezable CreateInstanceCore()
		{
			return new SplineDecimalKeyFrame();
		}

		// Token: 0x060052A1 RID: 21153 RVA: 0x00196750 File Offset: 0x00194D50
		protected override decimal InterpolateValueCore(decimal baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateDecimal(baseValue, base.Value, splineProgress);
		}

		// Token: 0x1700116C RID: 4460
		// (get) Token: 0x060052A2 RID: 21154 RVA: 0x00196798 File Offset: 0x00194D98
		// (set) Token: 0x060052A3 RID: 21155 RVA: 0x001967AA File Offset: 0x00194DAA
		public KeySpline KeySpline
		{
			get
			{
				return (KeySpline)base.GetValue(SplineDecimalKeyFrame.KeySplineProperty);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.SetValue(SplineDecimalKeyFrame.KeySplineProperty, value);
			}
		}

		// Token: 0x04002EF6 RID: 12022
		public static readonly DependencyProperty KeySplineProperty = DependencyProperty.Register("KeySpline", typeof(KeySpline), typeof(SplineDecimalKeyFrame), new PropertyMetadata(new KeySpline()));
	}
}
