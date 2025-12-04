using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000842 RID: 2114
	public class SplineVectorKeyFrame : VectorKeyFrame
	{
		// Token: 0x060052FF RID: 21247 RVA: 0x0018591B File Offset: 0x00183F1B
		public SplineVectorKeyFrame()
		{
		}

		// Token: 0x06005300 RID: 21248 RVA: 0x001971CD File Offset: 0x001957CD
		public SplineVectorKeyFrame(Vector value) : this()
		{
			base.Value = value;
		}

		// Token: 0x06005301 RID: 21249 RVA: 0x001971DC File Offset: 0x001957DC
		public SplineVectorKeyFrame(Vector value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x06005302 RID: 21250 RVA: 0x001971F2 File Offset: 0x001957F2
		public SplineVectorKeyFrame(Vector value, KeyTime keyTime, KeySpline keySpline) : this()
		{
			if (keySpline == null)
			{
				throw new ArgumentNullException("keySpline");
			}
			base.Value = value;
			base.KeyTime = keyTime;
			this.KeySpline = keySpline;
		}

		// Token: 0x06005303 RID: 21251 RVA: 0x0019721D File Offset: 0x0019581D
		protected override Freezable CreateInstanceCore()
		{
			return new SplineVectorKeyFrame();
		}

		// Token: 0x06005304 RID: 21252 RVA: 0x00197224 File Offset: 0x00195824
		protected override Vector InterpolateValueCore(Vector baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateVector(baseValue, base.Value, splineProgress);
		}

		// Token: 0x17001177 RID: 4471
		// (get) Token: 0x06005305 RID: 21253 RVA: 0x0019726C File Offset: 0x0019586C
		// (set) Token: 0x06005306 RID: 21254 RVA: 0x0019727E File Offset: 0x0019587E
		public KeySpline KeySpline
		{
			get
			{
				return (KeySpline)base.GetValue(SplineVectorKeyFrame.KeySplineProperty);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.SetValue(SplineVectorKeyFrame.KeySplineProperty, value);
			}
		}

		// Token: 0x04002F01 RID: 12033
		public static readonly DependencyProperty KeySplineProperty = DependencyProperty.Register("KeySpline", typeof(KeySpline), typeof(SplineVectorKeyFrame), new PropertyMetadata(new KeySpline()));
	}
}
