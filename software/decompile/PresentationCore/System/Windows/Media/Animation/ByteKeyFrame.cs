using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200079F RID: 1951
	public abstract class ByteKeyFrame : Freezable, IKeyFrame
	{
		// Token: 0x06004B10 RID: 19216 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		protected ByteKeyFrame()
		{
		}

		// Token: 0x06004B11 RID: 19217 RVA: 0x0018099E File Offset: 0x0017EF9E
		protected ByteKeyFrame(byte value) : this()
		{
			this.Value = value;
		}

		// Token: 0x06004B12 RID: 19218 RVA: 0x001809AD File Offset: 0x0017EFAD
		protected ByteKeyFrame(byte value, KeyTime keyTime) : this()
		{
			this.Value = value;
			this.KeyTime = keyTime;
		}

		// Token: 0x17001004 RID: 4100
		// (get) Token: 0x06004B13 RID: 19219 RVA: 0x001809C3 File Offset: 0x0017EFC3
		// (set) Token: 0x06004B14 RID: 19220 RVA: 0x001809D5 File Offset: 0x0017EFD5
		public KeyTime KeyTime
		{
			get
			{
				return (KeyTime)base.GetValue(ByteKeyFrame.KeyTimeProperty);
			}
			set
			{
				base.SetValueInternal(ByteKeyFrame.KeyTimeProperty, value);
			}
		}

		// Token: 0x17001005 RID: 4101
		// (get) Token: 0x06004B15 RID: 19221 RVA: 0x001809E8 File Offset: 0x0017EFE8
		// (set) Token: 0x06004B16 RID: 19222 RVA: 0x001809F5 File Offset: 0x0017EFF5
		object IKeyFrame.Value
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = (byte)value;
			}
		}

		// Token: 0x17001006 RID: 4102
		// (get) Token: 0x06004B17 RID: 19223 RVA: 0x00180A03 File Offset: 0x0017F003
		// (set) Token: 0x06004B18 RID: 19224 RVA: 0x00180A15 File Offset: 0x0017F015
		public byte Value
		{
			get
			{
				return (byte)base.GetValue(ByteKeyFrame.ValueProperty);
			}
			set
			{
				base.SetValueInternal(ByteKeyFrame.ValueProperty, value);
			}
		}

		// Token: 0x06004B19 RID: 19225 RVA: 0x00180A28 File Offset: 0x0017F028
		public byte InterpolateValue(byte baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 0.0 || keyFrameProgress > 1.0)
			{
				throw new ArgumentOutOfRangeException("keyFrameProgress");
			}
			return this.InterpolateValueCore(baseValue, keyFrameProgress);
		}

		// Token: 0x06004B1A RID: 19226
		protected abstract byte InterpolateValueCore(byte baseValue, double keyFrameProgress);

		// Token: 0x04002DE3 RID: 11747
		public static readonly DependencyProperty KeyTimeProperty = DependencyProperty.Register("KeyTime", typeof(KeyTime), typeof(ByteKeyFrame), new PropertyMetadata(KeyTime.Uniform));

		// Token: 0x04002DE4 RID: 11748
		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(byte), typeof(ByteKeyFrame), new PropertyMetadata());
	}
}
