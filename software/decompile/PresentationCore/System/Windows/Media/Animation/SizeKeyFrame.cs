using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007CF RID: 1999
	public abstract class SizeKeyFrame : Freezable, IKeyFrame
	{
		// Token: 0x06004D1C RID: 19740 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		protected SizeKeyFrame()
		{
		}

		// Token: 0x06004D1D RID: 19741 RVA: 0x001856AF File Offset: 0x00183CAF
		protected SizeKeyFrame(Size value) : this()
		{
			this.Value = value;
		}

		// Token: 0x06004D1E RID: 19742 RVA: 0x001856BE File Offset: 0x00183CBE
		protected SizeKeyFrame(Size value, KeyTime keyTime) : this()
		{
			this.Value = value;
			this.KeyTime = keyTime;
		}

		// Token: 0x17001065 RID: 4197
		// (get) Token: 0x06004D1F RID: 19743 RVA: 0x001856D4 File Offset: 0x00183CD4
		// (set) Token: 0x06004D20 RID: 19744 RVA: 0x001856E6 File Offset: 0x00183CE6
		public KeyTime KeyTime
		{
			get
			{
				return (KeyTime)base.GetValue(SizeKeyFrame.KeyTimeProperty);
			}
			set
			{
				base.SetValueInternal(SizeKeyFrame.KeyTimeProperty, value);
			}
		}

		// Token: 0x17001066 RID: 4198
		// (get) Token: 0x06004D21 RID: 19745 RVA: 0x001856F9 File Offset: 0x00183CF9
		// (set) Token: 0x06004D22 RID: 19746 RVA: 0x00185706 File Offset: 0x00183D06
		object IKeyFrame.Value
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = (Size)value;
			}
		}

		// Token: 0x17001067 RID: 4199
		// (get) Token: 0x06004D23 RID: 19747 RVA: 0x00185714 File Offset: 0x00183D14
		// (set) Token: 0x06004D24 RID: 19748 RVA: 0x00185726 File Offset: 0x00183D26
		public Size Value
		{
			get
			{
				return (Size)base.GetValue(SizeKeyFrame.ValueProperty);
			}
			set
			{
				base.SetValueInternal(SizeKeyFrame.ValueProperty, value);
			}
		}

		// Token: 0x06004D25 RID: 19749 RVA: 0x00185739 File Offset: 0x00183D39
		public Size InterpolateValue(Size baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 0.0 || keyFrameProgress > 1.0)
			{
				throw new ArgumentOutOfRangeException("keyFrameProgress");
			}
			return this.InterpolateValueCore(baseValue, keyFrameProgress);
		}

		// Token: 0x06004D26 RID: 19750
		protected abstract Size InterpolateValueCore(Size baseValue, double keyFrameProgress);

		// Token: 0x04002E27 RID: 11815
		public static readonly DependencyProperty KeyTimeProperty = DependencyProperty.Register("KeyTime", typeof(KeyTime), typeof(SizeKeyFrame), new PropertyMetadata(KeyTime.Uniform));

		// Token: 0x04002E28 RID: 11816
		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(Size), typeof(SizeKeyFrame), new PropertyMetadata());
	}
}
