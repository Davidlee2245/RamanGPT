using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020006FE RID: 1790
	public sealed class AxisAngleRotation3D : Rotation3D
	{
		// Token: 0x0600451F RID: 17695 RVA: 0x0016F26C File Offset: 0x0016D86C
		public AxisAngleRotation3D()
		{
		}

		// Token: 0x06004520 RID: 17696 RVA: 0x0016F27F File Offset: 0x0016D87F
		public AxisAngleRotation3D(Vector3D axis, double angle)
		{
			this.Axis = axis;
			this.Angle = angle;
		}

		// Token: 0x17000EE3 RID: 3811
		// (get) Token: 0x06004521 RID: 17697 RVA: 0x0016F2A0 File Offset: 0x0016D8A0
		internal override Quaternion InternalQuaternion
		{
			get
			{
				if (this._cachedQuaternionValue == AxisAngleRotation3D.c_dirtyQuaternion)
				{
					Vector3D axis = this.Axis;
					if (axis.LengthSquared > 1.1754943508222875E-38)
					{
						this._cachedQuaternionValue = new Quaternion(axis, this.Angle);
					}
					else
					{
						this._cachedQuaternionValue = Quaternion.Identity;
					}
				}
				return this._cachedQuaternionValue;
			}
		}

		// Token: 0x06004522 RID: 17698 RVA: 0x0016F2FD File Offset: 0x0016D8FD
		internal void AxisPropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			this._cachedQuaternionValue = AxisAngleRotation3D.c_dirtyQuaternion;
		}

		// Token: 0x06004523 RID: 17699 RVA: 0x0016F2FD File Offset: 0x0016D8FD
		internal void AnglePropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			this._cachedQuaternionValue = AxisAngleRotation3D.c_dirtyQuaternion;
		}

		// Token: 0x06004524 RID: 17700 RVA: 0x0016F30A File Offset: 0x0016D90A
		public new AxisAngleRotation3D Clone()
		{
			return (AxisAngleRotation3D)base.Clone();
		}

		// Token: 0x06004525 RID: 17701 RVA: 0x0016F317 File Offset: 0x0016D917
		public new AxisAngleRotation3D CloneCurrentValue()
		{
			return (AxisAngleRotation3D)base.CloneCurrentValue();
		}

		// Token: 0x06004526 RID: 17702 RVA: 0x0016F324 File Offset: 0x0016D924
		private static void AxisPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			AxisAngleRotation3D axisAngleRotation3D = (AxisAngleRotation3D)d;
			axisAngleRotation3D.AxisPropertyChangedHook(e);
			axisAngleRotation3D.PropertyChanged(AxisAngleRotation3D.AxisProperty);
		}

		// Token: 0x06004527 RID: 17703 RVA: 0x0016F33D File Offset: 0x0016D93D
		private static void AnglePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			AxisAngleRotation3D axisAngleRotation3D = (AxisAngleRotation3D)d;
			axisAngleRotation3D.AnglePropertyChangedHook(e);
			axisAngleRotation3D.PropertyChanged(AxisAngleRotation3D.AngleProperty);
		}

		// Token: 0x17000EE4 RID: 3812
		// (get) Token: 0x06004528 RID: 17704 RVA: 0x0016F356 File Offset: 0x0016D956
		// (set) Token: 0x06004529 RID: 17705 RVA: 0x0016F368 File Offset: 0x0016D968
		public Vector3D Axis
		{
			get
			{
				return (Vector3D)base.GetValue(AxisAngleRotation3D.AxisProperty);
			}
			set
			{
				base.SetValueInternal(AxisAngleRotation3D.AxisProperty, value);
			}
		}

		// Token: 0x17000EE5 RID: 3813
		// (get) Token: 0x0600452A RID: 17706 RVA: 0x0016F37B File Offset: 0x0016D97B
		// (set) Token: 0x0600452B RID: 17707 RVA: 0x0016F38D File Offset: 0x0016D98D
		public double Angle
		{
			get
			{
				return (double)base.GetValue(AxisAngleRotation3D.AngleProperty);
			}
			set
			{
				base.SetValueInternal(AxisAngleRotation3D.AngleProperty, value);
			}
		}

		// Token: 0x0600452C RID: 17708 RVA: 0x0016F3A0 File Offset: 0x0016D9A0
		protected override Freezable CreateInstanceCore()
		{
			return new AxisAngleRotation3D();
		}

		// Token: 0x0600452D RID: 17709 RVA: 0x0016F3A8 File Offset: 0x0016D9A8
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(AxisAngleRotation3D.AxisProperty, channel);
				DUCE.ResourceHandle animationResourceHandle2 = base.GetAnimationResourceHandle(AxisAngleRotation3D.AngleProperty, channel);
				DUCE.MILCMD_AXISANGLEROTATION3D milcmd_AXISANGLEROTATION3D;
				milcmd_AXISANGLEROTATION3D.Type = MILCMD.MilCmdAxisAngleRotation3D;
				milcmd_AXISANGLEROTATION3D.Handle = this._duceResource.GetHandle(channel);
				if (animationResourceHandle.IsNull)
				{
					milcmd_AXISANGLEROTATION3D.axis = CompositionResourceManager.Vector3DToMilPoint3F(this.Axis);
				}
				milcmd_AXISANGLEROTATION3D.hAxisAnimations = animationResourceHandle;
				if (animationResourceHandle2.IsNull)
				{
					milcmd_AXISANGLEROTATION3D.angle = this.Angle;
				}
				milcmd_AXISANGLEROTATION3D.hAngleAnimations = animationResourceHandle2;
				channel.SendCommand((byte*)(&milcmd_AXISANGLEROTATION3D), sizeof(DUCE.MILCMD_AXISANGLEROTATION3D));
			}
		}

		// Token: 0x0600452E RID: 17710 RVA: 0x0016F457 File Offset: 0x0016DA57
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_AXISANGLEROTATION3D))
			{
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x0600452F RID: 17711 RVA: 0x0016F484 File Offset: 0x0016DA84
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x06004530 RID: 17712 RVA: 0x0016F49B File Offset: 0x0016DA9B
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06004531 RID: 17713 RVA: 0x0016F4A9 File Offset: 0x0016DAA9
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06004532 RID: 17714 RVA: 0x0016F4B6 File Offset: 0x0016DAB6
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x06004533 RID: 17715 RVA: 0x0016F4C4 File Offset: 0x0016DAC4
		static AxisAngleRotation3D()
		{
			Type typeFromHandle = typeof(AxisAngleRotation3D);
			AxisAngleRotation3D.AxisProperty = Animatable.RegisterProperty("Axis", typeof(Vector3D), typeFromHandle, new Vector3D(0.0, 1.0, 0.0), new PropertyChangedCallback(AxisAngleRotation3D.AxisPropertyChanged), null, true, null);
			AxisAngleRotation3D.AngleProperty = Animatable.RegisterProperty("Angle", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(AxisAngleRotation3D.AnglePropertyChanged), null, true, null);
		}

		// Token: 0x04002BC6 RID: 11206
		private Quaternion _cachedQuaternionValue = AxisAngleRotation3D.c_dirtyQuaternion;

		// Token: 0x04002BC7 RID: 11207
		internal static readonly Quaternion c_dirtyQuaternion = new Quaternion(2.718281828459045, 3.141592653589793, 8.539734222673566, 55.0);

		// Token: 0x04002BC8 RID: 11208
		public static readonly DependencyProperty AxisProperty;

		// Token: 0x04002BC9 RID: 11209
		public static readonly DependencyProperty AngleProperty;

		// Token: 0x04002BCA RID: 11210
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002BCB RID: 11211
		internal static Vector3D s_Axis = new Vector3D(0.0, 1.0, 0.0);

		// Token: 0x04002BCC RID: 11212
		internal const double c_Angle = 0.0;
	}
}
