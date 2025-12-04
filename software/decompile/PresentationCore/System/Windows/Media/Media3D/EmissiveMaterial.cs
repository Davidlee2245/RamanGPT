using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000707 RID: 1799
	public sealed class EmissiveMaterial : Material
	{
		// Token: 0x0600456F RID: 17775 RVA: 0x0016F5F9 File Offset: 0x0016DBF9
		public EmissiveMaterial()
		{
		}

		// Token: 0x06004570 RID: 17776 RVA: 0x0016FD1B File Offset: 0x0016E31B
		public EmissiveMaterial(Brush brush)
		{
			this.Brush = brush;
		}

		// Token: 0x06004571 RID: 17777 RVA: 0x0016FD2A File Offset: 0x0016E32A
		public new EmissiveMaterial Clone()
		{
			return (EmissiveMaterial)base.Clone();
		}

		// Token: 0x06004572 RID: 17778 RVA: 0x0016FD37 File Offset: 0x0016E337
		public new EmissiveMaterial CloneCurrentValue()
		{
			return (EmissiveMaterial)base.CloneCurrentValue();
		}

		// Token: 0x06004573 RID: 17779 RVA: 0x0016FD44 File Offset: 0x0016E344
		private static void ColorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((EmissiveMaterial)d).PropertyChanged(EmissiveMaterial.ColorProperty);
		}

		// Token: 0x06004574 RID: 17780 RVA: 0x0016FD58 File Offset: 0x0016E358
		private static void BrushPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			EmissiveMaterial emissiveMaterial = (EmissiveMaterial)d;
			Brush resource = (Brush)e.OldValue;
			Brush resource2 = (Brush)e.NewValue;
			if (emissiveMaterial.Dispatcher != null)
			{
				DUCE.IResource resource3 = emissiveMaterial;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						emissiveMaterial.ReleaseResource(resource, channel);
						emissiveMaterial.AddRefResource(resource2, channel);
					}
				}
			}
			emissiveMaterial.PropertyChanged(EmissiveMaterial.BrushProperty);
		}

		// Token: 0x17000EED RID: 3821
		// (get) Token: 0x06004575 RID: 17781 RVA: 0x0016FE14 File Offset: 0x0016E414
		// (set) Token: 0x06004576 RID: 17782 RVA: 0x0016FE26 File Offset: 0x0016E426
		public Color Color
		{
			get
			{
				return (Color)base.GetValue(EmissiveMaterial.ColorProperty);
			}
			set
			{
				base.SetValueInternal(EmissiveMaterial.ColorProperty, value);
			}
		}

		// Token: 0x17000EEE RID: 3822
		// (get) Token: 0x06004577 RID: 17783 RVA: 0x0016FE39 File Offset: 0x0016E439
		// (set) Token: 0x06004578 RID: 17784 RVA: 0x0016FE4B File Offset: 0x0016E44B
		public Brush Brush
		{
			get
			{
				return (Brush)base.GetValue(EmissiveMaterial.BrushProperty);
			}
			set
			{
				base.SetValueInternal(EmissiveMaterial.BrushProperty, value);
			}
		}

		// Token: 0x06004579 RID: 17785 RVA: 0x0016FE59 File Offset: 0x0016E459
		protected override Freezable CreateInstanceCore()
		{
			return new EmissiveMaterial();
		}

		// Token: 0x0600457A RID: 17786 RVA: 0x0016FE60 File Offset: 0x0016E460
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				Brush brush = this.Brush;
				DUCE.ResourceHandle hbrush = (brush != null) ? ((DUCE.IResource)brush).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.MILCMD_EMISSIVEMATERIAL milcmd_EMISSIVEMATERIAL;
				milcmd_EMISSIVEMATERIAL.Type = MILCMD.MilCmdEmissiveMaterial;
				milcmd_EMISSIVEMATERIAL.Handle = this._duceResource.GetHandle(channel);
				milcmd_EMISSIVEMATERIAL.color = CompositionResourceManager.ColorToMilColorF(this.Color);
				milcmd_EMISSIVEMATERIAL.hbrush = hbrush;
				channel.SendCommand((byte*)(&milcmd_EMISSIVEMATERIAL), sizeof(DUCE.MILCMD_EMISSIVEMATERIAL));
			}
		}

		// Token: 0x0600457B RID: 17787 RVA: 0x0016FEE4 File Offset: 0x0016E4E4
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_EMISSIVEMATERIAL))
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

		// Token: 0x0600457C RID: 17788 RVA: 0x0016FF30 File Offset: 0x0016E530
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

		// Token: 0x0600457D RID: 17789 RVA: 0x0016FF63 File Offset: 0x0016E563
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x0600457E RID: 17790 RVA: 0x0016FF71 File Offset: 0x0016E571
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x0600457F RID: 17791 RVA: 0x0016FF7E File Offset: 0x0016E57E
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x17000EEF RID: 3823
		// (get) Token: 0x06004580 RID: 17792 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06004581 RID: 17793 RVA: 0x0016FF8C File Offset: 0x0016E58C
		static EmissiveMaterial()
		{
			Type typeFromHandle = typeof(EmissiveMaterial);
			EmissiveMaterial.ColorProperty = Animatable.RegisterProperty("Color", typeof(Color), typeFromHandle, Colors.White, new PropertyChangedCallback(EmissiveMaterial.ColorPropertyChanged), null, false, null);
			EmissiveMaterial.BrushProperty = Animatable.RegisterProperty("Brush", typeof(Brush), typeFromHandle, null, new PropertyChangedCallback(EmissiveMaterial.BrushPropertyChanged), null, false, null);
		}

		// Token: 0x04002BED RID: 11245
		public static readonly DependencyProperty ColorProperty;

		// Token: 0x04002BEE RID: 11246
		public static readonly DependencyProperty BrushProperty;

		// Token: 0x04002BEF RID: 11247
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002BF0 RID: 11248
		internal static Color s_Color = Colors.White;

		// Token: 0x04002BF1 RID: 11249
		internal static Brush s_Brush = null;
	}
}
