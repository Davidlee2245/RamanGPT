using System;
using System.Collections.Generic;
using System.Windows.Media.Animation;
using MS.Internal;

namespace System.Windows.Media
{
	// Token: 0x0200068A RID: 1674
	public sealed class PolyBezierSegment : PathSegment
	{
		// Token: 0x060042EB RID: 17131 RVA: 0x00169EAB File Offset: 0x001684AB
		internal override string ConvertToString(string format, IFormatProvider provider)
		{
			if (this.Points == null)
			{
				return "";
			}
			return "C" + this.Points.ConvertToString(format, provider);
		}

		// Token: 0x060042EC RID: 17132 RVA: 0x00169ED2 File Offset: 0x001684D2
		public new PolyBezierSegment Clone()
		{
			return (PolyBezierSegment)base.Clone();
		}

		// Token: 0x060042ED RID: 17133 RVA: 0x00169EDF File Offset: 0x001684DF
		public new PolyBezierSegment CloneCurrentValue()
		{
			return (PolyBezierSegment)base.CloneCurrentValue();
		}

		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x060042EE RID: 17134 RVA: 0x00169EEC File Offset: 0x001684EC
		// (set) Token: 0x060042EF RID: 17135 RVA: 0x00169EFE File Offset: 0x001684FE
		public PointCollection Points
		{
			get
			{
				return (PointCollection)base.GetValue(PolyBezierSegment.PointsProperty);
			}
			set
			{
				base.SetValueInternal(PolyBezierSegment.PointsProperty, value);
			}
		}

		// Token: 0x060042F0 RID: 17136 RVA: 0x00169F0C File Offset: 0x0016850C
		protected override Freezable CreateInstanceCore()
		{
			return new PolyBezierSegment();
		}

		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x060042F1 RID: 17137 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x060042F2 RID: 17138 RVA: 0x00169F14 File Offset: 0x00168514
		static PolyBezierSegment()
		{
			Type typeFromHandle = typeof(PolyBezierSegment);
			PolyBezierSegment.PointsProperty = Animatable.RegisterProperty("Points", typeof(PointCollection), typeFromHandle, new FreezableDefaultValueFactory(PointCollection.Empty), null, null, false, null);
		}

		// Token: 0x060042F3 RID: 17139 RVA: 0x00152C1B File Offset: 0x0015121B
		public PolyBezierSegment()
		{
		}

		// Token: 0x060042F4 RID: 17140 RVA: 0x00169F5E File Offset: 0x0016855E
		public PolyBezierSegment(IEnumerable<Point> points, bool isStroked)
		{
			if (points == null)
			{
				throw new ArgumentNullException("points");
			}
			this.Points = new PointCollection(points);
			base.IsStroked = isStroked;
		}

		// Token: 0x060042F5 RID: 17141 RVA: 0x00169F87 File Offset: 0x00168587
		internal PolyBezierSegment(IEnumerable<Point> points, bool isStroked, bool isSmoothJoin)
		{
			if (points == null)
			{
				throw new ArgumentNullException("points");
			}
			this.Points = new PointCollection(points);
			base.IsStroked = isStroked;
			base.IsSmoothJoin = isSmoothJoin;
		}

		// Token: 0x060042F6 RID: 17142 RVA: 0x00169FB8 File Offset: 0x001685B8
		internal override void AddToFigure(Matrix matrix, PathFigure figure, ref Point current)
		{
			PointCollection points = this.Points;
			if (points != null && points.Count >= 3)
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
					figure.Segments.Add(new PolyBezierSegment(pointCollection, base.IsStroked, base.IsSmoothJoin));
				}
				current = points.Internal_GetItem(points.Count - 1);
			}
		}

		// Token: 0x060042F7 RID: 17143 RVA: 0x0016A063 File Offset: 0x00168663
		internal override bool IsEmpty()
		{
			return this.Points == null || this.Points.Count < 3;
		}

		// Token: 0x060042F8 RID: 17144 RVA: 0x0016A07D File Offset: 0x0016867D
		internal override bool IsCurved()
		{
			return !this.IsEmpty();
		}

		// Token: 0x060042F9 RID: 17145 RVA: 0x0016A088 File Offset: 0x00168688
		internal override void SerializeData(StreamGeometryContext ctx)
		{
			ctx.PolyBezierTo(this.Points, base.IsStroked, base.IsSmoothJoin);
		}

		// Token: 0x04002A1C RID: 10780
		public static readonly DependencyProperty PointsProperty;

		// Token: 0x04002A1D RID: 10781
		internal static PointCollection s_Points = PointCollection.Empty;
	}
}
