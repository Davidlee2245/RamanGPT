using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000393 RID: 915
	public sealed class QuaternionRotation3D : Rotation3D
	{
		// Token: 0x060025E7 RID: 9703 RVA: 0x00109501 File Offset: 0x00107B01
		public QuaternionRotation3D()
		{
		}

		// Token: 0x060025E8 RID: 9704 RVA: 0x00109514 File Offset: 0x00107B14
		public QuaternionRotation3D(Quaternion quaternion)
		{
			this.Quaternion = quaternion;
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x060025E9 RID: 9705 RVA: 0x0010952E File Offset: 0x00107B2E
		internal override Quaternion InternalQuaternion
		{
			get
			{
				return this._cachedQuaternionValue;
			}
		}

		// Token: 0x060025EA RID: 9706 RVA: 0x00109536 File Offset: 0x00107B36
		public new QuaternionRotation3D Clone()
		{
			return (QuaternionRotation3D)base.Clone();
		}

		// Token: 0x060025EB RID: 9707 RVA: 0x00109543 File Offset: 0x00107B43
		public new QuaternionRotation3D CloneCurrentValue()
		{
			return (QuaternionRotation3D)base.CloneCurrentValue();
		}

		// Token: 0x060025EC RID: 9708 RVA: 0x00109550 File Offset: 0x00107B50
		private static void QuaternionPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			QuaternionRotation3D quaternionRotation3D = (QuaternionRotation3D)d;
			quaternionRotation3D._cachedQuaternionValue = (Quaternion)e.NewValue;
			quaternionRotation3D.PropertyChanged(QuaternionRotation3D.QuaternionProperty);
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x060025ED RID: 9709 RVA: 0x00109574 File Offset: 0x00107B74
		// (set) Token: 0x060025EE RID: 9710 RVA: 0x00109582 File Offset: 0x00107B82
		public Quaternion Quaternion
		{
			get
			{
				base.ReadPreamble();
				return this._cachedQuaternionValue;
			}
			set
			{
				base.SetValueInternal(QuaternionRotation3D.QuaternionProperty, value);
			}
		}

		// Token: 0x060025EF RID: 9711 RVA: 0x00109595 File Offset: 0x00107B95
		protected override Freezable CreateInstanceCore()
		{
			return new QuaternionRotation3D();
		}

		// Token: 0x060025F0 RID: 9712 RVA: 0x0010959C File Offset: 0x00107B9C
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(QuaternionRotation3D.QuaternionProperty, channel);
				DUCE.MILCMD_QUATERNIONROTATION3D milcmd_QUATERNIONROTATION3D;
				milcmd_QUATERNIONROTATION3D.Type = MILCMD.MilCmdQuaternionRotation3D;
				milcmd_QUATERNIONROTATION3D.Handle = this._duceResource.GetHandle(channel);
				if (animationResourceHandle.IsNull)
				{
					milcmd_QUATERNIONROTATION3D.quaternion = CompositionResourceManager.QuaternionToMilQuaternionF(this.Quaternion);
				}
				milcmd_QUATERNIONROTATION3D.hQuaternionAnimations = animationResourceHandle;
				channel.SendCommand((byte*)(&milcmd_QUATERNIONROTATION3D), sizeof(DUCE.MILCMD_QUATERNIONROTATION3D));
			}
		}

		// Token: 0x060025F1 RID: 9713 RVA: 0x0010961D File Offset: 0x00107C1D
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_QUATERNIONROTATION3D))
			{
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060025F2 RID: 9714 RVA: 0x0010964A File Offset: 0x00107C4A
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x060025F3 RID: 9715 RVA: 0x00109661 File Offset: 0x00107C61
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060025F4 RID: 9716 RVA: 0x0010966F File Offset: 0x00107C6F
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x060025F5 RID: 9717 RVA: 0x0010967C File Offset: 0x00107C7C
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x060025F6 RID: 9718 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x060025F7 RID: 9719 RVA: 0x0010968C File Offset: 0x00107C8C
		static QuaternionRotation3D()
		{
			Type typeFromHandle = typeof(QuaternionRotation3D);
			QuaternionRotation3D.QuaternionProperty = Animatable.RegisterProperty("Quaternion", typeof(Quaternion), typeFromHandle, Quaternion.Identity, new PropertyChangedCallback(QuaternionRotation3D.QuaternionPropertyChanged), null, true, null);
		}

		// Token: 0x04001BCC RID: 7116
		public static readonly DependencyProperty QuaternionProperty;

		// Token: 0x04001BCD RID: 7117
		private Quaternion _cachedQuaternionValue = Quaternion.Identity;

		// Token: 0x04001BCE RID: 7118
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04001BCF RID: 7119
		internal static Quaternion s_Quaternion = Quaternion.Identity;
	}
}
