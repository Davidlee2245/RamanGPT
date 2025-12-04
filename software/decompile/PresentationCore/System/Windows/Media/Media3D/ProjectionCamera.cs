using System;
using System.Windows.Media.Animation;

namespace System.Windows.Media.Media3D
{
	// Token: 0x0200071D RID: 1821
	public abstract class ProjectionCamera : Camera
	{
		// Token: 0x060046A7 RID: 18087 RVA: 0x00171E64 File Offset: 0x00170464
		internal ProjectionCamera()
		{
		}

		// Token: 0x060046A8 RID: 18088 RVA: 0x001739F8 File Offset: 0x00171FF8
		internal override Matrix3D GetViewMatrix()
		{
			Point3D position = this.Position;
			Vector3D lookDirection = this.LookDirection;
			Vector3D upDirection = this.UpDirection;
			return ProjectionCamera.CreateViewMatrix(base.Transform, ref position, ref lookDirection, ref upDirection);
		}

		// Token: 0x060046A9 RID: 18089 RVA: 0x00173A2C File Offset: 0x0017202C
		internal static Matrix3D CreateViewMatrix(Transform3D transform, ref Point3D position, ref Vector3D lookDirection, ref Vector3D upDirection)
		{
			Vector3D vector3D = -lookDirection;
			vector3D.Normalize();
			Vector3D vector3D2 = Vector3D.CrossProduct(upDirection, vector3D);
			vector3D2.Normalize();
			Vector3D vector = Vector3D.CrossProduct(vector3D, vector3D2);
			Vector3D vector2 = (Vector3D)position;
			double offsetX = -Vector3D.DotProduct(vector3D2, vector2);
			double offsetY = -Vector3D.DotProduct(vector, vector2);
			double offsetZ = -Vector3D.DotProduct(vector3D, vector2);
			Matrix3D result = new Matrix3D(vector3D2.X, vector.X, vector3D.X, 0.0, vector3D2.Y, vector.Y, vector3D.Y, 0.0, vector3D2.Z, vector.Z, vector3D.Z, 0.0, offsetX, offsetY, offsetZ, 1.0);
			Camera.PrependInverseTransform(transform, ref result);
			return result;
		}

		// Token: 0x060046AA RID: 18090 RVA: 0x00173B0C File Offset: 0x0017210C
		public new ProjectionCamera Clone()
		{
			return (ProjectionCamera)base.Clone();
		}

		// Token: 0x060046AB RID: 18091 RVA: 0x00173B19 File Offset: 0x00172119
		public new ProjectionCamera CloneCurrentValue()
		{
			return (ProjectionCamera)base.CloneCurrentValue();
		}

