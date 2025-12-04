using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007C4 RID: 1988
	public abstract class PointKeyFrame : Freezable, IKeyFrame
	{
		// Token: 0x06004CC2 RID: 19650 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		protected PointKeyFrame()
		{
		}

		// Token: 0x06004CC3 RID: 19651 RVA: 0x00184FE3 File Offset: 0x001835E3
		protected PointKeyFrame(Point value) : this()
		{
			this.Value = value;
		}

		// Token: 0x06004CC4 RID: 19652 RVA: 0x00184FF2 File Offset: 0x001835F2
		protected PointKeyFrame(Point value, KeyTime keyTime) : this()
		{
			this.Value = value;
			this.KeyTime = keyTime;
		}

		// Token: 0x17001056 RID: 4182
		// (get) Token: 0x06004CC5 RID: 19653 RVA: 0x00185008 File Offset: 0x00183608
		// (set) Token: 0x06004CC6 RID: 19654 RVA: 0x0018501A File Offset: 0x0018361A
		public KeyTime KeyTime
		{
			get
			{
				return (KeyTime)base.GetValue(PointKeyFrame.KeyTimeProperty);
			}
			set
			{
				base.SetValueInternal(PointKeyFrame.KeyTimeProperty, value);
			}
		}

		// Token: 0x17001057 RID: 4183
		// (get) Token: 0x06004CC7 RID: 19655 RVA: 0x0018502D File Offset: 0x0018362D
		// (set) Token: 0x06004CC8 RID: 19656 RVA: 0x0018503A File Offset: 0x0018363A
		object IKeyFrame.Value
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = (Point)value;
			}
		}

		// Token: 0x17001058 RID: 4184
		// (get) Token: 0x06004CC9 RID: 19657 RVA: 0x00185048 File Offset: 0x00183648
		// (set) Token: 0x06004CCA RID: 19658 RVA: 0x0018505A File Offset: 0x0018365A
		public Point Value
		{
			get
			{
				return (Point)base.GetValue(PointKeyFrame.ValueProperty);
			}
			set
			{
				base.SetValueInternal(PointKeyFrame.ValueProperty, value);
			}
		}

		// Token: 0x06004CCB RID: 19659 RVA: 0x0018506D File Offset: 0x0018366D
		public Point InterpolateValue(Point baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 0.0 || keyFrameProgress > 1.0)
			{
				throw new ArgumentOutOfRangeException("keyFrameProgress");
			}
			return this.InterpolateValueCore(baseValue, keyFrameProgress);
		}

		// Token: 0x06004CCC RID: 19660
		protected abstract Point InterpolateValueCore(Point baseValue, double keyFrameProgress);

		// Token: 0x04002E1D RID: 11805
		public static readonly DependencyProperty KeyTimeProperty = DependencyProperty.Register("KeyTime", typeof(KeyTime), typeof(PointKeyFrame), new PropertyMetadata(KeyTime.Uniform));

		// Token: 0x04002E1E RID: 11806
		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(Point), typeof(PointKeyFrame), new PropertyMetadata());
	}
}
