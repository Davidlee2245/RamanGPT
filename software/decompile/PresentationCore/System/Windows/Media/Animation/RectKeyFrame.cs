using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007CB RID: 1995
	public abstract class RectKeyFrame : Freezable, IKeyFrame
	{
		// Token: 0x06004CFA RID: 19706 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		protected RectKeyFrame()
		{
		}

		// Token: 0x06004CFB RID: 19707 RVA: 0x001853FF File Offset: 0x001839FF
		protected RectKeyFrame(Rect value) : this()
		{
			this.Value = value;
		}

		// Token: 0x06004CFC RID: 19708 RVA: 0x0018540E File Offset: 0x00183A0E
		protected RectKeyFrame(Rect value, KeyTime keyTime) : this()
		{
			this.Value = value;
			this.KeyTime = keyTime;
		}

		// Token: 0x1700105F RID: 4191
		// (get) Token: 0x06004CFD RID: 19709 RVA: 0x00185424 File Offset: 0x00183A24
		// (set) Token: 0x06004CFE RID: 19710 RVA: 0x00185436 File Offset: 0x00183A36
		public KeyTime KeyTime
		{
			get
			{
				return (KeyTime)base.GetValue(RectKeyFrame.KeyTimeProperty);
			}
			set
			{
				base.SetValueInternal(RectKeyFrame.KeyTimeProperty, value);
			}
		}

		// Token: 0x17001060 RID: 4192
		// (get) Token: 0x06004CFF RID: 19711 RVA: 0x00185449 File Offset: 0x00183A49
		// (set) Token: 0x06004D00 RID: 19712 RVA: 0x00185456 File Offset: 0x00183A56
		object IKeyFrame.Value
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = (Rect)value;
			}
		}

		// Token: 0x17001061 RID: 4193
		// (get) Token: 0x06004D01 RID: 19713 RVA: 0x00185464 File Offset: 0x00183A64
		// (set) Token: 0x06004D02 RID: 19714 RVA: 0x00185476 File Offset: 0x00183A76
		public Rect Value
		{
			get
			{
				return (Rect)base.GetValue(RectKeyFrame.ValueProperty);
			}
			set
			{
				base.SetValueInternal(RectKeyFrame.ValueProperty, value);
			}
		}

		// Token: 0x06004D03 RID: 19715 RVA: 0x00185489 File Offset: 0x00183A89
		public Rect InterpolateValue(Rect baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 0.0 || keyFrameProgress > 1.0)
			{
				throw new ArgumentOutOfRangeException("keyFrameProgress");
			}
			return this.InterpolateValueCore(baseValue, keyFrameProgress);
		}

		// Token: 0x06004D04 RID: 19716
		protected abstract Rect InterpolateValueCore(Rect baseValue, double keyFrameProgress);

		// Token: 0x04002E23 RID: 11811
		public static readonly DependencyProperty KeyTimeProperty = DependencyProperty.Register("KeyTime", typeof(KeyTime), typeof(RectKeyFrame), new PropertyMetadata(KeyTime.Uniform));

		// Token: 0x04002E24 RID: 11812
		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(Rect), typeof(RectKeyFrame), new PropertyMetadata());
	}
}
