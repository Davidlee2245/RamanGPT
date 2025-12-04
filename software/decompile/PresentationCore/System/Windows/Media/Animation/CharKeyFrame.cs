using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007A4 RID: 1956
	public abstract class CharKeyFrame : Freezable, IKeyFrame
	{
		// Token: 0x06004B5E RID: 19294 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		protected CharKeyFrame()
		{
		}

		// Token: 0x06004B5F RID: 19295 RVA: 0x0018193E File Offset: 0x0017FF3E
		protected CharKeyFrame(char value) : this()
		{
			this.Value = value;
		}

		// Token: 0x06004B60 RID: 19296 RVA: 0x0018194D File Offset: 0x0017FF4D
		protected CharKeyFrame(char value, KeyTime keyTime) : this()
		{
			this.Value = value;
			this.KeyTime = keyTime;
		}

		// Token: 0x17001013 RID: 4115
		// (get) Token: 0x06004B61 RID: 19297 RVA: 0x00181963 File Offset: 0x0017FF63
		// (set) Token: 0x06004B62 RID: 19298 RVA: 0x00181975 File Offset: 0x0017FF75
		public KeyTime KeyTime
		{
			get
			{
				return (KeyTime)base.GetValue(CharKeyFrame.KeyTimeProperty);
			}
			set
			{
				base.SetValueInternal(CharKeyFrame.KeyTimeProperty, value);
			}
		}

		// Token: 0x17001014 RID: 4116
		// (get) Token: 0x06004B63 RID: 19299 RVA: 0x00181988 File Offset: 0x0017FF88
		// (set) Token: 0x06004B64 RID: 19300 RVA: 0x00181995 File Offset: 0x0017FF95
		object IKeyFrame.Value
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = (char)value;
			}
		}

		// Token: 0x17001015 RID: 4117
		// (get) Token: 0x06004B65 RID: 19301 RVA: 0x001819A3 File Offset: 0x0017FFA3
		// (set) Token: 0x06004B66 RID: 19302 RVA: 0x001819B5 File Offset: 0x0017FFB5
		public char Value
		{
			get
			{
				return (char)base.GetValue(CharKeyFrame.ValueProperty);
			}
			set
			{
				base.SetValueInternal(CharKeyFrame.ValueProperty, value);
			}
		}

		// Token: 0x06004B67 RID: 19303 RVA: 0x001819C8 File Offset: 0x0017FFC8
		public char InterpolateValue(char baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 0.0 || keyFrameProgress > 1.0)
			{
				throw new ArgumentOutOfRangeException("keyFrameProgress");
			}
			return this.InterpolateValueCore(baseValue, keyFrameProgress);
		}

		// Token: 0x06004B68 RID: 19304
		protected abstract char InterpolateValueCore(char baseValue, double keyFrameProgress);

		// Token: 0x04002DEC RID: 11756
		public static readonly DependencyProperty KeyTimeProperty = DependencyProperty.Register("KeyTime", typeof(KeyTime), typeof(CharKeyFrame), new PropertyMetadata(KeyTime.Uniform));

		// Token: 0x04002DED RID: 11757
		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(char), typeof(CharKeyFrame), new PropertyMetadata());
	}
}
