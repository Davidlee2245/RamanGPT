using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007C0 RID: 1984
	public abstract class MatrixKeyFrame : Freezable, IKeyFrame
	{
		// Token: 0x06004CA0 RID: 19616 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		protected MatrixKeyFrame()
		{
		}

		// Token: 0x06004CA1 RID: 19617 RVA: 0x00184D47 File Offset: 0x00183347
		protected MatrixKeyFrame(Matrix value) : this()
		{
			this.Value = value;
		}

		// Token: 0x06004CA2 RID: 19618 RVA: 0x00184D56 File Offset: 0x00183356
		protected MatrixKeyFrame(Matrix value, KeyTime keyTime) : this()
		{
			this.Value = value;
			this.KeyTime = keyTime;
		}

		// Token: 0x17001050 RID: 4176
		// (get) Token: 0x06004CA3 RID: 19619 RVA: 0x00184D6C File Offset: 0x0018336C
		// (set) Token: 0x06004CA4 RID: 19620 RVA: 0x00184D7E File Offset: 0x0018337E
		public KeyTime KeyTime
		{
			get
			{
				return (KeyTime)base.GetValue(MatrixKeyFrame.KeyTimeProperty);
			}
			set
			{
				base.SetValueInternal(MatrixKeyFrame.KeyTimeProperty, value);
			}
		}

		// Token: 0x17001051 RID: 4177
		// (get) Token: 0x06004CA5 RID: 19621 RVA: 0x00184D91 File Offset: 0x00183391
		// (set) Token: 0x06004CA6 RID: 19622 RVA: 0x00184D9E File Offset: 0x0018339E
		object IKeyFrame.Value
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = (Matrix)value;
			}
		}

		// Token: 0x17001052 RID: 4178
		// (get) Token: 0x06004CA7 RID: 19623 RVA: 0x00184DAC File Offset: 0x001833AC
		// (set) Token: 0x06004CA8 RID: 19624 RVA: 0x00184DBE File Offset: 0x001833BE
		public Matrix Value
		{
			get
			{
				return (Matrix)base.GetValue(MatrixKeyFrame.ValueProperty);
			}
			set
			{
				base.SetValueInternal(MatrixKeyFrame.ValueProperty, value);
			}
		}

		// Token: 0x06004CA9 RID: 19625 RVA: 0x00184DD1 File Offset: 0x001833D1
		public Matrix InterpolateValue(Matrix baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 0.0 || keyFrameProgress > 1.0)
			{
				throw new ArgumentOutOfRangeException("keyFrameProgress");
			}
			return this.InterpolateValueCore(baseValue, keyFrameProgress);
		}

		// Token: 0x06004CAA RID: 19626
		protected abstract Matrix InterpolateValueCore(Matrix baseValue, double keyFrameProgress);

		// Token: 0x04002E19 RID: 11801
		public static readonly DependencyProperty KeyTimeProperty = DependencyProperty.Register("KeyTime", typeof(KeyTime), typeof(MatrixKeyFrame), new PropertyMetadata(KeyTime.Uniform));

		// Token: 0x04002E1A RID: 11802
		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(Matrix), typeof(MatrixKeyFrame), new PropertyMetadata());
	}
}
