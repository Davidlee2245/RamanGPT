using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal.Media3D;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000711 RID: 1809
	public sealed class MatrixCamera : Camera
	{
		// Token: 0x0600461F RID: 17951 RVA: 0x00171E64 File Offset: 0x00170464
		public MatrixCamera()
		{
		}

		// Token: 0x06004620 RID: 17952 RVA: 0x00171E6C File Offset: 0x0017046C
		public MatrixCamera(Matrix3D viewMatrix, Matrix3D projectionMatrix)
		{
			this.ViewMatrix = viewMatrix;
			this.ProjectionMatrix = projectionMatrix;
		}

		// Token: 0x06004621 RID: 17953 RVA: 0x00171E84 File Offset: 0x00170484
		internal override Matrix3D GetViewMatrix()
		{
			Matrix3D viewMatrix = this.ViewMatrix;
			Camera.PrependInverseTransform(base.Transform, ref viewMatrix);
			return viewMatrix;
		}

		// Token: 0x06004622 RID: 17954 RVA: 0x00171EA6 File Offset: 0x001704A6
		internal override Matrix3D GetProjectionMatrix(double aspectRatio)
		{
			return this.ProjectionMatrix;
		}

		// Token: 0x06004623 RID: 17955 RVA: 0x00171EB0 File Offset: 0x001704B0
		internal override RayHitTestParameters RayFromViewportPoint(Point p, Size viewSize, Rect3D boundingRect, out double distanceAdjustment)
		{
			Point normalizedPoint = M3DUtil.GetNormalizedPoint(p, viewSize);
			Matrix3D matrix3D = this.GetViewMatrix() * this.ProjectionMatrix;
			Matrix3D matrix = matrix3D;
			if (!matrix.HasInverse)
			{
				throw new NotSupportedException(SR.Get("HitTest_Singular"));
			}
			matrix.Invert();
			Point4D point4D = new Point4D(normalizedPoint.X, normalizedPoint.Y, 0.0, 1.0) * matrix;
			Point3D origin = new Point3D(point4D.X / point4D.W, point4D.Y / point4D.W, point4D.Z / point4D.W);
			double x = matrix.M31 - matrix.M34 * origin.X;
			double y = matrix.M32 - matrix.M34 * origin.Y;
			double z = matrix.M33 - matrix.M34 * origin.Z;
			Vector3D vector3D = new Vector3D(x, y, z);
			vector3D.Normalize();
			if (point4D.W < 0.0)
			{
				vector3D = -vector3D;
			}
			RayHitTestParameters rayHitTestParameters = new RayHitTestParameters(origin, vector3D);
			Matrix3D matrix2 = default(Matrix3D);
			matrix2.TranslatePrepend(new Vector3D(-p.X, viewSize.Height - p.Y, 0.0));
			matrix2.ScalePrepend(new Vector3D(viewSize.Width / 2.0, -viewSize.Height / 2.0, 1.0));
			matrix2.TranslatePrepend(new Vector3D(1.0, 1.0, 0.0));
			rayHitTestParameters.HitTestProjectionMatrix = matrix3D * matrix2;
			distanceAdjustment = 0.0;
			return rayHitTestParameters;
		}

		// Token: 0x06004624 RID: 17956 RVA: 0x00172089 File Offset: 0x00170689
		public new MatrixCamera Clone()
		{
			return (MatrixCamera)base.Clone();
		}

		// Token: 0x06004625 RID: 17957 RVA: 0x00172096 File Offset: 0x00170696
		public new MatrixCamera CloneCurrentValue()
		{
			return (MatrixCamera)base.CloneCurrentValue();
		}

		// Token: 0x06004626 RID: 17958 RVA: 0x001720A3 File Offset: 0x001706A3
		private static void ViewMatrixPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((MatrixCamera)d).PropertyChanged(MatrixCamera.ViewMatrixProperty);
		}

		// Token: 0x06004627 RID: 17959 RVA: 0x001720B5 File Offset: 0x001706B5
		private static void ProjectionMatrixPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((MatrixCamera)d).PropertyChanged(MatrixCamera.ProjectionMatrixProperty);
		}

		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x06004628 RID: 17960 RVA: 0x001720C7 File Offset: 0x001706C7
		// (set) Token: 0x06004629 RID: 17961 RVA: 0x001720D9 File Offset: 0x001706D9
		public Matrix3D ViewMatrix
		{
			get
			{
				return (Matrix3D)base.GetValue(MatrixCamera.ViewMatrixProperty);
			}
			set
			{
				base.SetValueInternal(MatrixCamera.ViewMatrixProperty, value);
			}
		}

		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x0600462A RID: 17962 RVA: 0x001720EC File Offset: 0x001706EC
		// (set) Token: 0x0600462B RID: 17963 RVA: 0x001720FE File Offset: 0x001706FE
		public Matrix3D ProjectionMatrix
		{
			get
			{
				return (Matrix3D)base.GetValue(MatrixCamera.ProjectionMatrixProperty);
			}
			set
			{
				base.SetValueInternal(MatrixCamera.ProjectionMatrixProperty, value);
			}
		}

		// Token: 0x0600462C RID: 17964 RVA: 0x00172111 File Offset: 0x00170711
		protected override Freezable CreateInstanceCore()
		{
			return new MatrixCamera();
		}

		// Token: 0x0600462D RID: 17965 RVA: 0x00172118 File Offset: 0x00170718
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
				DUCE.MILCMD_MATRIXCAMERA milcmd_MATRIXCAMERA;
				milcmd_MATRIXCAMERA.Type = MILCMD.MilCmdMatrixCamera;
				milcmd_MATRIXCAMERA.Handle = this._duceResource.GetHandle(channel);
				milcmd_MATRIXCAMERA.htransform = htransform;
				milcmd_MATRIXCAMERA.viewMatrix = CompositionResourceManager.Matrix3DToD3DMATRIX(this.ViewMatrix);
				milcmd_MATRIXCAMERA.projectionMatrix = CompositionResourceManager.Matrix3DToD3DMATRIX(this.ProjectionMatrix);
				channel.SendCommand((byte*)(&milcmd_MATRIXCAMERA), sizeof(DUCE.MILCMD_MATRIXCAMERA));
			}
		}

		// Token: 0x0600462E RID: 17966 RVA: 0x001721BC File Offset: 0x001707BC
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_MATRIXCAMERA))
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

		// Token: 0x0600462F RID: 17967 RVA: 0x00172208 File Offset: 0x00170808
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

		// Token: 0x06004630 RID: 17968 RVA: 0x0017223B File Offset: 0x0017083B
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06004631 RID: 17969 RVA: 0x00172249 File Offset: 0x00170849
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06004632 RID: 17970 RVA: 0x00172256 File Offset: 0x00170856
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x06004633 RID: 17971 RVA: 0x00172264 File Offset: 0x00170864
		static MatrixCamera()
		{
			Type typeFromHandle = typeof(MatrixCamera);
			MatrixCamera.ViewMatrixProperty = Animatable.RegisterProperty("ViewMatrix", typeof(Matrix3D), typeFromHandle, Matrix3D.Identity, new PropertyChangedCallback(MatrixCamera.ViewMatrixPropertyChanged), null, false, null);
			MatrixCamera.ProjectionMatrixProperty = Animatable.RegisterProperty("ProjectionMatrix", typeof(Matrix3D), typeFromHandle, Matrix3D.Identity, new PropertyChangedCallback(MatrixCamera.ProjectionMatrixPropertyChanged), null, false, null);
		}

		// Token: 0x04002C11 RID: 11281
		public static readonly DependencyProperty ViewMatrixProperty;

		// Token: 0x04002C12 RID: 11282
		public static readonly DependencyProperty ProjectionMatrixProperty;

		// Token: 0x04002C13 RID: 11283
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002C14 RID: 11284
		internal static Matrix3D s_ViewMatrix = Matrix3D.Identity;

		// Token: 0x04002C15 RID: 11285
		internal static Matrix3D s_ProjectionMatrix = Matrix3D.Identity;
	}
}
