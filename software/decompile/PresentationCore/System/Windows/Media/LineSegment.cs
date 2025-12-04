using System;
using System.Windows.Media.Animation;

namespace System.Windows.Media
{
	// Token: 0x020005D4 RID: 1492
	public sealed class LineSegment : PathSegment
	{
		// Token: 0x06003BE0 RID: 15328 RVA: 0x00152C1B File Offset: 0x0015121B
		public LineSegment()
		{
		}

		// Token: 0x06003BE1 RID: 15329 RVA: 0x001546F0 File Offset: 0x00152CF0
		public LineSegment(Point point, bool isStroked)
		{
			this.Point = point;
			base.IsStroked = isStroked;
		}

		// Token: 0x06003BE2 RID: 15330 RVA: 0x00154706 File Offset: 0x00152D06
		internal LineSegment(Point point, bool isStroked, bool isSmoothJoin)
		{
			this.Point = point;
			base.IsStroked = isStroked;
			base.IsSmoothJoin = isSmoothJoin;
		}

		// Token: 0x06003BE3 RID: 15331 RVA: 0x00154724 File Offset: 0x00152D24
		internal override void AddToFigure(Matrix matrix, PathFigure figure, ref Point current)
		{
			current = this.Point;
			if (matrix.IsIdentity)
			{
				figure.Segments.Add(this);
				return;
			}
			Point point = current;
			point *= matrix;
			figure.Segments.Add(new LineSegment(point, base.IsStroked, base.IsSmoothJoin));
		}

		// Token: 0x06003BE4 RID: 15332 RVA: 0x0015477F File Offset: 0x00152D7F
		internal override void SerializeData(StreamGeometryContext ctx)
		{
			ctx.LineTo(this.Point, base.IsStroked, base.IsSmoothJoin);
		}

		// Token: 0x06003BE5 RID: 15333 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal override bool IsCurved()
		{
			return false;
		}

		// Token: 0x06003BE6 RID: 15334 RVA: 0x00154799 File Offset: 0x00152D99
		internal override string ConvertToString(string format, IFormatProvider provider)
		{
			return "L" + ((IFormattable)this.Point).ToString(format, provider);
		}

		// Token: 0x06003BE7 RID: 15335 RVA: 0x001547B7 File Offset: 0x00152DB7
		public new LineSegment Clone()
		{
			return (LineSegment)base.Clone();
		}

		// Token: 0x06003BE8 RID: 15336 RVA: 0x001547C4 File Offset: 0x00152DC4
		public new LineSegment CloneCurrentValue()
		{
			return (LineSegment)base.CloneCurrentValue();
		}

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06003BE9 RID: 15337 RVA: 0x001547D1 File Offset: 0x00152DD1
		// (set) Token: 0x06003BEA RID: 15338 RVA: 0x001547E3 File Offset: 0x00152DE3
		public Point Point
		{
			get
			{
				return (Point)base.GetValue(LineSegment.PointProperty);
			}
			set
			{
				base.SetValueInternal(LineSegment.PointProperty, value);
			}
		}

		// Token: 0x06003BEB RID: 15339 RVA: 0x001547F6 File Offset: 0x00152DF6
		protected override Freezable CreateInstanceCore()
		{
			return new LineSegment();
		}

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06003BEC RID: 15340 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06003BED RID: 15341 RVA: 0x00154800 File Offset: 0x00152E00
		static LineSegment()
		{
			Type typeFromHandle = typeof(LineSegment);
			LineSegment.PointProperty = Animatable.RegisterProperty("Point", typeof(Point), typeFromHandle, default(Point), null, null, false, null);
		}

		// Token: 0x040026D1 RID: 9937
		public static readonly DependencyProperty PointProperty;

		// Token: 0x040026D2 RID: 9938
		internal static Point s_Point;
	}
}
