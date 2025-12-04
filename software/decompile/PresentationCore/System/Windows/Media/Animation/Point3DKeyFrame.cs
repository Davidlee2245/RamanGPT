using System;
using System.Windows.Media.Media3D;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007C6 RID: 1990
	public abstract class Point3DKeyFrame : Freezable, IKeyFrame
	{
		// Token: 0x06004CD3 RID: 19667 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		protected Point3DKeyFrame()
		{
		}

		// Token: 0x06004CD4 RID: 19668 RVA: 0x0018513B File Offset: 0x0018373B
		protected Point3DKeyFrame(Point3D value) : this()
		{
			this.Value = value;
		}

		// Token: 0x06004CD5 RID: 19669 RVA: 0x0018514A File Offset: 0x0018374A
		protected Point3DKeyFrame(Point3D value, KeyTime keyTime) : this()
		{
			this.Value = value;
			this.KeyTime = keyTime;
		}

		// Token: 0x17001059 RID: 4185
		// (get) Token: 0x06004CD6 RID: 19670 RVA: 0x00185160 File Offset: 0x00183760
		// (set) Token: 0x06004CD7 RID: 19671 RVA: 0x00185172 File Offset: 0x00183772
		public KeyTime KeyTime
		{
			get
			{
				return (KeyTime)base.GetValue(Point3DKeyFrame.KeyTimeProperty);
			}
			set
			{
				base.SetValueInternal(Point3DKeyFrame.KeyTimeProperty, value);
			}
		}

		// Token: 0x1700105A RID: 4186
		// (get) Token: 0x06004CD8 RID: 19672 RVA: 0x00185185 File Offset: 0x00183785
		// (set) Token: 0x06004CD9 RID: 19673 RVA: 0x00185192 File Offset: 0x00183792
		object IKeyFrame.Value
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = (Point3D)value;
			}
		}

		// Token: 0x1700105B RID: 4187
		// (get) Token: 0x06004CDA RID: 19674 RVA: 0x001851A0 File Offset: 0x001837A0
		// (set) Token: 0x06004CDB RID: 19675 RVA: 0x001851B2 File Offset: 0x001837B2
		public Point3D Value
		{
			get
			{
				return (Point3D)base.GetValue(Point3DKeyFrame.ValueProperty);
			}
			set
			{
				base.SetValueInternal(Point3DKeyFrame.ValueProperty, value);
			}
		}

		// Token: 0x06004CDC RID: 19676 RVA: 0x001851C5 File Offset: 0x001837C5
		public Point3D InterpolateValue(Point3D baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 0.0 || keyFrameProgress > 1.0)
			{
				throw new ArgumentOutOfRangeException("keyFrameProgress");
			}
			return this.InterpolateValueCore(baseValue, keyFrameProgress);
		}

		// Token: 0x06004CDD RID: 19677
		protected abstract Point3D InterpolateValueCore(Point3D baseValue, double keyFrameProgress);

		// Token: 0x04002E1F RID: 11807
		public static readonly DependencyProperty KeyTimeProperty = DependencyProperty.Register("KeyTime", typeof(KeyTime), typeof(Point3DKeyFrame), new PropertyMetadata(KeyTime.Uniform));

		// Token: 0x04002E20 RID: 11808
		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(Point3D), typeof(Point3DKeyFrame), new PropertyMetadata());
	}
}