		// Token: 0x060046AC RID: 18092 RVA: 0x00173B26 File Offset: 0x00172126
		private static void NearPlaneDistancePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ProjectionCamera)d).PropertyChanged(ProjectionCamera.NearPlaneDistanceProperty);
		}

		// Token: 0x060046AD RID: 18093 RVA: 0x00173B38 File Offset: 0x00172138
		private static void FarPlaneDistancePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ProjectionCamera)d).PropertyChanged(ProjectionCamera.FarPlaneDistanceProperty);
		}

		// Token: 0x060046AE RID: 18094 RVA: 0x00173B4A File Offset: 0x0017214A
		private static void PositionPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ProjectionCamera)d).PropertyChanged(ProjectionCamera.PositionProperty);
		}

		// Token: 0x060046AF RID: 18095 RVA: 0x00173B5C File Offset: 0x0017215C
		private static void LookDirectionPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ProjectionCamera)d).PropertyChanged(ProjectionCamera.LookDirectionProperty);
		}

		// Token: 0x060046B0 RID: 18096 RVA: 0x00173B6E File Offset: 0x0017216E
		private static void UpDirectionPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ProjectionCamera)d).PropertyChanged(ProjectionCamera.UpDirectionProperty);
		}

		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x060046B1 RID: 18097 RVA: 0x00173B80 File Offset: 0x00172180
		// (set) Token: 0x060046B2 RID: 18098 RVA: 0x00173B92 File Offset: 0x00172192
		public double NearPlaneDistance
		{
			get
			{
				return (double)base.GetValue(ProjectionCamera.NearPlaneDistanceProperty);
			}
			set
			{
				base.SetValueInternal(ProjectionCamera.NearPlaneDistanceProperty, value);
			}
		}

		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x060046B3 RID: 18099 RVA: 0x00173BA5 File Offset: 0x001721A5
		// (set) Token: 0x060046B4 RID: 18100 RVA: 0x00173BB7 File Offset: 0x001721B7
		public double FarPlaneDistance
		{
			get
			{
				return (double)base.GetValue(ProjectionCamera.FarPlaneDistanceProperty);
			}
			set
			{
				base.SetValueInternal(ProjectionCamera.FarPlaneDistanceProperty, value);
			}
		}

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x060046B5 RID: 18101 RVA: 0x00173BCA File Offset: 0x001721CA
		// (set) Token: 0x060046B6 RID: 18102 RVA: 0x00173BDC File Offset: 0x001721DC
		public Point3D Position
		{
			get
			{
				return (Point3D)base.GetValue(ProjectionCamera.PositionProperty);
			}
			set
			{
				base.SetValueInternal(ProjectionCamera.PositionProperty, value);
			}
		}

		// Token: 0x17000F24 RID: 3876
		// (get) Token: 0x060046B7 RID: 18103 RVA: 0x00173BEF File Offset: 0x001721EF
		// (set) Token: 0x060046B8 RID: 18104 RVA: 0x00173C01 File Offset: 0x00172201
		public Vector3D LookDirection
		{
			get
			{
				return (Vector3D)base.GetValue(ProjectionCamera.LookDirectionProperty);
			}
			set
			{
				base.SetValueInternal(ProjectionCamera.LookDirectionProperty, value);
			}
		}

		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x060046B9 RID: 18105 RVA: 0x00173C14 File Offset: 0x00172214
		// (set) Token: 0x060046BA RID: 18106 RVA: 0x00173C26 File Offset: 0x00172226
		public Vector3D UpDirection
		{
			get
			{
				return (Vector3D)base.GetValue(ProjectionCamera.UpDirectionProperty);
			}
			set
			{
				base.SetValueInternal(ProjectionCamera.UpDirectionProperty, value);
			}
		}

		// Token: 0x060046BB RID: 18107 RVA: 0x00173C3C File Offset: 0x0017223C
		static ProjectionCamera()
		{
			Type typeFromHandle = typeof(ProjectionCamera);
			ProjectionCamera.NearPlaneDistanceProperty = Animatable.RegisterProperty("NearPlaneDistance", typeof(double), typeFromHandle, 0.125, new PropertyChangedCallback(ProjectionCamera.NearPlaneDistancePropertyChanged), null, true, null);
			ProjectionCamera.FarPlaneDistanceProperty = Animatable.RegisterProperty("FarPlaneDistance", typeof(double), typeFromHandle, double.PositiveInfinity, new PropertyChangedCallback(ProjectionCamera.FarPlaneDistancePropertyChanged), null, true, null);
			ProjectionCamera.PositionProperty = Animatable.RegisterProperty("Position", typeof(Point3D), typeFromHandle, default(Point3D), new PropertyChangedCallback(ProjectionCamera.PositionPropertyChanged), null, true, null);
			ProjectionCamera.LookDirectionProperty = Animatable.RegisterProperty("LookDirection", typeof(Vector3D), typeFromHandle, new Vector3D(0.0, 0.0, -1.0), new PropertyChangedCallback(ProjectionCamera.LookDirectionPropertyChanged), null, true, null);
			ProjectionCamera.UpDirectionProperty = Animatable.RegisterProperty("UpDirection", typeof(Vector3D), typeFromHandle, new Vector3D(0.0, 1.0, 0.0), new PropertyChangedCallback(ProjectionCamera.UpDirectionPropertyChanged), null, true, null);
		}

		// Token: 0x04002C3A RID: 11322
		public static readonly DependencyProperty NearPlaneDistanceProperty;

		// Token: 0x04002C3B RID: 11323
		public static readonly DependencyProperty FarPlaneDistanceProperty;

		// Token: 0x04002C3C RID: 11324
		public static readonly DependencyProperty PositionProperty;

		// Token: 0x04002C3D RID: 11325
		public static readonly DependencyProperty LookDirectionProperty;

		// Token: 0x04002C3E RID: 11326
		public static readonly DependencyProperty UpDirectionProperty;

		// Token: 0x04002C3F RID: 11327
		internal const double c_NearPlaneDistance = 0.125;

		// Token: 0x04002C40 RID: 11328
		internal const double c_FarPlaneDistance = double.PositiveInfinity;

		// Token: 0x04002C41 RID: 11329
		internal static Point3D s_Position = default(Point3D);

		// Token: 0x04002C42 RID: 11330
		internal static Vector3D s_LookDirection = new Vector3D(0.0, 0.0, -1.0);

		// Token: 0x04002C43 RID: 11331
		internal static Vector3D s_UpDirection = new Vector3D(0.0, 1.0, 0.0);
	}
}
