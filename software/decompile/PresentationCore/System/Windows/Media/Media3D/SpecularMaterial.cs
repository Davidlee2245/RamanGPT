using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Media3D
{
	// Token: 0x0200072D RID: 1837
	public sealed class SpecularMaterial : Material
	{
		// Token: 0x06004754 RID: 18260 RVA: 0x0016F5F9 File Offset: 0x0016DBF9
		public SpecularMaterial()
		{
		}

		// Token: 0x06004755 RID: 18261 RVA: 0x00175BAA File Offset: 0x001741AA
		public SpecularMaterial(Brush brush, double specularPower)
		{
			this.Brush = brush;
			this.SpecularPower = specularPower;
		}

		// Token: 0x06004756 RID: 18262 RVA: 0x00175BC0 File Offset: 0x001741C0
		public new SpecularMaterial Clone()
		{
			return (SpecularMaterial)base.Clone();
		}

		// Token: 0x06004757 RID: 18263 RVA: 0x00175BCD File Offset: 0x001741CD
		public new SpecularMaterial CloneCurrentValue()
		{
			return (SpecularMaterial)base.CloneCurrentValue();
		}

		// Token: 0x06004758 RID: 18264 RVA: 0x00175BDA File Offset: 0x001741DA
		private static void ColorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((SpecularMaterial)d).PropertyChanged(SpecularMaterial.ColorProperty);
		}

		// Token: 0x06004759 RID: 18265 RVA: 0x00175BEC File Offset: 0x001741EC
		private static void BrushPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			SpecularMaterial specularMaterial = (SpecularMaterial)d;
			Brush resource = (Brush)e.OldValue;
			Brush resource2 = (Brush)e.NewValue;
			if (specularMaterial.Dispatcher != null)
			{
				DUCE.IResource resource3 = specularMaterial;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						specularMaterial.ReleaseResource(resource, channel);
						specularMaterial.AddRefResource(resource2, channel);
					}
				}
			}
			specularMaterial.PropertyChanged(SpecularMaterial.BrushProperty);
		}

		// Token: 0x0600475A RID: 18266 RVA: 0x00175CA8 File Offset: 0x001742A8
		private static void SpecularPowerPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((SpecularMaterial)d).PropertyChanged(SpecularMaterial.SpecularPowerProperty);
		}

		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x0600475B RID: 18267 RVA: 0x00175CBA File Offset: 0x001742BA
		// (set) Token: 0x0600475C RID: 18268 RVA: 0x00175CCC File Offset: 0x001742CC
		public Color Color
		{
			get
			{
				return (Color)base.GetValue(SpecularMaterial.ColorProperty);
			}
			set
			{
				base.SetValueInternal(SpecularMaterial.ColorProperty, value);
			}
		}

		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x0600475D RID: 18269 RVA: 0x00175CDF File Offset: 0x001742DF
		// (set) Token: 0x0600475E RID: 18270 RVA: 0x00175CF1 File Offset: 0x001742F1
		public Brush Brush
		{
			get
			{
				return (Brush)base.GetValue(SpecularMaterial.BrushProperty);
			}
			set
			{
				base.SetValueInternal(SpecularMaterial.BrushProperty, value);
			}
		}

		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x0600475F RID: 18271 RVA: 0x00175CFF File Offset: 0x001742FF
		// (set) Token: 0x06004760 RID: 18272 RVA: 0x00175D11 File Offset: 0x00174311
		public double SpecularPower
		{
			get
			{
				return (double)base.GetValue(SpecularMaterial.SpecularPowerProperty);
			}
			set
			{
				base.SetValueInternal(SpecularMaterial.SpecularPowerProperty, value);
			}
		}

		// Token: 0x06004761 RID: 18273 RVA: 0x00175D24 File Offset: 0x00174324
		protected override Freezable CreateInstanceCore()
		{
			return new SpecularMaterial();
		}

		// Token: 0x06004762 RID: 18274 RVA: 0x00175D2C File Offset: 0x0017432C
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				Brush brush = this.Brush;
				DUCE.ResourceHandle hbrush = (brush != null) ? ((DUCE.IResource)brush).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.MILCMD_SPECULARMATERIAL milcmd_SPECULARMATERIAL;
				milcmd_SPECULARMATERIAL.Type = MILCMD.MilCmdSpecularMaterial;
				milcmd_SPECULARMATERIAL.Handle = this._duceResource.GetHandle(channel);
				milcmd_SPECULARMATERIAL.color = CompositionResourceManager.ColorToMilColorF(this.Color);
				milcmd_SPECULARMATERIAL.hbrush = hbrush;
				milcmd_SPECULARMATERIAL.specularPower = this.SpecularPower;
				channel.SendCommand((byte*)(&milcmd_SPECULARMATERIAL), sizeof(DUCE.MILCMD_SPECULARMATERIAL));
			}
		}

		// Token: 0x06004763 RID: 18275 RVA: 0x00175DC0 File Offset: 0x001743C0
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_SPECULARMATERIAL))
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

		// Token: 0x06004764 RID: 18276 RVA: 0x00175E0C File Offset: 0x0017440C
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

		// Token: 0x06004765 RID: 18277 RVA: 0x00175E3F File Offset: 0x0017443F
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06004766 RID: 18278 RVA: 0x00175E4D File Offset: 0x0017444D
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06004767 RID: 18279 RVA: 0x00175E5A File Offset: 0x0017445A
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x06004768 RID: 18280 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06004769 RID: 18281 RVA: 0x00175E68 File Offset: 0x00174468
		static SpecularMaterial()
		{
			Type typeFromHandle = typeof(SpecularMaterial);
			SpecularMaterial.ColorProperty = Animatable.RegisterProperty("Color", typeof(Color), typeFromHandle, Colors.White, new PropertyChangedCallback(SpecularMaterial.ColorPropertyChanged), null, false, null);
			SpecularMaterial.BrushProperty = Animatable.RegisterProperty("Brush", typeof(Brush), typeFromHandle, null, new PropertyChangedCallback(SpecularMaterial.BrushPropertyChanged), null, false, null);
			SpecularMaterial.SpecularPowerProperty = Animatable.RegisterProperty("SpecularPower", typeof(double), typeFromHandle, 40.0, new PropertyChangedCallback(SpecularMaterial.SpecularPowerPropertyChanged), null, false, null);
		}

		// Token: 0x04002CCD RID: 11469
		public static readonly DependencyProperty ColorProperty;

		// Token: 0x04002CCE RID: 11470
		public static readonly DependencyProperty BrushProperty;

		// Token: 0x04002CCF RID: 11471
		public static readonly DependencyProperty SpecularPowerProperty;

		// Token: 0x04002CD0 RID: 11472
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002CD1 RID: 11473
		internal static Color s_Color = Colors.White;

		// Token: 0x04002CD2 RID: 11474
		internal static Brush s_Brush = null;

		// Token: 0x04002CD3 RID: 11475
		internal const double c_SpecularPower = 40.0;
	}
}
