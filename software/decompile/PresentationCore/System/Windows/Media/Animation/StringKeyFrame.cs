using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007D1 RID: 2001
	public abstract class StringKeyFrame : Freezable, IKeyFrame
	{
		// Token: 0x06004D2D RID: 19757 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		protected StringKeyFrame()
		{
		}

		// Token: 0x06004D2E RID: 19758 RVA: 0x00185807 File Offset: 0x00183E07
		protected StringKeyFrame(string value) : this()
		{
			this.Value = value;
		}

		// Token: 0x06004D2F RID: 19759 RVA: 0x00185816 File Offset: 0x00183E16
		protected StringKeyFrame(string value, KeyTime keyTime) : this()
		{
			this.Value = value;
			this.KeyTime = keyTime;
		}

		// Token: 0x17001068 RID: 4200
		// (get) Token: 0x06004D30 RID: 19760 RVA: 0x0018582C File Offset: 0x00183E2C
		// (set) Token: 0x06004D31 RID: 19761 RVA: 0x0018583E File Offset: 0x00183E3E
		public KeyTime KeyTime
		{
			get
			{
				return (KeyTime)base.GetValue(StringKeyFrame.KeyTimeProperty);
			}
			set
			{
				base.SetValueInternal(StringKeyFrame.KeyTimeProperty, value);
			}
		}

		// Token: 0x17001069 RID: 4201
		// (get) Token: 0x06004D32 RID: 19762 RVA: 0x00185851 File Offset: 0x00183E51
		// (set) Token: 0x06004D33 RID: 19763 RVA: 0x00185859 File Offset: 0x00183E59
		object IKeyFrame.Value
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = (string)value;
			}
		}

		// Token: 0x1700106A RID: 4202
		// (get) Token: 0x06004D34 RID: 19764 RVA: 0x00185867 File Offset: 0x00183E67
		// (set) Token: 0x06004D35 RID: 19765 RVA: 0x00185879 File Offset: 0x00183E79
		public string Value
		{
			get
			{
				return (string)base.GetValue(StringKeyFrame.ValueProperty);
			}
			set
			{
				base.SetValueInternal(StringKeyFrame.ValueProperty, value);
			}
		}

		// Token: 0x06004D36 RID: 19766 RVA: 0x00185887 File Offset: 0x00183E87
		public string InterpolateValue(string baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 0.0 || keyFrameProgress > 1.0)
			{
				throw new ArgumentOutOfRangeException("keyFrameProgress");
			}
			return this.InterpolateValueCore(baseValue, keyFrameProgress);
		}

		// Token: 0x06004D37 RID: 19767
		protected abstract string InterpolateValueCore(string baseValue, double keyFrameProgress);

		// Token: 0x04002E29 RID: 11817
		public static readonly DependencyProperty KeyTimeProperty = DependencyProperty.Register("KeyTime", typeof(KeyTime), typeof(StringKeyFrame), new PropertyMetadata(KeyTime.Uniform));

		// Token: 0x04002E2A RID: 11818
		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(string), typeof(StringKeyFrame), new PropertyMetadata());
	}
}
