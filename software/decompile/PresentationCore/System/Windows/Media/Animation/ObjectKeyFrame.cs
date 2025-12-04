using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007C2 RID: 1986
	public abstract class ObjectKeyFrame : Freezable, IKeyFrame
	{
		// Token: 0x06004CB1 RID: 19633 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		protected ObjectKeyFrame()
		{
		}

		// Token: 0x06004CB2 RID: 19634 RVA: 0x00184E9F File Offset: 0x0018349F
		protected ObjectKeyFrame(object value) : this()
		{
			this.Value = value;
		}

		// Token: 0x06004CB3 RID: 19635 RVA: 0x00184EAE File Offset: 0x001834AE
		protected ObjectKeyFrame(object value, KeyTime keyTime) : this()
		{
			this.Value = value;
			this.KeyTime = keyTime;
		}

		// Token: 0x17001053 RID: 4179
		// (get) Token: 0x06004CB4 RID: 19636 RVA: 0x00184EC4 File Offset: 0x001834C4
		// (set) Token: 0x06004CB5 RID: 19637 RVA: 0x00184ED6 File Offset: 0x001834D6
		public KeyTime KeyTime
		{
			get
			{
				return (KeyTime)base.GetValue(ObjectKeyFrame.KeyTimeProperty);
			}
			set
			{
				base.SetValueInternal(ObjectKeyFrame.KeyTimeProperty, value);
			}
		}

		// Token: 0x17001054 RID: 4180
		// (get) Token: 0x06004CB6 RID: 19638 RVA: 0x00184EE9 File Offset: 0x001834E9
		// (set) Token: 0x06004CB7 RID: 19639 RVA: 0x00184EF1 File Offset: 0x001834F1
		object IKeyFrame.Value
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = value;
			}
		}

		// Token: 0x17001055 RID: 4181
		// (get) Token: 0x06004CB8 RID: 19640 RVA: 0x00184EFA File Offset: 0x001834FA
		// (set) Token: 0x06004CB9 RID: 19641 RVA: 0x00184F07 File Offset: 0x00183507
		public object Value
		{
			get
			{
				return base.GetValue(ObjectKeyFrame.ValueProperty);
			}
			set
			{
				base.SetValueInternal(ObjectKeyFrame.ValueProperty, value);
			}
		}

		// Token: 0x06004CBA RID: 19642 RVA: 0x00184F15 File Offset: 0x00183515
		public object InterpolateValue(object baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 0.0 || keyFrameProgress > 1.0)
			{
				throw new ArgumentOutOfRangeException("keyFrameProgress");
			}
			return this.InterpolateValueCore(baseValue, keyFrameProgress);
		}

		// Token: 0x06004CBB RID: 19643
		protected abstract object InterpolateValueCore(object baseValue, double keyFrameProgress);

		// Token: 0x04002E1B RID: 11803
		public static readonly DependencyProperty KeyTimeProperty = DependencyProperty.Register("KeyTime", typeof(KeyTime), typeof(ObjectKeyFrame), new PropertyMetadata(KeyTime.Uniform));

		// Token: 0x04002E1C RID: 11804
		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(object), typeof(ObjectKeyFrame), new PropertyMetadata());
	}
}
