using System;
using System.Windows.Media.Media3D;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007D5 RID: 2005
	public abstract class Vector3DKeyFrame : Freezable, IKeyFrame
	{
		// Token: 0x06004D4F RID: 19791 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		protected Vector3DKeyFrame()
		{
		}

		// Token: 0x06004D50 RID: 19792 RVA: 0x00185AAB File Offset: 0x001840AB
		protected Vector3DKeyFrame(Vector3D value) : this()
		{
			this.Value = value;
		}

		// Token: 0x06004D51 RID: 19793 RVA: 0x00185ABA File Offset: 0x001840BA
		protected Vector3DKeyFrame(Vector3D value, KeyTime keyTime) : this()
		{
			this.Value = value;
			this.KeyTime = keyTime;
		}

		// Token: 0x1700106E RID: 4206
		// (get) Token: 0x06004D52 RID: 19794 RVA: 0x00185AD0 File Offset: 0x001840D0
		// (set) Token: 0x06004D53 RID: 19795 RVA: 0x00185AE2 File Offset: 0x001840E2
		public KeyTime KeyTime
		{
			get
			{
				return (KeyTime)base.GetValue(Vector3DKeyFrame.KeyTimeProperty);
			}
			set
			{
				base.SetValueInternal(Vector3DKeyFrame.KeyTimeProperty, value);
			}
		}

		// Token: 0x1700106F RID: 4207
		// (get) Token: 0x06004D54 RID: 19796 RVA: 0x00185AF5 File Offset: 0x001840F5
		// (set) Token: 0x06004D55 RID: 19797 RVA: 0x00185B02 File Offset: 0x00184102
		object IKeyFrame.Value
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = (Vector3D)value;
			}
		}

		// Token: 0x17001070 RID: 4208
		// (get) Token: 0x06004D56 RID: 19798 RVA: 0x00185B10 File Offset: 0x00184110
		// (set) Token: 0x06004D57 RID: 19799 RVA: 0x00185B22 File Offset: 0x00184122
		public Vector3D Value
		{
			get
			{
				return (Vector3D)base.GetValue(Vector3DKeyFrame.ValueProperty);
			}
			set
			{
				base.SetValueInternal(Vector3DKeyFrame.ValueProperty, value);
			}
		}

		// Token: 0x06004D58 RID: 19800 RVA: 0x00185B35 File Offset: 0x00184135
		public Vector3D InterpolateValue(Vector3D baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 0.0 || keyFrameProgress > 1.0)
			{
				throw new ArgumentOutOfRangeException("keyFrameProgress");
			}
			return this.InterpolateValueCore(baseValue, keyFrameProgress);
		}

		// Token: 0x06004D59 RID: 19801
		protected abstract Vector3D InterpolateValueCore(Vector3D baseValue, double keyFrameProgress);

		// Token: 0x04002E2D RID: 11821
		public static readonly DependencyProperty KeyTimeProperty = DependencyProperty.Register("KeyTime", typeof(KeyTime), typeof(Vector3DKeyFrame), new PropertyMetadata(KeyTime.Uniform));

		// Token: 0x04002E2E RID: 11822
		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(Vector3D), typeof(Vector3DKeyFrame), new PropertyMetadata());
	}
}
