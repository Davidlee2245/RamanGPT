using System;
using System.Windows.Media.Animation;
using MS.Internal;

namespace System.Windows.Media
{
	// Token: 0x02000691 RID: 1681
	public sealed class QuadraticBezierSegment : PathSegment
	{
		// Token: 0x06004300 RID: 17152 RVA: 0x00152C1B File Offset: 0x0015121B
		public QuadraticBezierSegment()
		{
		}

		// Token: 0x06004301 RID: 17153 RVA: 0x0016A1D2 File Offset: 0x001687D2
		public QuadraticBezierSegment(Point point1, Point point2, bool isStroked)
		{
			this.Point1 = point1;
			this.Point2 = point2;
			base.IsStroked = isStroked;
		}

		// Token: 0x06004302 RID: 17154 RVA: 0x0016A1EF File Offset: 0x001687EF
		internal QuadraticBezierSegment(Point point1, Point point2, bool isStroked, bool isSmoothJoin)
		{
			this.Point1 = point1;
			this.Point2 = point2;
			base.IsStroked = isStroked;
			base.IsSmoothJoin = isSmoothJoin;
		}

		// Token: 0x06004303 RID: 17155 RVA: 0x0016A214 File Offset: 0x00168814
		internal override void AddToFigure(Matrix matrix, PathFigure figure, ref Point current)
		{
			current = this.Point2;
			if (matrix.IsIdentity)
			{
				figure.Segments.Add(this);
				return;
			}
			Point point = this.Point1;
			point *= matrix;
			Point point2 = current;
			point2 *= matrix;
			figure.Segments.Add(new QuadraticBezierSegment(point, point2, base.IsStroked, base.IsSmoothJoin));
		}

		// Token: 0x06004304 RID: 17156 RVA: 0x0016A27F File Offset: 0x0016887F
		internal override void SerializeData(StreamGeometryContext ctx)
		{
			ctx.QuadraticBezierTo(this.Point1, this.Point2, base.IsStroked, base.IsSmoothJoin);
		}

		// Token: 0x06004305 RID: 17157 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override bool IsCurved()
		{
			return true;
		}

		// Token: 0x06004306 RID: 17158 RVA: 0x0016A2A0 File Offset: 0x001688A0
		internal override string ConvertToString(string format, IFormatProvider provider)
		{
			char numericListSeparator = TokenizerHelper.GetNumericListSeparator(provider);
			return string.Format(provider, string.Concat(new string[]
			{
				"Q{1:",
				format,
				"}{0}{2:",
				format,
				"}"
			}), numericListSeparator, this.Point1, this.Point2);
		}

		// Token: 0x06004307 RID: 17159 RVA: 0x0016A301 File Offset: 0x00168901
		public new QuadraticBezierSegment Clone()
		{
			return (QuadraticBezierSegment)base.Clone();
		}

		// Token: 0x06004308 RID: 17160 RVA: 0x0016A30E File Offset: 0x0016890E
		public new QuadraticBezierSegment CloneCurrentValue()
		{
			return (QuadraticBezierSegment)base.CloneCurrentValue();
		}

		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x06004309 RID: 17161 RVA: 0x0016A31B File Offset: 0x0016891B
		// (set) Token: 0x0600430A RID: 17162 RVA: 0x0016A32D File Offset: 0x0016892D
		public Point Point1
		{
			get
			{
				return (Point)base.GetValue(QuadraticBezierSegment.Point1Property);
			}
			set
			{
				base.SetValueInternal(QuadraticBezierSegment.Point1Property, value);
			}
		}

		// Token: 0x17000E97 RID: 3735
		// (get) Token: 0x0600430B RID: 17163 RVA: 0x0016A340 File Offset: 0x00168940
		// (set) Token: 0x0600430C RID: 17164 RVA: 0x0016A352 File Offset: 0x00168952
		public Point Point2
		{
			get
			{
				return (Point)base.GetValue(QuadraticBezierSegment.Point2Property);
			}
			set
			{
				base.SetValueInternal(QuadraticBezierSegment.Point2Property, value);
			}
		}

		// Token: 0x0600430D RID: 17165 RVA: 0x0016A365 File Offset: 0x00168965
		protected override Freezable CreateInstanceCore()
		{
			return new QuadraticBezierSegment();
		}

		// Token: 0x0600430E RID: 17166 RVA: 0x0016A36C File Offset: 0x0016896C
		static QuadraticBezierSegment()
		{
			Type typeFromHandle = typeof(QuadraticBezierSegment);
			QuadraticBezierSegment.Point1Property = Animatable.RegisterProperty("Point1", typeof(Point), typeFromHandle, default(Point), null, null, false, null);
			QuadraticBezierSegment.Point2Property = Animatable.RegisterProperty("Point2", typeof(Point), typeFromHandle, default(Point), null, null, false, null);
		}

		// Token: 0x04002A3C RID: 10812
		public static readonly DependencyProperty Point1Property;

		// Token: 0x04002A3D RID: 10813
		public static readonly DependencyProperty Point2Property;

		// Token: 0x04002A3E RID: 10814
		internal static Point s_Point1;

		// Token: 0x04002A3F RID: 10815
		internal static Point s_Point2;
	}
}
