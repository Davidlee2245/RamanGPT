using System;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Effects
{
	// Token: 0x020008AF RID: 2223
	internal sealed class ImplicitInputBrush : Brush
	{
		// Token: 0x060057D1 RID: 22481 RVA: 0x001A754B File Offset: 0x001A5B4B
		public new ImplicitInputBrush Clone()
		{
			return (ImplicitInputBrush)base.Clone();
		}

		// Token: 0x060057D2 RID: 22482 RVA: 0x001A7558 File Offset: 0x001A5B58
		public new ImplicitInputBrush CloneCurrentValue()
		{
			return (ImplicitInputBrush)base.CloneCurrentValue();
		}

		// Token: 0x060057D3 RID: 22483 RVA: 0x001A7565 File Offset: 0x001A5B65
		protected override Freezable CreateInstanceCore()
		{
			return new ImplicitInputBrush();
		}

		// Token: 0x060057D4 RID: 22484 RVA: 0x001A756C File Offset: 0x001A5B6C
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				Transform transform = base.Transform;
				Transform relativeTransform = base.RelativeTransform;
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
				DUCE.MILCMD_IMPLICITINPUTBRUSH milcmd_IMPLICITINPUTBRUSH;
				milcmd_IMPLICITINPUTBRUSH.Type = MILCMD.MilCmdImplicitInputBrush;
				milcmd_IMPLICITINPUTBRUSH.Handle = this._duceResource.GetHandle(channel);
				if (animationResourceHandle.IsNull)
				{
					milcmd_IMPLICITINPUTBRUSH.Opacity = base.Opacity;
				}
				milcmd_IMPLICITINPUTBRUSH.hOpacityAnimations = animationResourceHandle;
				milcmd_IMPLICITINPUTBRUSH.hTransform = hTransform;
				milcmd_IMPLICITINPUTBRUSH.hRelativeTransform = hRelativeTransform;
				channel.SendCommand((byte*)(&milcmd_IMPLICITINPUTBRUSH), sizeof(DUCE.MILCMD_IMPLICITINPUTBRUSH));
			}
		}

		// Token: 0x060057D5 RID: 22485 RVA: 0x001A7644 File Offset: 0x001A5C44
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_IMPLICITINPUTBRUSH))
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

		// Token: 0x060057D6 RID: 22486 RVA: 0x001A76A4 File Offset: 0x001A5CA4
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

		// Token: 0x060057D7 RID: 22487 RVA: 0x001A76E8 File Offset: 0x001A5CE8
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060057D8 RID: 22488 RVA: 0x001A76F6 File Offset: 0x001A5CF6
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x060057D9 RID: 22489 RVA: 0x001A7703 File Offset: 0x001A5D03
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x040030AE RID: 12462
		internal DUCE.MultiChannelResource _duceResource;
	}
}
