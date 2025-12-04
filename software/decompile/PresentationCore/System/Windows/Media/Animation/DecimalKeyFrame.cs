using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007B1 RID: 1969
	public abstract class DecimalKeyFrame : Freezable, IKeyFrame
	{
		// Token: 0x06004C32 RID: 19506 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		protected DecimalKeyFrame()
		{
		}

		// Token: 0x06004C33 RID: 19507 RVA: 0x00184576 File Offset: 0x00182B76
		protected DecimalKeyFrame(decimal value) : this()
		{
			this.Value = value;
		}

		// Token: 0x06004C34 RID: 19508 RVA: 0x00184585 File Offset: 0x00182B85
		protected DecimalKeyFrame(decimal value, KeyTime keyTime) : this()
		{
			this.Value = value;
			this.KeyTime = keyTime;
		}

		// Token: 0x17001041 RID: 4161
		// (get) Token: 0x06004C35 RID: 19509 RVA: 0x0018459B File Offset: 0x00182B9B
		// (set) Token: 0x06004C36 RID: 19510 RVA: 0x001845AD File Offset: 0x00182BAD
		public KeyTime KeyTime
		{
			get
			{
				return (KeyTime)base.GetValue(DecimalKeyFrame.KeyTimeProperty);
			}
			set
			{
				base.SetValueInternal(DecimalKeyFrame.KeyTimeProperty, value);
			}
		}

		// Token: 0x17001042 RID: 4162
		// (get) Token: 0x06004C37 RID: 19511 RVA: 0x001845C0 File Offset: 0x00182BC0
		// (set) Token: 0x06004C38 RID: 19512 RVA: 0x001845CD File Offset: 0x00182BCD
		object IKeyFrame.Value
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = (decimal)value;
			}
		}

		// Token: 0x17001043 RID: 4163
		// (get) Token: 0x06004C39 RID: 19513 RVA: 0x001845DB File Offset: 0x00182BDB
		// (set) Token: 0x06004C3A RID: 19514 RVA: 0x001845ED File Offset: 0x00182BED
		public decimal Value
		{
			get
			{
				return (decimal)base.GetValue(DecimalKeyFrame.ValueProperty);
			}
			set
			{
				base.SetValueInternal(DecimalKeyFrame.ValueProperty, value);
			}
		}

		// Token: 0x06004C3B RID: 19515 RVA: 0x00184600 File Offset: 0x00182C00
		public decimal InterpolateValue(decimal baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 0.0 || keyFrameProgress > 1.0)
			{
				throw new ArgumentOutOfRangeException("keyFrameProgress");
			}
			return this.InterpolateValueCore(baseValue, keyFrameProgress);
		}

		// Token: 0x06004C3C RID: 19516
		protected abstract decimal InterpolateValueCore(decimal baseValue, double keyFrameProgress);

		// Token: 0x04002E0F RID: 11791
		public static readonly DependencyProperty KeyTimeProperty = DependencyProperty.Register("KeyTime", typeof(KeyTime), typeof(DecimalKeyFrame), new PropertyMetadata(KeyTime.Uniform));

		// Token: 0x04002E10 RID: 11792
		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(decimal), typeof(DecimalKeyFrame), new PropertyMetadata());
	}
}
