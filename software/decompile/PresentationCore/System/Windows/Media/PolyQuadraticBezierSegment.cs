using System;
using System.Collections.Generic;
using System.Windows.Media.Animation;
using MS.Internal;

namespace System.Windows.Media
{
	// Token: 0x02000692 RID: 1682
	public sealed class PolyQuadraticBezierSegment : PathSegment
	{
		// Token: 0x0600430F RID: 17167 RVA: 0x0016A3DC File Offset: 0x001689DC
		internal override string ConvertToString(string format, IFormatProvider provider)
		{
			if (this.Points == null)
			{
				return "";
			}
			return "Q" + this.Points.ConvertToString(format, provider);
		}

		// Token: 0x06004310 RID: 17168 RVA: 0x0016A403 File Offset: 0x00168A03
		public new PolyQuadraticBezierSegment Clone()
		{
			return (PolyQuadraticBezierSegment)base.Clone();
		}

		// Token: 0x06004311 RID: 17169 RVA: 0x0016A410 File Offset: 0x00168A10
		public new PolyQuadraticBezierSegment CloneCurrentValue()
		{
			return (PolyQuadraticBezierSegment)base.CloneCurrentValue();
		}

		// Token: 0x17000E98 RID: 3736
		// (get) Token: 0x06004312 RID: 17170 RVA: 0x0016A41D File Offset: 0x00168A1D
		// (set) Token: 0x06004313 RID: 17171 RVA: 0x0016A42F File Offset: 0x00168A2F
		public PointCollection Points
		{
			get
			{
				return (PointCollection)base.GetValue(PolyQuadraticBezierSegment.PointsProperty);
			}
			set
			{
				base.SetValueInternal(PolyQuadraticBezierSegment.PointsProperty, value);
			}
		}

		// Token: 0x06004314 RID: 17172 RVA: 0x0016A43D File Offset: 0x00168A3D
		protected override Freezable CreateInstanceCore()
		{
			return new PolyQuadraticBezierSegment();
		}

		// Token: 0x17000E99 RID: 3737
		// (get) Token: 0x06004315 RID: 17173 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06004316 RID: 17174 RVA: 0x0016A444 File Offset: 0x00168A44
		static PolyQuadraticBezierSegment()
		{
			Type typeFromHandle = typeof(PolyQuadraticBezierSegment);
			PolyQuadraticBezierSegment.PointsProperty = Animatable.RegisterProperty("Points", typeof(PointCollection), typeFromHandle, new FreezableDefaultValueFactory(PointCollection.Empty), null, null, false, null);
		}

		// Token: 0x06004317 RID: 17175 RVA: 0x00152C1B File Offset: 0x0015121B
		public PolyQuadraticBezierSegment()
		{
		}

		// Token: 0x06004318 RID: 17176 RVA: 0x0016A48E File Offset: 0x00168A8E
		public PolyQuadraticBezierSegment(IEnumerable<Point> points, bool isStroked)
		{
			if (points == null)
			{
				throw new ArgumentNullException("points");
			}
			this.Points = new PointCollection(points);
			base.IsStroked = isStroked;
		}

		// Token: 0x06004319 RID: 17177 RVA: 0x0016A4B7 File Offset: 0x00168AB7
		internal PolyQuadraticBezierSegment(IEnumerable<Point> points, bool isStroked, bool isSmoothJoin)
		{
			if (points == null)
			{
				throw new ArgumentNullException("points");
			}
			this.Points = new PointCollection(points);
			base.IsStroked = isStroked;
			base.IsSmoothJoin = isSmoothJoin;
		}

		// Token: 0x0600431A RID: 17178 RVA: 0x0016A4E8 File Offset: 0x00168AE8
		internal override void AddToFigure(Matrix matrix, PathFigure figure, ref Point current)
		{
			PointCollection points = this.Points;
			if (points != null && points.Count >= 2)
			{
				if (matrix.IsIdentity)
				{
					figure.Segments.Add(this);
				}
				else
				{
					PointCollection pointCollection = new PointCollection();
					Point point = default(Point);
					int count = points.Count;
					for (int i = 0; i < count; i++)
					{
						point = points.Internal_GetItem(i);
						point *= matrix;
						pointCollection.Add(point);
					}
					figure.Segments.Add(new PolyQuadraticBezierSegment(pointCollection, base.IsStroked, base.IsSmoothJoin));
				}
				current = points.Internal_GetItem(points.Count - 1);
			}
		}

		// Token: 0x0600431B RID: 17179 RVA: 0x0016A593 File Offset: 0x00168B93
		internal override bool IsEmpty()
		{
			return this.Points == null || this.Points.Count < 2;
		}

		// Token: 0x0600431C RID: 17180 RVA: 0x0016A07D File Offset: 0x0016867D
		internal override bool IsCurved()
		{
			return !this.IsEmpty();
		}

		// Token: 0x0600431D RID: 17181 RVA: 0x0016A5AD File Offset: 0x00168BAD
		internal override void SerializeData(StreamGeometryContext ctx)
		{
			ctx.PolyQuadraticBezierTo(this.Points, base.IsStroked, base.IsSmoothJoin);
		}

		// Token: 0x04002A40 RID: 10816
		public static readonly DependencyProperty PointsProperty;

		// Token: 0x04002A41 RID: 10817
		internal static PointCollection s_Points = PointCollection.Empty;
	}
}
