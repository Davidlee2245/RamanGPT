using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Media3D
{
	// Token: 0x0200072F RID: 1839
	public sealed class SpotLight : PointLightBase
	{
		// Token: 0x0600476A RID: 18282 RVA: 0x00175F24 File Offset: 0x00174524
		public SpotLight(Color diffuseColor, Point3D position, Vector3D direction, double outerConeAngle, double innerConeAngle) : this()
		{
			base.Color = diffuseColor;
			base.Position = position;
			this.Direction = direction;
			this.OuterConeAngle = outerConeAngle;
			this.InnerConeAngle = innerConeAngle;
		}

		// Token: 0x0600476B RID: 18283 RVA: 0x001744E7 File Offset: 0x00172AE7
		public SpotLight()
		{
		}

		// Token: 0x0600476C RID: 18284 RVA: 0x00175F51 File Offset: 0x00174551
		public new SpotLight Clone()
		{
			return (SpotLight)base.Clone();
		}

		// Token: 0x0600476D RID: 18285 RVA: 0x00175F5E File Offset: 0x0017455E
		public new SpotLight CloneCurrentValue()
		{
			return (SpotLight)base.CloneCurrentValue();
		}

		// Token: 0x0600476E RID: 18286 RVA: 0x00175F6B File Offset: 0x0017456B
		private static void DirectionPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((SpotLight)d).PropertyChanged(SpotLight.DirectionProperty);
		}

		// Token: 0x0600476F RID: 18287 RVA: 0x00175F7D File Offset: 0x0017457D
		private static void OuterConeAnglePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((SpotLight)d).PropertyChanged(SpotLight.OuterConeAngleProperty);
		}

		// Token: 0x06004770 RID: 18288 RVA: 0x00175F8F File Offset: 0x0017458F
		private static void InnerConeAnglePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((SpotLight)d).PropertyChanged(SpotLight.InnerConeAngleProperty);
		}

		// Token: 0x17000F4C RID: 3916
		// (get) Token: 0x06004771 RID: 18289 RVA: 0x00175FA1 File Offset: 0x001745A1
		// (set) Token: 0x06004772 RID: 18290 RVA: 0x00175FB3 File Offset: 0x001745B3
		public Vector3D Direction
		{
			get
			{
				return (Vector3D)base.GetValue(SpotLight.DirectionProperty);
			}
			set
			{
				base.SetValueInternal(SpotLight.DirectionProperty, value);
			}
		}

		// Token: 0x17000F4D RID: 3917
		// (get) Token: 0x06004773 RID: 18291 RVA: 0x00175FC6 File Offset: 0x001745C6
		// (set) Token: 0x06004774 RID: 18292 RVA: 0x00175FD8 File Offset: 0x001745D8
		public double OuterConeAngle
		{
			get
			{
				return (double)base.GetValue(SpotLight.OuterConeAngleProperty);
			}
			set
			{
				base.SetValueInternal(SpotLight.OuterConeAngleProperty, value);
			}
		}

		// Token: 0x17000F4E RID: 3918
		// (get) Token: 0x06004775 RID: 18293 RVA: 0x00175FEB File Offset: 0x001745EB
		// (set) Token: 0x06004776 RID: 18294 RVA: 0x00175FFD File Offset: 0x001745FD
		public double InnerConeAngle
		{
			get
			{
				return (double)base.GetValue(SpotLight.InnerConeAngleProperty);
			}
			set
			{
				base.SetValueInternal(SpotLight.InnerConeAngleProperty, value);
			}
		}

		// Token: 0x06004777 RID: 18295 RVA: 0x00176010 File Offset: 0x00174610
		protected override Freezable CreateInstanceCore()
		{
			return new SpotLight();
		}

		// Token: 0x06004778 RID: 18296 RVA: 0x00176018 File Offset: 0x00174618
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				Transform3D transform = base.Transform;
				DUCE.ResourceHandle htransform;
				if (transform == null || transform == Transform3D.Identity)
				{
					htransform = DUCE.ResourceHandle.Null;
				}
				else
				{
					htransform = ((DUCE.IResource)transform).GetHandle(channel);
				}
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(Light.ColorProperty, channel);
				DUCE.ResourceHandle animationResourceHandle2 = base.GetAnimationResourceHandle(PointLightBase.PositionProperty, channel);
				DUCE.ResourceHandle animationResourceHandle3 = base.GetAnimationResourceHandle(PointLightBase.RangeProperty, channel);
				DUCE.ResourceHandle animationResourceHandle4 = base.GetAnimationResourceHandle(PointLightBase.ConstantAttenuationProperty, channel);
				DUCE.ResourceHandle animationResourceHandle5 = base.GetAnimationResourceHandle(PointLightBase.LinearAttenuationProperty, channel);
				DUCE.ResourceHandle animationResourceHandle6 = base.GetAnimationResourceHandle(PointLightBase.QuadraticAttenuationProperty, channel);
				DUCE.ResourceHandle animationResourceHandle7 = base.GetAnimationResourceHandle(SpotLight.DirectionProperty, channel);
				DUCE.ResourceHandle animationResourceHandle8 = base.GetAnimationResourceHandle(SpotLight.OuterConeAngleProperty, channel);
				DUCE.ResourceHandle animationResourceHandle9 = base.GetAnimationResourceHandle(SpotLight.InnerConeAngleProperty, channel);
				DUCE.MILCMD_SPOTLIGHT milcmd_SPOTLIGHT;
				milcmd_SPOTLIGHT.Type = MILCMD.MilCmdSpotLight;
				milcmd_SPOTLIGHT.Handle = this._duceResource.GetHandle(channel);
				milcmd_SPOTLIGHT.htransform = htransform;
				if (animationResourceHandle.IsNull)
				{
					milcmd_SPOTLIGHT.color = CompositionResourceManager.ColorToMilColorF(base.Color);
				}
				milcmd_SPOTLIGHT.hColorAnimations = animationResourceHandle;
				if (animationResourceHandle2.IsNull)
				{
					milcmd_SPOTLIGHT.position = CompositionResourceManager.Point3DToMilPoint3F(base.Position);
				}
				milcmd_SPOTLIGHT.hPositionAnimations = animationResourceHandle2;
				if (animationResourceHandle3.IsNull)
				{
					milcmd_SPOTLIGHT.range = base.Range;
				}
				milcmd_SPOTLIGHT.hRangeAnimations = animationResourceHandle3;
				if (animationResourceHandle4.IsNull)
				{
					milcmd_SPOTLIGHT.constantAttenuation = base.ConstantAttenuation;
				}
				milcmd_SPOTLIGHT.hConstantAttenuationAnimations = animationResourceHandle4;
				if (animationResourceHandle5.IsNull)
				{
					milcmd_SPOTLIGHT.linearAttenuation = base.LinearAttenuation;
				}
				milcmd_SPOTLIGHT.hLinearAttenuationAnimations = animationResourceHandle5;
				if (animationResourceHandle6.IsNull)
				{
					milcmd_SPOTLIGHT.quadraticAttenuation = base.QuadraticAttenuation;
				}
				milcmd_SPOTLIGHT.hQuadraticAttenuationAnimations = animationResourceHandle6;
				if (animationResourceHandle7.IsNull)
				{
					milcmd_SPOTLIGHT.direction = CompositionResourceManager.Vector3DToMilPoint3F(this.Direction);
				}
				milcmd_SPOTLIGHT.hDirectionAnimations = animationResourceHandle7;
				if (animationResourceHandle8.IsNull)
				{
					milcmd_SPOTLIGHT.outerConeAngle = this.OuterConeAngle;
				}
				milcmd_SPOTLIGHT.hOuterConeAngleAnimations = animationResourceHandle8;
				if (animationResourceHandle9.IsNull)
				{
					milcmd_SPOTLIGHT.innerConeAngle = this.InnerConeAngle;
				}
				milcmd_SPOTLIGHT.hInnerConeAngleAnimations = animationResourceHandle9;
				channel.SendCommand((byte*)(&milcmd_SPOTLIGHT), sizeof(DUCE.MILCMD_SPOTLIGHT));
			}
		}

		// Token: 0x06004779 RID: 18297 RVA: 0x00176238 File Offset: 0x00174838
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_SPOTLIGHT))
			{
				Transform3D transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).AddRefOnChannel(channel);
				}
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x0600477A RID: 18298 RVA: 0x00176284 File Offset: 0x00174884
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				Transform3D transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).ReleaseOnChannel(channel);
				}
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x0600477B RID: 18299 RVA: 0x001762B7 File Offset: 0x001748B7
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x0600477C RID: 18300 RVA: 0x001762C5 File Offset: 0x001748C5
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x0600477D RID: 18301 RVA: 0x001762D2 File Offset: 0x001748D2
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x0600477E RID: 18302 RVA: 0x001762E0 File Offset: 0x001748E0
		static SpotLight()
		{
			Type typeFromHandle = typeof(SpotLight);
			SpotLight.DirectionProperty = Animatable.RegisterProperty("Direction", typeof(Vector3D), typeFromHandle, new Vector3D(0.0, 0.0, -1.0), new PropertyChangedCallback(SpotLight.DirectionPropertyChanged), null, true, null);
			SpotLight.OuterConeAngleProperty = Animatable.RegisterProperty("OuterConeAngle", typeof(double), typeFromHandle, 90.0, new PropertyChangedCallback(SpotLight.OuterConeAnglePropertyChanged), null, true, null);
			SpotLight.InnerConeAngleProperty = Animatable.RegisterProperty("InnerConeAngle", typeof(double), typeFromHandle, 180.0, new PropertyChangedCallback(SpotLight.InnerConeAnglePropertyChanged), null, true, null);
		}

		// Token: 0x04002CD9 RID: 11481
		public static readonly DependencyProperty DirectionProperty;

		// Token: 0x04002CDA RID: 11482
		public static readonly DependencyProperty OuterConeAngleProperty;

		// Token: 0x04002CDB RID: 11483
		public static readonly DependencyProperty InnerConeAngleProperty;

		// Token: 0x04002CDC RID: 11484
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002CDD RID: 11485
		internal static Vector3D s_Direction = new Vector3D(0.0, 0.0, -1.0);

		// Token: 0x04002CDE RID: 11486
		internal const double c_OuterConeAngle = 90.0;

		// Token: 0x04002CDF RID: 11487
		internal const double c_InnerConeAngle = 180.0;
	}
}
