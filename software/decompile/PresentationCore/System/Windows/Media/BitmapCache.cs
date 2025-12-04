using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal.KnownBoxes;

namespace System.Windows.Media
{
	// Token: 0x020005D5 RID: 1493
	public sealed class BitmapCache : CacheMode
	{
		// Token: 0x06003BEE RID: 15342 RVA: 0x00154844 File Offset: 0x00152E44
		public BitmapCache()
		{
		}

		// Token: 0x06003BEF RID: 15343 RVA: 0x0015484C File Offset: 0x00152E4C
		public BitmapCache(double renderAtScale)
		{
			this.RenderAtScale = renderAtScale;
		}

		// Token: 0x06003BF0 RID: 15344 RVA: 0x0015485B File Offset: 0x00152E5B
		public new BitmapCache Clone()
		{
			return (BitmapCache)base.Clone();
		}

		// Token: 0x06003BF1 RID: 15345 RVA: 0x00154868 File Offset: 0x00152E68
		public new BitmapCache CloneCurrentValue()
		{
			return (BitmapCache)base.CloneCurrentValue();
		}

		// Token: 0x06003BF2 RID: 15346 RVA: 0x00154875 File Offset: 0x00152E75
		private static void RenderAtScalePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((BitmapCache)d).PropertyChanged(BitmapCache.RenderAtScaleProperty);
		}

		// Token: 0x06003BF3 RID: 15347 RVA: 0x00154887 File Offset: 0x00152E87
		private static void SnapsToDevicePixelsPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((BitmapCache)d).PropertyChanged(BitmapCache.SnapsToDevicePixelsProperty);
		}

		// Token: 0x06003BF4 RID: 15348 RVA: 0x00154899 File Offset: 0x00152E99
		private static void EnableClearTypePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((BitmapCache)d).PropertyChanged(BitmapCache.EnableClearTypeProperty);
		}

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06003BF5 RID: 15349 RVA: 0x001548AB File Offset: 0x00152EAB
		// (set) Token: 0x06003BF6 RID: 15350 RVA: 0x001548BD File Offset: 0x00152EBD
		public double RenderAtScale
		{
			get
			{
				return (double)base.GetValue(BitmapCache.RenderAtScaleProperty);
			}
			set
			{
				base.SetValueInternal(BitmapCache.RenderAtScaleProperty, value);
			}
		}

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x06003BF7 RID: 15351 RVA: 0x001548D0 File Offset: 0x00152ED0
		// (set) Token: 0x06003BF8 RID: 15352 RVA: 0x001548E2 File Offset: 0x00152EE2
		public bool SnapsToDevicePixels
		{
			get
			{
				return (bool)base.GetValue(BitmapCache.SnapsToDevicePixelsProperty);
			}
			set
			{
				base.SetValueInternal(BitmapCache.SnapsToDevicePixelsProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x06003BF9 RID: 15353 RVA: 0x001548F5 File Offset: 0x00152EF5
		// (set) Token: 0x06003BFA RID: 15354 RVA: 0x00154907 File Offset: 0x00152F07
		public bool EnableClearType
		{
			get
			{
				return (bool)base.GetValue(BitmapCache.EnableClearTypeProperty);
			}
			set
			{
				base.SetValueInternal(BitmapCache.EnableClearTypeProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x06003BFB RID: 15355 RVA: 0x0015491A File Offset: 0x00152F1A
		protected override Freezable CreateInstanceCore()
		{
			return new BitmapCache();
		}

		// Token: 0x06003BFC RID: 15356 RVA: 0x00154924 File Offset: 0x00152F24
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(BitmapCache.RenderAtScaleProperty, channel);
				DUCE.MILCMD_BITMAPCACHE milcmd_BITMAPCACHE;
				milcmd_BITMAPCACHE.Type = MILCMD.MilCmdBitmapCache;
				milcmd_BITMAPCACHE.Handle = this._duceResource.GetHandle(channel);
				if (animationResourceHandle.IsNull)
				{
					milcmd_BITMAPCACHE.RenderAtScale = this.RenderAtScale;
				}
				milcmd_BITMAPCACHE.hRenderAtScaleAnimations = animationResourceHandle;
				milcmd_BITMAPCACHE.SnapsToDevicePixels = CompositionResourceManager.BooleanToUInt32(this.SnapsToDevicePixels);
				milcmd_BITMAPCACHE.EnableClearType = CompositionResourceManager.BooleanToUInt32(this.EnableClearType);
				channel.SendCommand((byte*)(&milcmd_BITMAPCACHE), sizeof(DUCE.MILCMD_BITMAPCACHE));
			}
		}

		// Token: 0x06003BFD RID: 15357 RVA: 0x001549CA File Offset: 0x00152FCA
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_BITMAPCACHE))
			{
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06003BFE RID: 15358 RVA: 0x001549F8 File Offset: 0x00152FF8
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x06003BFF RID: 15359 RVA: 0x00154A0F File Offset: 0x0015300F
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06003C00 RID: 15360 RVA: 0x00154A1D File Offset: 0x0015301D
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06003C01 RID: 15361 RVA: 0x00154A2A File Offset: 0x0015302A
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x06003C02 RID: 15362 RVA: 0x00154A38 File Offset: 0x00153038
		static BitmapCache()
		{
			Type typeFromHandle = typeof(BitmapCache);
			BitmapCache.RenderAtScaleProperty = Animatable.RegisterProperty("RenderAtScale", typeof(double), typeFromHandle, 1.0, new PropertyChangedCallback(BitmapCache.RenderAtScalePropertyChanged), null, true, null);
			BitmapCache.SnapsToDevicePixelsProperty = Animatable.RegisterProperty("SnapsToDevicePixels", typeof(bool), typeFromHandle, false, new PropertyChangedCallback(BitmapCache.SnapsToDevicePixelsPropertyChanged), null, false, null);
			BitmapCache.EnableClearTypeProperty = Animatable.RegisterProperty("EnableClearType", typeof(bool), typeFromHandle, false, new PropertyChangedCallback(BitmapCache.EnableClearTypePropertyChanged), null, false, null);
		}

		// Token: 0x040026D3 RID: 9939
		public static readonly DependencyProperty RenderAtScaleProperty;

		// Token: 0x040026D4 RID: 9940
		public static readonly DependencyProperty SnapsToDevicePixelsProperty;

		// Token: 0x040026D5 RID: 9941
		public static readonly DependencyProperty EnableClearTypeProperty;

		// Token: 0x040026D6 RID: 9942
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x040026D7 RID: 9943
		internal const double c_RenderAtScale = 1.0;

		// Token: 0x040026D8 RID: 9944
		internal const bool c_SnapsToDevicePixels = false;

		// Token: 0x040026D9 RID: 9945
		internal const bool c_EnableClearType = false;
	}
}
