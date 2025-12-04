using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media
{
	// Token: 0x020006C5 RID: 1733
	public sealed class SkewTransform : Transform
	{
		// Token: 0x060043B2 RID: 17330 RVA: 0x000A9F88 File Offset: 0x000A8588
		public SkewTransform()
		{
		}

		// Token: 0x060043B3 RID: 17331 RVA: 0x0016BDA2 File Offset: 0x0016A3A2
		public SkewTransform(double angleX, double angleY)
		{
			this.AngleX = angleX;
			this.AngleY = angleY;
		}

		// Token: 0x060043B4 RID: 17332 RVA: 0x0016BDB8 File Offset: 0x0016A3B8
		public SkewTransform(double angleX, double angleY, double centerX, double centerY) : this(angleX, angleY)
		{
			this.CenterX = centerX;
			this.CenterY = centerY;
		}

		// Token: 0x17000EB9 RID: 3769
		// (get) Token: 0x060043B5 RID: 17333 RVA: 0x0016BDD4 File Offset: 0x0016A3D4
		public override Matrix Value
		{
			get
			{
				base.ReadPreamble();
				Matrix result = default(Matrix);
				double angleX = this.AngleX;
				double angleY = this.AngleY;
				double centerX = this.CenterX;
				double centerY = this.CenterY;
				bool flag = centerX != 0.0 || centerY != 0.0;
				if (flag)
				{
					result.Translate(-centerX, -centerY);
				}
				result.Skew(angleX, angleY);
				if (flag)
				{
					result.Translate(centerX, centerY);
				}
				return result;
			}
		}

		// Token: 0x17000EBA RID: 3770
		// (get) Token: 0x060043B6 RID: 17334 RVA: 0x0016BE50 File Offset: 0x0016A450
		internal override bool IsIdentity
		{
			get
			{
				return this.AngleX == 0.0 && this.AngleY == 0.0 && base.CanFreeze;
			}
		}

		// Token: 0x060043B7 RID: 17335 RVA: 0x0016BE7C File Offset: 0x0016A47C
		public new SkewTransform Clone()
		{
			return (SkewTransform)base.Clone();
		}

		// Token: 0x060043B8 RID: 17336 RVA: 0x0016BE89 File Offset: 0x0016A489
		public new SkewTransform CloneCurrentValue()
		{
			return (SkewTransform)base.CloneCurrentValue();
		}

		// Token: 0x060043B9 RID: 17337 RVA: 0x0016BE96 File Offset: 0x0016A496
		private static void AngleXPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((SkewTransform)d).PropertyChanged(SkewTransform.AngleXProperty);
		}

		// Token: 0x060043BA RID: 17338 RVA: 0x0016BEA8 File Offset: 0x0016A4A8
		private static void AngleYPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((SkewTransform)d).PropertyChanged(SkewTransform.AngleYProperty);
		}

		// Token: 0x060043BB RID: 17339 RVA: 0x0016BEBA File Offset: 0x0016A4BA
		private static void CenterXPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((SkewTransform)d).PropertyChanged(SkewTransform.CenterXProperty);
		}

		// Token: 0x060043BC RID: 17340 RVA: 0x0016BECC File Offset: 0x0016A4CC
		private static void CenterYPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((SkewTransform)d).PropertyChanged(SkewTransform.CenterYProperty);
		}

		// Token: 0x17000EBB RID: 3771
		// (get) Token: 0x060043BD RID: 17341 RVA: 0x0016BEDE File Offset: 0x0016A4DE
		// (set) Token: 0x060043BE RID: 17342 RVA: 0x0016BEF0 File Offset: 0x0016A4F0
		public double AngleX
		{
			get
			{
				return (double)base.GetValue(SkewTransform.AngleXProperty);
			}
			set
			{
				base.SetValueInternal(SkewTransform.AngleXProperty, value);
			}
		}

		// Token: 0x17000EBC RID: 3772
		// (get) Token: 0x060043BF RID: 17343 RVA: 0x0016BF03 File Offset: 0x0016A503
		// (set) Token: 0x060043C0 RID: 17344 RVA: 0x0016BF15 File Offset: 0x0016A515
		public double AngleY
		{
			get
			{
				return (double)base.GetValue(SkewTransform.AngleYProperty);
			}
			set
			{
				base.SetValueInternal(SkewTransform.AngleYProperty, value);
			}
		}

		// Token: 0x17000EBD RID: 3773
		// (get) Token: 0x060043C1 RID: 17345 RVA: 0x0016BF28 File Offset: 0x0016A528
		// (set) Token: 0x060043C2 RID: 17346 RVA: 0x0016BF3A File Offset: 0x0016A53A
		public double CenterX
		{
			get
			{
				return (double)base.GetValue(SkewTransform.CenterXProperty);
			}
			set
			{
				base.SetValueInternal(SkewTransform.CenterXProperty, value);
			}
		}

		// Token: 0x17000EBE RID: 3774
		// (get) Token: 0x060043C3 RID: 17347 RVA: 0x0016BF4D File Offset: 0x0016A54D
		// (set) Token: 0x060043C4 RID: 17348 RVA: 0x0016BF5F File Offset: 0x0016A55F
		public double CenterY
		{
			get
			{
				return (double)base.GetValue(SkewTransform.CenterYProperty);
			}
			set
			{
				base.SetValueInternal(SkewTransform.CenterYProperty, value);
			}
		}

		// Token: 0x060043C5 RID: 17349 RVA: 0x0016BF72 File Offset: 0x0016A572
		protected override Freezable CreateInstanceCore()
		{
			return new SkewTransform();
		}

		// Token: 0x060043C6 RID: 17350 RVA: 0x0016BF7C File Offset: 0x0016A57C
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(SkewTransform.AngleXProperty, channel);
				DUCE.ResourceHandle animationResourceHandle2 = base.GetAnimationResourceHandle(SkewTransform.AngleYProperty, channel);
				DUCE.ResourceHandle animationResourceHandle3 = base.GetAnimationResourceHandle(SkewTransform.CenterXProperty, channel);
				DUCE.ResourceHandle animationResourceHandle4 = base.GetAnimationResourceHandle(SkewTransform.CenterYProperty, channel);
				DUCE.MILCMD_SKEWTRANSFORM milcmd_SKEWTRANSFORM;
				milcmd_SKEWTRANSFORM.Type = MILCMD.MilCmdSkewTransform;
				milcmd_SKEWTRANSFORM.Handle = this._duceResource.GetHandle(channel);
				if (animationResourceHandle.IsNull)
				{
					milcmd_SKEWTRANSFORM.AngleX = this.AngleX;
				}
				milcmd_SKEWTRANSFORM.hAngleXAnimations = animationResourceHandle;
				if (animationResourceHandle2.IsNull)
				{
					milcmd_SKEWTRANSFORM.AngleY = this.AngleY;
				}
				milcmd_SKEWTRANSFORM.hAngleYAnimations = animationResourceHandle2;
				if (animationResourceHandle3.IsNull)
				{
					milcmd_SKEWTRANSFORM.CenterX = this.CenterX;
				}
				milcmd_SKEWTRANSFORM.hCenterXAnimations = animationResourceHandle3;
				if (animationResourceHandle4.IsNull)
				{
					milcmd_SKEWTRANSFORM.CenterY = this.CenterY;
				}
				milcmd_SKEWTRANSFORM.hCenterYAnimations = animationResourceHandle4;
				channel.SendCommand((byte*)(&milcmd_SKEWTRANSFORM), sizeof(DUCE.MILCMD_SKEWTRANSFORM));
			}
		}

		// Token: 0x060043C7 RID: 17351 RVA: 0x0016C07C File Offset: 0x0016A67C
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_SKEWTRANSFORM))
			{
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060043C8 RID: 17352 RVA: 0x0016C0AA File Offset: 0x0016A6AA
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x060043C9 RID: 17353 RVA: 0x0016C0C1 File Offset: 0x0016A6C1
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060043CA RID: 17354 RVA: 0x0016C0CF File Offset: 0x0016A6CF
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x060043CB RID: 17355 RVA: 0x0016C0DC File Offset: 0x0016A6DC
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x060043CC RID: 17356 RVA: 0x0016C0EC File Offset: 0x0016A6EC
		static SkewTransform()
		{
			Type typeFromHandle = typeof(SkewTransform);
			SkewTransform.AngleXProperty = Animatable.RegisterProperty("AngleX", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(SkewTransform.AngleXPropertyChanged), null, true, null);
			SkewTransform.AngleYProperty = Animatable.RegisterProperty("AngleY", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(SkewTransform.AngleYPropertyChanged), null, true, null);
			SkewTransform.CenterXProperty = Animatable.RegisterProperty("CenterX", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(SkewTransform.CenterXPropertyChanged), null, true, null);
			SkewTransform.CenterYProperty = Animatable.RegisterProperty("CenterY", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(SkewTransform.CenterYPropertyChanged), null, true, null);
		}

		// Token: 0x04002B1B RID: 11035
		public static readonly DependencyProperty AngleXProperty;

		// Token: 0x04002B1C RID: 11036
		public static readonly DependencyProperty AngleYProperty;

		// Token: 0x04002B1D RID: 11037
		public static readonly DependencyProperty CenterXProperty;

		// Token: 0x04002B1E RID: 11038
		public static readonly DependencyProperty CenterYProperty;

		// Token: 0x04002B1F RID: 11039
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002B20 RID: 11040
		internal const double c_AngleX = 0.0;

		// Token: 0x04002B21 RID: 11041
		internal const double c_AngleY = 0.0;

		// Token: 0x04002B22 RID: 11042
		internal const double c_CenterX = 0.0;

		// Token: 0x04002B23 RID: 11043
		internal const double c_CenterY = 0.0;
	}
}
