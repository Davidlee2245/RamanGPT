using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Effects
{
	// Token: 0x020008A9 RID: 2217
	public sealed class BlurEffect : Effect
	{
		// Token: 0x0600577E RID: 22398 RVA: 0x001A664C File Offset: 0x001A4C4C
		internal override Rect GetRenderBounds(Rect contentBounds)
		{
			Point point = default(Point);
			Point point2 = default(Point);
			double radius = this.Radius;
			point.X = contentBounds.TopLeft.X - radius;
			point.Y = contentBounds.TopLeft.Y - radius;
			point2.X = contentBounds.BottomRight.X + radius;
			point2.Y = contentBounds.BottomRight.Y + radius;
			return new Rect(point, point2);
		}

		// Token: 0x0600577F RID: 22399 RVA: 0x001A66D7 File Offset: 0x001A4CD7
		public new BlurEffect Clone()
		{
			return (BlurEffect)base.Clone();
		}

		// Token: 0x06005780 RID: 22400 RVA: 0x001A66E4 File Offset: 0x001A4CE4
		public new BlurEffect CloneCurrentValue()
		{
			return (BlurEffect)base.CloneCurrentValue();
		}

		// Token: 0x06005781 RID: 22401 RVA: 0x001A66F1 File Offset: 0x001A4CF1
		private static void RadiusPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((BlurEffect)d).PropertyChanged(BlurEffect.RadiusProperty);
		}

		// Token: 0x06005782 RID: 22402 RVA: 0x001A6703 File Offset: 0x001A4D03
		private static void KernelTypePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((BlurEffect)d).PropertyChanged(BlurEffect.KernelTypeProperty);
		}

		// Token: 0x06005783 RID: 22403 RVA: 0x001A6715 File Offset: 0x001A4D15
		private static void RenderingBiasPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((BlurEffect)d).PropertyChanged(BlurEffect.RenderingBiasProperty);
		}

		// Token: 0x17001267 RID: 4711
		// (get) Token: 0x06005784 RID: 22404 RVA: 0x001A6727 File Offset: 0x001A4D27
		// (set) Token: 0x06005785 RID: 22405 RVA: 0x001A6739 File Offset: 0x001A4D39
		public double Radius
		{
			get
			{
				return (double)base.GetValue(BlurEffect.RadiusProperty);
			}
			set
			{
				base.SetValueInternal(BlurEffect.RadiusProperty, value);
			}
		}

		// Token: 0x17001268 RID: 4712
		// (get) Token: 0x06005786 RID: 22406 RVA: 0x001A674C File Offset: 0x001A4D4C
		// (set) Token: 0x06005787 RID: 22407 RVA: 0x001A675E File Offset: 0x001A4D5E
		public KernelType KernelType
		{
			get
			{
				return (KernelType)base.GetValue(BlurEffect.KernelTypeProperty);
			}
			set
			{
				base.SetValueInternal(BlurEffect.KernelTypeProperty, value);
			}
		}

		// Token: 0x17001269 RID: 4713
		// (get) Token: 0x06005788 RID: 22408 RVA: 0x001A6771 File Offset: 0x001A4D71
		// (set) Token: 0x06005789 RID: 22409 RVA: 0x001A6783 File Offset: 0x001A4D83
		public RenderingBias RenderingBias
		{
			get
			{
				return (RenderingBias)base.GetValue(BlurEffect.RenderingBiasProperty);
			}
			set
			{
				base.SetValueInternal(BlurEffect.RenderingBiasProperty, value);
			}
		}

		// Token: 0x0600578A RID: 22410 RVA: 0x001A6796 File Offset: 0x001A4D96
		protected override Freezable CreateInstanceCore()
		{
			return new BlurEffect();
		}

		// Token: 0x0600578B RID: 22411 RVA: 0x001A67A0 File Offset: 0x001A4DA0
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(BlurEffect.RadiusProperty, channel);
				DUCE.MILCMD_BLUREFFECT milcmd_BLUREFFECT;
				milcmd_BLUREFFECT.Type = MILCMD.MilCmdBlurEffect;
				milcmd_BLUREFFECT.Handle = this._duceResource.GetHandle(channel);
				if (animationResourceHandle.IsNull)
				{
					milcmd_BLUREFFECT.Radius = this.Radius;
				}
				milcmd_BLUREFFECT.hRadiusAnimations = animationResourceHandle;
				milcmd_BLUREFFECT.KernelType = this.KernelType;
				milcmd_BLUREFFECT.RenderingBias = this.RenderingBias;
				channel.SendCommand((byte*)(&milcmd_BLUREFFECT), sizeof(DUCE.MILCMD_BLUREFFECT));
			}
		}

		// Token: 0x0600578C RID: 22412 RVA: 0x001A6836 File Offset: 0x001A4E36
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_BLUREFFECT))
			{
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x0600578D RID: 22413 RVA: 0x001A6864 File Offset: 0x001A4E64
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x0600578E RID: 22414 RVA: 0x001A687B File Offset: 0x001A4E7B
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x0600578F RID: 22415 RVA: 0x001A6889 File Offset: 0x001A4E89
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06005790 RID: 22416 RVA: 0x001A6896 File Offset: 0x001A4E96
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x06005791 RID: 22417 RVA: 0x001A68A4 File Offset: 0x001A4EA4
		static BlurEffect()
		{
			Type typeFromHandle = typeof(BlurEffect);
			BlurEffect.RadiusProperty = Animatable.RegisterProperty("Radius", typeof(double), typeFromHandle, 5.0, new PropertyChangedCallback(BlurEffect.RadiusPropertyChanged), null, true, null);
			BlurEffect.KernelTypeProperty = Animatable.RegisterProperty("KernelType", typeof(KernelType), typeFromHandle, KernelType.Gaussian, new PropertyChangedCallback(BlurEffect.KernelTypePropertyChanged), new ValidateValueCallback(ValidateEnums.IsKernelTypeValid), false, null);
			BlurEffect.RenderingBiasProperty = Animatable.RegisterProperty("RenderingBias", typeof(RenderingBias), typeFromHandle, RenderingBias.Performance, new PropertyChangedCallback(BlurEffect.RenderingBiasPropertyChanged), new ValidateValueCallback(ValidateEnums.IsRenderingBiasValid), false, null);
		}

		// Token: 0x04003074 RID: 12404
		public static readonly DependencyProperty RadiusProperty;

		// Token: 0x04003075 RID: 12405
		public static readonly DependencyProperty KernelTypeProperty;

		// Token: 0x04003076 RID: 12406
		public static readonly DependencyProperty RenderingBiasProperty;

		// Token: 0x04003077 RID: 12407
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04003078 RID: 12408
		internal const double c_Radius = 5.0;

		// Token: 0x04003079 RID: 12409
		internal const KernelType c_KernelType = KernelType.Gaussian;

		// Token: 0x0400307A RID: 12410
		internal const RenderingBias c_RenderingBias = RenderingBias.Performance;
	}
}
