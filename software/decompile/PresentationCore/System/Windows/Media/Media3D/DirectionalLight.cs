using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000705 RID: 1797
	public sealed class DirectionalLight : Light
	{
		// Token: 0x06004560 RID: 17760 RVA: 0x0016FA91 File Offset: 0x0016E091
		public DirectionalLight()
		{
		}

		// Token: 0x06004561 RID: 17761 RVA: 0x0016FA99 File Offset: 0x0016E099
		public DirectionalLight(Color diffuseColor, Vector3D direction)
		{
			base.Color = diffuseColor;
			this.Direction = direction;
		}

		// Token: 0x06004562 RID: 17762 RVA: 0x0016FAAF File Offset: 0x0016E0AF
		public new DirectionalLight Clone()
		{
			return (DirectionalLight)base.Clone();
		}

		// Token: 0x06004563 RID: 17763 RVA: 0x0016FABC File Offset: 0x0016E0BC
		public new DirectionalLight CloneCurrentValue()
		{
			return (DirectionalLight)base.CloneCurrentValue();
		}

		// Token: 0x06004564 RID: 17764 RVA: 0x0016FAC9 File Offset: 0x0016E0C9
		private static void DirectionPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((DirectionalLight)d).PropertyChanged(DirectionalLight.DirectionProperty);
		}

		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x06004565 RID: 17765 RVA: 0x0016FADB File Offset: 0x0016E0DB
		// (set) Token: 0x06004566 RID: 17766 RVA: 0x0016FAED File Offset: 0x0016E0ED
		public Vector3D Direction
		{
			get
			{
				return (Vector3D)base.GetValue(DirectionalLight.DirectionProperty);
			}
			set
			{
				base.SetValueInternal(DirectionalLight.DirectionProperty, value);
			}
		}

		// Token: 0x06004567 RID: 17767 RVA: 0x0016FB00 File Offset: 0x0016E100
		protected override Freezable CreateInstanceCore()
		{
			return new DirectionalLight();
		}

		// Token: 0x06004568 RID: 17768 RVA: 0x0016FB08 File Offset: 0x0016E108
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
				DUCE.ResourceHandle animationResourceHandle2 = base.GetAnimationResourceHandle(DirectionalLight.DirectionProperty, channel);
				DUCE.MILCMD_DIRECTIONALLIGHT milcmd_DIRECTIONALLIGHT;
				milcmd_DIRECTIONALLIGHT.Type = MILCMD.MilCmdDirectionalLight;
				milcmd_DIRECTIONALLIGHT.Handle = this._duceResource.GetHandle(channel);
				milcmd_DIRECTIONALLIGHT.htransform = htransform;
				if (animationResourceHandle.IsNull)
				{
					milcmd_DIRECTIONALLIGHT.color = CompositionResourceManager.ColorToMilColorF(base.Color);
				}
				milcmd_DIRECTIONALLIGHT.hColorAnimations = animationResourceHandle;
				if (animationResourceHandle2.IsNull)
				{
					milcmd_DIRECTIONALLIGHT.direction = CompositionResourceManager.Vector3DToMilPoint3F(this.Direction);
				}
				milcmd_DIRECTIONALLIGHT.hDirectionAnimations = animationResourceHandle2;
				channel.SendCommand((byte*)(&milcmd_DIRECTIONALLIGHT), sizeof(DUCE.MILCMD_DIRECTIONALLIGHT));
			}
		}

		// Token: 0x06004569 RID: 17769 RVA: 0x0016FBE8 File Offset: 0x0016E1E8
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_DIRECTIONALLIGHT))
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

		// Token: 0x0600456A RID: 17770 RVA: 0x0016FC34 File Offset: 0x0016E234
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

		// Token: 0x0600456B RID: 17771 RVA: 0x0016FC67 File Offset: 0x0016E267
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x0600456C RID: 17772 RVA: 0x0016FC75 File Offset: 0x0016E275
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x0600456D RID: 17773 RVA: 0x0016FC82 File Offset: 0x0016E282
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x0600456E RID: 17774 RVA: 0x0016FC90 File Offset: 0x0016E290
		static DirectionalLight()
		{
			Type typeFromHandle = typeof(DirectionalLight);
			DirectionalLight.DirectionProperty = Animatable.RegisterProperty("Direction", typeof(Vector3D), typeFromHandle, new Vector3D(0.0, 0.0, -1.0), new PropertyChangedCallback(DirectionalLight.DirectionPropertyChanged), null, true, null);
		}

		// Token: 0x04002BE3 RID: 11235
		public static readonly DependencyProperty DirectionProperty;

		// Token: 0x04002BE4 RID: 11236
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002BE5 RID: 11237
		internal static Vector3D s_Direction = new Vector3D(0.0, 0.0, -1.0);
	}
}
