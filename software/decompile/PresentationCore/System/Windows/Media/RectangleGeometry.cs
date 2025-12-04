using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal;

namespace System.Windows.Media
{
	// Token: 0x02000418 RID: 1048
	public sealed class RectangleGeometry : Geometry
	{
		// Token: 0x06002C71 RID: 11377 RVA: 0x000ABB6E File Offset: 0x000AA16E
		public RectangleGeometry()
		{
		}

		// Token: 0x06002C72 RID: 11378 RVA: 0x001200F0 File Offset: 0x0011E6F0
		public RectangleGeometry(Rect rect)
		{
			this.Rect = rect;
		}

		// Token: 0x06002C73 RID: 11379 RVA: 0x001200FF File Offset: 0x0011E6FF
		public RectangleGeometry(Rect rect, double radiusX, double radiusY) : this(rect)
		{
			this.RadiusX = radiusX;
			this.RadiusY = radiusY;
		}

		// Token: 0x06002C74 RID: 11380 RVA: 0x00120116 File Offset: 0x0011E716
		public RectangleGeometry(Rect rect, double radiusX, double radiusY, Transform transform) : this(rect, radiusX, radiusY)
		{
			base.Transform = transform;
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06002C75 RID: 11381 RVA: 0x0012012C File Offset: 0x0011E72C
		public override Rect Bounds
		{
			get
			{
				base.ReadPreamble();
				Rect rect = this.Rect;
				Transform transform = base.Transform;
				Rect result;
				if (rect.IsEmpty)
				{
					result = Rect.Empty;
				}
				else if (transform == null || transform.IsIdentity)
				{
					result = rect;
				}
				else
				{
					double radiusX = this.RadiusX;
					double radiusY = this.RadiusY;
					if (radiusX == 0.0 && radiusY == 0.0)
					{
						result = rect;
						transform.TransformRect(ref result);
					}
					else
					{
						Matrix geometryMatrix;
						Transform.GetTransformValue(transform, out geometryMatrix);
						result = RectangleGeometry.GetBoundsHelper(null, Matrix.Identity, rect, radiusX, radiusY, geometryMatrix, Geometry.StandardFlatteningTolerance, ToleranceType.Absolute);
					}
				}
				return result;
			}
		}

		// Token: 0x06002C76 RID: 11382 RVA: 0x001201C4 File Offset: 0x0011E7C4
		internal override bool AreClose(Geometry geometry)
		{
			RectangleGeometry rectangleGeometry = geometry as RectangleGeometry;
			if (rectangleGeometry != null)
			{
				Rect rect = this.Rect;
				Rect rect2 = rectangleGeometry.Rect;
				return DoubleUtil.AreClose(rect.X, rect2.X) && DoubleUtil.AreClose(rect.Y, rect2.Y) && DoubleUtil.AreClose(rect.Width, rect2.Width) && DoubleUtil.AreClose(rect.Height, rect2.Height) && DoubleUtil.AreClose(this.RadiusX, rectangleGeometry.RadiusX) && DoubleUtil.AreClose(this.RadiusY, rectangleGeometry.RadiusY) && this.Transform == rectangleGeometry.Transform && this.IsFrozen == rectangleGeometry.IsFrozen;
			}
			return base.AreClose(geometry);
		}

		// Token: 0x06002C77 RID: 11383 RVA: 0x00120294 File Offset: 0x0011E894
		internal override Rect GetBoundsInternal(Pen pen, Matrix worldMatrix, double tolerance, ToleranceType type)
		{
			Matrix geometryMatrix;
			Transform.GetTransformValue(base.Transform, out geometryMatrix);
			return RectangleGeometry.GetBoundsHelper(pen, worldMatrix, this.Rect, this.RadiusX, this.RadiusY, geometryMatrix, tolerance, type);
		}

		// Token: 0x06002C78 RID: 11384 RVA: 0x001202CC File Offset: 0x0011E8CC
		internal unsafe static Rect GetBoundsHelper(Pen pen, Matrix worldMatrix, Rect rect, double radiusX, double radiusY, Matrix geometryMatrix, double tolerance, ToleranceType type)
		{
			Rect result;
			if (rect.IsEmpty)
			{
				result = Rect.Empty;
			}
			else if ((pen == null || pen.DoesNotContainGaps) && geometryMatrix.IsIdentity && worldMatrix.IsIdentity)
			{
				result = rect;
				if (Pen.ContributesToBounds(pen))
				{
					double num = Math.Abs(pen.Thickness);
					result.X -= 0.5 * num;
					result.Y -= 0.5 * num;
					result.Width += num;
					result.Height += num;
				}
			}
			else
			{
				uint num2;
				uint segmentCount;
				RectangleGeometry.GetCounts(rect, radiusX, radiusY, out num2, out segmentCount);
				Invariant.Assert(num2 > 0U);
				Point* ptr = stackalloc Point[checked(unchecked((UIntPtr)num2) * (UIntPtr)sizeof(Point))];
				RectangleGeometry.GetPointList(ptr, num2, rect, radiusX, radiusY);
				byte[] array;
				byte* pTypes;
				if ((array = RectangleGeometry.GetTypeList(rect, radiusX, radiusY)) == null || array.Length == 0)
				{
					pTypes = null;
				}
				else
				{
					pTypes = &array[0];
				}
				result = Geometry.GetBoundsHelper(pen, &worldMatrix, ptr, pTypes, num2, segmentCount, &geometryMatrix, tolerance, type, false);
				array = null;
			}
			return result;
		}

		// Token: 0x06002C79 RID: 11385 RVA: 0x001203F4 File Offset: 0x0011E9F4
		internal unsafe override bool ContainsInternal(Pen pen, Point hitPoint, double tolerance, ToleranceType type)
		{
			if (this.IsEmpty())
			{
				return false;
			}
			double radiusX = this.RadiusX;
			double radiusY = this.RadiusY;
			Rect rect = this.Rect;
			uint pointCount = this.GetPointCount(rect, radiusX, radiusY);
			uint segmentCount = this.GetSegmentCount(rect, radiusX, radiusY);
			Point* ptr = stackalloc Point[checked(unchecked((UIntPtr)pointCount) * (UIntPtr)sizeof(Point))];
			RectangleGeometry.GetPointList(ptr, pointCount, rect, radiusX, radiusY);
			byte[] typeList;
			byte* pTypes;
			if ((typeList = RectangleGeometry.GetTypeList(rect, radiusX, radiusY)) == null || typeList.Length == 0)
			{
				pTypes = null;
			}
			else
			{
				pTypes = &typeList[0];
			}
			return base.ContainsInternal(pen, hitPoint, tolerance, type, ptr, pointCount, pTypes, segmentCount);
		}

		// Token: 0x06002C7A RID: 11386 RVA: 0x00120484 File Offset: 0x0011EA84
		public override double GetArea(double tolerance, ToleranceType type)
		{
			base.ReadPreamble();
			if (this.IsEmpty())
			{
				return 0.0;
			}
			double radiusX = this.RadiusX;
			double radiusY = this.RadiusY;
			Rect rect = this.Rect;
			double num = Math.Abs(rect.Width * rect.Height);
			num -= Math.Abs(radiusX * radiusY) * 0.8584073464102069;
			Transform transform = base.Transform;
			if (!transform.IsIdentity)
			{
				num *= Math.Abs(transform.Value.Determinant);
			}
			return num;
		}

		// Token: 0x06002C7B RID: 11387 RVA: 0x00120514 File Offset: 0x0011EB14
		internal override PathFigureCollection GetTransformedFigureCollection(Transform transform)
		{
			if (this.IsEmpty())
			{
				return null;
			}
			Matrix combinedMatrix = base.GetCombinedMatrix(transform);
			double radiusX = this.RadiusX;
			double radiusY = this.RadiusY;
			Rect rect = this.Rect;
			if (RectangleGeometry.IsRounded(radiusX, radiusY))
			{
				Point[] pointList = this.GetPointList(rect, radiusX, radiusY);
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
						new LineSegment(pointList[4], true, true),
						new BezierSegment(pointList[5], pointList[6], pointList[7], true, true),
						new LineSegment(pointList[8], true, true),
						new BezierSegment(pointList[9], pointList[10], pointList[11], true, true),
						new LineSegment(pointList[12], true, true),
						new BezierSegment(pointList[13], pointList[14], pointList[15], true, true)
					}, true)
				};
			}
			return new PathFigureCollection
			{
				new PathFigure(rect.TopLeft * combinedMatrix, new PathSegment[]
				{
					new PolyLineSegment(new Point[]
					{
						rect.TopRight * combinedMatrix,
						rect.BottomRight * combinedMatrix,
						rect.BottomLeft * combinedMatrix
					}, true)
				}, true)
			};
		}

		// Token: 0x06002C7C RID: 11388 RVA: 0x001206F3 File Offset: 0x0011ECF3
		internal static bool IsRounded(double radiusX, double radiusY)
		{
			return radiusX != 0.0 && radiusY != 0.0;
		}

		// Token: 0x06002C7D RID: 11389 RVA: 0x00120712 File Offset: 0x0011ED12
		internal bool IsRounded()
		{
			return this.RadiusX != 0.0 && this.RadiusY != 0.0;
		}

		// Token: 0x06002C7E RID: 11390 RVA: 0x0012073C File Offset: 0x0011ED3C
		internal override PathGeometry GetAsPathGeometry()
		{
			PathStreamGeometryContext pathStreamGeometryContext = new PathStreamGeometryContext(FillRule.EvenOdd, base.Transform);
			PathGeometry.ParsePathGeometryData(this.GetPathGeometryData(), pathStreamGeometryContext);
			return pathStreamGeometryContext.GetPathGeometry();
		}

		// Token: 0x06002C7F RID: 11391 RVA: 0x00120768 File Offset: 0x0011ED68
		internal override Geometry.PathGeometryData GetPathGeometryData()
		{
			if (this.IsObviouslyEmpty())
			{
				return Geometry.GetEmptyPathGeometryData();
			}
			Geometry.PathGeometryData result = default(Geometry.PathGeometryData);
			result.FillRule = FillRule.EvenOdd;
			result.Matrix = CompositionResourceManager.TransformToMilMatrix3x2D(base.Transform);
			double radiusX = this.RadiusX;
			double radiusY = this.RadiusY;
			Rect rect = this.Rect;
			ByteStreamGeometryContext byteStreamGeometryContext = new ByteStreamGeometryContext();
			if (RectangleGeometry.IsRounded(radiusX, radiusY))
			{
				Point[] pointList = this.GetPointList(rect, radiusX, radiusY);
				byteStreamGeometryContext.BeginFigure(pointList[0], true, true);
				byteStreamGeometryContext.BezierTo(pointList[1], pointList[2], pointList[3], true, false);
				byteStreamGeometryContext.LineTo(pointList[4], true, false);
				byteStreamGeometryContext.BezierTo(pointList[5], pointList[6], pointList[7], true, false);
				byteStreamGeometryContext.LineTo(pointList[8], true, false);
				byteStreamGeometryContext.BezierTo(pointList[9], pointList[10], pointList[11], true, false);
				byteStreamGeometryContext.LineTo(pointList[12], true, false);
				byteStreamGeometryContext.BezierTo(pointList[13], pointList[14], pointList[15], true, false);
			}
			else
			{
				byteStreamGeometryContext.BeginFigure(rect.TopLeft, true, true);
				byteStreamGeometryContext.LineTo(this.Rect.TopRight, true, false);
				byteStreamGeometryContext.LineTo(this.Rect.BottomRight, true, false);
				byteStreamGeometryContext.LineTo(this.Rect.BottomLeft, true, false);
			}
			byteStreamGeometryContext.Close();
			result.SerializedData = byteStreamGeometryContext.GetData();
			return result;
		}

		// Token: 0x06002C80 RID: 11392 RVA: 0x00120918 File Offset: 0x0011EF18
		private unsafe Point[] GetPointList(Rect rect, double radiusX, double radiusY)
		{
			uint pointCount = this.GetPointCount(rect, radiusX, radiusY);
			Point[] array2;
			Point[] array = array2 = new Point[pointCount];
			Point* points;
			if (array == null || array2.Length == 0)
			{
				points = null;
			}
			else
			{
				points = &array2[0];
			}
			RectangleGeometry.GetPointList(points, pointCount, rect, radiusX, radiusY);
			array2 = null;
			return array;
		}

		// Token: 0x06002C81 RID: 11393 RVA: 0x0012095C File Offset: 0x0011EF5C
		private unsafe static void GetPointList(Point* points, uint pointsCount, Rect rect, double radiusX, double radiusY)
		{
			if (RectangleGeometry.IsRounded(radiusX, radiusY))
			{
				Invariant.Assert(pointsCount >= RectangleGeometry.c_roundedPointCount);
				radiusX = Math.Min(rect.Width * 0.5, Math.Abs(radiusX));
				radiusY = Math.Min(rect.Height * 0.5, Math.Abs(radiusY));
				double num = 0.44771525016920655 * radiusX;
				double num2 = 0.44771525016920655 * radiusY;
				points[1].X = (points->X = (points[15].X = (points[14].X = rect.X)));
				points[2].X = (points[13].X = rect.X + num);
				points[3].X = (points[12].X = rect.X + radiusX);
				points[4].X = (points[11].X = rect.Right - radiusX);
				points[5].X = (points[10].X = rect.Right - num);
				points[6].X = (points[7].X = (points[8].X = (points[9].X = rect.Right)));
				points[2].Y = (points[3].Y = (points[4].Y = (points[5].Y = rect.Y)));
				points[1].Y = (points[6].Y = rect.Y + num2);
				points->Y = (points[7].Y = rect.Y + radiusY);
				points[15].Y = (points[8].Y = rect.Bottom - radiusY);
				points[14].Y = (points[9].Y = rect.Bottom - num2);
				points[13].Y = (points[12].Y = (points[11].Y = (points[10].Y = rect.Bottom)));
				points[16] = *points;
				return;
			}
			Invariant.Assert(pointsCount >= 5U);
			points->X = (points[3].X = (points[4].X = rect.X));
			points[1].X = (points[2].X = rect.Right);
			points->Y = (points[1].Y = (points[4].Y = rect.Y));
			points[2].Y = (points[3].Y = rect.Bottom);
		}

		// Token: 0x06002C82 RID: 11394 RVA: 0x00120D52 File Offset: 0x0011F352
		private static byte[] GetTypeList(Rect rect, double radiusX, double radiusY)
		{
			if (rect.IsEmpty)
			{
				return null;
			}
			if (RectangleGeometry.IsRounded(radiusX, radiusY))
			{
				return RectangleGeometry.s_roundedPathTypes;
			}
			return RectangleGeometry.s_squaredPathTypes;
		}

		// Token: 0x06002C83 RID: 11395 RVA: 0x00120D73 File Offset: 0x0011F373
		private uint GetPointCount(Rect rect, double radiusX, double radiusY)
		{
			if (rect.IsEmpty)
			{
				return 0U;
			}
			if (RectangleGeometry.IsRounded(radiusX, radiusY))
			{
				return RectangleGeometry.c_roundedPointCount;
			}
			return 5U;
		}

		// Token: 0x06002C84 RID: 11396 RVA: 0x00120D90 File Offset: 0x0011F390
		private uint GetSegmentCount(Rect rect, double radiusX, double radiusY)
		{
			if (rect.IsEmpty)
			{
				return 0U;
			}
			if (RectangleGeometry.IsRounded(radiusX, radiusY))
			{
				return RectangleGeometry.c_roundedSegmentCount;
			}
			return 4U;
		}

		// Token: 0x06002C85 RID: 11397 RVA: 0x00120DAD File Offset: 0x0011F3AD
		private static void GetCounts(Rect rect, double radiusX, double radiusY, out uint pointCount, out uint segmentCount)
		{
			if (rect.IsEmpty)
			{
				pointCount = 0U;
				segmentCount = 0U;
				return;
			}
			if (RectangleGeometry.IsRounded(radiusX, radiusY))
			{
				pointCount = RectangleGeometry.c_roundedPointCount;
				segmentCount = RectangleGeometry.c_roundedSegmentCount;
				return;
			}
			pointCount = 5U;
			segmentCount = 4U;
		}

		// Token: 0x06002C86 RID: 11398 RVA: 0x00120DE0 File Offset: 0x0011F3E0
		public override bool IsEmpty()
		{
			return this.Rect.IsEmpty;
		}

		// Token: 0x06002C87 RID: 11399 RVA: 0x00120DFB File Offset: 0x0011F3FB
		public override bool MayHaveCurves()
		{
			return this.IsRounded();
		}

		// Token: 0x06002C88 RID: 11400 RVA: 0x00120E03 File Offset: 0x0011F403
		public new RectangleGeometry Clone()
		{
			return (RectangleGeometry)base.Clone();
		}

		// Token: 0x06002C89 RID: 11401 RVA: 0x00120E10 File Offset: 0x0011F410
		public new RectangleGeometry CloneCurrentValue()
		{
			return (RectangleGeometry)base.CloneCurrentValue();
		}

		// Token: 0x06002C8A RID: 11402 RVA: 0x00120E1D File Offset: 0x0011F41D
		private static void RadiusXPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((RectangleGeometry)d).PropertyChanged(RectangleGeometry.RadiusXProperty);
		}

		// Token: 0x06002C8B RID: 11403 RVA: 0x00120E2F File Offset: 0x0011F42F
		private static void RadiusYPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((RectangleGeometry)d).PropertyChanged(RectangleGeometry.RadiusYProperty);
		}

		// Token: 0x06002C8C RID: 11404 RVA: 0x00120E41 File Offset: 0x0011F441
		private static void RectPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((RectangleGeometry)d).PropertyChanged(RectangleGeometry.RectProperty);
		}

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x06002C8D RID: 11405 RVA: 0x00120E53 File Offset: 0x0011F453
		// (set) Token: 0x06002C8E RID: 11406 RVA: 0x00120E65 File Offset: 0x0011F465
		public double RadiusX
		{
			get
			{
				return (double)base.GetValue(RectangleGeometry.RadiusXProperty);
			}
			set
			{
				base.SetValueInternal(RectangleGeometry.RadiusXProperty, value);
			}
		}

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x06002C8F RID: 11407 RVA: 0x00120E78 File Offset: 0x0011F478
		// (set) Token: 0x06002C90 RID: 11408 RVA: 0x00120E8A File Offset: 0x0011F48A
		public double RadiusY
		{
			get
			{
				return (double)base.GetValue(RectangleGeometry.RadiusYProperty);
			}
			set
			{
				base.SetValueInternal(RectangleGeometry.RadiusYProperty, value);
			}
		}

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x06002C91 RID: 11409 RVA: 0x00120E9D File Offset: 0x0011F49D
		// (set) Token: 0x06002C92 RID: 11410 RVA: 0x00120EAF File Offset: 0x0011F4AF
		public Rect Rect
		{
			get
			{
				return (Rect)base.GetValue(RectangleGeometry.RectProperty);
			}
			set
			{
				base.SetValueInternal(RectangleGeometry.RectProperty, value);
			}
		}

		// Token: 0x06002C93 RID: 11411 RVA: 0x00120EC2 File Offset: 0x0011F4C2
		protected override Freezable CreateInstanceCore()
		{
			return new RectangleGeometry();
		}

		// Token: 0x06002C94 RID: 11412 RVA: 0x00120ECC File Offset: 0x0011F4CC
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
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(RectangleGeometry.RadiusXProperty, channel);
				DUCE.ResourceHandle animationResourceHandle2 = base.GetAnimationResourceHandle(RectangleGeometry.RadiusYProperty, channel);
				DUCE.ResourceHandle animationResourceHandle3 = base.GetAnimationResourceHandle(RectangleGeometry.RectProperty, channel);
				DUCE.MILCMD_RECTANGLEGEOMETRY milcmd_RECTANGLEGEOMETRY;
				milcmd_RECTANGLEGEOMETRY.Type = MILCMD.MilCmdRectangleGeometry;
				milcmd_RECTANGLEGEOMETRY.Handle = this._duceResource.GetHandle(channel);
				milcmd_RECTANGLEGEOMETRY.hTransform = hTransform;
				if (animationResourceHandle.IsNull)
				{
					milcmd_RECTANGLEGEOMETRY.RadiusX = this.RadiusX;
				}
				milcmd_RECTANGLEGEOMETRY.hRadiusXAnimations = animationResourceHandle;
				if (animationResourceHandle2.IsNull)
				{
					milcmd_RECTANGLEGEOMETRY.RadiusY = this.RadiusY;
				}
				milcmd_RECTANGLEGEOMETRY.hRadiusYAnimations = animationResourceHandle2;
				if (animationResourceHandle3.IsNull)
				{
					milcmd_RECTANGLEGEOMETRY.Rect = this.Rect;
				}
				milcmd_RECTANGLEGEOMETRY.hRectAnimations = animationResourceHandle3;
				channel.SendCommand((byte*)(&milcmd_RECTANGLEGEOMETRY), sizeof(DUCE.MILCMD_RECTANGLEGEOMETRY));
			}
		}

		// Token: 0x06002C95 RID: 11413 RVA: 0x00120FD0 File Offset: 0x0011F5D0
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_RECTANGLEGEOMETRY))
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

		// Token: 0x06002C96 RID: 11414 RVA: 0x0012101C File Offset: 0x0011F61C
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

		// Token: 0x06002C97 RID: 11415 RVA: 0x0012104F File Offset: 0x0011F64F
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06002C98 RID: 11416 RVA: 0x0012105D File Offset: 0x0011F65D
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06002C99 RID: 11417 RVA: 0x0012106A File Offset: 0x0011F66A
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x06002C9A RID: 11418 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06002C9B RID: 11419 RVA: 0x00121078 File Offset: 0x0011F678
		static RectangleGeometry()
		{
			Type typeFromHandle = typeof(RectangleGeometry);
			RectangleGeometry.RadiusXProperty = Animatable.RegisterProperty("RadiusX", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(RectangleGeometry.RadiusXPropertyChanged), null, true, null);
			RectangleGeometry.RadiusYProperty = Animatable.RegisterProperty("RadiusY", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(RectangleGeometry.RadiusYPropertyChanged), null, true, null);
			RectangleGeometry.RectProperty = Animatable.RegisterProperty("Rect", typeof(Rect), typeFromHandle, Rect.Empty, new PropertyChangedCallback(RectangleGeometry.RectPropertyChanged), null, true, null);
		}

		// Token: 0x04001E1D RID: 7709
		private static uint c_roundedSegmentCount = 8U;

		// Token: 0x04001E1E RID: 7710
		private static uint c_roundedPointCount = 17U;

		// Token: 0x04001E1F RID: 7711
		private static byte smoothBezier = 42;

		// Token: 0x04001E20 RID: 7712
		private static byte smoothLine = 9;

		// Token: 0x04001E21 RID: 7713
		private static byte[] s_roundedPathTypes = new byte[]
		{
			58,
			RectangleGeometry.smoothLine,
			RectangleGeometry.smoothBezier,
			RectangleGeometry.smoothLine,
			RectangleGeometry.smoothBezier,
			RectangleGeometry.smoothLine,
			RectangleGeometry.smoothBezier,
			RectangleGeometry.smoothLine
		};

		// Token: 0x04001E22 RID: 7714
		private const uint c_squaredSegmentCount = 4U;

		// Token: 0x04001E23 RID: 7715
		private const uint c_squaredPointCount = 5U;

		// Token: 0x04001E24 RID: 7716
		private static readonly byte[] s_squaredPathTypes = new byte[]
		{
			17,
			1,
			1,
			1
		};

		// Token: 0x04001E25 RID: 7717
		public static readonly DependencyProperty RadiusXProperty;

		// Token: 0x04001E26 RID: 7718
		public static readonly DependencyProperty RadiusYProperty;

		// Token: 0x04001E27 RID: 7719
		public static readonly DependencyProperty RectProperty;

		// Token: 0x04001E28 RID: 7720
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04001E29 RID: 7721
		internal const double c_RadiusX = 0.0;

		// Token: 0x04001E2A RID: 7722
		internal const double c_RadiusY = 0.0;

		// Token: 0x04001E2B RID: 7723
		internal static Rect s_Rect = Rect.Empty;
	}
}
