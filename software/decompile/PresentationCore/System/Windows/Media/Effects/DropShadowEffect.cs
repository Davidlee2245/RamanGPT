using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Effects
{
	// Token: 0x020008AC RID: 2220
	public sealed class DropShadowEffect : Effect
	{
		// Token: 0x060057AE RID: 22446 RVA: 0x001A6E40 File Offset: 0x001A5440
		internal override Rect GetRenderBounds(Rect contentBounds)
		{
			Point point = default(Point);
			Point point2 = default(Point);
			double blurRadius = this.BlurRadius;
			point.X = contentBounds.TopLeft.X - blurRadius;
			point.Y = contentBounds.TopLeft.Y - blurRadius;
			point2.X = contentBounds.BottomRight.X + blurRadius;
			point2.Y = contentBounds.BottomRight.Y + blurRadius;
			double shadowDepth = this.ShadowDepth;
			double num = 0.017453292519943295 * this.Direction;
			double num2 = shadowDepth * Math.Cos(num);
			double num3 = shadowDepth * Math.Sin(num);
			if (num2 >= 0.0)
			{
				point2.X += num2;
			}
			else
			{
				point.X += num2;
			}
			if (num3 >= 0.0)
			{
				point.Y -= num3;
			}
			else
			{
				point2.Y -= num3;
			}
			return new Rect(point, point2);
		}

		// Token: 0x060057AF RID: 22447 RVA: 0x001A6F57 File Offset: 0x001A5557
		public new DropShadowEffect Clone()
		{
			return (DropShadowEffect)base.Clone();
		}

		// Token: 0x060057B0 RID: 22448 RVA: 0x001A6F64 File Offset: 0x001A5564
		public new DropShadowEffect CloneCurrentValue()
		{
			return (DropShadowEffect)base.CloneCurrentValue();
		}

		// Token: 0x060057B1 RID: 22449 RVA: 0x001A6F71 File Offset: 0x001A5571
		private static void ShadowDepthPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((DropShadowEffect)d).PropertyChanged(DropShadowEffect.ShadowDepthProperty);
		}

		// Token: 0x060057B2 RID: 22450 RVA: 0x001A6F83 File Offset: 0x001A5583
		private static void ColorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((DropShadowEffect)d).PropertyChanged(DropShadowEffect.ColorProperty);
		}

		// Token: 0x060057B3 RID: 22451 RVA: 0x001A6F95 File Offset: 0x001A5595
		private static void DirectionPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((DropShadowEffect)d).PropertyChanged(DropShadowEffect.DirectionProperty);
		}

		// Token: 0x060057B4 RID: 22452 RVA: 0x001A6FA7 File Offset: 0x001A55A7
		private static void OpacityPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((DropShadowEffect)d).PropertyChanged(DropShadowEffect.OpacityProperty);
		}

		// Token: 0x060057B5 RID: 22453 RVA: 0x001A6FB9 File Offset: 0x001A55B9
		private static void BlurRadiusPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((DropShadowEffect)d).PropertyChanged(DropShadowEffect.BlurRadiusProperty);
		}

		// Token: 0x060057B6 RID: 22454 RVA: 0x001A6FCB File Offset: 0x001A55CB
		private static void RenderingBiasPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((DropShadowEffect)d).PropertyChanged(DropShadowEffect.RenderingBiasProperty);
		}

		// Token: 0x17001270 RID: 4720
		// (get) Token: 0x060057B7 RID: 22455 RVA: 0x001A6FDD File Offset: 0x001A55DD
		// (set) Token: 0x060057B8 RID: 22456 RVA: 0x001A6FEF File Offset: 0x001A55EF
		public double ShadowDepth
		{
			get
			{
				return (double)base.GetValue(DropShadowEffect.ShadowDepthProperty);
			}
			set
			{
				base.SetValueInternal(DropShadowEffect.ShadowDepthProperty, value);
			}
		}

		// Token: 0x17001271 RID: 4721
		// (get) Token: 0x060057B9 RID: 22457 RVA: 0x001A7002 File Offset: 0x001A5602
		// (set) Token: 0x060057BA RID: 22458 RVA: 0x001A7014 File Offset: 0x001A5614
		public Color Color
		{
			get
			{
				return (Color)base.GetValue(DropShadowEffect.ColorProperty);
			}
			set
			{
				base.SetValueInternal(DropShadowEffect.ColorProperty, value);
			}
		}

		// Token: 0x17001272 RID: 4722
		// (get) Token: 0x060057BB RID: 22459 RVA: 0x001A7027 File Offset: 0x001A5627
		// (set) Token: 0x060057BC RID: 22460 RVA: 0x001A7039 File Offset: 0x001A5639
		public double Direction
		{
			get
			{
				return (double)base.GetValue(DropShadowEffect.DirectionProperty);
			}
			set
			{
				base.SetValueInternal(DropShadowEffect.DirectionProperty, value);
			}
		}

		// Token: 0x17001273 RID: 4723
		// (get) Token: 0x060057BD RID: 22461 RVA: 0x001A704C File Offset: 0x001A564C
		// (set) Token: 0x060057BE RID: 22462 RVA: 0x001A705E File Offset: 0x001A565E
		public double Opacity
		{
			get
			{
				return (double)base.GetValue(DropShadowEffect.OpacityProperty);
			}
			set
			{
				base.SetValueInternal(DropShadowEffect.OpacityProperty, value);
			}
		}

		// Token: 0x17001274 RID: 4724
		// (get) Token: 0x060057BF RID: 22463 RVA: 0x001A7071 File Offset: 0x001A5671
		// (set) Token: 0x060057C0 RID: 22464 RVA: 0x001A7083 File Offset: 0x001A5683
		public double BlurRadius
		{
			get
			{
				return (double)base.GetValue(DropShadowEffect.BlurRadiusProperty);
			}
			set
			{
				base.SetValueInternal(DropShadowEffect.BlurRadiusProperty, value);
			}
		}

		// Token: 0x17001275 RID: 4725
		// (get) Token: 0x060057C1 RID: 22465 RVA: 0x001A7096 File Offset: 0x001A5696
		// (set) Token: 0x060057C2 RID: 22466 RVA: 0x001A70A8 File Offset: 0x001A56A8
		public RenderingBias RenderingBias
		{
			get
			{
				return (RenderingBias)base.GetValue(DropShadowEffect.RenderingBiasProperty);
			}
			set
			{
				base.SetValueInternal(DropShadowEffect.RenderingBiasProperty, value);
			}
		}

		// Token: 0x060057C3 RID: 22467 RVA: 0x001A70BB File Offset: 0x001A56BB
		protected override Freezable CreateInstanceCore()
		{
			return new DropShadowEffect();
		}

		// Token: 0x060057C4 RID: 22468 RVA: 0x001A70C4 File Offset: 0x001A56C4
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(DropShadowEffect.ShadowDepthProperty, channel);
				DUCE.ResourceHandle animationResourceHandle2 = base.GetAnimationResourceHandle(DropShadowEffect.ColorProperty, channel);
				DUCE.ResourceHandle animationResourceHandle3 = base.GetAnimationResourceHandle(DropShadowEffect.DirectionProperty, channel);
				DUCE.ResourceHandle animationResourceHandle4 = base.GetAnimationResourceHandle(DropShadowEffect.OpacityProperty, channel);
				DUCE.ResourceHandle animationResourceHandle5 = base.GetAnimationResourceHandle(DropShadowEffect.BlurRadiusProperty, channel);
				DUCE.MILCMD_DROPSHADOWEFFECT milcmd_DROPSHADOWEFFECT;
				milcmd_DROPSHADOWEFFECT.Type = MILCMD.MilCmdDropShadowEffect;
				milcmd_DROPSHADOWEFFECT.Handle = this._duceResource.GetHandle(channel);
				if (animationResourceHandle.IsNull)
				{
					milcmd_DROPSHADOWEFFECT.ShadowDepth = this.ShadowDepth;
				}
				milcmd_DROPSHADOWEFFECT.hShadowDepthAnimations = animationResourceHandle;
				if (animationResourceHandle2.IsNull)
				{
					milcmd_DROPSHADOWEFFECT.Color = CompositionResourceManager.ColorToMilColorF(this.Color);
				}
				milcmd_DROPSHADOWEFFECT.hColorAnimations = animationResourceHandle2;
				if (animationResourceHandle3.IsNull)
				{
					milcmd_DROPSHADOWEFFECT.Direction = this.Direction;
				}
				milcmd_DROPSHADOWEFFECT.hDirectionAnimations = animationResourceHandle3;
				if (animationResourceHandle4.IsNull)
				{
					milcmd_DROPSHADOWEFFECT.Opacity = this.Opacity;
				}
				milcmd_DROPSHADOWEFFECT.hOpacityAnimations = animationResourceHandle4;
				if (animationResourceHandle5.IsNull)
				{
					milcmd_DROPSHADOWEFFECT.BlurRadius = this.BlurRadius;
				}
				milcmd_DROPSHADOWEFFECT.hBlurRadiusAnimations = animationResourceHandle5;
				milcmd_DROPSHADOWEFFECT.RenderingBias = this.RenderingBias;
				channel.SendCommand((byte*)(&milcmd_DROPSHADOWEFFECT), sizeof(DUCE.MILCMD_DROPSHADOWEFFECT));
			}
		}

		// Token: 0x060057C5 RID: 22469 RVA: 0x001A7203 File Offset: 0x001A5803
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_DROPSHADOWEFFECT))
			{
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060057C6 RID: 22470 RVA: 0x001A7231 File Offset: 0x001A5831
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x060057C7 RID: 22471 RVA: 0x001A7248 File Offset: 0x001A5848
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060057C8 RID: 22472 RVA: 0x001A7256 File Offset: 0x001A5856
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x060057C9 RID: 22473 RVA: 0x001A7263 File Offset: 0x001A5863
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x060057CA RID: 22474 RVA: 0x001A7274 File Offset: 0x001A5874
		static DropShadowEffect()
		{
			Type typeFromHandle = typeof(DropShadowEffect);
			DropShadowEffect.ShadowDepthProperty = Animatable.RegisterProperty("ShadowDepth", typeof(double), typeFromHandle, 5.0, new PropertyChangedCallback(DropShadowEffect.ShadowDepthPropertyChanged), null, true, null);
			DropShadowEffect.ColorProperty = Animatable.RegisterProperty("Color", typeof(Color), typeFromHandle, Colors.Black, new PropertyChangedCallback(DropShadowEffect.ColorPropertyChanged), null, true, null);
			DropShadowEffect.DirectionProperty = Animatable.RegisterProperty("Direction", typeof(double), typeFromHandle, 315.0, new PropertyChangedCallback(DropShadowEffect.DirectionPropertyChanged), null, true, null);
			DropShadowEffect.OpacityProperty = Animatable.RegisterProperty("Opacity", typeof(double), typeFromHandle, 1.0, new PropertyChangedCallback(DropShadowEffect.OpacityPropertyChanged), null, true, null);
			DropShadowEffect.BlurRadiusProperty = Animatable.RegisterProperty("BlurRadius", typeof(double), typeFromHandle, 5.0, new PropertyChangedCallback(DropShadowEffect.BlurRadiusPropertyChanged), null, true, null);
			DropShadowEffect.RenderingBiasProperty = Animatable.RegisterProperty("RenderingBias", typeof(RenderingBias), typeFromHandle, RenderingBias.Performance, new PropertyChangedCallback(DropShadowEffect.RenderingBiasPropertyChanged), new ValidateValueCallback(ValidateEnums.IsRenderingBiasValid), false, null);
		}

		// Token: 0x0400308F RID: 12431
		public static readonly DependencyProperty ShadowDepthProperty;

		// Token: 0x04003090 RID: 12432
		public static readonly DependencyProperty ColorProperty;

		// Token: 0x04003091 RID: 12433
		public static readonly DependencyProperty DirectionProperty;

		// Token: 0x04003092 RID: 12434
		public static readonly DependencyProperty OpacityProperty;

		// Token: 0x04003093 RID: 12435
		public static readonly DependencyProperty BlurRadiusProperty;

		// Token: 0x04003094 RID: 12436
		public static readonly DependencyProperty RenderingBiasProperty;

		// Token: 0x04003095 RID: 12437
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04003096 RID: 12438
		internal const double c_ShadowDepth = 5.0;

		// Token: 0x04003097 RID: 12439
		internal static Color s_Color = Colors.Black;

		// Token: 0x04003098 RID: 12440
		internal const double c_Direction = 315.0;

		// Token: 0x04003099 RID: 12441
		internal const double c_Opacity = 1.0;

		// Token: 0x0400309A RID: 12442
		internal const double c_BlurRadius = 5.0;

		// Token: 0x0400309B RID: 12443
		internal const RenderingBias c_RenderingBias = RenderingBias.Performance;
	}
}
