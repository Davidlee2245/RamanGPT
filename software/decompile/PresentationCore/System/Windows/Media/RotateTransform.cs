using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media
{
	// Token: 0x020006C1 RID: 1729
	public sealed class RotateTransform : Transform
	{
		// Token: 0x06004397 RID: 17303 RVA: 0x000A9F88 File Offset: 0x000A8588
		public RotateTransform()
		{
		}

		// Token: 0x06004398 RID: 17304 RVA: 0x0016BA11 File Offset: 0x0016A011
		public RotateTransform(double angle)
		{
			this.Angle = angle;
		}

		// Token: 0x06004399 RID: 17305 RVA: 0x0016BA20 File Offset: 0x0016A020
		public RotateTransform(double angle, double centerX, double centerY) : this(angle)
		{
			this.CenterX = centerX;
			this.CenterY = centerY;
		}

		// Token: 0x17000EB4 RID: 3764
		// (get) Token: 0x0600439A RID: 17306 RVA: 0x0016BA38 File Offset: 0x0016A038
		public override Matrix Value
		{
			get
			{
				base.ReadPreamble();
				Matrix result = default(Matrix);
				result.RotateAt(this.Angle, this.CenterX, this.CenterY);
				return result;
			}
		}

		// Token: 0x17000EB5 RID: 3765
		// (get) Token: 0x0600439B RID: 17307 RVA: 0x0016BA6D File Offset: 0x0016A06D
		internal override bool IsIdentity
		{
			get
			{
				return this.Angle == 0.0 && base.CanFreeze;
			}
		}

		// Token: 0x0600439C RID: 17308 RVA: 0x0016BA88 File Offset: 0x0016A088
		public new RotateTransform Clone()
		{
			return (RotateTransform)base.Clone();
		}

		// Token: 0x0600439D RID: 17309 RVA: 0x0016BA95 File Offset: 0x0016A095
		public new RotateTransform CloneCurrentValue()
		{
			return (RotateTransform)base.CloneCurrentValue();
		}

		// Token: 0x0600439E RID: 17310 RVA: 0x0016BAA2 File Offset: 0x0016A0A2
		private static void AnglePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((RotateTransform)d).PropertyChanged(RotateTransform.AngleProperty);
		}

		// Token: 0x0600439F RID: 17311 RVA: 0x0016BAB4 File Offset: 0x0016A0B4
		private static void CenterXPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((RotateTransform)d).PropertyChanged(RotateTransform.CenterXProperty);
		}

		// Token: 0x060043A0 RID: 17312 RVA: 0x0016BAC6 File Offset: 0x0016A0C6
		private static void CenterYPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((RotateTransform)d).PropertyChanged(RotateTransform.CenterYProperty);
		}

		// Token: 0x17000EB6 RID: 3766
		// (get) Token: 0x060043A1 RID: 17313 RVA: 0x0016BAD8 File Offset: 0x0016A0D8
		// (set) Token: 0x060043A2 RID: 17314 RVA: 0x0016BAEA File Offset: 0x0016A0EA
		public double Angle
		{
			get
			{
				return (double)base.GetValue(RotateTransform.AngleProperty);
			}
			set
			{
				base.SetValueInternal(RotateTransform.AngleProperty, value);
			}
		}

		// Token: 0x17000EB7 RID: 3767
		// (get) Token: 0x060043A3 RID: 17315 RVA: 0x0016BAFD File Offset: 0x0016A0FD
		// (set) Token: 0x060043A4 RID: 17316 RVA: 0x0016BB0F File Offset: 0x0016A10F
		public double CenterX
		{
			get
			{
				return (double)base.GetValue(RotateTransform.CenterXProperty);
			}
			set
			{
				base.SetValueInternal(RotateTransform.CenterXProperty, value);
			}
		}

		// Token: 0x17000EB8 RID: 3768
		// (get) Token: 0x060043A5 RID: 17317 RVA: 0x0016BB22 File Offset: 0x0016A122
		// (set) Token: 0x060043A6 RID: 17318 RVA: 0x0016BB34 File Offset: 0x0016A134
		public double CenterY
		{
			get
			{
				return (double)base.GetValue(RotateTransform.CenterYProperty);
			}
			set
			{
				base.SetValueInternal(RotateTransform.CenterYProperty, value);
			}
		}

		// Token: 0x060043A7 RID: 17319 RVA: 0x0016BB47 File Offset: 0x0016A147
		protected override Freezable CreateInstanceCore()
		{
			return new RotateTransform();
		}

		// Token: 0x060043A8 RID: 17320 RVA: 0x0016BB50 File Offset: 0x0016A150
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(RotateTransform.AngleProperty, channel);
				DUCE.ResourceHandle animationResourceHandle2 = base.GetAnimationResourceHandle(RotateTransform.CenterXProperty, channel);
				DUCE.ResourceHandle animationResourceHandle3 = base.GetAnimationResourceHandle(RotateTransform.CenterYProperty, channel);
				DUCE.MILCMD_ROTATETRANSFORM milcmd_ROTATETRANSFORM;
				milcmd_ROTATETRANSFORM.Type = MILCMD.MilCmdRotateTransform;
				milcmd_ROTATETRANSFORM.Handle = this._duceResource.GetHandle(channel);
				if (animationResourceHandle.IsNull)
				{
					milcmd_ROTATETRANSFORM.Angle = this.Angle;
				}
				milcmd_ROTATETRANSFORM.hAngleAnimations = animationResourceHandle;
				if (animationResourceHandle2.IsNull)
				{
					milcmd_ROTATETRANSFORM.CenterX = this.CenterX;
				}
				milcmd_ROTATETRANSFORM.hCenterXAnimations = animationResourceHandle2;
				if (animationResourceHandle3.IsNull)
				{
					milcmd_ROTATETRANSFORM.CenterY = this.CenterY;
				}
				milcmd_ROTATETRANSFORM.hCenterYAnimations = animationResourceHandle3;
				channel.SendCommand((byte*)(&milcmd_ROTATETRANSFORM), sizeof(DUCE.MILCMD_ROTATETRANSFORM));
			}
		}

		// Token: 0x060043A9 RID: 17321 RVA: 0x0016BC25 File Offset: 0x0016A225
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_ROTATETRANSFORM))
			{
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060043AA RID: 17322 RVA: 0x0016BC53 File Offset: 0x0016A253
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x060043AB RID: 17323 RVA: 0x0016BC6A File Offset: 0x0016A26A
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060043AC RID: 17324 RVA: 0x0016BC78 File Offset: 0x0016A278
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x060043AD RID: 17325 RVA: 0x0016BC85 File Offset: 0x0016A285
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x060043AE RID: 17326 RVA: 0x0016BC94 File Offset: 0x0016A294
		static RotateTransform()
		{
			Type typeFromHandle = typeof(RotateTransform);
			RotateTransform.AngleProperty = Animatable.RegisterProperty("Angle", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(RotateTransform.AnglePropertyChanged), null, true, null);
			RotateTransform.CenterXProperty = Animatable.RegisterProperty("CenterX", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(RotateTransform.CenterXPropertyChanged), null, true, null);
			RotateTransform.CenterYProperty = Animatable.RegisterProperty("CenterY", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(RotateTransform.CenterYPropertyChanged), null, true, null);
		}

		// Token: 0x04002B00 RID: 11008
		public static readonly DependencyProperty AngleProperty;

		// Token: 0x04002B01 RID: 11009
		public static readonly DependencyProperty CenterXProperty;

		// Token: 0x04002B02 RID: 11010
		public static readonly DependencyProperty CenterYProperty;

		// Token: 0x04002B03 RID: 11011
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002B04 RID: 11012
		internal const double c_Angle = 0.0;

		// Token: 0x04002B05 RID: 11013
		internal const double c_CenterX = 0.0;

		// Token: 0x04002B06 RID: 11014
		internal const double c_CenterY = 0.0;
	}
}
