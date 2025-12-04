using System;
using System.Windows.Media.Media3D;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200078E RID: 1934
	public class SplineQuaternionKeyFrame : QuaternionKeyFrame
	{
		// Token: 0x17000FD9 RID: 4057
		// (get) Token: 0x06004A47 RID: 19015 RVA: 0x0017E0C0 File Offset: 0x0017C6C0
		// (set) Token: 0x06004A48 RID: 19016 RVA: 0x0017E0D2 File Offset: 0x0017C6D2
		public bool UseShortestPath
		{
			get
			{
				return (bool)base.GetValue(SplineQuaternionKeyFrame.UseShortestPathProperty);
			}
			set
			{
				base.SetValue(SplineQuaternionKeyFrame.UseShortestPathProperty, value);
			}
		}

		// Token: 0x06004A49 RID: 19017 RVA: 0x0017CBF3 File Offset: 0x0017B1F3
		public SplineQuaternionKeyFrame()
		{
		}

		// Token: 0x06004A4A RID: 19018 RVA: 0x0017E0E0 File Offset: 0x0017C6E0
		public SplineQuaternionKeyFrame(Quaternion value) : this()
		{
			base.Value = value;
		}

		// Token: 0x06004A4B RID: 19019 RVA: 0x0017E0EF File Offset: 0x0017C6EF
		public SplineQuaternionKeyFrame(Quaternion value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x06004A4C RID: 19020 RVA: 0x0017E105 File Offset: 0x0017C705
		public SplineQuaternionKeyFrame(Quaternion value, KeyTime keyTime, KeySpline keySpline) : this()
		{
			if (keySpline == null)
			{
				throw new ArgumentNullException("keySpline");
			}
			base.Value = value;
			base.KeyTime = keyTime;
			this.KeySpline = keySpline;
		}

		// Token: 0x06004A4D RID: 19021 RVA: 0x0017E130 File Offset: 0x0017C730
		protected override Freezable CreateInstanceCore()
		{
			return new SplineQuaternionKeyFrame();
		}

		// Token: 0x06004A4E RID: 19022 RVA: 0x0017E138 File Offset: 0x0017C738
		protected override Quaternion InterpolateValueCore(Quaternion baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateQuaternion(baseValue, base.Value, splineProgress, this.UseShortestPath);
		}

		// Token: 0x17000FDA RID: 4058
		// (get) Token: 0x06004A4F RID: 19023 RVA: 0x0017E186 File Offset: 0x0017C786
		// (set) Token: 0x06004A50 RID: 19024 RVA: 0x0017E198 File Offset: 0x0017C798
		public KeySpline KeySpline
		{
			get
			{
				return (KeySpline)base.GetValue(SplineQuaternionKeyFrame.KeySplineProperty);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.SetValue(SplineQuaternionKeyFrame.KeySplineProperty, value);
			}
		}

		// Token: 0x04002DBD RID: 11709
		public static readonly DependencyProperty UseShortestPathProperty = DependencyProperty.Register("UseShortestPath", typeof(bool), typeof(SplineQuaternionKeyFrame), new PropertyMetadata(BooleanBoxes.TrueBox));

		// Token: 0x04002DBE RID: 11710
		public static readonly DependencyProperty KeySplineProperty = DependencyProperty.Register("KeySpline", typeof(KeySpline), typeof(SplineQuaternionKeyFrame), new PropertyMetadata(new KeySpline()));
	}
}
