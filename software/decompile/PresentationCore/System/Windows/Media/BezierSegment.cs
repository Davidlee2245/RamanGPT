using System;
using System.Windows.Media.Animation;
using MS.Internal;

namespace System.Windows.Media
{
	// Token: 0x020005D3 RID: 1491
	public sealed class BezierSegment : PathSegment
	{
		// Token: 0x06003BCE RID: 15310 RVA: 0x00152C1B File Offset: 0x0015121B
		public BezierSegment()
		{
		}

		// Token: 0x06003BCF RID: 15311 RVA: 0x00154441 File Offset: 0x00152A41
		public BezierSegment(Point point1, Point point2, Point point3, bool isStroked)
		{
			this.Point1 = point1;
			this.Point2 = point2;
			this.Point3 = point3;
			base.IsStroked = isStroked;
		}

		// Token: 0x06003BD0 RID: 15312 RVA: 0x00154466 File Offset: 0x00152A66
		internal BezierSegment(Point point1, Point point2, Point point3, bool isStroked, bool isSmoothJoin)
		{
			this.Point1 = point1;
			this.Point2 = point2;
			this.Point3 = point3;
			base.IsStroked = isStroked;
			base.IsSmoothJoin = isSmoothJoin;
		}

		// Token: 0x06003BD1 RID: 15313 RVA: 0x00154494 File Offset: 0x00152A94
		internal override void AddToFigure(Matrix matrix, PathFigure figure, ref Point current)
		{
			current = this.Point3;
			if (matrix.IsIdentity)
			{
				figure.Segments.Add(this);
				return;
			}
			Point point = this.Point1;
			point *= matrix;
			Point point2 = this.Point2;
			point2 *= matrix;
			Point point3 = current;
			point3 *= matrix;
			figure.Segments.Add(new BezierSegment(point, point2, point3, base.IsStroked, base.IsSmoothJoin));
		}

		// Token: 0x06003BD2 RID: 15314 RVA: 0x0015450F File Offset: 0x00152B0F
		internal override void SerializeData(StreamGeometryContext ctx)
		{
			ctx.BezierTo(this.Point1, this.Point2, this.Point3, base.IsStroked, base.IsSmoothJoin);
		}

		// Token: 0x06003BD3 RID: 15315 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override bool IsCurved()
		{
			return true;
		}

		// Token: 0x06003BD4 RID: 15316 RVA: 0x00154538 File Offset: 0x00152B38
		internal override string ConvertToString(string format, IFormatProvider provider)
		{
			char numericListSeparator = TokenizerHelper.GetNumericListSeparator(provider);
			return string.Format(provider, string.Concat(new string[]
			{
				"C{1:",
				format,
				"}{0}{2:",
				format,
				"}{0}{3:",
				format,
				"}"
			}), new object[]
			{
				numericListSeparator,
				this.Point1,
				this.Point2,
				this.Point3
			});
		}

		// Token: 0x06003BD5 RID: 15317 RVA: 0x001545C2 File Offset: 0x00152BC2
		public new BezierSegment Clone()
		{
			return (BezierSegment)base.Clone();
		}

		// Token: 0x06003BD6 RID: 15318 RVA: 0x001545CF File Offset: 0x00152BCF
		public new BezierSegment CloneCurrentValue()
		{
			return (BezierSegment)base.CloneCurrentValue();
		}

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x06003BD7 RID: 15319 RVA: 0x001545DC File Offset: 0x00152BDC
		// (set) Token: 0x06003BD8 RID: 15320 RVA: 0x001545EE File Offset: 0x00152BEE
		public Point Point1
		{
			get
			{
				return (Point)base.GetValue(BezierSegment.Point1Property);
			}
			set
			{
				base.SetValueInternal(BezierSegment.Point1Property, value);
			}
		}

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x06003BD9 RID: 15321 RVA: 0x00154601 File Offset: 0x00152C01
		// (set) Token: 0x06003BDA RID: 15322 RVA: 0x00154613 File Offset: 0x00152C13
		public Point Point2
		{
			get
			{
				return (Point)base.GetValue(BezierSegment.Point2Property);
			}
			set
			{
				base.SetValueInternal(BezierSegment.Point2Property, value);
			}
		}

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06003BDB RID: 15323 RVA: 0x00154626 File Offset: 0x00152C26
		// (set) Token: 0x06003BDC RID: 15324 RVA: 0x00154638 File Offset: 0x00152C38
		public Point Point3
		{
			get
			{
				return (Point)base.GetValue(BezierSegment.Point3Property);
			}
			set
			{
				base.SetValueInternal(BezierSegment.Point3Property, value);
			}
		}

		// Token: 0x06003BDD RID: 15325 RVA: 0x0015464B File Offset: 0x00152C4B
		protected override Freezable CreateInstanceCore()
		{
			return new BezierSegment();
		}

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x06003BDE RID: 15326 RVA: 0x000B6CA1 File Offset: 0x000B52A1
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x06003BDF RID: 15327 RVA: 0x00154654 File Offset: 0x00152C54
		static BezierSegment()
		{
			Type typeFromHandle = typeof(BezierSegment);
			BezierSegment.Point1Property = Animatable.RegisterProperty("Point1", typeof(Point), typeFromHandle, default(Point), null, null, false, null);
			BezierSegment.Point2Property = Animatable.RegisterProperty("Point2", typeof(Point), typeFromHandle, default(Point), null, null, false, null);
			BezierSegment.Point3Property = Animatable.RegisterProperty("Point3", typeof(Point), typeFromHandle, default(Point), null, null, false, null);
		}

		// Token: 0x040026CB RID: 9931
		public static readonly DependencyProperty Point1Property;

		// Token: 0x040026CC RID: 9932
		public static readonly DependencyProperty Point2Property;

		// Token: 0x040026CD RID: 9933
		public static readonly DependencyProperty Point3Property;

		// Token: 0x040026CE RID: 9934
		internal static Point s_Point1;

		// Token: 0x040026CF RID: 9935
		internal static Point s_Point2;

		// Token: 0x040026D0 RID: 9936
		internal static Point s_Point3;
	}
}
