using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007D3 RID: 2003
	public abstract class VectorKeyFrame : Freezable, IKeyFrame
	{
		// Token: 0x06004D3E RID: 19774 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		protected VectorKeyFrame()
		{
		}

		// Token: 0x06004D3F RID: 19775 RVA: 0x00185953 File Offset: 0x00183F53
		protected VectorKeyFrame(Vector value) : this()
		{
			this.Value = value;
		}

		// Token: 0x06004D40 RID: 19776 RVA: 0x00185962 File Offset: 0x00183F62
		protected VectorKeyFrame(Vector value, KeyTime keyTime) : this()
		{
			this.Value = value;
			this.KeyTime = keyTime;
		}

		// Token: 0x1700106B RID: 4203
		// (get) Token: 0x06004D41 RID: 19777 RVA: 0x00185978 File Offset: 0x00183F78
		// (set) Token: 0x06004D42 RID: 19778 RVA: 0x0018598A File Offset: 0x00183F8A
		public KeyTime KeyTime
		{
			get
			{
				return (KeyTime)base.GetValue(VectorKeyFrame.KeyTimeProperty);
			}
			set
			{
				base.SetValueInternal(VectorKeyFrame.KeyTimeProperty, value);
			}
		}

		// Token: 0x1700106C RID: 4204
		// (get) Token: 0x06004D43 RID: 19779 RVA: 0x0018599D File Offset: 0x00183F9D
		// (set) Token: 0x06004D44 RID: 19780 RVA: 0x001859AA File Offset: 0x00183FAA
		object IKeyFrame.Value
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = (Vector)value;
			}
		}

		// Token: 0x1700106D RID: 4205
		// (get) Token: 0x06004D45 RID: 19781 RVA: 0x001859B8 File Offset: 0x00183FB8
		// (set) Token: 0x06004D46 RID: 19782 RVA: 0x001859CA File Offset: 0x00183FCA
		public Vector Value
		{
			get
			{
				return (Vector)base.GetValue(VectorKeyFrame.ValueProperty);
			}
			set
			{
				base.SetValueInternal(VectorKeyFrame.ValueProperty, value);
			}
		}

		// Token: 0x06004D47 RID: 19783 RVA: 0x001859DD File Offset: 0x00183FDD
		public Vector InterpolateValue(Vector baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 0.0 || keyFrameProgress > 1.0)
			{
				throw new ArgumentOutOfRangeException("keyFrameProgress");
			}
			return this.InterpolateValueCore(baseValue, keyFrameProgress);
		}

		// Token: 0x06004D48 RID: 19784
		protected abstract Vector InterpolateValueCore(Vector baseValue, double keyFrameProgress);

		// Token: 0x04002E2B RID: 11819
		public static readonly DependencyProperty KeyTimeProperty = DependencyProperty.Register("KeyTime", typeof(KeyTime), typeof(VectorKeyFrame), new PropertyMetadata(KeyTime.Uniform));

		// Token: 0x04002E2C RID: 11820
		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(Vector), typeof(VectorKeyFrame), new PropertyMetadata());
	}
}
