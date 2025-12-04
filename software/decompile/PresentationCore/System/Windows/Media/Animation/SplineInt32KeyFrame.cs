using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200083A RID: 2106
	public class SplineInt32KeyFrame : Int32KeyFrame
	{
		// Token: 0x060052B7 RID: 21175 RVA: 0x00184A5F File Offset: 0x0018305F
		public SplineInt32KeyFrame()
		{
		}

		// Token: 0x060052B8 RID: 21176 RVA: 0x001969ED File Offset: 0x00194FED
		public SplineInt32KeyFrame(int value) : this()
		{
			base.Value = value;
		}

		// Token: 0x060052B9 RID: 21177 RVA: 0x001969FC File Offset: 0x00194FFC
		public SplineInt32KeyFrame(int value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x060052BA RID: 21178 RVA: 0x00196A12 File Offset: 0x00195012
		public SplineInt32KeyFrame(int value, KeyTime keyTime, KeySpline keySpline) : this()
		{
			if (keySpline == null)
			{
				throw new ArgumentNullException("keySpline");
			}
			base.Value = value;
			base.KeyTime = keyTime;
			this.KeySpline = keySpline;
		}

		// Token: 0x060052BB RID: 21179 RVA: 0x00196A3D File Offset: 0x0019503D
		protected override Freezable CreateInstanceCore()
		{
			return new SplineInt32KeyFrame();
		}

		// Token: 0x060052BC RID: 21180 RVA: 0x00196A44 File Offset: 0x00195044
		protected override int InterpolateValueCore(int baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateInt32(baseValue, base.Value, splineProgress);
		}

		// Token: 0x1700116F RID: 4463
		// (get) Token: 0x060052BD RID: 21181 RVA: 0x00196A8C File Offset: 0x0019508C
		// (set) Token: 0x060052BE RID: 21182 RVA: 0x00196A9E File Offset: 0x0019509E
		public KeySpline KeySpline
		{
			get
			{
				return (KeySpline)base.GetValue(SplineInt32KeyFrame.KeySplineProperty);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.SetValue(SplineInt32KeyFrame.KeySplineProperty, value);
			}
		}

		// Token: 0x04002EF9 RID: 12025
		public static readonly DependencyProperty KeySplineProperty = DependencyProperty.Register("KeySpline", typeof(KeySpline), typeof(SplineInt32KeyFrame), new PropertyMetadata(new KeySpline()));
	}
}
