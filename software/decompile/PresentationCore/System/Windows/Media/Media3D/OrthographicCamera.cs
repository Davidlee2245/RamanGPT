using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal.Media3D;

namespace System.Windows.Media.Media3D
{
	// Token: 0x0200071C RID: 1820
	public sealed class OrthographicCamera : ProjectionCamera
	{
		// Token: 0x06004694 RID: 18068 RVA: 0x00173427 File Offset: 0x00171A27
		public OrthographicCamera()
		{
		}

		// Token: 0x06004695 RID: 18069 RVA: 0x0017342F File Offset: 0x00171A2F
		public OrthographicCamera(Point3D position, Vector3D lookDirection, Vector3D upDirection, double width)
		{
			base.Position = position;
			base.LookDirection = lookDirection;
			base.UpDirection = upDirection;
			this.Width = width;
		}

		// Token: 0x06004696 RID: 18070 RVA: 0x00173454 File Offset: 0x00171A54
		internal Matrix3D GetProjectionMatrix(double aspectRatio, double zn, double zf)
		{
			double width = this.Width;
			double num = width / aspectRatio;
			double num2 = 1.0 / (zn - zf);
			double offsetZ = zn * num2;
			return new Matrix3D(2.0 / width, 0.0, 0.0, 0.0, 0.0, 2.0 / num, 0.0, 0.0, 0.0, 0.0, num2, 0.0, 0.0, 0.0, offsetZ, 1.0);
		}

		// Token: 0x06004697 RID: 18071 RVA: 0x00173507 File Offset: 0x00171B07
		internal override Matrix3D GetProjectionMatrix(double aspectRatio)
		{
			return this.GetProjectionMatrix(aspectRatio, base.NearPlaneDistance, base.FarPlaneDistance);
		}

		// Token: 0x06004698 RID: 18072 RVA: 0x0017351C File Offset: 0x00171B1C
		internal override RayHitTestParameters RayFromViewportPoint(Point p, Size viewSize, Rect3D boundingRect, out double distanceAdjustment)
		{
			Point3D position = base.Position;
			Vector3D lookDirection = base.LookDirection;
			Vector3D upDirection = base.UpDirection;
			double num = base.NearPlaneDistance;
			double farPlaneDistance = base.FarPlaneDistance;
			double width = this.Width;
			Point normalizedPoint = M3DUtil.GetNormalizedPoint(p, viewSize);
			double aspectRatio = M3DUtil.GetAspectRatio(viewSize);
			double num2 = width;
			double num3 = num2 / aspectRatio;
			Vector3D direction = new Vector3D(0.0, 0.0, -1.0);
			Matrix3D matrix3D = ProjectionCamera.CreateViewMatrix(base.Transform, ref position, ref lookDirection, ref upDirection);
			Matrix3D matrix3D2 = matrix3D;
			matrix3D2.Invert();
			Rect3D rect3D = M3DUtil.ComputeTransformedAxisAlignedBoundingBox(ref boundingRect, ref matrix3D);
			double num4 = -this.AddEpsilon(rect3D.Z + rect3D.SizeZ);
			if (num4 > num)
			{
				distanceAdjustment = num4 - num;
				num = num4;
			}
			else
			{
				distanceAdjustment = 0.0;
			}
			Point3D origin = new Point3D(normalizedPoint.X * (num2 / 2.0), normalizedPoint.Y * (num3 / 2.0), -num);
			matrix3D2.MultiplyPoint(ref origin);
			matrix3D2.MultiplyVector(ref direction);
			RayHitTestParameters rayHitTestParameters = new RayHitTestParameters(origin, direction);
			Matrix3D projectionMatrix = this.GetProjectionMatrix(aspectRatio, num, farPlaneDistance);
			Matrix3D matrix = default(Matrix3D);
			matrix.TranslatePrepend(new Vector3D(-p.X, viewSize.Height - p.Y, 0.0));
			matrix.ScalePrepend(new Vector3D(viewSize.Width / 2.0, -viewSize.Height / 2.0, 1.0));
			matrix.TranslatePrepend(new Vector3D(1.0, 1.0, 0.0));
			rayHitTestParameters.HitTestProjectionMatrix = matrix3D * projectionMatrix * matrix;
			return rayHitTestParameters;
		}

		// Token: 0x06004699 RID: 18073 RVA: 0x001736EF File Offset: 0x00171CEF
		private double AddEpsilon(double x)
		{
			return x + 0.1 * Math.Abs(x) + 1.0;
		}

		// Token: 0x0600469A RID: 18074 RVA: 0x0017370D File Offset: 0x00171D0D
		public new OrthographicCamera Clone()
		{
			return (OrthographicCamera)base.Clone();
		}

		// Token: 0x0600469B RID: 18075 RVA: 0x0017371A File Offset: 0x00171D1A
		public new OrthographicCamera CloneCurrentValue()
		{
			return (OrthographicCamera)base.CloneCurrentValue();
		}

