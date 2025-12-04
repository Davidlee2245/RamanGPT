using System;
using System.Collections.Generic;
using System.Windows.Media.Composition;

namespace System.Windows.Media
{
	// Token: 0x02000121 RID: 289
	internal class PathStreamGeometryContext : CapacityStreamGeometryContext
	{
		// Token: 0x06000EB3 RID: 3763 RVA: 0x000AAC93 File Offset: 0x000A9293
		internal PathStreamGeometryContext()
		{
			this._pathGeometry = new PathGeometry();
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x000AACA8 File Offset: 0x000A92A8
		internal PathStreamGeometryContext(FillRule fillRule, Transform transform)
		{
			this._pathGeometry = new PathGeometry();
			if (fillRule != PathStreamGeometryContext.s_defaultFillRule)
			{
				this._pathGeometry.FillRule = fillRule;
			}
			if (transform != null && !transform.IsIdentity)
			{
				this._pathGeometry.Transform = transform.Clone();
			}
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x000AACF6 File Offset: 0x000A92F6
		internal override void SetFigureCount(int figureCount)
		{
			this._figures = new PathFigureCollection(figureCount);
			this._pathGeometry.Figures = this._figures;
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x000AAD15 File Offset: 0x000A9315
		internal override void SetSegmentCount(int segmentCount)
		{
			this._segments = new PathSegmentCollection(segmentCount);
			this._currentFigure.Segments = this._segments;
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x000AAD34 File Offset: 0x000A9334
		internal override void SetClosedState(bool isClosed)
		{
			if (isClosed != this._currentIsClosed)
			{
				this._currentFigure.IsClosed = isClosed;
				this._currentIsClosed = isClosed;
			}
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x000AAD54 File Offset: 0x000A9354
		public override void BeginFigure(Point startPoint, bool isFilled, bool isClosed)
		{
			if (this._currentFigure == null && this._figures == null)
			{
				this._figures = new PathFigureCollection();
				this._pathGeometry.Figures = this._figures;
			}
			this.FinishSegment();
			this._segments = null;
			this._currentFigure = new PathFigure();
			this._currentIsClosed = isClosed;
			if (startPoint != PathStreamGeometryContext.s_defaultValueForPathFigureStartPoint)
			{
				this._currentFigure.StartPoint = startPoint;
			}
			if (isClosed != PathStreamGeometryContext.s_defaultValueForPathFigureIsClosed)
			{
				this._currentFigure.IsClosed = isClosed;
			}
			if (isFilled != PathStreamGeometryContext.s_defaultValueForPathFigureIsFilled)
			{
				this._currentFigure.IsFilled = isFilled;
			}
			this._figures.Add(this._currentFigure);
			this._currentSegmentType = MIL_SEGMENT_TYPE.MilSegmentNone;
		}

		// Token: 0x06000EB9 RID: 3769 RVA: 0x000AAE05 File Offset: 0x000A9405
		public override void LineTo(Point point, bool isStroked, bool isSmoothJoin)
		{
			this.PrepareToAddPoints(1, isStroked, isSmoothJoin, MIL_SEGMENT_TYPE.MilSegmentPolyLine);
			this._currentSegmentPoints.Add(point);
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x000AAE1D File Offset: 0x000A941D
		public override void QuadraticBezierTo(Point point1, Point point2, bool isStroked, bool isSmoothJoin)
		{
			this.PrepareToAddPoints(2, isStroked, isSmoothJoin, MIL_SEGMENT_TYPE.MilSegmentPolyQuadraticBezier);
			this._currentSegmentPoints.Add(point1);
			this._currentSegmentPoints.Add(point2);
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x000AAE42 File Offset: 0x000A9442
		public override void BezierTo(Point point1, Point point2, Point point3, bool isStroked, bool isSmoothJoin)
		{
			this.PrepareToAddPoints(3, isStroked, isSmoothJoin, MIL_SEGMENT_TYPE.MilSegmentPolyBezier);
			this._currentSegmentPoints.Add(point1);
			this._currentSegmentPoints.Add(point2);
			this._currentSegmentPoints.Add(point3);
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x000AAE74 File Offset: 0x000A9474
		public override void PolyLineTo(IList<Point> points, bool isStroked, bool isSmoothJoin)
		{
			this.GenericPolyTo(points, isStroked, isSmoothJoin, MIL_SEGMENT_TYPE.MilSegmentPolyLine);
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x000AAE80 File Offset: 0x000A9480
		public override void PolyQuadraticBezierTo(IList<Point> points, bool isStroked, bool isSmoothJoin)
		{
			this.GenericPolyTo(points, isStroked, isSmoothJoin, MIL_SEGMENT_TYPE.MilSegmentPolyQuadraticBezier);
		}

		// Token: 0x06000EBE RID: 3774 RVA: 0x000AAE8C File Offset: 0x000A948C
		public override void PolyBezierTo(IList<Point> points, bool isStroked, bool isSmoothJoin)
		{
			this.GenericPolyTo(points, isStroked, isSmoothJoin, MIL_SEGMENT_TYPE.MilSegmentPolyBezier);
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x000AAE98 File Offset: 0x000A9498
		public override void ArcTo(Point point, Size size, double rotationAngle, bool isLargeArc, SweepDirection sweepDirection, bool isStroked, bool isSmoothJoin)
		{
			this.FinishSegment();
			if (this._segments == null)
			{
				this._segments = new PathSegmentCollection();
				this._currentFigure.Segments = this._segments;
			}
			ArcSegment arcSegment = new ArcSegment();
			arcSegment.Point = point;
			arcSegment.Size = size;
			if (isLargeArc != PathStreamGeometryContext.s_defaultValueForArcSegmentIsLargeArc)
			{
				arcSegment.IsLargeArc = isLargeArc;
			}
			if (sweepDirection != PathStreamGeometryContext.s_defaultValueForArcSegmentSweepDirection)
			{
				arcSegment.SweepDirection = sweepDirection;
			}
			if (rotationAngle != PathStreamGeometryContext.s_defaultValueForArcSegmentRotationAngle)
			{
				arcSegment.RotationAngle = rotationAngle;
			}
			if (isStroked != PathStreamGeometryContext.s_defaultValueForPathSegmentIsStroked)
			{
				arcSegment.IsStroked = isStroked;
			}
			if (isSmoothJoin != PathStreamGeometryContext.s_defaultValueForPathSegmentIsSmoothJoin)
			{
				arcSegment.IsSmoothJoin = isSmoothJoin;
			}
			this._segments.Add(arcSegment);
			this._currentSegmentType = MIL_SEGMENT_TYPE.MilSegmentArc;
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x00087B63 File Offset: 0x00086163
		public override void Close()
		{
		}

		// Token: 0x06000EC1 RID: 3777 RVA: 0x000AAF49 File Offset: 0x000A9549
		internal PathGeometry GetPathGeometry()
		{
			this.FinishSegment();
			return this._pathGeometry;
		}

		// Token: 0x06000EC2 RID: 3778 RVA: 0x000AAF58 File Offset: 0x000A9558
		private void GenericPolyTo(IList<Point> points, bool isStroked, bool isSmoothJoin, MIL_SEGMENT_TYPE segmentType)
		{
			int count = points.Count;
			this.PrepareToAddPoints(count, isStroked, isSmoothJoin, segmentType);
			for (int i = 0; i < count; i++)
			{
				this._currentSegmentPoints.Add(points[i]);
			}
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x000AAF98 File Offset: 0x000A9598
		private void PrepareToAddPoints(int count, bool isStroked, bool isSmoothJoin, MIL_SEGMENT_TYPE segmentType)
		{
			if (this._currentSegmentType != segmentType || this._currentSegmentIsStroked != isStroked || this._currentSegmentIsSmoothJoin != isSmoothJoin)
			{
				this.FinishSegment();
				this._currentSegmentType = segmentType;
				this._currentSegmentIsStroked = isStroked;
				this._currentSegmentIsSmoothJoin = isSmoothJoin;
			}
			if (this._currentSegmentPoints == null)
			{
				this._currentSegmentPoints = new PointCollection();
			}
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x000AAFF0 File Offset: 0x000A95F0
		private void FinishSegment()
		{
			if (this._currentSegmentPoints != null)
			{
				int count = this._currentSegmentPoints.Count;
				if (this._segments == null)
				{
					this._segments = new PathSegmentCollection();
					this._currentFigure.Segments = this._segments;
				}
				PathSegment pathSegment;
				switch (this._currentSegmentType)
				{
				case MIL_SEGMENT_TYPE.MilSegmentPolyLine:
					if (count == 1)
					{
						pathSegment = new LineSegment
						{
							Point = this._currentSegmentPoints[0]
						};
					}
					else
					{
						pathSegment = new PolyLineSegment
						{
							Points = this._currentSegmentPoints
						};
					}
					break;
				case MIL_SEGMENT_TYPE.MilSegmentPolyBezier:
					if (count == 3)
					{
						pathSegment = new BezierSegment
						{
							Point1 = this._currentSegmentPoints[0],
							Point2 = this._currentSegmentPoints[1],
							Point3 = this._currentSegmentPoints[2]
						};
					}
					else
					{
						pathSegment = new PolyBezierSegment
						{
							Points = this._currentSegmentPoints
						};
					}
					break;
				case MIL_SEGMENT_TYPE.MilSegmentPolyQuadraticBezier:
					if (count == 2)
					{
						pathSegment = new QuadraticBezierSegment
						{
							Point1 = this._currentSegmentPoints[0],
							Point2 = this._currentSegmentPoints[1]
						};
					}
					else
					{
						pathSegment = new PolyQuadraticBezierSegment
						{
							Points = this._currentSegmentPoints
						};
					}
					break;
				default:
					pathSegment = null;
					break;
				}
				if (this._currentSegmentIsStroked != PathStreamGeometryContext.s_defaultValueForPathSegmentIsStroked)
				{
					pathSegment.IsStroked = this._currentSegmentIsStroked;
				}
				if (this._currentSegmentIsSmoothJoin != PathStreamGeometryContext.s_defaultValueForPathSegmentIsSmoothJoin)
				{
					pathSegment.IsSmoothJoin = this._currentSegmentIsSmoothJoin;
				}
				this._segments.Add(pathSegment);
				this._currentSegmentPoints = null;
				this._currentSegmentType = MIL_SEGMENT_TYPE.MilSegmentNone;
			}
		}

		// Token: 0x04000B04 RID: 2820
		private PathGeometry _pathGeometry;

		// Token: 0x04000B05 RID: 2821
		private PathFigureCollection _figures;

		// Token: 0x04000B06 RID: 2822
		private PathFigure _currentFigure;

		// Token: 0x04000B07 RID: 2823
		private PathSegmentCollection _segments;

		// Token: 0x04000B08 RID: 2824
		private bool _currentIsClosed;

		// Token: 0x04000B09 RID: 2825
		private MIL_SEGMENT_TYPE _currentSegmentType;

		// Token: 0x04000B0A RID: 2826
		private PointCollection _currentSegmentPoints;

		// Token: 0x04000B0B RID: 2827
		private bool _currentSegmentIsStroked;

		// Token: 0x04000B0C RID: 2828
		private bool _currentSegmentIsSmoothJoin;

		// Token: 0x04000B0D RID: 2829
		private static FillRule s_defaultFillRule = (FillRule)PathGeometry.FillRuleProperty.GetDefaultValue(typeof(PathGeometry));

		// Token: 0x04000B0E RID: 2830
		private static bool s_defaultValueForPathFigureIsClosed = (bool)PathFigure.IsClosedProperty.GetDefaultValue(typeof(PathFigure));

		// Token: 0x04000B0F RID: 2831
		private static bool s_defaultValueForPathFigureIsFilled = (bool)PathFigure.IsFilledProperty.GetDefaultValue(typeof(PathFigure));

		// Token: 0x04000B10 RID: 2832
		private static Point s_defaultValueForPathFigureStartPoint = (Point)PathFigure.StartPointProperty.GetDefaultValue(typeof(PathFigure));

		// Token: 0x04000B11 RID: 2833
		private static bool s_defaultValueForPathSegmentIsStroked = (bool)PathSegment.IsStrokedProperty.GetDefaultValue(typeof(PathSegment));

		// Token: 0x04000B12 RID: 2834
		private static bool s_defaultValueForPathSegmentIsSmoothJoin = (bool)PathSegment.IsSmoothJoinProperty.GetDefaultValue(typeof(PathSegment));

		// Token: 0x04000B13 RID: 2835
		private static bool s_defaultValueForArcSegmentIsLargeArc = (bool)ArcSegment.IsLargeArcProperty.GetDefaultValue(typeof(ArcSegment));

		// Token: 0x04000B14 RID: 2836
		private static SweepDirection s_defaultValueForArcSegmentSweepDirection = (SweepDirection)ArcSegment.SweepDirectionProperty.GetDefaultValue(typeof(ArcSegment));

		// Token: 0x04000B15 RID: 2837
		private static double s_defaultValueForArcSegmentRotationAngle = (double)ArcSegment.RotationAngleProperty.GetDefaultValue(typeof(ArcSegment));
	}
}
