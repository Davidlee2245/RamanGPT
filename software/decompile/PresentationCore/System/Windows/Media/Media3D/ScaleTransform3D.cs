using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Media3D
{
	// Token: 0x0200072B RID: 1835
	public sealed class ScaleTransform3D : AffineTransform3D
	{
		// Token: 0x06004731 RID: 18225 RVA: 0x00175425 File Offset: 0x00173A25
		public ScaleTransform3D()
		{
		}

		// Token: 0x06004732 RID: 18226 RVA: 0x0017545C File Offset: 0x00173A5C
		public ScaleTransform3D(Vector3D scale)
		{
			this.ScaleX = scale.X;
			this.ScaleY = scale.Y;
			this.ScaleZ = scale.Z;
		}

		// Token: 0x06004733 RID: 18227 RVA: 0x001754C4 File Offset: 0x00173AC4
		public ScaleTransform3D(double scaleX, double scaleY, double scaleZ)
		{
			this.ScaleX = scaleX;
			this.ScaleY = scaleY;
			this.ScaleZ = scaleZ;
		}

		// Token: 0x06004734 RID: 18228 RVA: 0x0017551C File Offset: 0x00173B1C
		public ScaleTransform3D(Vector3D scale, Point3D center)
		{
			this.ScaleX = scale.X;
			this.ScaleY = scale.Y;
			this.ScaleZ = scale.Z;
			this.CenterX = center.X;
			this.CenterY = center.Y;
			this.CenterZ = center.Z;
		}

		// Token: 0x06004735 RID: 18229 RVA: 0x001755AC File Offset: 0x00173BAC
		public ScaleTransform3D(double scaleX, double scaleY, double scaleZ, double centerX, double centerY, double centerZ)
		{
			this.ScaleX = scaleX;
			this.ScaleY = scaleY;
			this.ScaleZ = scaleZ;
			this.CenterX = centerX;
			this.CenterY = centerY;
			this.CenterZ = centerZ;
		}

		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x06004736 RID: 18230 RVA: 0x0017561C File Offset: 0x00173C1C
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

		// Token: 0x06004737 RID: 18231 RVA: 0x00175640 File Offset: 0x00173C40
		internal override void Append(ref Matrix3D matrix)
		{
			Vector3D scale = new Vector3D(this._cachedScaleXValue, this._cachedScaleYValue, this._cachedScaleZValue);
			if (this._cachedCenterXValue == 0.0 && this._cachedCenterYValue == 0.0 && this._cachedCenterZValue == 0.0)
			{
				matrix.Scale(scale);
				return;
			}
			matrix.ScaleAt(scale, new Point3D(this._cachedCenterXValue, this._cachedCenterYValue, this._cachedCenterZValue));
		}

		// Token: 0x06004738 RID: 18232 RVA: 0x001756BF File Offset: 0x00173CBF
		public new ScaleTransform3D Clone()
		{
			return (ScaleTransform3D)base.Clone();
		}

		// Token: 0x06004739 RID: 18233 RVA: 0x001756CC File Offset: 0x00173CCC
		public new ScaleTransform3D CloneCurrentValue()
		{
			return (ScaleTransform3D)base.CloneCurrentValue();
		}

		// Token: 0x0600473A RID: 18234 RVA: 0x001756D9 File Offset: 0x00173CD9
		private static void ScaleXPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ScaleTransform3D scaleTransform3D = (ScaleTransform3D)d;
			scaleTransform3D._cachedScaleXValue = (double)e.NewValue;
			scaleTransform3D.PropertyChanged(ScaleTransform3D.ScaleXProperty);
		}

		// Token: 0x0600473B RID: 18235 RVA: 0x001756FD File Offset: 0x00173CFD
		private static void ScaleYPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ScaleTransform3D scaleTransform3D = (ScaleTransform3D)d;
			scaleTransform3D._cachedScaleYValue = (double)e.NewValue;
			scaleTransform3D.PropertyChanged(ScaleTransform3D.ScaleYProperty);
		}

		// Token: 0x0600473C RID: 18236 RVA: 0x00175721 File Offset: 0x00173D21
		private static void ScaleZPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ScaleTransform3D scaleTransform3D = (ScaleTransform3D)d;
			scaleTransform3D._cachedScaleZValue = (double)e.NewValue;
			scaleTransform3D.PropertyChanged(ScaleTransform3D.ScaleZProperty);
		}

		// Token: 0x0600473D RID: 18237 RVA: 0x00175745 File Offset: 0x00173D45
		private static void CenterXPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ScaleTransform3D scaleTransform3D = (ScaleTransform3D)d;
			scaleTransform3D._cachedCenterXValue = (double)e.NewValue;
			scaleTransform3D.PropertyChanged(ScaleTransform3D.CenterXProperty);
		}

		// Token: 0x0600473E RID: 18238 RVA: 0x00175769 File Offset: 0x00173D69
		private static void CenterYPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ScaleTransform3D scaleTransform3D = (ScaleTransform3D)d;
			scaleTransform3D._cachedCenterYValue = (double)e.NewValue;
			scaleTransform3D.PropertyChanged(ScaleTransform3D.CenterYProperty);
		}

		// Token: 0x0600473F RID: 18239 RVA: 0x0017578D File Offset: 0x00173D8D
		private static void CenterZPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ScaleTransform3D scaleTransform3D = (ScaleTransform3D)d;
			scaleTransform3D._cachedCenterZValue = (double)e.NewValue;
			scaleTransform3D.PropertyChanged(ScaleTransform3D.CenterZProperty);
		}

		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x06004740 RID: 18240 RVA: 0x001757B1 File Offset: 0x00173DB1
		// (set) Token: 0x06004741 RID: 18241 RVA: 0x001757BF File Offset: 0x00173DBF
		public double ScaleX
		{
			get
			{
				base.ReadPreamble();
				return this._cachedScaleXValue;
			}
			set
			{
				base.SetValueInternal(ScaleTransform3D.ScaleXProperty, value);
			}
		}

		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x06004742 RID: 18242 RVA: 0x001757D2 File Offset: 0x00173DD2
		// (set) Token: 0x06004743 RID: 18243 RVA: 0x001757E0 File Offset: 0x00173DE0
		public double ScaleY
		{
			get
			{
				base.ReadPreamble();
				return this._cachedScaleYValue;
			}
			set
			{
				base.SetValueInternal(ScaleTransform3D.ScaleYProperty, value);
			}
		}

		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x06004744 RID: 18244 RVA: 0x001757F3 File Offset: 0x00173DF3
		// (set) Token: 0x06004745 RID: 18245 RVA: 0x00175801 File Offset: 0x00173E01
		public double ScaleZ
		{
			get
			{
				base.ReadPreamble();
				return this._cachedScaleZValue;
			}
			set
			{
				base.SetValueInternal(ScaleTransform3D.ScaleZProperty, value);
			}
		}

		// Token: 0x17000F45 RID: 3909
		// (get) Token: 0x06004746 RID: 18246 RVA: 0x00175814 File Offset: 0x00173E14
		// (set) Token: 0x06004747 RID: 18247 RVA: 0x00175822 File Offset: 0x00173E22
		public double CenterX
		{
			get
			{
				base.ReadPreamble();
				return this._cachedCenterXValue;
			}
			set
			{
				base.SetValueInternal(ScaleTransform3D.CenterXProperty, value);
			}
		}

		// Token: 0x17000F46 RID: 3910
		// (get) Token: 0x06004748 RID: 18248 RVA: 0x00175835 File Offset: 0x00173E35
		// (set) Token: 0x06004749 RID: 18249 RVA: 0x00175843 File Offset: 0x00173E43
		public double CenterY
		{
			get
			{
				base.ReadPreamble();
				return this._cachedCenterYValue;
			}
			set
			{
				base.SetValueInternal(ScaleTransform3D.CenterYProperty, value);
			}
		}

		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x0600474A RID: 18250 RVA: 0x00175856 File Offset: 0x00173E56
		// (set) Token: 0x0600474B RID: 18251 RVA: 0x00175864 File Offset: 0x00173E64
		public double CenterZ
		{
			get
			{
				base.ReadPreamble();
				return this._cachedCenterZValue;
			}
			set
			{
				base.SetValueInternal(ScaleTransform3D.CenterZProperty, value);
			}
		}

		// Token: 0x0600474C RID: 18252 RVA: 0x00175877 File Offset: 0x00173E77
		protected override Freezable CreateInstanceCore()
		{
			return new ScaleTransform3D();
		}

		// Token: 0x0600474D RID: 18253 RVA: 0x00175880 File Offset: 0x00173E80
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(ScaleTransform3D.ScaleXProperty, channel);
				DUCE.ResourceHandle animationResourceHandle2 = base.GetAnimationResourceHandle(ScaleTransform3D.ScaleYProperty, channel);
				DUCE.ResourceHandle animationResourceHandle3 = base.GetAnimationResourceHandle(ScaleTransform3D.ScaleZProperty, channel);
				DUCE.ResourceHandle animationResourceHandle4 = base.GetAnimationResourceHandle(ScaleTransform3D.CenterXProperty, channel);
				DUCE.ResourceHandle animationResourceHandle5 = base.GetAnimationResourceHandle(ScaleTransform3D.CenterYProperty, channel);
				DUCE.ResourceHandle animationResourceHandle6 = base.GetAnimationResourceHandle(ScaleTransform3D.CenterZProperty, channel);
				DUCE.MILCMD_SCALETRANSFORM3D milcmd_SCALETRANSFORM3D;
				milcmd_SCALETRANSFORM3D.Type = MILCMD.MilCmdScaleTransform3D;
				milcmd_SCALETRANSFORM3D.Handle = this._duceResource.GetHandle(channel);
				if (animationResourceHandle.IsNull)
				{
					milcmd_SCALETRANSFORM3D.scaleX = this.ScaleX;
				}
				milcmd_SCALETRANSFORM3D.hScaleXAnimations = animationResourceHandle;
				if (animationResourceHandle2.IsNull)
				{
					milcmd_SCALETRANSFORM3D.scaleY = this.ScaleY;
				}
				milcmd_SCALETRANSFORM3D.hScaleYAnimations = animationResourceHandle2;
				if (animationResourceHandle3.IsNull)
				{
					milcmd_SCALETRANSFORM3D.scaleZ = this.ScaleZ;
				}
				milcmd_SCALETRANSFORM3D.hScaleZAnimations = animationResourceHandle3;
				if (animationResourceHandle4.IsNull)
				{
					milcmd_SCALETRANSFORM3D.centerX = this.CenterX;
				}
				milcmd_SCALETRANSFORM3D.hCenterXAnimations = animationResourceHandle4;
				if (animationResourceHandle5.IsNull)
				{
					milcmd_SCALETRANSFORM3D.centerY = this.CenterY;
				}
				milcmd_SCALETRANSFORM3D.hCenterYAnimations = animationResourceHandle5;
				if (animationResourceHandle6.IsNull)
				{
					milcmd_SCALETRANSFORM3D.centerZ = this.CenterZ;
				}
				milcmd_SCALETRANSFORM3D.hCenterZAnimations = animationResourceHandle6;
				channel.SendCommand((byte*)(&milcmd_SCALETRANSFORM3D), sizeof(DUCE.MILCMD_SCALETRANSFORM3D));
			}
		}

		// Token: 0x0600474E RID: 18254 RVA: 0x001759DA File Offset: 0x00173FDA
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_SCALETRANSFORM3D))
			{
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x0600474F RID: 18255 RVA: 0x00175A08 File Offset: 0x00174008
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x06004750 RID: 18256 RVA: 0x00175A1F File Offset: 0x0017401F
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06004751 RID: 18257 RVA: 0x00175A2D File Offset: 0x0017402D
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06004752 RID: 18258 RVA: 0x00175A3A File Offset: 0x0017403A
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x06004753 RID: 18259 RVA: 0x00175A48 File Offset: 0x00174048
		static ScaleTransform3D()
		{
			Type typeFromHandle = typeof(ScaleTransform3D);
			ScaleTransform3D.ScaleXProperty = Animatable.RegisterProperty("ScaleX", typeof(double), typeFromHandle, 1.0, new PropertyChangedCallback(ScaleTransform3D.ScaleXPropertyChanged), null, true, null);
			ScaleTransform3D.ScaleYProperty = Animatable.RegisterProperty("ScaleY", typeof(double), typeFromHandle, 1.0, new PropertyChangedCallback(ScaleTransform3D.ScaleYPropertyChanged), null, true, null);
			ScaleTransform3D.ScaleZProperty = Animatable.RegisterProperty("ScaleZ", typeof(double), typeFromHandle, 1.0, new PropertyChangedCallback(ScaleTransform3D.ScaleZPropertyChanged), null, true, null);
			ScaleTransform3D.CenterXProperty = Animatable.RegisterProperty("CenterX", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(ScaleTransform3D.CenterXPropertyChanged), null, true, null);
			ScaleTransform3D.CenterYProperty = Animatable.RegisterProperty("CenterY", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(ScaleTransform3D.CenterYPropertyChanged), null, true, null);
			ScaleTransform3D.CenterZProperty = Animatable.RegisterProperty("CenterZ", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(ScaleTransform3D.CenterZPropertyChanged), null, true, null);
		}

		// Token: 0x04002CAC RID: 11436
		public static readonly DependencyProperty ScaleXProperty;

		// Token: 0x04002CAD RID: 11437
		public static readonly DependencyProperty ScaleYProperty;

		// Token: 0x04002CAE RID: 11438
		public static readonly DependencyProperty ScaleZProperty;

		// Token: 0x04002CAF RID: 11439
		public static readonly DependencyProperty CenterXProperty;

		// Token: 0x04002CB0 RID: 11440
		public static readonly DependencyProperty CenterYProperty;

		// Token: 0x04002CB1 RID: 11441
		public static readonly DependencyProperty CenterZProperty;

		// Token: 0x04002CB2 RID: 11442
		private double _cachedScaleXValue = 1.0;

		// Token: 0x04002CB3 RID: 11443
		private double _cachedScaleYValue = 1.0;

		// Token: 0x04002CB4 RID: 11444
		private double _cachedScaleZValue = 1.0;

		// Token: 0x04002CB5 RID: 11445
		private double _cachedCenterXValue;

		// Token: 0x04002CB6 RID: 11446
		private double _cachedCenterYValue;

		// Token: 0x04002CB7 RID: 11447
		private double _cachedCenterZValue;

		// Token: 0x04002CB8 RID: 11448
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002CB9 RID: 11449
		internal const double c_ScaleX = 1.0;

		// Token: 0x04002CBA RID: 11450
		internal const double c_ScaleY = 1.0;

		// Token: 0x04002CBB RID: 11451
		internal const double c_ScaleZ = 1.0;

		// Token: 0x04002CBC RID: 11452
		internal const double c_CenterX = 0.0;

		// Token: 0x04002CBD RID: 11453
		internal const double c_CenterY = 0.0;

		// Token: 0x04002CBE RID: 11454
		internal const double c_CenterZ = 0.0;
	}
}
