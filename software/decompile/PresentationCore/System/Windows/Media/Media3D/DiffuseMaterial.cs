using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000702 RID: 1794
	public sealed class DiffuseMaterial : Material
	{
		// Token: 0x06004539 RID: 17721 RVA: 0x0016F5F9 File Offset: 0x0016DBF9
		public DiffuseMaterial()
		{
		}

		// Token: 0x0600453A RID: 17722 RVA: 0x0016F601 File Offset: 0x0016DC01
		public DiffuseMaterial(Brush brush)
		{
			this.Brush = brush;
		}

		// Token: 0x0600453B RID: 17723 RVA: 0x0016F610 File Offset: 0x0016DC10
		public new DiffuseMaterial Clone()
		{
			return (DiffuseMaterial)base.Clone();
		}

		// Token: 0x0600453C RID: 17724 RVA: 0x0016F61D File Offset: 0x0016DC1D
		public new DiffuseMaterial CloneCurrentValue()
		{
			return (DiffuseMaterial)base.CloneCurrentValue();
		}

		// Token: 0x0600453D RID: 17725 RVA: 0x0016F62A File Offset: 0x0016DC2A
		private static void ColorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((DiffuseMaterial)d).PropertyChanged(DiffuseMaterial.ColorProperty);
		}

		// Token: 0x0600453E RID: 17726 RVA: 0x0016F63C File Offset: 0x0016DC3C
		private static void AmbientColorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((DiffuseMaterial)d).PropertyChanged(DiffuseMaterial.AmbientColorProperty);
		}

		// Token: 0x0600453F RID: 17727 RVA: 0x0016F650 File Offset: 0x0016DC50
		private static void BrushPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			DiffuseMaterial diffuseMaterial = (DiffuseMaterial)d;
			Brush resource = (Brush)e.OldValue;
			Brush resource2 = (Brush)e.NewValue;
			if (diffuseMaterial.Dispatcher != null)
			{
				DUCE.IResource resource3 = diffuseMaterial;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						diffuseMaterial.ReleaseResource(resource, channel);
						diffuseMaterial.AddRefResource(resource2, channel);
					}
				}
			}
			diffuseMaterial.PropertyChanged(DiffuseMaterial.BrushProperty);
		}

		// Token: 0x17000EE8 RID: 3816
		// (get) Token: 0x06004540 RID: 17728 RVA: 0x0016F70C File Offset: 0x0016DD0C
		// (set) Token: 0x06004541 RID: 17729 RVA: 0x0016F71E File Offset: 0x0016DD1E
		public Color Color
		{
			get
			{
				return (Color)base.GetValue(DiffuseMaterial.ColorProperty);
			}
			set
			{
				base.SetValueInternal(DiffuseMaterial.ColorProperty, value);
			}
		}

		// Token: 0x17000EE9 RID: 3817
		// (get) Token: 0x06004542 RID: 17730 RVA: 0x0016F731 File Offset: 0x0016DD31
		// (set) Token: 0x06004543 RID: 17731 RVA: 0x0016F743 File Offset: 0x0016DD43
		public Color AmbientColor
		{
			get
			{
				return (Color)base.GetValue(DiffuseMaterial.AmbientColorProperty);
			}
			set
			{
				base.SetValueInternal(DiffuseMaterial.AmbientColorProperty, value);
			}
		}

		// Token: 0x17000EEA RID: 3818
		// (get) Token: 0x06004544 RID: 17732 RVA: 0x0016F756 File Offset: 0x0016DD56
		// (set) Token: 0x06004545 RID: 17733 RVA: 0x0016F768 File Offset: 0x0016DD68
		public Brush Brush
		{
			get
			{
				return (Brush)base.GetValue(DiffuseMaterial.BrushProperty);
			}
			set
			{
				base.SetValueInternal(DiffuseMaterial.BrushProperty, value);
			}
		}

		// Token: 0x06004546 RID: 17734 RVA: 0x0016F776 File Offset: 0x0016DD76
		protected override Freezable CreateInstanceCore()
		{
			return new DiffuseMaterial();
		}

		// Token: 0x06004547 RID: 17735 RVA: 0x0016F780 File Offset: 0x0016DD80
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				Brush brush = this.Brush;
				DUCE.ResourceHandle hbrush = (brush != null) ? ((DUCE.IResource)brush).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.MILCMD_DIFFUSEMATERIAL milcmd_DIFFUSEMATERIAL;
				milcmd_DIFFUSEMATERIAL.Type = MILCMD.MilCmdDiffuseMaterial;
				milcmd_DIFFUSEMATERIAL.Handle = this._duceResource.GetHandle(channel);
				milcmd_DIFFUSEMATERIAL.color = CompositionResourceManager.ColorToMilColorF(this.Color);
				milcmd_DIFFUSEMATERIAL.ambientColor = CompositionResourceManager.ColorToMilColorF(this.AmbientColor);
				milcmd_DIFFUSEMATERIAL.hbrush = hbrush;
				channel.SendCommand((byte*)(&milcmd_DIFFUSEMATERIAL), sizeof(DUCE.MILCMD_DIFFUSEMATERIAL));
			}
		}

		// Token: 0x06004548 RID: 17736 RVA: 0x0016F818 File Offset: 0x0016DE18
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_DIFFUSEMATERIAL))
			{
				Brush brush = this.Brush;
				if (brush != null)
				{
					((DUCE.IResource)brush).AddRefOnChannel(channel);
				}
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06004549 RID: 17737 RVA: 0x0016F864 File Offset: 0x0016DE64
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				Brush brush = this.Brush;
				if (brush != null)
				{
					((DUCE.IResource)brush).ReleaseOnChannel(channel);
				}
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x0600454A RID: 17738 RVA: 0x0016F897 File Offset: 0x0016DE97
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x0600454B RID: 17739 RVA: 0x0016F8A5 File Offset: 0x0016DEA5
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x0600454C RID: 17740 RVA: 0x0016F8B2 File Offset: 0x0016DEB2
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x0600454D RID: 17741 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x0600454E RID: 17742 RVA: 0x0016F8C0 File Offset: 0x0016DEC0
		static DiffuseMaterial()
		{
			Type typeFromHandle = typeof(DiffuseMaterial);
			DiffuseMaterial.ColorProperty = Animatable.RegisterProperty("Color", typeof(Color), typeFromHandle, Colors.White, new PropertyChangedCallback(DiffuseMaterial.ColorPropertyChanged), null, false, null);
			DiffuseMaterial.AmbientColorProperty = Animatable.RegisterProperty("AmbientColor", typeof(Color), typeFromHandle, Colors.White, new PropertyChangedCallback(DiffuseMaterial.AmbientColorPropertyChanged), null, false, null);
			DiffuseMaterial.BrushProperty = Animatable.RegisterProperty("Brush", typeof(Brush), typeFromHandle, null, new PropertyChangedCallback(DiffuseMaterial.BrushPropertyChanged), null, false, null);
		}

		// Token: 0x04002BD7 RID: 11223
		public static readonly DependencyProperty ColorProperty;

		// Token: 0x04002BD8 RID: 11224
		public static readonly DependencyProperty AmbientColorProperty;

		// Token: 0x04002BD9 RID: 11225
		public static readonly DependencyProperty BrushProperty;

		// Token: 0x04002BDA RID: 11226
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002BDB RID: 11227
		internal static Color s_Color = Colors.White;

		// Token: 0x04002BDC RID: 11228
		internal static Color s_AmbientColor = Colors.White;

		// Token: 0x04002BDD RID: 11229
		internal static Brush s_Brush = null;
	}
}
