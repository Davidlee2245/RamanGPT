using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007CD RID: 1997
	public abstract class SingleKeyFrame : Freezable, IKeyFrame
	{
		// Token: 0x06004D0B RID: 19723 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		protected SingleKeyFrame()
		{
		}

		// Token: 0x06004D0C RID: 19724 RVA: 0x00185557 File Offset: 0x00183B57
		protected SingleKeyFrame(float value) : this()
		{
			this.Value = value;
		}

		// Token: 0x06004D0D RID: 19725 RVA: 0x00185566 File Offset: 0x00183B66
		protected SingleKeyFrame(float value, KeyTime keyTime) : this()
		{
			this.Value = value;
			this.KeyTime = keyTime;
		}

		// Token: 0x17001062 RID: 4194
		// (get) Token: 0x06004D0E RID: 19726 RVA: 0x0018557C File Offset: 0x00183B7C
		// (set) Token: 0x06004D0F RID: 19727 RVA: 0x0018558E File Offset: 0x00183B8E
		public KeyTime KeyTime
		{
			get
			{
				return (KeyTime)base.GetValue(SingleKeyFrame.KeyTimeProperty);
			}
			set
			{
				base.SetValueInternal(SingleKeyFrame.KeyTimeProperty, value);
			}
		}

		// Token: 0x17001063 RID: 4195
		// (get) Token: 0x06004D10 RID: 19728 RVA: 0x001855A1 File Offset: 0x00183BA1
		// (set) Token: 0x06004D11 RID: 19729 RVA: 0x001855AE File Offset: 0x00183BAE
		object IKeyFrame.Value
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = (float)value;
			}
		}

		// Token: 0x17001064 RID: 4196
		// (get) Token: 0x06004D12 RID: 19730 RVA: 0x001855BC File Offset: 0x00183BBC
		// (set) Token: 0x06004D13 RID: 19731 RVA: 0x001855CE File Offset: 0x00183BCE
		public float Value
		{
			get
			{
				return (float)base.GetValue(SingleKeyFrame.ValueProperty);
			}
			set
			{
				base.SetValueInternal(SingleKeyFrame.ValueProperty, value);
			}
		}

		// Token: 0x06004D14 RID: 19732 RVA: 0x001855E1 File Offset: 0x00183BE1
		public float InterpolateValue(float baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 0.0 || keyFrameProgress > 1.0)
			{
				throw new ArgumentOutOfRangeException("keyFrameProgress");
			}
			return this.InterpolateValueCore(baseValue, keyFrameProgress);
		}

		// Token: 0x06004D15 RID: 19733
		protected abstract float InterpolateValueCore(float baseValue, double keyFrameProgress);

		// Token: 0x04002E25 RID: 11813
		public static readonly DependencyProperty KeyTimeProperty = DependencyProperty.Register("KeyTime", typeof(KeyTime), typeof(SingleKeyFrame), new PropertyMetadata(KeyTime.Uniform));

		// Token: 0x04002E26 RID: 11814
		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(float), typeof(SingleKeyFrame), new PropertyMetadata());
	}
}
