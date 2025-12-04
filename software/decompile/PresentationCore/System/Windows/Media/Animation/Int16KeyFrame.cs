using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007BA RID: 1978
	public abstract class Int16KeyFrame : Freezable, IKeyFrame
	{
		// Token: 0x06004C6D RID: 19565 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		protected Int16KeyFrame()
		{
		}

		// Token: 0x06004C6E RID: 19566 RVA: 0x0018493F File Offset: 0x00182F3F
		protected Int16KeyFrame(short value) : this()
		{
			this.Value = value;
		}

		// Token: 0x06004C6F RID: 19567 RVA: 0x0018494E File Offset: 0x00182F4E
		protected Int16KeyFrame(short value, KeyTime keyTime) : this()
		{
			this.Value = value;
			this.KeyTime = keyTime;
		}

		// Token: 0x17001047 RID: 4167
		// (get) Token: 0x06004C70 RID: 19568 RVA: 0x00184964 File Offset: 0x00182F64
		// (set) Token: 0x06004C71 RID: 19569 RVA: 0x00184976 File Offset: 0x00182F76
		public KeyTime KeyTime
		{
			get
			{
				return (KeyTime)base.GetValue(Int16KeyFrame.KeyTimeProperty);
			}
			set
			{
				base.SetValueInternal(Int16KeyFrame.KeyTimeProperty, value);
			}
		}

		// Token: 0x17001048 RID: 4168
		// (get) Token: 0x06004C72 RID: 19570 RVA: 0x00184989 File Offset: 0x00182F89
		// (set) Token: 0x06004C73 RID: 19571 RVA: 0x00184996 File Offset: 0x00182F96
		object IKeyFrame.Value
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = (short)value;
			}
		}

		// Token: 0x17001049 RID: 4169
		// (get) Token: 0x06004C74 RID: 19572 RVA: 0x001849A4 File Offset: 0x00182FA4
		// (set) Token: 0x06004C75 RID: 19573 RVA: 0x001849B6 File Offset: 0x00182FB6
		public short Value
		{
			get
			{
				return (short)base.GetValue(Int16KeyFrame.ValueProperty);
			}
			set
			{
				base.SetValueInternal(Int16KeyFrame.ValueProperty, value);
			}
		}

		// Token: 0x06004C76 RID: 19574 RVA: 0x001849C9 File Offset: 0x00182FC9
		public short InterpolateValue(short baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 0.0 || keyFrameProgress > 1.0)
			{
				throw new ArgumentOutOfRangeException("keyFrameProgress");
			}
			return this.InterpolateValueCore(baseValue, keyFrameProgress);
		}

		// Token: 0x06004C77 RID: 19575
		protected abstract short InterpolateValueCore(short baseValue, double keyFrameProgress);

		// Token: 0x04002E13 RID: 11795
		public static readonly DependencyProperty KeyTimeProperty = DependencyProperty.Register("KeyTime", typeof(KeyTime), typeof(Int16KeyFrame), new PropertyMetadata(KeyTime.Uniform));

		// Token: 0x04002E14 RID: 11796
		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(short), typeof(Int16KeyFrame), new PropertyMetadata());
	}
}
