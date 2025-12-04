using System;
using System.Collections.Generic;
using System.Windows.Media.Animation;
using MS.Internal;

namespace System.Windows.Media
{
	// Token: 0x02000689 RID: 1673
	public sealed class PolyLineSegment : PathSegment
	{
		// Token: 0x060042DC RID: 17116 RVA: 0x00169CBE File Offset: 0x001682BE
		internal override string ConvertToString(string format, IFormatProvider provider)
		{
			if (this.IsEmpty())
			{
				return "";
			}
			return "L" + this.Points.ConvertToString(format, provider);
		}

		// Token: 0x060042DD RID: 17117 RVA: 0x00169CE5 File Offset: 0x001682E5
		public new PolyLineSegment Clone()
		{
			return (PolyLineSegment)base.Clone();
		}

		// Token: 0x060042DE RID: 17118 RVA: 0x00169CF2 File Offset: 0x001682F2
		public new PolyLineSegment CloneCurrentValue()
		{
			return (PolyLineSegment)base.CloneCurrentValue();
		}

		// Token: 0x17000E90 RID: 3728
		// (get) Token: 0x060042DF RID: 17119 RVA: 0x00169CFF File Offset: 0x001682FF
		// (set) Token: 0x060042E0 RID: 17120 RVA: 0x00169D11 File Offset: 0x00168311
		public PointCollection Points
		{
			get
			{
				return (PointCollection)base.GetValue(PolyLineSegment.PointsProperty);
			}
			set
			{
				base.SetValueInternal(PolyLineSegment.PointsProperty, value);
			}
		}

		// Token: 0x060042E1 RID: 17121 RVA: 0x00169D1F File Offset: 0x0016831F
		protected override Freezable CreateInstanceCore()
		{
			return new PolyLineSegment();
		}

		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x060042E2 RID: 17122 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x060042E3 RID: 17123 RVA: 0x00169D28 File Offset: 0x00168328
		static PolyLineSegment()
		{
			Type typeFromHandle = typeof(PolyLineSegment);
			PolyLineSegment.PointsProperty = Animatable.RegisterProperty("Points", typeof(PointCollection), typeFromHandle, new FreezableDefaultValueFactory(PointCollection.Empty), null, null, false, null);
		}

		// Token: 0x060042E4 RID: 17124 RVA: 0x00152C1B File Offset: 0x0015121B
		public PolyLineSegment()
		{
		}

		// Token: 0x060042E5 RID: 17125 RVA: 0x00169D72 File Offset: 0x00168372
		public PolyLineSegment(IEnumerable<Point> points, bool isStroked)
		{
			if (points == null)
			{
				throw new ArgumentNullException("points");
			}
			this.Points = new PointCollection(points);
			base.IsStroked = isStroked;
		}

		// Token: 0x060042E6 RID: 17126 RVA: 0x00169D9B File Offset: 0x0016839B
		internal PolyLineSegment(IEnumerable<Point> points, bool isStroked, bool isSmoothJoin)
		{
			if (points == null)
			{
				throw new ArgumentNullException("points");
			}
			this.Points = new PointCollection(points);
			base.IsStroked = isStroked;
			base.IsSmoothJoin = isSmoothJoin;
		}

		// Token: 0x060042E7 RID: 17127 RVA: 0x00169DCC File Offset: 0x001683CC
		internal override void AddToFigure(Matrix matrix, PathFigure figure, ref Point current)
		{
			PointCollection points = this.Points;
			if (points != null && points.Count >= 1)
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
					figure.Segments.Add(new PolyLineSegment(pointCollection, base.IsStroked, base.IsSmoothJoin));
				}
				current = points.Internal_GetItem(points.Count - 1);
			}
		}

		// Token: 0x060042E8 RID: 17128 RVA: 0x00169E77 File Offset: 0x00168477
		internal override bool IsEmpty()
		{
			return this.Points == null || this.Points.Count < 1;
		}

		// Token: 0x060042E9 RID: 17129 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal override bool IsCurved()
		{
			return false;
		}

		// Token: 0x060042EA RID: 17130 RVA: 0x00169E91 File Offset: 0x00168491
		internal override void SerializeData(StreamGeometryContext ctx)
		{
			ctx.PolyLineTo(this.Points, base.IsStroked, base.IsSmoothJoin);
		}

		// Token: 0x04002A1A RID: 10778
		public static readonly DependencyProperty PointsProperty;

		// Token: 0x04002A1B RID: 10779
		internal static PointCollection s_Points = PointCollection.Empty;
	}
}
