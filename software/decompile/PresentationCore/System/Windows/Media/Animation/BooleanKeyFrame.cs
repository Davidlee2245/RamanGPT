using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000799 RID: 1945
	public abstract class BooleanKeyFrame : Freezable, IKeyFrame
	{
		// Token: 0x06004AA6 RID: 19110 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		protected BooleanKeyFrame()
		{
		}

		// Token: 0x06004AA7 RID: 19111 RVA: 0x0017F3D6 File Offset: 0x0017D9D6
		protected BooleanKeyFrame(bool value) : this()
		{
			this.Value = value;
		}

		// Token: 0x06004AA8 RID: 19112 RVA: 0x0017F3E5 File Offset: 0x0017D9E5
		protected BooleanKeyFrame(bool value, KeyTime keyTime) : this()
		{
			this.Value = value;
			this.KeyTime = keyTime;
		}

		// Token: 0x17000FED RID: 4077
		// (get) Token: 0x06004AA9 RID: 19113 RVA: 0x0017F3FB File Offset: 0x0017D9FB
		// (set) Token: 0x06004AAA RID: 19114 RVA: 0x0017F40D File Offset: 0x0017DA0D
		public KeyTime KeyTime
		{
			get
			{
				return (KeyTime)base.GetValue(BooleanKeyFrame.KeyTimeProperty);
			}
			set
			{
				base.SetValueInternal(BooleanKeyFrame.KeyTimeProperty, value);
			}
		}

		// Token: 0x17000FEE RID: 4078
		// (get) Token: 0x06004AAB RID: 19115 RVA: 0x0017F420 File Offset: 0x0017DA20
		// (set) Token: 0x06004AAC RID: 19116 RVA: 0x0017F42D File Offset: 0x0017DA2D
		object IKeyFrame.Value
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = (bool)value;
			}
		}

		// Token: 0x17000FEF RID: 4079
		// (get) Token: 0x06004AAD RID: 19117 RVA: 0x0017F43B File Offset: 0x0017DA3B
		// (set) Token: 0x06004AAE RID: 19118 RVA: 0x0017F44D File Offset: 0x0017DA4D
		public bool Value
		{
			get
			{
				return (bool)base.GetValue(BooleanKeyFrame.ValueProperty);
			}
			set
			{
				base.SetValueInternal(BooleanKeyFrame.ValueProperty, value);
			}
		}

		// Token: 0x06004AAF RID: 19119 RVA: 0x0017F460 File Offset: 0x0017DA60
		public bool InterpolateValue(bool baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 0.0 || keyFrameProgress > 1.0)
			{
				throw new ArgumentOutOfRangeException("keyFrameProgress");
			}
			return this.InterpolateValueCore(baseValue, keyFrameProgress);
		}

		// Token: 0x06004AB0 RID: 19120
		protected abstract bool InterpolateValueCore(bool baseValue, double keyFrameProgress);

		// Token: 0x04002DD3 RID: 11731
		public static readonly DependencyProperty KeyTimeProperty = DependencyProperty.Register("KeyTime", typeof(KeyTime), typeof(BooleanKeyFrame), new PropertyMetadata(KeyTime.Uniform));

		// Token: 0x04002DD4 RID: 11732
		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(bool), typeof(BooleanKeyFrame), new PropertyMetadata());
	}
}
