using System;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020006FA RID: 1786
	public sealed class AmbientLight : Light
	{
		// Token: 0x060044EF RID: 17647 RVA: 0x0016ED84 File Offset: 0x0016D384
		public AmbientLight() : this(Colors.White)
		{
		}

		// Token: 0x060044F0 RID: 17648 RVA: 0x0016ED91 File Offset: 0x0016D391
		public AmbientLight(Color ambientColor)
		{
			base.Color = ambientColor;
		}

		// Token: 0x060044F1 RID: 17649 RVA: 0x0016EDA0 File Offset: 0x0016D3A0
		public new AmbientLight Clone()
		{
			return (AmbientLight)base.Clone();
		}

		// Token: 0x060044F2 RID: 17650 RVA: 0x0016EDAD File Offset: 0x0016D3AD
		public new AmbientLight CloneCurrentValue()
		{
			return (AmbientLight)base.CloneCurrentValue();
		}

		// Token: 0x060044F3 RID: 17651 RVA: 0x0016EDBA File Offset: 0x0016D3BA
		protected override Freezable CreateInstanceCore()
		{
			return new AmbientLight();
		}

		// Token: 0x060044F4 RID: 17652 RVA: 0x0016EDC4 File Offset: 0x0016D3C4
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
				DUCE.MILCMD_AMBIENTLIGHT milcmd_AMBIENTLIGHT;
				milcmd_AMBIENTLIGHT.Type = MILCMD.MilCmdAmbientLight;
				milcmd_AMBIENTLIGHT.Handle = this._duceResource.GetHandle(channel);
				milcmd_AMBIENTLIGHT.htransform = htransform;
				if (animationResourceHandle.IsNull)
				{
					milcmd_AMBIENTLIGHT.color = CompositionResourceManager.ColorToMilColorF(base.Color);
				}
				milcmd_AMBIENTLIGHT.hColorAnimations = animationResourceHandle;
				channel.SendCommand((byte*)(&milcmd_AMBIENTLIGHT), sizeof(DUCE.MILCMD_AMBIENTLIGHT));
			}
		}

		// Token: 0x060044F5 RID: 17653 RVA: 0x0016EE74 File Offset: 0x0016D474
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_AMBIENTLIGHT))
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

		// Token: 0x060044F6 RID: 17654 RVA: 0x0016EEC0 File Offset: 0x0016D4C0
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

		// Token: 0x060044F7 RID: 17655 RVA: 0x0016EEF3 File Offset: 0x0016D4F3
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060044F8 RID: 17656 RVA: 0x0016EF01 File Offset: 0x0016D501
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x060044F9 RID: 17657 RVA: 0x0016EF0E File Offset: 0x0016D50E
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x17000EDE RID: 3806
		// (get) Token: 0x060044FA RID: 17658 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x04002BBC RID: 11196
		internal DUCE.MultiChannelResource _duceResource;
	}
}