		// Token: 0x0600469C RID: 18076 RVA: 0x00173727 File Offset: 0x00171D27
		private static void WidthPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((OrthographicCamera)d).PropertyChanged(OrthographicCamera.WidthProperty);
		}

		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x0600469D RID: 18077 RVA: 0x00173739 File Offset: 0x00171D39
		// (set) Token: 0x0600469E RID: 18078 RVA: 0x0017374B File Offset: 0x00171D4B
		public double Width
		{
			get
			{
				return (double)base.GetValue(OrthographicCamera.WidthProperty);
			}
			set
			{
				base.SetValueInternal(OrthographicCamera.WidthProperty, value);
			}
		}

		// Token: 0x0600469F RID: 18079 RVA: 0x0017375E File Offset: 0x00171D5E
		protected override Freezable CreateInstanceCore()
		{
			return new OrthographicCamera();
		}

		// Token: 0x060046A0 RID: 18080 RVA: 0x00173768 File Offset: 0x00171D68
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
				DUCE.ResourceHandle animationResourceHandle6 = base.GetAnimationResourceHandle(OrthographicCamera.WidthProperty, channel);
				DUCE.MILCMD_ORTHOGRAPHICCAMERA milcmd_ORTHOGRAPHICCAMERA;
				milcmd_ORTHOGRAPHICCAMERA.Type = MILCMD.MilCmdOrthographicCamera;
				milcmd_ORTHOGRAPHICCAMERA.Handle = this._duceResource.GetHandle(channel);
				milcmd_ORTHOGRAPHICCAMERA.htransform = htransform;
				if (animationResourceHandle.IsNull)
				{
					milcmd_ORTHOGRAPHICCAMERA.nearPlaneDistance = base.NearPlaneDistance;
				}
				milcmd_ORTHOGRAPHICCAMERA.hNearPlaneDistanceAnimations = animationResourceHandle;
				if (animationResourceHandle2.IsNull)
				{
					milcmd_ORTHOGRAPHICCAMERA.farPlaneDistance = base.FarPlaneDistance;
				}
				milcmd_ORTHOGRAPHICCAMERA.hFarPlaneDistanceAnimations = animationResourceHandle2;
				if (animationResourceHandle3.IsNull)
				{
					milcmd_ORTHOGRAPHICCAMERA.position = CompositionResourceManager.Point3DToMilPoint3F(base.Position);
				}
				milcmd_ORTHOGRAPHICCAMERA.hPositionAnimations = animationResourceHandle3;
				if (animationResourceHandle4.IsNull)
				{
					milcmd_ORTHOGRAPHICCAMERA.lookDirection = CompositionResourceManager.Vector3DToMilPoint3F(base.LookDirection);
				}
				milcmd_ORTHOGRAPHICCAMERA.hLookDirectionAnimations = animationResourceHandle4;
				if (animationResourceHandle5.IsNull)
				{
					milcmd_ORTHOGRAPHICCAMERA.upDirection = CompositionResourceManager.Vector3DToMilPoint3F(base.UpDirection);
				}
				milcmd_ORTHOGRAPHICCAMERA.hUpDirectionAnimations = animationResourceHandle5;
				if (animationResourceHandle6.IsNull)
				{
					milcmd_ORTHOGRAPHICCAMERA.width = this.Width;
				}
				milcmd_ORTHOGRAPHICCAMERA.hWidthAnimations = animationResourceHandle6;
				channel.SendCommand((byte*)(&milcmd_ORTHOGRAPHICCAMERA), sizeof(DUCE.MILCMD_ORTHOGRAPHICCAMERA));
			}
		}

		// Token: 0x060046A1 RID: 18081 RVA: 0x00173900 File Offset: 0x00171F00
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_ORTHOGRAPHICCAMERA))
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

		// Token: 0x060046A2 RID: 18082 RVA: 0x0017394C File Offset: 0x00171F4C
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

		// Token: 0x060046A3 RID: 18083 RVA: 0x0017397F File Offset: 0x00171F7F
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060046A4 RID: 18084 RVA: 0x0017398D File Offset: 0x00171F8D
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x060046A5 RID: 18085 RVA: 0x0017399A File Offset: 0x00171F9A
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x060046A6 RID: 18086 RVA: 0x001739A8 File Offset: 0x00171FA8
		static OrthographicCamera()
		{
			Type typeFromHandle = typeof(OrthographicCamera);
			OrthographicCamera.WidthProperty = Animatable.RegisterProperty("Width", typeof(double), typeFromHandle, 2.0, new PropertyChangedCallback(OrthographicCamera.WidthPropertyChanged), null, true, null);
		}

		// Token: 0x04002C37 RID: 11319
		public static readonly DependencyProperty WidthProperty;

		// Token: 0x04002C38 RID: 11320
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002C39 RID: 11321
		internal const double c_Width = 2.0;
	}
}
