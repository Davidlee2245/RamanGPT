using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007BE RID: 1982
	public abstract class Int64KeyFrame : Freezable, IKeyFrame
	{
		// Token: 0x06004C8F RID: 19599 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		protected Int64KeyFrame()
		{
		}

		// Token: 0x06004C90 RID: 19600 RVA: 0x00184BEF File Offset: 0x001831EF
		protected Int64KeyFrame(long value) : this()
		{
			this.Value = value;
		}

		// Token: 0x06004C91 RID: 19601 RVA: 0x00184BFE File Offset: 0x001831FE
		protected Int64KeyFrame(long value, KeyTime keyTime) : this()
		{
			this.Value = value;
			this.KeyTime = keyTime;
		}

		// Token: 0x1700104D RID: 4173
		// (get) Token: 0x06004C92 RID: 19602 RVA: 0x00184C14 File Offset: 0x00183214
		// (set) Token: 0x06004C93 RID: 19603 RVA: 0x00184C26 File Offset: 0x00183226
		public KeyTime KeyTime
		{
			get
			{
				return (KeyTime)base.GetValue(Int64KeyFrame.KeyTimeProperty);
			}
			set
			{
				base.SetValueInternal(Int64KeyFrame.KeyTimeProperty, value);
			}
		}

		// Token: 0x1700104E RID: 4174
		// (get) Token: 0x06004C94 RID: 19604 RVA: 0x00184C39 File Offset: 0x00183239
		// (set) Token: 0x06004C95 RID: 19605 RVA: 0x00184C46 File Offset: 0x00183246
		object IKeyFrame.Value
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = (long)value;
			}
		}

		// Token: 0x1700104F RID: 4175
		// (get) Token: 0x06004C96 RID: 19606 RVA: 0x00184C54 File Offset: 0x00183254
		// (set) Token: 0x06004C97 RID: 19607 RVA: 0x00184C66 File Offset: 0x00183266
		public long Value
		{
			get
			{
				return (long)base.GetValue(Int64KeyFrame.ValueProperty);
			}
			set
			{
				base.SetValueInternal(Int64KeyFrame.ValueProperty, value);
			}
		}

		// Token: 0x06004C98 RID: 19608 RVA: 0x00184C79 File Offset: 0x00183279
		public long InterpolateValue(long baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 0.0 || keyFrameProgress > 1.0)
			{
				throw new ArgumentOutOfRangeException("keyFrameProgress");
			}
			return this.InterpolateValueCore(baseValue, keyFrameProgress);
		}

		// Token: 0x06004C99 RID: 19609
		protected abstract long InterpolateValueCore(long baseValue, double keyFrameProgress);

		// Token: 0x04002E17 RID: 11799
		public static readonly DependencyProperty KeyTimeProperty = DependencyProperty.Register("KeyTime", typeof(KeyTime), typeof(Int64KeyFrame), new PropertyMetadata(KeyTime.Uniform));

		// Token: 0x04002E18 RID: 11800
		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(long), typeof(Int64KeyFrame), new PropertyMetadata());
	}
}
