using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000729 RID: 1833
	public sealed class RotateTransform3D : AffineTransform3D
	{
		// Token: 0x06004715 RID: 18197 RVA: 0x00174EA4 File Offset: 0x001734A4
		public RotateTransform3D()
		{
		}

		// Token: 0x06004716 RID: 18198 RVA: 0x00174EB7 File Offset: 0x001734B7
		public RotateTransform3D(Rotation3D rotation)
		{
			this.Rotation = rotation;
		}

		// Token: 0x06004717 RID: 18199 RVA: 0x00174ED4 File Offset: 0x001734D4
		public RotateTransform3D(Rotation3D rotation, Point3D center)
		{
			this.Rotation = rotation;
			this.CenterX = center.X;
			this.CenterY = center.Y;
			this.CenterZ = center.Z;
		}

		// Token: 0x06004718 RID: 18200 RVA: 0x00174F20 File Offset: 0x00173520
		public RotateTransform3D(Rotation3D rotation, double centerX, double centerY, double centerZ)
		{
			this.Rotation = rotation;
			this.CenterX = centerX;
			this.CenterY = centerY;
			this.CenterZ = centerZ;
		}

		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x06004719 RID: 18201 RVA: 0x00174F50 File Offset: 0x00173550
		public override Matrix3D Value
		{
			get
			{
				base.ReadPreamble();
				Rotation3D cachedRotationValue = this._cachedRotationValue;
				if (cachedRotationValue == null)
				{
					return Matrix3D.Identity;
				}
				Quaternion internalQuaternion = cachedRotationValue.InternalQuaternion;
				Point3D point3D = new Point3D(this._cachedCenterXValue, this._cachedCenterYValue, this._cachedCenterZValue);
				return Matrix3D.CreateRotationMatrix(ref internalQuaternion, ref point3D);
			}
		}

		// Token: 0x0600471A RID: 18202 RVA: 0x00174F9C File Offset: 0x0017359C
		internal override void Append(ref Matrix3D matrix)
		{
			matrix *= this.Value;
		}

		// Token: 0x0600471B RID: 18203 RVA: 0x00174FB5 File Offset: 0x001735B5
		public new RotateTransform3D Clone()
		{
			return (RotateTransform3D)base.Clone();
		}

		// Token: 0x0600471C RID: 18204 RVA: 0x00174FC2 File Offset: 0x001735C2
		public new RotateTransform3D CloneCurrentValue()
		{
			return (RotateTransform3D)base.CloneCurrentValue();
		}

		// Token: 0x0600471D RID: 18205 RVA: 0x00174FCF File Offset: 0x001735CF
		private static void CenterXPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			RotateTransform3D rotateTransform3D = (RotateTransform3D)d;
			rotateTransform3D._cachedCenterXValue = (double)e.NewValue;
			rotateTransform3D.PropertyChanged(RotateTransform3D.CenterXProperty);
		}

		// Token: 0x0600471E RID: 18206 RVA: 0x00174FF3 File Offset: 0x001735F3
		private static void CenterYPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			RotateTransform3D rotateTransform3D = (RotateTransform3D)d;
			rotateTransform3D._cachedCenterYValue = (double)e.NewValue;
			rotateTransform3D.PropertyChanged(RotateTransform3D.CenterYProperty);
		}

		// Token: 0x0600471F RID: 18207 RVA: 0x00175017 File Offset: 0x00173617
		private static void CenterZPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			RotateTransform3D rotateTransform3D = (RotateTransform3D)d;
			rotateTransform3D._cachedCenterZValue = (double)e.NewValue;
			rotateTransform3D.PropertyChanged(RotateTransform3D.CenterZProperty);
		}

		// Token: 0x06004720 RID: 18208 RVA: 0x0017503C File Offset: 0x0017363C
		private static void RotationPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			RotateTransform3D rotateTransform3D = (RotateTransform3D)d;
			rotateTransform3D._cachedRotationValue = (Rotation3D)e.NewValue;
			Rotation3D resource = (Rotation3D)e.OldValue;
			Rotation3D resource2 = (Rotation3D)e.NewValue;
			if (rotateTransform3D.Dispatcher != null)
			{
				DUCE.IResource resource3 = rotateTransform3D;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						rotateTransform3D.ReleaseResource(resource, channel);
						rotateTransform3D.AddRefResource(resource2, channel);
					}
				}
			}
			rotateTransform3D.PropertyChanged(RotateTransform3D.RotationProperty);
		}

		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x06004721 RID: 18209 RVA: 0x00175108 File Offset: 0x00173708
		// (set) Token: 0x06004722 RID: 18210 RVA: 0x00175116 File Offset: 0x00173716
		public double CenterX
		{
			get
			{
				base.ReadPreamble();
				return this._cachedCenterXValue;
			}
			set
			{
				base.SetValueInternal(RotateTransform3D.CenterXProperty, value);
			}
		}

		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x06004723 RID: 18211 RVA: 0x00175129 File Offset: 0x00173729
		// (set) Token: 0x06004724 RID: 18212 RVA: 0x00175137 File Offset: 0x00173737
		public double CenterY
		{
			get
			{
				base.ReadPreamble();
				return this._cachedCenterYValue;
			}
			set
			{
				base.SetValueInternal(RotateTransform3D.CenterYProperty, value);
			}
		}

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x06004725 RID: 18213 RVA: 0x0017514A File Offset: 0x0017374A
		// (set) Token: 0x06004726 RID: 18214 RVA: 0x00175158 File Offset: 0x00173758
		public double CenterZ
		{
			get
			{
				base.ReadPreamble();
				return this._cachedCenterZValue;
			}
			set
			{
				base.SetValueInternal(RotateTransform3D.CenterZProperty, value);
			}
		}

		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x06004727 RID: 18215 RVA: 0x0017516B File Offset: 0x0017376B
		// (set) Token: 0x06004728 RID: 18216 RVA: 0x00175179 File Offset: 0x00173779
		public Rotation3D Rotation
		{
			get
			{
				base.ReadPreamble();
				return this._cachedRotationValue;
			}
			set
			{
				base.SetValueInternal(RotateTransform3D.RotationProperty, value);
			}
		}

		// Token: 0x06004729 RID: 18217 RVA: 0x00175187 File Offset: 0x00173787
		protected override Freezable CreateInstanceCore()
		{
			return new RotateTransform3D();
		}

		// Token: 0x0600472A RID: 18218 RVA: 0x00175190 File Offset: 0x00173790
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				Rotation3D rotation = this.Rotation;
				DUCE.ResourceHandle hrotation = (rotation != null) ? ((DUCE.IResource)rotation).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(RotateTransform3D.CenterXProperty, channel);
				DUCE.ResourceHandle animationResourceHandle2 = base.GetAnimationResourceHandle(RotateTransform3D.CenterYProperty, channel);
				DUCE.ResourceHandle animationResourceHandle3 = base.GetAnimationResourceHandle(RotateTransform3D.CenterZProperty, channel);
				DUCE.MILCMD_ROTATETRANSFORM3D milcmd_ROTATETRANSFORM3D;
				milcmd_ROTATETRANSFORM3D.Type = MILCMD.MilCmdRotateTransform3D;
				milcmd_ROTATETRANSFORM3D.Handle = this._duceResource.GetHandle(channel);
				if (animationResourceHandle.IsNull)
				{
					milcmd_ROTATETRANSFORM3D.centerX = this.CenterX;
				}
				milcmd_ROTATETRANSFORM3D.hCenterXAnimations = animationResourceHandle;
				if (animationResourceHandle2.IsNull)
				{
					milcmd_ROTATETRANSFORM3D.centerY = this.CenterY;
				}
				milcmd_ROTATETRANSFORM3D.hCenterYAnimations = animationResourceHandle2;
				if (animationResourceHandle3.IsNull)
				{
					milcmd_ROTATETRANSFORM3D.centerZ = this.CenterZ;
				}
				milcmd_ROTATETRANSFORM3D.hCenterZAnimations = animationResourceHandle3;
				milcmd_ROTATETRANSFORM3D.hrotation = hrotation;
				channel.SendCommand((byte*)(&milcmd_ROTATETRANSFORM3D), sizeof(DUCE.MILCMD_ROTATETRANSFORM3D));
			}
		}

		// Token: 0x0600472B RID: 18219 RVA: 0x00175288 File Offset: 0x00173888
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_ROTATETRANSFORM3D))
			{
				Rotation3D rotation = this.Rotation;
				if (rotation != null)
				{
					((DUCE.IResource)rotation).AddRefOnChannel(channel);
				}
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x0600472C RID: 18220 RVA: 0x001752D4 File Offset: 0x001738D4
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				Rotation3D rotation = this.Rotation;
				if (rotation != null)
				{
					((DUCE.IResource)rotation).ReleaseOnChannel(channel);
				}
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x0600472D RID: 18221 RVA: 0x00175307 File Offset: 0x00173907
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x0600472E RID: 18222 RVA: 0x00175315 File Offset: 0x00173915
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x0600472F RID: 18223 RVA: 0x00175322 File Offset: 0x00173922
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x06004730 RID: 18224 RVA: 0x00175330 File Offset: 0x00173930
		static RotateTransform3D()
		{
			Type typeFromHandle = typeof(RotateTransform3D);
			RotateTransform3D.CenterXProperty = Animatable.RegisterProperty("CenterX", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(RotateTransform3D.CenterXPropertyChanged), null, true, null);
			RotateTransform3D.CenterYProperty = Animatable.RegisterProperty("CenterY", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(RotateTransform3D.CenterYPropertyChanged), null, true, null);
			RotateTransform3D.CenterZProperty = Animatable.RegisterProperty("CenterZ", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(RotateTransform3D.CenterZPropertyChanged), null, true, null);
			RotateTransform3D.RotationProperty = Animatable.RegisterProperty("Rotation", typeof(Rotation3D), typeFromHandle, Rotation3D.Identity, new PropertyChangedCallback(RotateTransform3D.RotationPropertyChanged), null, false, null);
		}

		// Token: 0x04002C96 RID: 11414
		public static readonly DependencyProperty CenterXProperty;

		// Token: 0x04002C97 RID: 11415
		public static readonly DependencyProperty CenterYProperty;

		// Token: 0x04002C98 RID: 11416
		public static readonly DependencyProperty CenterZProperty;

		// Token: 0x04002C99 RID: 11417
		public static readonly DependencyProperty RotationProperty;

		// Token: 0x04002C9A RID: 11418
		private double _cachedCenterXValue;

		// Token: 0x04002C9B RID: 11419
		private double _cachedCenterYValue;

		// Token: 0x04002C9C RID: 11420
		private double _cachedCenterZValue;

		// Token: 0x04002C9D RID: 11421
		private Rotation3D _cachedRotationValue = Rotation3D.Identity;

		// Token: 0x04002C9E RID: 11422
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002C9F RID: 11423
		internal const double c_CenterX = 0.0;

		// Token: 0x04002CA0 RID: 11424
		internal const double c_CenterY = 0.0;

		// Token: 0x04002CA1 RID: 11425
		internal const double c_CenterZ = 0.0;

		// Token: 0x04002CA2 RID: 11426
		internal static Rotation3D s_Rotation = Rotation3D.Identity;
	}
}
