using System;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000722 RID: 1826
	public sealed class PointLight : PointLightBase
	{
		// Token: 0x060046D4 RID: 18132 RVA: 0x001744E7 File Offset: 0x00172AE7
		public PointLight()
		{
		}

		// Token: 0x060046D5 RID: 18133 RVA: 0x001744EF File Offset: 0x00172AEF
		public PointLight(Color diffuseColor, Point3D position) : this()
		{
			base.Color = diffuseColor;
			base.Position = position;
		}

		// Token: 0x060046D6 RID: 18134 RVA: 0x00174505 File Offset: 0x00172B05
		public new PointLight Clone()
		{
			return (PointLight)base.Clone();
		}

		// Token: 0x060046D7 RID: 18135 RVA: 0x00174512 File Offset: 0x00172B12
		public new PointLight CloneCurrentValue()
		{
			return (PointLight)base.CloneCurrentValue();
		}

		// Token: 0x060046D8 RID: 18136 RVA: 0x0017451F File Offset: 0x00172B1F
		protected override Freezable CreateInstanceCore()
		{
			return new PointLight();
		}

		// Token: 0x060046D9 RID: 18137 RVA: 0x00174528 File Offset: 0x00172B28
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
				DUCE.MILCMD_POINTLIGHT milcmd_POINTLIGHT;
				milcmd_POINTLIGHT.Type = MILCMD.MilCmdPointLight;
				milcmd_POINTLIGHT.Handle = this._duceResource.GetHandle(channel);
				milcmd_POINTLIGHT.htransform = htransform;
				if (animationResourceHandle.IsNull)
				{
					milcmd_POINTLIGHT.color = CompositionResourceManager.ColorToMilColorF(base.Color);
				}
				milcmd_POINTLIGHT.hColorAnimations = animationResourceHandle;
				if (animationResourceHandle2.IsNull)
				{
					milcmd_POINTLIGHT.position = CompositionResourceManager.Point3DToMilPoint3F(base.Position);
				}
				milcmd_POINTLIGHT.hPositionAnimations = animationResourceHandle2;
				if (animationResourceHandle3.IsNull)
				{
					milcmd_POINTLIGHT.range = base.Range;
				}
				milcmd_POINTLIGHT.hRangeAnimations = animationResourceHandle3;
				if (animationResourceHandle4.IsNull)
				{
					milcmd_POINTLIGHT.constantAttenuation = base.ConstantAttenuation;
				}
				milcmd_POINTLIGHT.hConstantAttenuationAnimations = animationResourceHandle4;
				if (animationResourceHandle5.IsNull)
				{
					milcmd_POINTLIGHT.linearAttenuation = base.LinearAttenuation;
				}
				milcmd_POINTLIGHT.hLinearAttenuationAnimations = animationResourceHandle5;
				if (animationResourceHandle6.IsNull)
				{
					milcmd_POINTLIGHT.quadraticAttenuation = base.QuadraticAttenuation;
				}
				milcmd_POINTLIGHT.hQuadraticAttenuationAnimations = animationResourceHandle6;
				channel.SendCommand((byte*)(&milcmd_POINTLIGHT), sizeof(DUCE.MILCMD_POINTLIGHT));
			}
		}

		// Token: 0x060046DA RID: 18138 RVA: 0x001746BC File Offset: 0x00172CBC
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_POINTLIGHT))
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

		// Token: 0x060046DB RID: 18139 RVA: 0x00174708 File Offset: 0x00172D08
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

		// Token: 0x060046DC RID: 18140 RVA: 0x0017473B File Offset: 0x00172D3B
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060046DD RID: 18141 RVA: 0x00174749 File Offset: 0x00172D49
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x060046DE RID: 18142 RVA: 0x00174756 File Offset: 0x00172D56
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x04002C69 RID: 11369
		internal DUCE.MultiChannelResource _duceResource;
	}
}
