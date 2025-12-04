using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media
{
	// Token: 0x0200069A RID: 1690
	public sealed class RadialGradientBrush : GradientBrush
	{
		// Token: 0x06004331 RID: 17201 RVA: 0x00163C74 File Offset: 0x00162274
		public RadialGradientBrush()
		{
		}

		// Token: 0x06004332 RID: 17202 RVA: 0x0016A90B File Offset: 0x00168F0B
		public RadialGradientBrush(Color startColor, Color endColor)
		{
			base.GradientStops.Add(new GradientStop(startColor, 0.0));
			base.GradientStops.Add(new GradientStop(endColor, 1.0));
		}

		// Token: 0x06004333 RID: 17203 RVA: 0x00163D26 File Offset: 0x00162326
		public RadialGradientBrush(GradientStopCollection gradientStopCollection) : base(gradientStopCollection)
		{
		}

		// Token: 0x06004334 RID: 17204 RVA: 0x0016A948 File Offset: 0x00168F48
		private unsafe void ManualUpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				Transform transform = base.Transform;
				Transform relativeTransform = base.RelativeTransform;
				GradientStopCollection gradientStops = base.GradientStops;
				DUCE.ResourceHandle hTransform;
				if (transform == null || transform == Transform.Identity)
				{
					hTransform = DUCE.ResourceHandle.Null;
				}
				else
				{
					hTransform = ((DUCE.IResource)transform).GetHandle(channel);
				}
				DUCE.ResourceHandle hRelativeTransform;
				if (relativeTransform == null || relativeTransform == Transform.Identity)
				{
					hRelativeTransform = DUCE.ResourceHandle.Null;
				}
				else
				{
					hRelativeTransform = ((DUCE.IResource)relativeTransform).GetHandle(channel);
				}
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(Brush.OpacityProperty, channel);
				DUCE.ResourceHandle animationResourceHandle2 = base.GetAnimationResourceHandle(RadialGradientBrush.CenterProperty, channel);
				DUCE.ResourceHandle animationResourceHandle3 = base.GetAnimationResourceHandle(RadialGradientBrush.RadiusXProperty, channel);
				DUCE.ResourceHandle animationResourceHandle4 = base.GetAnimationResourceHandle(RadialGradientBrush.RadiusYProperty, channel);
				DUCE.ResourceHandle animationResourceHandle5 = base.GetAnimationResourceHandle(RadialGradientBrush.GradientOriginProperty, channel);
				DUCE.MILCMD_RADIALGRADIENTBRUSH milcmd_RADIALGRADIENTBRUSH;
				milcmd_RADIALGRADIENTBRUSH.Type = MILCMD.MilCmdRadialGradientBrush;
				milcmd_RADIALGRADIENTBRUSH.Handle = this._duceResource.GetHandle(channel);
				double opacity = base.Opacity;
				DUCE.CopyBytes((byte*)(&milcmd_RADIALGRADIENTBRUSH.Opacity), (byte*)(&opacity), 8);
				milcmd_RADIALGRADIENTBRUSH.hOpacityAnimations = animationResourceHandle;
				milcmd_RADIALGRADIENTBRUSH.hTransform = hTransform;
				milcmd_RADIALGRADIENTBRUSH.hRelativeTransform = hRelativeTransform;
				milcmd_RADIALGRADIENTBRUSH.ColorInterpolationMode = base.ColorInterpolationMode;
				milcmd_RADIALGRADIENTBRUSH.MappingMode = base.MappingMode;
				milcmd_RADIALGRADIENTBRUSH.SpreadMethod = base.SpreadMethod;
				Point center = this.Center;
				DUCE.CopyBytes((byte*)(&milcmd_RADIALGRADIENTBRUSH.Center), (byte*)(&center), 16);
				milcmd_RADIALGRADIENTBRUSH.hCenterAnimations = animationResourceHandle2;
				double radiusX = this.RadiusX;
				DUCE.CopyBytes((byte*)(&milcmd_RADIALGRADIENTBRUSH.RadiusX), (byte*)(&radiusX), 8);
				milcmd_RADIALGRADIENTBRUSH.hRadiusXAnimations = animationResourceHandle3;
				double radiusY = this.RadiusY;
				DUCE.CopyBytes((byte*)(&milcmd_RADIALGRADIENTBRUSH.RadiusY), (byte*)(&radiusY), 8);
				milcmd_RADIALGRADIENTBRUSH.hRadiusYAnimations = animationResourceHandle4;
				Point gradientOrigin = this.GradientOrigin;
				DUCE.CopyBytes((byte*)(&milcmd_RADIALGRADIENTBRUSH.GradientOrigin), (byte*)(&gradientOrigin), 16);
				milcmd_RADIALGRADIENTBRUSH.hGradientOriginAnimations = animationResourceHandle5;
				int num = (gradientStops == null) ? 0 : gradientStops.Count;
				milcmd_RADIALGRADIENTBRUSH.GradientStopsSize = (uint)(sizeof(DUCE.MIL_GRADIENTSTOP) * num);
				channel.BeginCommand((byte*)(&milcmd_RADIALGRADIENTBRUSH), sizeof(DUCE.MILCMD_RADIALGRADIENTBRUSH), sizeof(DUCE.MIL_GRADIENTSTOP) * num);
				for (int i = 0; i < num; i++)
				{
					GradientStop gradientStop = gradientStops.Internal_GetItem(i);
					double offset = gradientStop.Offset;
					DUCE.MIL_GRADIENTSTOP mil_GRADIENTSTOP;
					DUCE.CopyBytes((byte*)(&mil_GRADIENTSTOP.Position), (byte*)(&offset), 8);
					mil_GRADIENTSTOP.Color = CompositionResourceManager.ColorToMilColorF(gradientStop.Color);
					channel.AppendCommandData((byte*)(&mil_GRADIENTSTOP), sizeof(DUCE.MIL_GRADIENTSTOP));
				}
				channel.EndCommand();
			}
		}

		// Token: 0x06004335 RID: 17205 RVA: 0x0016AB92 File Offset: 0x00169192
		public new RadialGradientBrush Clone()
		{
			return (RadialGradientBrush)base.Clone();
		}

		// Token: 0x06004336 RID: 17206 RVA: 0x0016AB9F File Offset: 0x0016919F
		public new RadialGradientBrush CloneCurrentValue()
		{
			return (RadialGradientBrush)base.CloneCurrentValue();
		}

		// Token: 0x06004337 RID: 17207 RVA: 0x0016ABAC File Offset: 0x001691AC
		private static void CenterPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((RadialGradientBrush)d).PropertyChanged(RadialGradientBrush.CenterProperty);
		}

		// Token: 0x06004338 RID: 17208 RVA: 0x0016ABBE File Offset: 0x001691BE
		private static void RadiusXPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((RadialGradientBrush)d).PropertyChanged(RadialGradientBrush.RadiusXProperty);
		}

		// Token: 0x06004339 RID: 17209 RVA: 0x0016ABD0 File Offset: 0x001691D0
		private static void RadiusYPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((RadialGradientBrush)d).PropertyChanged(RadialGradientBrush.RadiusYProperty);
		}

		// Token: 0x0600433A RID: 17210 RVA: 0x0016ABE2 File Offset: 0x001691E2
		private static void GradientOriginPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((RadialGradientBrush)d).PropertyChanged(RadialGradientBrush.GradientOriginProperty);
		}

		// Token: 0x17000E9D RID: 3741
		// (get) Token: 0x0600433B RID: 17211 RVA: 0x0016ABF4 File Offset: 0x001691F4
		// (set) Token: 0x0600433C RID: 17212 RVA: 0x0016AC06 File Offset: 0x00169206
		public Point Center
		{
			get
			{
				return (Point)base.GetValue(RadialGradientBrush.CenterProperty);
			}
			set
			{
				base.SetValueInternal(RadialGradientBrush.CenterProperty, value);
			}
		}

		// Token: 0x17000E9E RID: 3742
		// (get) Token: 0x0600433D RID: 17213 RVA: 0x0016AC19 File Offset: 0x00169219
		// (set) Token: 0x0600433E RID: 17214 RVA: 0x0016AC2B File Offset: 0x0016922B
		public double RadiusX
		{
			get
			{
				return (double)base.GetValue(RadialGradientBrush.RadiusXProperty);
			}
			set
			{
				base.SetValueInternal(RadialGradientBrush.RadiusXProperty, value);
			}
		}

		// Token: 0x17000E9F RID: 3743
		// (get) Token: 0x0600433F RID: 17215 RVA: 0x0016AC3E File Offset: 0x0016923E
		// (set) Token: 0x06004340 RID: 17216 RVA: 0x0016AC50 File Offset: 0x00169250
		public double RadiusY
		{
			get
			{
				return (double)base.GetValue(RadialGradientBrush.RadiusYProperty);
			}
			set
			{
				base.SetValueInternal(RadialGradientBrush.RadiusYProperty, value);
			}
		}

		// Token: 0x17000EA0 RID: 3744
		// (get) Token: 0x06004341 RID: 17217 RVA: 0x0016AC63 File Offset: 0x00169263
		// (set) Token: 0x06004342 RID: 17218 RVA: 0x0016AC75 File Offset: 0x00169275
		public Point GradientOrigin
		{
			get
			{
				return (Point)base.GetValue(RadialGradientBrush.GradientOriginProperty);
			}
			set
			{
				base.SetValueInternal(RadialGradientBrush.GradientOriginProperty, value);
			}
		}

		// Token: 0x06004343 RID: 17219 RVA: 0x0016AC88 File Offset: 0x00169288
		protected override Freezable CreateInstanceCore()
		{
			return new RadialGradientBrush();
		}

		// Token: 0x06004344 RID: 17220 RVA: 0x0016AC8F File Offset: 0x0016928F
		internal override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			this.ManualUpdateResource(channel, skipOnChannelCheck);
			base.UpdateResource(channel, skipOnChannelCheck);
		}

		// Token: 0x06004345 RID: 17221 RVA: 0x0016ACA4 File Offset: 0x001692A4
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_RADIALGRADIENTBRUSH))
			{
				Transform transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).AddRefOnChannel(channel);
				}
				Transform relativeTransform = base.RelativeTransform;
				if (relativeTransform != null)
				{
					((DUCE.IResource)relativeTransform).AddRefOnChannel(channel);
				}
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06004346 RID: 17222 RVA: 0x0016AD04 File Offset: 0x00169304
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				Transform transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).ReleaseOnChannel(channel);
				}
				Transform relativeTransform = base.RelativeTransform;
				if (relativeTransform != null)
				{
					((DUCE.IResource)relativeTransform).ReleaseOnChannel(channel);
				}
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x06004347 RID: 17223 RVA: 0x0016AD48 File Offset: 0x00169348
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06004348 RID: 17224 RVA: 0x0016AD56 File Offset: 0x00169356
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06004349 RID: 17225 RVA: 0x0016AD63 File Offset: 0x00169363
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x17000EA1 RID: 3745
		// (get) Token: 0x0600434A RID: 17226 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x0600434B RID: 17227 RVA: 0x0016AD74 File Offset: 0x00169374
		static RadialGradientBrush()
		{
			Type typeFromHandle = typeof(RadialGradientBrush);
			RadialGradientBrush.CenterProperty = Animatable.RegisterProperty("Center", typeof(Point), typeFromHandle, new Point(0.5, 0.5), new PropertyChangedCallback(RadialGradientBrush.CenterPropertyChanged), null, true, null);
			RadialGradientBrush.RadiusXProperty = Animatable.RegisterProperty("RadiusX", typeof(double), typeFromHandle, 0.5, new PropertyChangedCallback(RadialGradientBrush.RadiusXPropertyChanged), null, true, null);
			RadialGradientBrush.RadiusYProperty = Animatable.RegisterProperty("RadiusY", typeof(double), typeFromHandle, 0.5, new PropertyChangedCallback(RadialGradientBrush.RadiusYPropertyChanged), null, true, null);
			RadialGradientBrush.GradientOriginProperty = Animatable.RegisterProperty("GradientOrigin", typeof(Point), typeFromHandle, new Point(0.5, 0.5), new PropertyChangedCallback(RadialGradientBrush.GradientOriginPropertyChanged), null, true, null);
		}

		// Token: 0x04002A78 RID: 10872
		public static readonly DependencyProperty CenterProperty;

		// Token: 0x04002A79 RID: 10873
		public static readonly DependencyProperty RadiusXProperty;

		// Token: 0x04002A7A RID: 10874
		public static readonly DependencyProperty RadiusYProperty;

		// Token: 0x04002A7B RID: 10875
		public static readonly DependencyProperty GradientOriginProperty;

		// Token: 0x04002A7C RID: 10876
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002A7D RID: 10877
		internal static Point s_Center = new Point(0.5, 0.5);

		// Token: 0x04002A7E RID: 10878
		internal const double c_RadiusX = 0.5;

		// Token: 0x04002A7F RID: 10879
		internal const double c_RadiusY = 0.5;

		// Token: 0x04002A80 RID: 10880
		internal static Point s_GradientOrigin = new Point(0.5, 0.5);
	}
}
