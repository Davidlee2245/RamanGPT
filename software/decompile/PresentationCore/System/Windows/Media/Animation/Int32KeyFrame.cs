using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007BC RID: 1980
	public abstract class Int32KeyFrame : Freezable, IKeyFrame
	{
		// Token: 0x06004C7E RID: 19582 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		protected Int32KeyFrame()
		{
		}

		// Token: 0x06004C7F RID: 19583 RVA: 0x00184A97 File Offset: 0x00183097
		protected Int32KeyFrame(int value) : this()
		{
			this.Value = value;
		}

		// Token: 0x06004C80 RID: 19584 RVA: 0x00184AA6 File Offset: 0x001830A6
		protected Int32KeyFrame(int value, KeyTime keyTime) : this()
		{
			this.Value = value;
			this.KeyTime = keyTime;
		}

		// Token: 0x1700104A RID: 4170
		// (get) Token: 0x06004C81 RID: 19585 RVA: 0x00184ABC File Offset: 0x001830BC
		// (set) Token: 0x06004C82 RID: 19586 RVA: 0x00184ACE File Offset: 0x001830CE
		public KeyTime KeyTime
		{
			get
			{
				return (KeyTime)base.GetValue(Int32KeyFrame.KeyTimeProperty);
			}
			set
			{
				base.SetValueInternal(Int32KeyFrame.KeyTimeProperty, value);
			}
		}

		// Token: 0x1700104B RID: 4171
		// (get) Token: 0x06004C83 RID: 19587 RVA: 0x00184AE1 File Offset: 0x001830E1
		// (set) Token: 0x06004C84 RID: 19588 RVA: 0x00184AEE File Offset: 0x001830EE
		object IKeyFrame.Value
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = (int)value;
			}
		}

		// Token: 0x1700104C RID: 4172
		// (get) Token: 0x06004C85 RID: 19589 RVA: 0x00184AFC File Offset: 0x001830FC
		// (set) Token: 0x06004C86 RID: 19590 RVA: 0x00184B0E File Offset: 0x0018310E
		public int Value
		{
			get
			{
				return (int)base.GetValue(Int32KeyFrame.ValueProperty);
			}
			set
			{
				base.SetValueInternal(Int32KeyFrame.ValueProperty, value);
			}
		}

		// Token: 0x06004C87 RID: 19591 RVA: 0x00184B21 File Offset: 0x00183121
		public int InterpolateValue(int baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 0.0 || keyFrameProgress > 1.0)
			{
				throw new ArgumentOutOfRangeException("keyFrameProgress");
			}
			return this.InterpolateValueCore(baseValue, keyFrameProgress);
		}

		// Token: 0x06004C88 RID: 19592
		protected abstract int InterpolateValueCore(int baseValue, double keyFrameProgress);

		// Token: 0x04002E15 RID: 11797
		public static readonly DependencyProperty KeyTimeProperty = DependencyProperty.Register("KeyTime", typeof(KeyTime), typeof(Int32KeyFrame), new PropertyMetadata(KeyTime.Uniform));

		// Token: 0x04002E16 RID: 11798
		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(int), typeof(Int32KeyFrame), new PropertyMetadata());
	}
}
