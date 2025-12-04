using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000839 RID: 2105
	public class SplineInt16KeyFrame : Int16KeyFrame
	{
		// Token: 0x060052AE RID: 21166 RVA: 0x00184907 File Offset: 0x00182F07
		public SplineInt16KeyFrame()
		{
		}

		// Token: 0x060052AF RID: 21167 RVA: 0x001968F1 File Offset: 0x00194EF1
		public SplineInt16KeyFrame(short value) : this()
		{
			base.Value = value;
		}

		// Token: 0x060052B0 RID: 21168 RVA: 0x00196900 File Offset: 0x00194F00
		public SplineInt16KeyFrame(short value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x060052B1 RID: 21169 RVA: 0x00196916 File Offset: 0x00194F16
		public SplineInt16KeyFrame(short value, KeyTime keyTime, KeySpline keySpline) : this()
		{
			if (keySpline == null)
			{
				throw new ArgumentNullException("keySpline");
			}
			base.Value = value;
			base.KeyTime = keyTime;
			this.KeySpline = keySpline;
		}

		// Token: 0x060052B2 RID: 21170 RVA: 0x00196941 File Offset: 0x00194F41
		protected override Freezable CreateInstanceCore()
		{
			return new SplineInt16KeyFrame();
		}

		// Token: 0x060052B3 RID: 21171 RVA: 0x00196948 File Offset: 0x00194F48
		protected override short InterpolateValueCore(short baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateInt16(baseValue, base.Value, splineProgress);
		}

		// Token: 0x1700116E RID: 4462
		// (get) Token: 0x060052B4 RID: 21172 RVA: 0x00196990 File Offset: 0x00194F90
		// (set) Token: 0x060052B5 RID: 21173 RVA: 0x001969A2 File Offset: 0x00194FA2
		public KeySpline KeySpline
		{
			get
			{
				return (KeySpline)base.GetValue(SplineInt16KeyFrame.KeySplineProperty);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.SetValue(SplineInt16KeyFrame.KeySplineProperty, value);
			}
		}

		// Token: 0x04002EF8 RID: 12024
		public static readonly DependencyProperty KeySplineProperty = DependencyProperty.Register("KeySpline", typeof(KeySpline), typeof(SplineInt16KeyFrame), new PropertyMetadata(new KeySpline()));
	}
}
