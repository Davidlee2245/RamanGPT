using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal.Media3D;

namespace System.Windows.Media.Media3D
{
	// Token: 0x0200071F RID: 1823
	public sealed class PerspectiveCamera : ProjectionCamera
	{
		// Token: 0x060046BC RID: 18108 RVA: 0x00173427 File Offset: 0x00171A27
		public PerspectiveCamera()
		{
		}

		// Token: 0x060046BD RID: 18109 RVA: 0x00173DEA File Offset: 0x001723EA
		public PerspectiveCamera(Point3D position, Vector3D lookDirection, Vector3D upDirection, double fieldOfView)
		{
			base.Position = position;
			base.LookDirection = lookDirection;
			base.UpDirection = upDirection;
			this.FieldOfView = fieldOfView;
		}

		// Token: 0x060046BE RID: 18110 RVA: 0x00173E10 File Offset: 0x00172410
		internal Matrix3D GetProjectionMatrix(double aspectRatio, double zn, double zf)
		{
			double num = Math.Tan(M3DUtil.DegreesToRadians(this.FieldOfView) / 2.0);
			double m = aspectRatio / num;
			double m2 = 1.0 / num;
			double num2 = (zf != double.PositiveInfinity) ? (zf / (zn - zf)) : -1.0;
			double offsetZ = zn * num2;
			return new Matrix3D(m2, 0.0, 0.0, 0.0, 0.0, m, 0.0, 0.0, 0.0, 0.0, num2, -1.0, 0.0, 0.0, offsetZ, 0.0);
		}

		// Token: 0x060046BF RID: 18111 RVA: 0x00173EDC File Offset: 0x001724DC
		internal override Matrix3D GetProjectionMatrix(double aspectRatio)
		{
			return this.GetProjectionMatrix(aspectRatio, base.NearPlaneDistance, base.FarPlaneDistance);
		}

		// Token: 0x060046C0 RID: 18112 RVA: 0x00173EF4 File Offset: 0x001724F4
		internal override RayHitTestParameters RayFromViewportPoint(Point p, Size viewSize, Rect3D boundingRect, out double distanceAdjustment)
		{
			Point3D position = base.Position;
			Vector3D lookDirection = base.LookDirection;
			Vector3D upDirection = base.UpDirection;
			Transform3D transform = base.Transform;
			double nearPlaneDistance = base.NearPlaneDistance;
			double farPlaneDistance = base.FarPlaneDistance;
			double num = M3DUtil.DegreesToRadians(this.FieldOfView);
			Point normalizedPoint = M3DUtil.GetNormalizedPoint(p, viewSize);
			double aspectRatio = M3DUtil.GetAspectRatio(viewSize);
			double num2 = Math.Tan(num / 2.0);
			double num3 = aspectRatio / num2;
			double num4 = 1.0 / num2;
			Vector3D vector3D = new Vector3D(normalizedPoint.X / num4, normalizedPoint.Y / num3, -1.0);
			Matrix3D matrix3D = ProjectionCamera.CreateViewMatrix(null, ref position, ref lookDirection, ref upDirection);
			Matrix3D matrix3D2 = matrix3D;
			matrix3D2.Invert();
			matrix3D2.MultiplyVector(ref vector3D);
			Point3D origin = position + nearPlaneDistance * vector3D;
			vector3D.Normalize();
			if (transform != null && transform != Transform3D.Identity)
			{
				Matrix3D value = transform.Value;
				value.MultiplyPoint(ref origin);
				value.MultiplyVector(ref vector3D);
				Camera.PrependInverseTransform(value, ref matrix3D);
			}
			RayHitTestParameters rayHitTestParameters = new RayHitTestParameters(origin, vector3D);
			Matrix3D projectionMatrix = this.GetProjectionMatrix(aspectRatio, nearPlaneDistance, farPlaneDistance);
			Matrix3D matrix = default(Matrix3D);
			matrix.TranslatePrepend(new Vector3D(-p.X, viewSize.Height - p.Y, 0.0));
			matrix.ScalePrepend(new Vector3D(viewSize.Width / 2.0, -viewSize.Height / 2.0, 1.0));
			matrix.TranslatePrepend(new Vector3D(1.0, 1.0, 0.0));
			rayHitTestParameters.HitTestProjectionMatrix = matrix3D * projectionMatrix * matrix;
			distanceAdjustment = 0.0;
			return rayHitTestParameters;
		}

		// Token: 0x060046C1 RID: 18113 RVA: 0x001740C7 File Offset: 0x001726C7
		public new PerspectiveCamera Clone()
		{
			return (PerspectiveCamera)base.Clone();
		}

		// Token: 0x060046C2 RID: 18114 RVA: 0x001740D4 File Offset: 0x001726D4
		public new PerspectiveCamera CloneCurrentValue()
		{
			return (PerspectiveCamera)base.CloneCurrentValue();
		}

