using System;
using System.Windows.Media.Media3D;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000779 RID: 1913
	public abstract class QuaternionKeyFrame : Freezable, IKeyFrame
	{
		// Token: 0x060049BB RID: 18875 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		protected QuaternionKeyFrame()
		{
		}

		// Token: 0x060049BC RID: 18876 RVA: 0x0017CD15 File Offset: 0x0017B315
		protected QuaternionKeyFrame(Quaternion value) : this()
		{
			this.Value = value;
		}

		// Token: 0x060049BD RID: 18877 RVA: 0x0017CD24 File Offset: 0x0017B324
		protected QuaternionKeyFrame(Quaternion value, KeyTime keyTime) : this()
		{
			this.Value = value;
			this.KeyTime = keyTime;
		}

		// Token: 0x17000FBC RID: 4028
		// (get) Token: 0x060049BE RID: 18878 RVA: 0x0017CD3A File Offset: 0x0017B33A
		// (set) Token: 0x060049BF RID: 18879 RVA: 0x0017CD4C File Offset: 0x0017B34C
		public KeyTime KeyTime
		{
			get
			{
				return (KeyTime)base.GetValue(QuaternionKeyFrame.KeyTimeProperty);
			}
			set
			{
				base.SetValueInternal(QuaternionKeyFrame.KeyTimeProperty, value);
			}
		}

		// Token: 0x17000FBD RID: 4029
		// (get) Token: 0x060049C0 RID: 18880 RVA: 0x0017CD5F File Offset: 0x0017B35F
		// (set) Token: 0x060049C1 RID: 18881 RVA: 0x0017CD6C File Offset: 0x0017B36C
		object IKeyFrame.Value
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = (Quaternion)value;
			}
		}

		// Token: 0x17000FBE RID: 4030
		// (get) Token: 0x060049C2 RID: 18882 RVA: 0x0017CD7A File Offset: 0x0017B37A
		// (set) Token: 0x060049C3 RID: 18883 RVA: 0x0017CD8C File Offset: 0x0017B38C
		public Quaternion Value
		{
			get
			{
				return (Quaternion)base.GetValue(QuaternionKeyFrame.ValueProperty);
			}
			set
			{
				base.SetValueInternal(QuaternionKeyFrame.ValueProperty, value);
			}
		}

		// Token: 0x060049C4 RID: 18884 RVA: 0x0017CD9F File Offset: 0x0017B39F
		public Quaternion InterpolateValue(Quaternion baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 0.0 || keyFrameProgress > 1.0)
			{
				throw new ArgumentOutOfRangeException("keyFrameProgress");
			}
			return this.InterpolateValueCore(baseValue, keyFrameProgress);
		}

		// Token: 0x060049C5 RID: 18885
		protected abstract Quaternion InterpolateValueCore(Quaternion baseValue, double keyFrameProgress);

		// Token: 0x04002D9D RID: 11677
		public static readonly DependencyProperty KeyTimeProperty = DependencyProperty.Register("KeyTime", typeof(KeyTime), typeof(QuaternionKeyFrame), new PropertyMetadata(KeyTime.Uniform));

		// Token: 0x04002D9E RID: 11678
		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(Quaternion), typeof(QuaternionKeyFrame), new PropertyMetadata());
	}
}
