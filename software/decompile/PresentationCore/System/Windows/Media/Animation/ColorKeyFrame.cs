using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007AA RID: 1962
	public abstract class ColorKeyFrame : Freezable, IKeyFrame
	{
		// Token: 0x06004BC8 RID: 19400 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		protected ColorKeyFrame()
		{
		}

		// Token: 0x06004BC9 RID: 19401 RVA: 0x00182F5A File Offset: 0x0018155A
		protected ColorKeyFrame(Color value) : this()
		{
			this.Value = value;
		}

		// Token: 0x06004BCA RID: 19402 RVA: 0x00182F69 File Offset: 0x00181569
		protected ColorKeyFrame(Color value, KeyTime keyTime) : this()
		{
			this.Value = value;
			this.KeyTime = keyTime;
		}

		// Token: 0x1700102A RID: 4138
		// (get) Token: 0x06004BCB RID: 19403 RVA: 0x00182F7F File Offset: 0x0018157F
		// (set) Token: 0x06004BCC RID: 19404 RVA: 0x00182F91 File Offset: 0x00181591
		public KeyTime KeyTime
		{
			get
			{
				return (KeyTime)base.GetValue(ColorKeyFrame.KeyTimeProperty);
			}
			set
			{
				base.SetValueInternal(ColorKeyFrame.KeyTimeProperty, value);
			}
		}

		// Token: 0x1700102B RID: 4139
		// (get) Token: 0x06004BCD RID: 19405 RVA: 0x00182FA4 File Offset: 0x001815A4
		// (set) Token: 0x06004BCE RID: 19406 RVA: 0x00182FB1 File Offset: 0x001815B1
		object IKeyFrame.Value
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = (Color)value;
			}
		}

		// Token: 0x1700102C RID: 4140
		// (get) Token: 0x06004BCF RID: 19407 RVA: 0x00182FBF File Offset: 0x001815BF
		// (set) Token: 0x06004BD0 RID: 19408 RVA: 0x00182FD1 File Offset: 0x001815D1
		public Color Value
		{
			get
			{
				return (Color)base.GetValue(ColorKeyFrame.ValueProperty);
			}
			set
			{
				base.SetValueInternal(ColorKeyFrame.ValueProperty, value);
			}
		}

		// Token: 0x06004BD1 RID: 19409 RVA: 0x00182FE4 File Offset: 0x001815E4
		public Color InterpolateValue(Color baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 0.0 || keyFrameProgress > 1.0)
			{
				throw new ArgumentOutOfRangeException("keyFrameProgress");
			}
			return this.InterpolateValueCore(baseValue, keyFrameProgress);
		}

		// Token: 0x06004BD2 RID: 19410
		protected abstract Color InterpolateValueCore(Color baseValue, double keyFrameProgress);

		// Token: 0x04002DFC RID: 11772
		public static readonly DependencyProperty KeyTimeProperty = DependencyProperty.Register("KeyTime", typeof(KeyTime), typeof(ColorKeyFrame), new PropertyMetadata(KeyTime.Uniform));

		// Token: 0x04002DFD RID: 11773
		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(Color), typeof(ColorKeyFrame), new PropertyMetadata());
	}
}
