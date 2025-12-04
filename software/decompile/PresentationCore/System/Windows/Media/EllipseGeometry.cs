using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020005E0 RID: 1504
	public sealed class EllipseGeometry : Geometry
	{
		// Token: 0x06003C5A RID: 15450 RVA: 0x000ABB6E File Offset: 0x000AA16E
		public EllipseGeometry()
		{
		}

		// Token: 0x06003C5B RID: 15451 RVA: 0x00155B4C File Offset: 0x0015414C
		public EllipseGeometry(Rect rect)
		{
			if (rect.IsEmpty)
			{
				throw new ArgumentException(SR.Get("Rect_Empty", new object[]
				{
					"rect"
				}));
			}
			this.RadiusX = (rect.Right - rect.X) * 0.5;
			this.RadiusY = (rect.Bottom - rect.Y) * 0.5;
			this.Center = new Point(rect.X + this.RadiusX, rect.Y + this.RadiusY);
		}

		// Token: 0x06003C5C RID: 15452 RVA: 0x00155BEB File Offset: 0x001541EB
		public EllipseGeometry(Point center, double radiusX, double radiusY)
		{
			this.Center = center;
			this.RadiusX = radiusX;
			this.RadiusY = radiusY;
		}

		// Token: 0x06003C5D RID: 15453 RVA: 0x00155C08 File Offset: 0x00154208
		public EllipseGeometry(Point center, double radiusX, double radiusY, Transform transform) : this(center, radiusX, radiusY)
		{
			base.Transform = transform;
		}

		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x06003C5E RID: 15454 RVA: 0x00155C1C File Offset: 0x0015421C
		public override Rect Bounds
		{
			get
			{
				base.ReadPreamble();
				Transform transform = base.Transform;
				Rect boundsHelper;
				if (transform == null || transform.IsIdentity)
				{
					Point center = this.Center;
					double radiusX = this.RadiusX;
					double radiusY = this.RadiusY;
					boundsHelper = new Rect(center.X - Math.Abs(radiusX), center.Y - Math.Abs(radiusY), 2.0 * Math.Abs(radiusX), 2.0 * Math.Abs(radiusY));
				}
				else
				{
					Matrix geometryMatrix;
					Transform.GetTransformValue(transform, out geometryMatrix);
					boundsHelper = EllipseGeometry.GetBoundsHelper(null, Matrix.Identity, this.Center, this.RadiusX, this.RadiusY, geometryMatrix, Geometry.StandardFlatteningTolerance, ToleranceType.Absolute);
				}
				return boundsHelper;
			}
		}

		// Token: 0x06003C5F RID: 15455 RVA: 0x00155CD0 File Offset: 0x001542D0
		internal override Rect GetBoundsInternal(Pen pen, Matrix matrix, double tolerance, ToleranceType type)
		{
			Matrix geometryMatrix;
			Transform.GetTransformValue(base.Transform, out geometryMatrix);
			return EllipseGeometry.GetBoundsHelper(pen, matrix, this.Center, this.RadiusX, this.RadiusY, geometryMatrix, tolerance, type);
		}

		// Token: 0x06003C60 RID: 15456 RVA: 0x00155D08 File Offset: 0x00154308
		internal unsafe static Rect GetBoundsHelper(Pen pen, Matrix worldMatrix, Point center, double radiusX, double radiusY, Matrix geometryMatrix, double tolerance, ToleranceType type)
		{
			Rect boundsHelper;
			if ((pen == null || pen.DoesNotContainGaps) && worldMatrix.IsIdentity && geometryMatrix.IsIdentity)
			{
				double num = 0.0;
				if (Pen.ContributesToBounds(pen))
				{
					num = Math.Abs(pen.Thickness);
				}
				boundsHelper = new Rect(center.X - Math.Abs(radiusX) - 0.5 * num, center.Y - Math.Abs(radiusY) - 0.5 * num, 2.0 * Math.Abs(radiusX) + num, 2.0 * Math.Abs(radiusY) + num);
			}
			else
			{
				Point* ptr = stackalloc Point[checked(unchecked((UIntPtr)13) * (UIntPtr)sizeof(Point))];
				EllipseGeometry.GetPointList(ptr, 13U, center, radiusX, radiusY);
				byte[] array;
				byte* pTypes;
				if ((array = EllipseGeometry.s_roundedPathTypes) == null || array.Length == 0)
				{
					pTypes = null;
				}
				else
				{
					pTypes = &array[0];
				}
				boundsHelper = Geometry.GetBoundsHelper(pen, &worldMatrix, ptr, pTypes, 13U, 4U, &geometryMatrix, tolerance, type, false);
				array = null;
			}
			return boundsHelper;
		}

		// Token: 0x06003C61 RID: 15457 RVA: 0x00155E10 File Offset: 0x00154410
		internal unsafe override bool ContainsInternal(Pen pen, Point hitPoint, double tolerance, ToleranceType type)
		{
			Point* ptr = stackalloc Point[checked(unchecked((UIntPtr)this.GetPointCount()) * (UIntPtr)sizeof(Point))];
			EllipseGeometry.GetPointList(ptr, this.GetPointCount(), this.Center, this.RadiusX, this.RadiusY);
			byte[] typeList;
			byte* pTypes;
			if ((typeList = this.GetTypeList()) == null || typeList.Length == 0)
			{
				pTypes = null;
			}
			else
			{
				pTypes = &typeList[0];
			}
			return base.ContainsInternal(pen, hitPoint, tolerance, type, ptr, this.GetPointCount(), pTypes, this.GetSegmentCount());
		}

		// Token: 0x06003C62 RID: 15458 RVA: 0x000864F4 File Offset: 0x00084AF4
		public override bool IsEmpty()
		{
			return false;
		}

		// Token: 0x06003C63 RID: 15459 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool MayHaveCurves()
		{
			return true;
		}

		// Token: 0x06003C64 RID: 15460 RVA: 0x00155E84 File Offset: 0x00154484
		public override double GetArea(double tolerance, ToleranceType type)
		{
			base.ReadPreamble();
			double num = Math.Abs(this.RadiusX * this.RadiusY) * 3.141592653589793;
			Transform transform = base.Transform;
			if (transform != null && !transform.IsIdentity)
			{
				num *= Math.Abs(transform.Value.Determinant);
			}
			return num;
		}

		// Token: 0x06003C65 RID: 15461 RVA: 0x00155EE0 File Offset: 0x001544E0
		internal override PathFigureCollection GetTransformedFigureCollection(Transform transform)
		{
			Point[] pointList = this.GetPointList();
			Matrix combinedMatrix = base.GetCombinedMatrix(transform);
			if (!combinedMatrix.IsIdentity)
			{
				for (int i = 0; i < pointList.Length; i++)
				{
					pointList[i] *= combinedMatrix;
				}
			}
			return new PathFigureCollection
			{
				new PathFigure(pointList[0], new PathSegment[]
				{
					new BezierSegment(pointList[1], pointList[2], pointList[3], true, true),
					new BezierSegment(pointList[4], pointList[5], pointList[6], true, true),
					new BezierSegment(pointList[7], pointList[8], pointList[9], true, true),
					new BezierSegment(pointList[10], pointList[11], pointList[12], true, true)
				}, true)
			};
		}

		// Token: 0x06003C66 RID: 15462 RVA: 0x0012073C File Offset: 0x0011ED3C
		internal override PathGeometry GetAsPathGeometry()
		{
			PathStreamGeometryContext pathStreamGeometryContext = new PathStreamGeometryContext(FillRule.EvenOdd, base.Transform);
			PathGeometry.ParsePathGeometryData(this.GetPathGeometryData(), pathStreamGeometryContext);
			return pathStreamGeometryContext.GetPathGeometry();
		}

		// Token: 0x06003C67 RID: 15463 RVA: 0x00155FCC File Offset: 0x001545CC
		internal override Geometry.PathGeometryData GetPathGeometryData()
		{
			if (this.IsObviouslyEmpty())
			{
				return Geometry.GetEmptyPathGeometryData();
			}
			Geometry.PathGeometryData result = default(Geometry.PathGeometryData);
			result.FillRule = FillRule.EvenOdd;
			result.Matrix = CompositionResourceManager.TransformToMilMatrix3x2D(base.Transform);
			Point[] pointList = this.GetPointList();
			ByteStreamGeometryContext byteStreamGeometryContext = new ByteStreamGeometryContext();
			byteStreamGeometryContext.BeginFigure(pointList[0], true, true);
			for (int i = 0; i < 12; i += 3)
			{
				byteStreamGeometryContext.BezierTo(pointList[i + 1], pointList[i + 2], pointList[i + 3], true, true);
			}
			byteStreamGeometryContext.Close();
			result.SerializedData = byteStreamGeometryContext.GetData();
			return result;
		}

		// Token: 0x06003C68 RID: 15464 RVA: 0x0015606C File Offset: 0x0015466C
		private unsafe Point[] GetPointList()
		{
			Point[] array2;
			Point[] array = array2 = new Point[this.GetPointCount()];
			Point* points;
			if (array == null || array2.Length == 0)
			{
				points = null;
			}
			else
			{
				points = &array2[0];
			}
			EllipseGeometry.GetPointList(points, this.GetPointCount(), this.Center, this.RadiusX, this.RadiusY);
			array2 = null;
			return array;
		}

		// Token: 0x06003C69 RID: 15465 RVA: 0x001560BC File Offset: 0x001546BC
		private unsafe static void GetPointList(Point* points, uint pointsCount, Point center, double radiusX, double radiusY)
		{
			Invariant.Assert(pointsCount >= 13U);
			radiusX = Math.Abs(radiusX);
			radiusY = Math.Abs(radiusY);
			double num = radiusX * 0.5522847498307935;
			points->X = (points[1].X = (points[11].X = (points[12].X = center.X + radiusX)));
			points[2].X = (points[10].X = center.X + num);
			points[3].X = (points[9].X = center.X);
			points[4].X = (points[8].X = center.X - num);
			points[5].X = (points[6].X = (points[7].X = center.X - radiusX));
			num = radiusY * 0.5522847498307935;
			points[2].Y = (points[3].Y = (points[4].Y = center.Y + radiusY));
			points[1].Y = (points[5].Y = center.Y + num);
			points->Y = (points[6].Y = (points[12].Y = center.Y));
			points[7].Y = (points[11].Y = center.Y - num);
			points[8].Y = (points[9].Y = (points[10].Y = center.Y - radiusY));
		}

		// Token: 0x06003C6A RID: 15466 RVA: 0x00156316 File Offset: 0x00154916
		private byte[] GetTypeList()
		{
			return EllipseGeometry.s_roundedPathTypes;
		}

		// Token: 0x06003C6B RID: 15467 RVA: 0x0015631D File Offset: 0x0015491D
		private uint GetPointCount()
		{
			return 13U;
		}

		// Token: 0x06003C6C RID: 15468 RVA: 0x000C0EFB File Offset: 0x000BF4FB
		private uint GetSegmentCount()
		{
			return 4U;
		}

		// Token: 0x06003C6D RID: 15469 RVA: 0x00156321 File Offset: 0x00154921
		public new EllipseGeometry Clone()
		{
			return (EllipseGeometry)base.Clone();
		}

		// Token: 0x06003C6E RID: 15470 RVA: 0x0015632E File Offset: 0x0015492E
		public new EllipseGeometry CloneCurrentValue()
		{
			return (EllipseGeometry)base.CloneCurrentValue();
		}

		// Token: 0x06003C6F RID: 15471 RVA: 0x0015633B File Offset: 0x0015493B
		private static void RadiusXPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((EllipseGeometry)d).PropertyChanged(EllipseGeometry.RadiusXProperty);
		}

		// Token: 0x06003C70 RID: 15472 RVA: 0x0015634D File Offset: 0x0015494D
		private static void RadiusYPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((EllipseGeometry)d).PropertyChanged(EllipseGeometry.RadiusYProperty);
		}

		// Token: 0x06003C71 RID: 15473 RVA: 0x0015635F File Offset: 0x0015495F
		private static void CenterPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((EllipseGeometry)d).PropertyChanged(EllipseGeometry.CenterProperty);
		}

		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x06003C72 RID: 15474 RVA: 0x00156371 File Offset: 0x00154971
		// (set) Token: 0x06003C73 RID: 15475 RVA: 0x00156383 File Offset: 0x00154983
		public double RadiusX
		{
			get
			{
				return (double)base.GetValue(EllipseGeometry.RadiusXProperty);
			}
			set
			{
				base.SetValueInternal(EllipseGeometry.RadiusXProperty, value);
			}
		}

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x06003C74 RID: 15476 RVA: 0x00156396 File Offset: 0x00154996
		// (set) Token: 0x06003C75 RID: 15477 RVA: 0x001563A8 File Offset: 0x001549A8
		public double RadiusY
		{
			get
			{
				return (double)base.GetValue(EllipseGeometry.RadiusYProperty);
			}
			set
			{
				base.SetValueInternal(EllipseGeometry.RadiusYProperty, value);
			}
		}

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x06003C76 RID: 15478 RVA: 0x001563BB File Offset: 0x001549BB
		// (set) Token: 0x06003C77 RID: 15479 RVA: 0x001563CD File Offset: 0x001549CD
		public Point Center
		{
			get
			{
				return (Point)base.GetValue(EllipseGeometry.CenterProperty);
			}
			set
			{
				base.SetValueInternal(EllipseGeometry.CenterProperty, value);
			}
		}

		// Token: 0x06003C78 RID: 15480 RVA: 0x001563E0 File Offset: 0x001549E0
		protected override Freezable CreateInstanceCore()
		{
			return new EllipseGeometry();
		}

		// Token: 0x06003C79 RID: 15481 RVA: 0x001563E8 File Offset: 0x001549E8
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				Transform transform = base.Transform;
				DUCE.ResourceHandle hTransform;
				if (transform == null || transform == Transform.Identity)
				{
					hTransform = DUCE.ResourceHandle.Null;
				}
				else
				{
					hTransform = ((DUCE.IResource)transform).GetHandle(channel);
				}
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(EllipseGeometry.RadiusXProperty, channel);
				DUCE.ResourceHandle animationResourceHandle2 = base.GetAnimationResourceHandle(EllipseGeometry.RadiusYProperty, channel);
				DUCE.ResourceHandle animationResourceHandle3 = base.GetAnimationResourceHandle(EllipseGeometry.CenterProperty, channel);
				DUCE.MILCMD_ELLIPSEGEOMETRY milcmd_ELLIPSEGEOMETRY;
				milcmd_ELLIPSEGEOMETRY.Type = MILCMD.MilCmdEllipseGeometry;
				milcmd_ELLIPSEGEOMETRY.Handle = this._duceResource.GetHandle(channel);
				milcmd_ELLIPSEGEOMETRY.hTransform = hTransform;
				if (animationResourceHandle.IsNull)
				{
					milcmd_ELLIPSEGEOMETRY.RadiusX = this.RadiusX;
				}
				milcmd_ELLIPSEGEOMETRY.hRadiusXAnimations = animationResourceHandle;
				if (animationResourceHandle2.IsNull)
				{
					milcmd_ELLIPSEGEOMETRY.RadiusY = this.RadiusY;
				}
				milcmd_ELLIPSEGEOMETRY.hRadiusYAnimations = animationResourceHandle2;
				if (animationResourceHandle3.IsNull)
				{
					milcmd_ELLIPSEGEOMETRY.Center = this.Center;
				}
				milcmd_ELLIPSEGEOMETRY.hCenterAnimations = animationResourceHandle3;
				channel.SendCommand((byte*)(&milcmd_ELLIPSEGEOMETRY), sizeof(DUCE.MILCMD_ELLIPSEGEOMETRY));
			}
		}

		// Token: 0x06003C7A RID: 15482 RVA: 0x001564EC File Offset: 0x00154AEC
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_ELLIPSEGEOMETRY))
			{
				Transform transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).AddRefOnChannel(channel);
				}
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06003C7B RID: 15483 RVA: 0x00156538 File Offset: 0x00154B38
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				Transform transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).ReleaseOnChannel(channel);
				}
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x06003C7C RID: 15484 RVA: 0x0015656B File Offset: 0x00154B6B
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06003C7D RID: 15485 RVA: 0x00156579 File Offset: 0x00154B79
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06003C7E RID: 15486 RVA: 0x00156586 File Offset: 0x00154B86
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x06003C7F RID: 15487 RVA: 0x000B6CA1 File Offset: 0x000B52A1
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x06003C80 RID: 15488 RVA: 0x00156594 File Offset: 0x00154B94
		static EllipseGeometry()
		{
			Type typeFromHandle = typeof(EllipseGeometry);
			EllipseGeometry.RadiusXProperty = Animatable.RegisterProperty("RadiusX", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(EllipseGeometry.RadiusXPropertyChanged), null, true, null);
			EllipseGeometry.RadiusYProperty = Animatable.RegisterProperty("RadiusY", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(EllipseGeometry.RadiusYPropertyChanged), null, true, null);
			EllipseGeometry.CenterProperty = Animatable.RegisterProperty("Center", typeof(Point), typeFromHandle, default(Point), new PropertyChangedCallback(EllipseGeometry.CenterPropertyChanged), null, true, null);
		}

		// Token: 0x04002707 RID: 9991
		internal const double c_arcAsBezier = 0.5522847498307935;

		// Token: 0x04002708 RID: 9992
		private const uint c_segmentCount = 4U;

		// Token: 0x04002709 RID: 9993
		private const uint c_pointCount = 13U;

		// Token: 0x0400270A RID: 9994
		private const byte c_smoothBezier = 42;

		// Token: 0x0400270B RID: 9995
		private static readonly byte[] s_roundedPathTypes = new byte[]
		{
			58,
			42,
			42,
			42
		};

		// Token: 0x0400270C RID: 9996
		public static readonly DependencyProperty RadiusXProperty;

		// Token: 0x0400270D RID: 9997
		public static readonly DependencyProperty RadiusYProperty;

		// Token: 0x0400270E RID: 9998
		public static readonly DependencyProperty CenterProperty;

		// Token: 0x0400270F RID: 9999
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002710 RID: 10000
		internal const double c_RadiusX = 0.0;

		// Token: 0x04002711 RID: 10001
		internal const double c_RadiusY = 0.0;

		// Token: 0x04002712 RID: 10002
		internal static Point s_Center = default(Point);
	}
}