		// Token: 0x060046C3 RID: 18115 RVA: 0x001740E1 File Offset: 0x001726E1
		private static void FieldOfViewPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((PerspectiveCamera)d).PropertyChanged(PerspectiveCamera.FieldOfViewProperty);
		}

		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x060046C4 RID: 18116 RVA: 0x001740F3 File Offset: 0x001726F3
		// (set) Token: 0x060046C5 RID: 18117 RVA: 0x00174105 File Offset: 0x00172705
		public double FieldOfView
		{
			get
			{
				return (double)base.GetValue(PerspectiveCamera.FieldOfViewProperty);
			}
			set
			{
				base.SetValueInternal(PerspectiveCamera.FieldOfViewProperty, value);
			}
		}

		// Token: 0x060046C6 RID: 18118 RVA: 0x00174118 File Offset: 0x00172718
		protected override Freezable CreateInstanceCore()
		{
			return new PerspectiveCamera();
		}

		// Token: 0x060046C7 RID: 18119 RVA: 0x00174120 File Offset: 0x00172720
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
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(ProjectionCamera.NearPlaneDistanceProperty, channel);
				DUCE.ResourceHandle animationResourceHandle2 = base.GetAnimationResourceHandle(ProjectionCamera.FarPlaneDistanceProperty, channel);
				DUCE.ResourceHandle animationResourceHandle3 = base.GetAnimationResourceHandle(ProjectionCamera.PositionProperty, channel);
				DUCE.ResourceHandle animationResourceHandle4 = base.GetAnimationResourceHandle(ProjectionCamera.LookDirectionProperty, channel);
				DUCE.ResourceHandle animationResourceHandle5 = base.GetAnimationResourceHandle(ProjectionCamera.UpDirectionProperty, channel);
				DUCE.ResourceHandle animationResourceHandle6 = base.GetAnimationResourceHandle(PerspectiveCamera.FieldOfViewProperty, channel);
				DUCE.MILCMD_PERSPECTIVECAMERA milcmd_PERSPECTIVECAMERA;
				milcmd_PERSPECTIVECAMERA.Type = MILCMD.MilCmdPerspectiveCamera;
				milcmd_PERSPECTIVECAMERA.Handle = this._duceResource.GetHandle(channel);
				milcmd_PERSPECTIVECAMERA.htransform = htransform;
				if (animationResourceHandle.IsNull)
				{
					milcmd_PERSPECTIVECAMERA.nearPlaneDistance = base.NearPlaneDistance;
				}
				milcmd_PERSPECTIVECAMERA.hNearPlaneDistanceAnimations = animationResourceHandle;
				if (animationResourceHandle2.IsNull)
				{
					milcmd_PERSPECTIVECAMERA.farPlaneDistance = base.FarPlaneDistance;
				}
				milcmd_PERSPECTIVECAMERA.hFarPlaneDistanceAnimations = animationResourceHandle2;
				if (animationResourceHandle3.IsNull)
				{
					milcmd_PERSPECTIVECAMERA.position = CompositionResourceManager.Point3DToMilPoint3F(base.Position);
				}
				milcmd_PERSPECTIVECAMERA.hPositionAnimations = animationResourceHandle3;
				if (animationResourceHandle4.IsNull)
				{
					milcmd_PERSPECTIVECAMERA.lookDirection = CompositionResourceManager.Vector3DToMilPoint3F(base.LookDirection);
				}
				milcmd_PERSPECTIVECAMERA.hLookDirectionAnimations = animationResourceHandle4;
				if (animationResourceHandle5.IsNull)
				{
					milcmd_PERSPECTIVECAMERA.upDirection = CompositionResourceManager.Vector3DToMilPoint3F(base.UpDirection);
				}
				milcmd_PERSPECTIVECAMERA.hUpDirectionAnimations = animationResourceHandle5;
				if (animationResourceHandle6.IsNull)
				{
					milcmd_PERSPECTIVECAMERA.fieldOfView = this.FieldOfView;
				}
				milcmd_PERSPECTIVECAMERA.hFieldOfViewAnimations = animationResourceHandle6;
				channel.SendCommand((byte*)(&milcmd_PERSPECTIVECAMERA), sizeof(DUCE.MILCMD_PERSPECTIVECAMERA));
			}
		}

		// Token: 0x060046C8 RID: 18120 RVA: 0x001742B8 File Offset: 0x001728B8
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_PERSPECTIVECAMERA))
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

		// Token: 0x060046C9 RID: 18121 RVA: 0x00174304 File Offset: 0x00172904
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

		// Token: 0x060046CA RID: 18122 RVA: 0x00174337 File Offset: 0x00172937
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060046CB RID: 18123 RVA: 0x00174345 File Offset: 0x00172945
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x060046CC RID: 18124 RVA: 0x00174352 File Offset: 0x00172952
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x060046CD RID: 18125 RVA: 0x00174360 File Offset: 0x00172960
		static PerspectiveCamera()
		{
			Type typeFromHandle = typeof(PerspectiveCamera);
			PerspectiveCamera.FieldOfViewProperty = Animatable.RegisterProperty("FieldOfView", typeof(double), typeFromHandle, 45.0, new PropertyChangedCallback(PerspectiveCamera.FieldOfViewPropertyChanged), null, true, null);
		}

		// Token: 0x04002C53 RID: 11347
		public static readonly DependencyProperty FieldOfViewProperty;

		// Token: 0x04002C54 RID: 11348
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002C55 RID: 11349
		internal const double c_FieldOfView = 45.0;
	}
}
