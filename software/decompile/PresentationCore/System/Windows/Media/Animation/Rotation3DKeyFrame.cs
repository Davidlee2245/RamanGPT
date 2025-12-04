using System;
using System.Windows.Media.Media3D;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007C9 RID: 1993
	public abstract class Rotation3DKeyFrame : Freezable, IKeyFrame
	{
		// Token: 0x06004CE9 RID: 19689 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		protected Rotation3DKeyFrame()
		{
		}

		// Token: 0x06004CEA RID: 19690 RVA: 0x001852B0 File Offset: 0x001838B0
		protected Rotation3DKeyFrame(Rotation3D value) : this()
		{
			this.Value = value;
		}

		// Token: 0x06004CEB RID: 19691 RVA: 0x001852BF File Offset: 0x001838BF
		protected Rotation3DKeyFrame(Rotation3D value, KeyTime keyTime) : this()
		{
			this.Value = value;
			this.KeyTime = keyTime;
		}

		// Token: 0x1700105C RID: 4188
		// (get) Token: 0x06004CEC RID: 19692 RVA: 0x001852D5 File Offset: 0x001838D5
		// (set) Token: 0x06004CED RID: 19693 RVA: 0x001852E7 File Offset: 0x001838E7
		public KeyTime KeyTime
		{
			get
			{
				return (KeyTime)base.GetValue(Rotation3DKeyFrame.KeyTimeProperty);
			}
			set
			{
				base.SetValueInternal(Rotation3DKeyFrame.KeyTimeProperty, value);
			}
		}

		// Token: 0x1700105D RID: 4189
		// (get) Token: 0x06004CEE RID: 19694 RVA: 0x001852FA File Offset: 0x001838FA
		// (set) Token: 0x06004CEF RID: 19695 RVA: 0x00185302 File Offset: 0x00183902
		object IKeyFrame.Value
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = (Rotation3D)value;
			}
		}

		// Token: 0x1700105E RID: 4190
		// (get) Token: 0x06004CF0 RID: 19696 RVA: 0x00185310 File Offset: 0x00183910
		// (set) Token: 0x06004CF1 RID: 19697 RVA: 0x00185322 File Offset: 0x00183922
		public Rotation3D Value
		{
			get
			{
				return (Rotation3D)base.GetValue(Rotation3DKeyFrame.ValueProperty);
			}
			set
			{
				base.SetValueInternal(Rotation3DKeyFrame.ValueProperty, value);
			}
		}

		// Token: 0x06004CF2 RID: 19698 RVA: 0x00185330 File Offset: 0x00183930
		public Rotation3D InterpolateValue(Rotation3D baseValue, double keyFrameProgress)
		{
			if (keyFrameProgress < 0.0 || keyFrameProgress > 1.0)
			{
				throw new ArgumentOutOfRangeException("keyFrameProgress");
			}
			return this.InterpolateValueCore(baseValue, keyFrameProgress);
		}

		// Token: 0x06004CF3 RID: 19699
		protected abstract Rotation3D InterpolateValueCore(Rotation3D baseValue, double keyFrameProgress);

		// Token: 0x04002E21 RID: 11809
		public static readonly DependencyProperty KeyTimeProperty = DependencyProperty.Register("KeyTime", typeof(KeyTime), typeof(Rotation3DKeyFrame), new PropertyMetadata(KeyTime.Uniform));

		// Token: 0x04002E22 RID: 11810
		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(Rotation3D), typeof(Rotation3DKeyFrame), new PropertyMetadata());
	}
}
