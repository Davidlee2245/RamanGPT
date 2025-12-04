using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000734 RID: 1844
	public sealed class TranslateTransform3D : AffineTransform3D
	{
		// Token: 0x060047C7 RID: 18375 RVA: 0x001771EC File Offset: 0x001757EC
		public TranslateTransform3D()
		{
		}

		// Token: 0x060047C8 RID: 18376 RVA: 0x001771F4 File Offset: 0x001757F4
		public TranslateTransform3D(Vector3D offset)
		{
			this.OffsetX = offset.X;
			this.OffsetY = offset.Y;
			this.OffsetZ = offset.Z;
		}

		// Token: 0x060047C9 RID: 18377 RVA: 0x00177223 File Offset: 0x00175823
		public TranslateTransform3D(double offsetX, double offsetY, double offsetZ)
		{
			this.OffsetX = offsetX;
			this.OffsetY = offsetY;
			this.OffsetZ = offsetZ;
		}

		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x060047CA RID: 18378 RVA: 0x0017561C File Offset: 0x00173C1C
		public override Matrix3D Value
		{
			get
			{
				base.ReadPreamble();
				Matrix3D result = default(Matrix3D);
				this.Append(ref result);
				return result;
			}
		}

		// Token: 0x060047CB RID: 18379 RVA: 0x00177240 File Offset: 0x00175840
		internal override void Append(ref Matrix3D matrix)
		{
			matrix.Translate(new Vector3D(this._cachedOffsetXValue, this._cachedOffsetYValue, this._cachedOffsetZValue));
		}

		// Token: 0x060047CC RID: 18380 RVA: 0x0017725F File Offset: 0x0017585F
		public new TranslateTransform3D Clone()
		{
			return (TranslateTransform3D)base.Clone();
		}

		// Token: 0x060047CD RID: 18381 RVA: 0x0017726C File Offset: 0x0017586C
		public new TranslateTransform3D CloneCurrentValue()
		{
			return (TranslateTransform3D)base.CloneCurrentValue();
		}

		// Token: 0x060047CE RID: 18382 RVA: 0x00177279 File Offset: 0x00175879
		private static void OffsetXPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			TranslateTransform3D translateTransform3D = (TranslateTransform3D)d;
			translateTransform3D._cachedOffsetXValue = (double)e.NewValue;
			translateTransform3D.PropertyChanged(TranslateTransform3D.OffsetXProperty);
		}

		// Token: 0x060047CF RID: 18383 RVA: 0x0017729D File Offset: 0x0017589D
		private static void OffsetYPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			TranslateTransform3D translateTransform3D = (TranslateTransform3D)d;
			translateTransform3D._cachedOffsetYValue = (double)e.NewValue;
			translateTransform3D.PropertyChanged(TranslateTransform3D.OffsetYProperty);
		}

		// Token: 0x060047D0 RID: 18384 RVA: 0x001772C1 File Offset: 0x001758C1
		private static void OffsetZPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			TranslateTransform3D translateTransform3D = (TranslateTransform3D)d;
			translateTransform3D._cachedOffsetZValue = (double)e.NewValue;
			translateTransform3D.PropertyChanged(TranslateTransform3D.OffsetZProperty);
		}

		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x060047D1 RID: 18385 RVA: 0x001772E5 File Offset: 0x001758E5
		// (set) Token: 0x060047D2 RID: 18386 RVA: 0x001772F3 File Offset: 0x001758F3
		public double OffsetX
		{
			get
			{
				base.ReadPreamble();
				return this._cachedOffsetXValue;
			}
			set
			{
				base.SetValueInternal(TranslateTransform3D.OffsetXProperty, value);
			}
		}

		// Token: 0x17000F5E RID: 3934
		// (get) Token: 0x060047D3 RID: 18387 RVA: 0x00177306 File Offset: 0x00175906
		// (set) Token: 0x060047D4 RID: 18388 RVA: 0x00177314 File Offset: 0x00175914
		public double OffsetY
		{
			get
			{
				base.ReadPreamble();
				return this._cachedOffsetYValue;
			}
			set
			{
				base.SetValueInternal(TranslateTransform3D.OffsetYProperty, value);
			}
		}

		// Token: 0x17000F5F RID: 3935
		// (get) Token: 0x060047D5 RID: 18389 RVA: 0x00177327 File Offset: 0x00175927
		// (set) Token: 0x060047D6 RID: 18390 RVA: 0x00177335 File Offset: 0x00175935
		public double OffsetZ
		{
			get
			{
				base.ReadPreamble();
				return this._cachedOffsetZValue;
			}
			set
			{
				base.SetValueInternal(TranslateTransform3D.OffsetZProperty, value);
			}
		}

		// Token: 0x060047D7 RID: 18391 RVA: 0x00177348 File Offset: 0x00175948
		protected override Freezable CreateInstanceCore()
		{
			return new TranslateTransform3D();
		}

		// Token: 0x060047D8 RID: 18392 RVA: 0x00177350 File Offset: 0x00175950
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(TranslateTransform3D.OffsetXProperty, channel);
				DUCE.ResourceHandle animationResourceHandle2 = base.GetAnimationResourceHandle(TranslateTransform3D.OffsetYProperty, channel);
				DUCE.ResourceHandle animationResourceHandle3 = base.GetAnimationResourceHandle(TranslateTransform3D.OffsetZProperty, channel);
				DUCE.MILCMD_TRANSLATETRANSFORM3D milcmd_TRANSLATETRANSFORM3D;
				milcmd_TRANSLATETRANSFORM3D.Type = MILCMD.MilCmdTranslateTransform3D;
				milcmd_TRANSLATETRANSFORM3D.Handle = this._duceResource.GetHandle(channel);
				if (animationResourceHandle.IsNull)
				{
					milcmd_TRANSLATETRANSFORM3D.offsetX = this.OffsetX;
				}
				milcmd_TRANSLATETRANSFORM3D.hOffsetXAnimations = animationResourceHandle;
				if (animationResourceHandle2.IsNull)
				{
					milcmd_TRANSLATETRANSFORM3D.offsetY = this.OffsetY;
				}
				milcmd_TRANSLATETRANSFORM3D.hOffsetYAnimations = animationResourceHandle2;
				if (animationResourceHandle3.IsNull)
				{
					milcmd_TRANSLATETRANSFORM3D.offsetZ = this.OffsetZ;
				}
				milcmd_TRANSLATETRANSFORM3D.hOffsetZAnimations = animationResourceHandle3;
				channel.SendCommand((byte*)(&milcmd_TRANSLATETRANSFORM3D), sizeof(DUCE.MILCMD_TRANSLATETRANSFORM3D));
			}
		}

		// Token: 0x060047D9 RID: 18393 RVA: 0x00177425 File Offset: 0x00175A25
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_TRANSLATETRANSFORM3D))
			{
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060047DA RID: 18394 RVA: 0x00177453 File Offset: 0x00175A53
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x060047DB RID: 18395 RVA: 0x0017746A File Offset: 0x00175A6A
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060047DC RID: 18396 RVA: 0x00177478 File Offset: 0x00175A78
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x060047DD RID: 18397 RVA: 0x00177485 File Offset: 0x00175A85
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x060047DE RID: 18398 RVA: 0x00177494 File Offset: 0x00175A94
		static TranslateTransform3D()
		{
			Type typeFromHandle = typeof(TranslateTransform3D);
			TranslateTransform3D.OffsetXProperty = Animatable.RegisterProperty("OffsetX", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(TranslateTransform3D.OffsetXPropertyChanged), null, true, null);
			TranslateTransform3D.OffsetYProperty = Animatable.RegisterProperty("OffsetY", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(TranslateTransform3D.OffsetYPropertyChanged), null, true, null);
			TranslateTransform3D.OffsetZProperty = Animatable.RegisterProperty("OffsetZ", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(TranslateTransform3D.OffsetZPropertyChanged), null, true, null);
		}

		// Token: 0x04002D00 RID: 11520
		public static readonly DependencyProperty OffsetXProperty;

		// Token: 0x04002D01 RID: 11521
		public static readonly DependencyProperty OffsetYProperty;

		// Token: 0x04002D02 RID: 11522
		public static readonly DependencyProperty OffsetZProperty;

		// Token: 0x04002D03 RID: 11523
		private double _cachedOffsetXValue;

		// Token: 0x04002D04 RID: 11524
		private double _cachedOffsetYValue;

		// Token: 0x04002D05 RID: 11525
		private double _cachedOffsetZValue;

		// Token: 0x04002D06 RID: 11526
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002D07 RID: 11527
		internal const double c_OffsetX = 0.0;

		// Token: 0x04002D08 RID: 11528
		internal const double c_OffsetY = 0.0;

		// Token: 0x04002D09 RID: 11529
		internal const double c_OffsetZ = 0.0;
	}
}
