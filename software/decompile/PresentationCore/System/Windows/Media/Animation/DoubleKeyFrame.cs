using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007B8 RID: 1976
	public abstract class DoubleKeyFrame : Freezable, IKeyFrame
	{
		// Token: 0x06004C5C RID: 19548 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		protected DoubleKeyFrame()
		{
		}

		// Token: 0x06004C5D RID: 19549 RVA: 0x001847E7 File Offset: 0x00182DE7
		protected DoubleKeyFrame(double value) : this()
		{
			this.Value = value;
		}

		// Token: 0x06004C5E RID: 19550 RVA: 0x001847F6 File Offset: 0x00182DF6
		protected DoubleKeyFrame(double value, KeyTime keyTime) : this()
		{
			this.Value = value;
			this.KeyTime = keyTime;
		}

		// Token: 0x17001044 RID: 4164
		// (get) Token: 0x06004C5F RID: 19551 RVA: 0x0018480C File Offset: 0x00182E0C
		// (set) Token: 0x06004C60 RID: 19552 RVA: 0x0018481E File Offset: 0x00182E1E
		public KeyTime KeyTime
		{
			get
			{
				return (KeyTime)base.GetValue(DoubleKeyFrame.KeyTimeProperty);
			}
			set
			{
				base.SetValueInternal(DoubleKeyFrame.KeyTimeProperty, value);
			}
		}

		// Token: 0x17001045 RID: 4165
		// (get) Token: 0x06004C61 RID: 19553 RVA: 0x00184831 File Offset: 0x00182E31
		// (set) Token: 0x06004C62 RID: 19554 RVA: 0x0018483E File Offset: 0x00182E3E
		object IKeyFrame.Value
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = (double)value;
			}
		}

		// Token: 0x17001046 RID: 4166
		// (get) Token: 0x06004C63 RID: 19555 RVA: 0x0018484C File Offset: 0x00182E4C
		// (set) Token: 0x06004C64 RID: 19556 RVA: 0x0018485E File Offset: 0x00182E5E
		public double Value
		{
			get
			{
				return (double)base.GetValue(DoubleKeyFrame.ValueProperty);
			}
			set
			{
				base.SetValueInternal(DoubleKeyFrame.ValueProperty, value);
			}
		}

		// Token: 0x06004C65 RID: 19557 RVA: 0x00184871 File Offset: 0x00182E71
		public double InterpolateValue(double baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 0.0 || keyFrameProgress > 1.0)
			{
				throw new ArgumentOutOfRangeException("keyFrameProgress");
			}
			return this.InterpolateValueCore(baseValue, keyFrameProgress);
		}

		// Token: 0x06004C66 RID: 19558
		protected abstract double InterpolateValueCore(double baseValue, double keyFrameProgress);

		// Token: 0x04002E11 RID: 11793
		public static readonly DependencyProperty KeyTimeProperty = DependencyProperty.Register("KeyTime", typeof(KeyTime), typeof(DoubleKeyFrame), new PropertyMetadata(KeyTime.Uniform));

		// Token: 0x04002E12 RID: 11794
		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(double), typeof(DoubleKeyFrame), new PropertyMetadata());
	}
}
