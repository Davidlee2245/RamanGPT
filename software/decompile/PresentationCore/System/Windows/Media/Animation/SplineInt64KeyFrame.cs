using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200083B RID: 2107
	public class SplineInt64KeyFrame : Int64KeyFrame
	{
		// Token: 0x060052C0 RID: 21184 RVA: 0x00184BB7 File Offset: 0x001831B7
		public SplineInt64KeyFrame()
		{
		}

		// Token: 0x060052C1 RID: 21185 RVA: 0x00196AE9 File Offset: 0x001950E9
		public SplineInt64KeyFrame(long value) : this()
		{
			base.Value = value;
		}

		// Token: 0x060052C2 RID: 21186 RVA: 0x00196AF8 File Offset: 0x001950F8
		public SplineInt64KeyFrame(long value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x060052C3 RID: 21187 RVA: 0x00196B0E File Offset: 0x0019510E
		public SplineInt64KeyFrame(long value, KeyTime keyTime, KeySpline keySpline) : this()
		{
			if (keySpline == null)
			{
				throw new ArgumentNullException("keySpline");
			}
			base.Value = value;
			base.KeyTime = keyTime;
			this.KeySpline = keySpline;
		}

		// Token: 0x060052C4 RID: 21188 RVA: 0x00196B39 File Offset: 0x00195139
		protected override Freezable CreateInstanceCore()
		{
			return new SplineInt64KeyFrame();
		}

		// Token: 0x060052C5 RID: 21189 RVA: 0x00196B40 File Offset: 0x00195140
		protected override long InterpolateValueCore(long baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateInt64(baseValue, base.Value, splineProgress);
		}

		// Token: 0x17001170 RID: 4464
		// (get) Token: 0x060052C6 RID: 21190 RVA: 0x00196B88 File Offset: 0x00195188
		// (set) Token: 0x060052C7 RID: 21191 RVA: 0x00196B9A File Offset: 0x0019519A
		public KeySpline KeySpline
		{
			get
			{
				return (KeySpline)base.GetValue(SplineInt64KeyFrame.KeySplineProperty);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.SetValue(SplineInt64KeyFrame.KeySplineProperty, value);
			}
		}

		// Token: 0x04002EFA RID: 12026
		public static readonly DependencyProperty KeySplineProperty = DependencyProperty.Register("KeySpline", typeof(KeySpline), typeof(SplineInt64KeyFrame), new PropertyMetadata(new KeySpline()));
	}
}
