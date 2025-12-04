using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000838 RID: 2104
	public class SplineDoubleKeyFrame : DoubleKeyFrame
	{
		// Token: 0x060052A5 RID: 21157 RVA: 0x001847AF File Offset: 0x00182DAF
		public SplineDoubleKeyFrame()
		{
		}

		// Token: 0x060052A6 RID: 21158 RVA: 0x001967F5 File Offset: 0x00194DF5
		public SplineDoubleKeyFrame(double value) : this()
		{
			base.Value = value;
		}

		// Token: 0x060052A7 RID: 21159 RVA: 0x00196804 File Offset: 0x00194E04
		public SplineDoubleKeyFrame(double value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x060052A8 RID: 21160 RVA: 0x0019681A File Offset: 0x00194E1A
		public SplineDoubleKeyFrame(double value, KeyTime keyTime, KeySpline keySpline) : this()
		{
			if (keySpline == null)
			{
				throw new ArgumentNullException("keySpline");
			}
			base.Value = value;
			base.KeyTime = keyTime;
			this.KeySpline = keySpline;
		}

		// Token: 0x060052A9 RID: 21161 RVA: 0x00196845 File Offset: 0x00194E45
		protected override Freezable CreateInstanceCore()
		{
			return new SplineDoubleKeyFrame();
		}

		// Token: 0x060052AA RID: 21162 RVA: 0x0019684C File Offset: 0x00194E4C
		protected override double InterpolateValueCore(double baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateDouble(baseValue, base.Value, splineProgress);
		}

		// Token: 0x1700116D RID: 4461
		// (get) Token: 0x060052AB RID: 21163 RVA: 0x00196894 File Offset: 0x00194E94
		// (set) Token: 0x060052AC RID: 21164 RVA: 0x001968A6 File Offset: 0x00194EA6
		public KeySpline KeySpline
		{
			get
			{
				return (KeySpline)base.GetValue(SplineDoubleKeyFrame.KeySplineProperty);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.SetValue(SplineDoubleKeyFrame.KeySplineProperty, value);
			}
		}

		// Token: 0x04002EF7 RID: 12023
		public static readonly DependencyProperty KeySplineProperty = DependencyProperty.Register("KeySpline", typeof(KeySpline), typeof(SplineDoubleKeyFrame), new PropertyMetadata(new KeySpline()));
	}
}
