using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Ink;

namespace MS.Internal.Ink
{
	// Token: 0x0200033C RID: 828
	internal class Lasso
	{
		// Token: 0x060022FE RID: 8958 RVA: 0x000F89CD File Offset: 0x000F6FCD
		internal Lasso()
		{
			this._points = new List<Point>();
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x060022FF RID: 8959 RVA: 0x000F89EB File Offset: 0x000F6FEB
		// (set) Token: 0x06002300 RID: 8960 RVA: 0x000F89F3 File Offset: 0x000F6FF3
		internal Rect Bounds
		{
			get
			{
				return this._bounds;
			}
			set
			{
				this._bounds = value;
			}
		}

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x06002301 RID: 8961 RVA: 0x000F89FC File Offset: 0x000F6FFC
		internal bool IsEmpty
		{
			get
			{
				return this._points.Count < 3;
			}
		}

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06002302 RID: 8962 RVA: 0x000F8A0C File Offset: 0x000F700C
		internal int PointCount
		{
			get
			{
				return this._points.Count;
			}
		}

		// Token: 0x170006EF RID: 1775
		internal Point this[int index]
		{
			get
			{
				return this._points[index];
			}
		}

		// Token: 0x06002304 RID: 8964 RVA: 0x000F8A28 File Offset: 0x000F7028
		internal void AddPoints(IEnumerable<Point> points)
		{
			foreach (Point point in points)
			{
				this.AddPoint(point);
			}
		}

		// Token: 0x06002305 RID: 8965 RVA: 0x000F8A70 File Offset: 0x000F7070
		internal void AddPoint(Point point)
		{
			if (!this.Filter(point))
			{
				this.AddPointImpl(point);
			}
		}

		// Token: 0x06002306 RID: 8966 RVA: 0x000F8A84 File Offset: 0x000F7084
		internal bool Contains(Point point)
		{
			if (!this._bounds.Contains(point))
			{
				return false;
			}
			bool flag = false;
			int num = this._points.Count;
			while (--num >= 0)
			{
				if (!DoubleUtil.AreClose(this._points[num].Y, point.Y))
				{
					flag = (point.Y < this._points[num].Y);
					break;
				}
			}
			bool flag2 = false;
			Point point2 = this._points[this._points.Count - 1];
			for (int i = 0; i < this._points.Count; i++)
			{
				Point point3 = this._points[i];
				if (DoubleUtil.AreClose(point3.Y, point.Y))
				{
					if (DoubleUtil.AreClose(point3.X, point.X))
					{
						flag2 = true;
						break;
					}
					if (i != 0 && DoubleUtil.AreClose(point2.Y, point.Y) && DoubleUtil.GreaterThanOrClose(point.X, Math.Min(point2.X, point3.X)) && DoubleUtil.LessThanOrClose(point.X, Math.Max(point2.X, point3.X)))
					{
						flag2 = true;
						break;
					}
				}
				else if (flag != point.Y < point3.Y)
				{
					flag = !flag;
					if (DoubleUtil.GreaterThanOrClose(point.X, Math.Max(point2.X, point3.X)))
					{
						flag2 = !flag2;
					}
					else if (DoubleUtil.GreaterThanOrClose(point.X, Math.Min(point2.X, point3.X)))
					{
						Vector vector = point3 - point2;
						double value = point2.X + vector.X / vector.Y * (point.Y - point2.Y);
						if (DoubleUtil.GreaterThanOrClose(point.X, value))
						{
							flag2 = !flag2;
						}
					}
				}
				point2 = point3;
			}
			return flag2;
		}

		// Token: 0x06002307 RID: 8967 RVA: 0x000F8C9C File Offset: 0x000F729C
		internal StrokeIntersection[] HitTest(StrokeNodeIterator iterator)
		{
			if (this._points.Count < 3)
			{
				return Array.Empty<StrokeIntersection>();
			}
			Point point = default(Point);
			Point point2 = this._points[this._points.Count - 1];
			Rect rect = Rect.Empty;
			Lasso.LassoCrossing item = Lasso.LassoCrossing.EmptyCrossing;
			List<Lasso.LassoCrossing> list = new List<Lasso.LassoCrossing>();
			for (int i = 0; i < iterator.Count; i++)
			{
				StrokeNode strokeNode = iterator[i];
				Rect bounds = strokeNode.GetBounds();
				rect.Union(bounds);
				if (rect.IntersectsWith(this._bounds))
				{
					Point point3 = point2;
					foreach (Point point4 in this._points)
					{
						Rect rect2 = new Rect(point3, point4);
						if (!rect.IntersectsWith(rect2))
						{
							point3 = point4;
						}
						else
						{
							StrokeFIndices newFIndices = strokeNode.CutTest(point3, point4);
							point3 = point4;
							if (!newFIndices.IsEmpty)
							{
								Lasso.LassoCrossing lassoCrossing = new Lasso.LassoCrossing(newFIndices, strokeNode);
								if (!item.Merge(lassoCrossing))
								{
									list.Add(item);
									item = lassoCrossing;
								}
							}
						}
					}
				}
				rect = bounds;
				point = strokeNode.Position;
			}
			if (!item.IsEmpty)
			{
				list.Add(item);
			}
			if (list.Count != 0)
			{
				Lasso.SortAndMerge(ref list);
				List<StrokeIntersection> list2 = new List<StrokeIntersection>();
				this.ProduceHitTestResults(list, list2);
				return list2.ToArray();
			}
			if (this.Contains(point))
			{
				return new StrokeIntersection[]
				{
					StrokeIntersection.Full
				};
			}
			return Array.Empty<StrokeIntersection>();
		}

		// Token: 0x06002308 RID: 8968 RVA: 0x000F8E3C File Offset: 0x000F743C
		private static void SortAndMerge(ref List<Lasso.LassoCrossing> crossingList)
		{
			crossingList.Sort();
			List<Lasso.LassoCrossing> list = new List<Lasso.LassoCrossing>();
			Lasso.LassoCrossing item = Lasso.LassoCrossing.EmptyCrossing;
			foreach (Lasso.LassoCrossing lassoCrossing in crossingList)
			{
				if (!item.Merge(lassoCrossing))
				{
					list.Add(item);
					item = lassoCrossing;
				}
			}
			if (!item.IsEmpty)
			{
				list.Add(item);
			}
			crossingList = list;
		}

		// Token: 0x06002309 RID: 8969 RVA: 0x000F8EC0 File Offset: 0x000F74C0
		private bool SegmentWithinLasso(StrokeNode strokeNode, double fIndex)
		{
			bool result;
			if (DoubleUtil.AreClose(fIndex, StrokeFIndices.BeforeFirst))
			{
				result = this.Contains(strokeNode.GetPointAt(0.0));
			}
			else if (DoubleUtil.AreClose(fIndex, StrokeFIndices.AfterLast))
			{
				result = this.Contains(strokeNode.Position);
			}
			else
			{
				result = this.Contains(strokeNode.GetPointAt(fIndex));
			}
			return result;
		}

		// Token: 0x0600230A RID: 8970 RVA: 0x000F8F20 File Offset: 0x000F7520
		private void ProduceHitTestResults(List<Lasso.LassoCrossing> crossingList, List<StrokeIntersection> strokeIntersections)
		{
			bool flag = false;
			for (int i = 0; i <= crossingList.Count; i++)
			{
				bool flag2 = false;
				bool flag3 = true;
				StrokeIntersection item = default(StrokeIntersection);
				if (i == 0)
				{
					item.HitBegin = StrokeFIndices.BeforeFirst;
					item.InBegin = StrokeFIndices.BeforeFirst;
				}
				else
				{
					Lasso.LassoCrossing lassoCrossing = crossingList[i - 1];
					item.InBegin = lassoCrossing.FIndices.EndFIndex;
					lassoCrossing = crossingList[i - 1];
					item.HitBegin = lassoCrossing.FIndices.BeginFIndex;
					flag2 = this.SegmentWithinLasso(crossingList[i - 1].EndNode, item.InBegin);
				}
				if (i == crossingList.Count)
				{
					if (DoubleUtil.AreClose(item.InBegin, StrokeFIndices.AfterLast))
					{
						item.InEnd = StrokeFIndices.BeforeFirst;
					}
					else
					{
						item.InEnd = StrokeFIndices.AfterLast;
					}
					item.HitEnd = StrokeFIndices.AfterLast;
				}
				else
				{
					Lasso.LassoCrossing lassoCrossing = crossingList[i];
					item.InEnd = lassoCrossing.FIndices.BeginFIndex;
					if (DoubleUtil.AreClose(item.InEnd, StrokeFIndices.BeforeFirst))
					{
						item.InBegin = StrokeFIndices.AfterLast;
					}
					lassoCrossing = crossingList[i];
					item.HitEnd = lassoCrossing.FIndices.EndFIndex;
					flag2 = this.SegmentWithinLasso(crossingList[i].StartNode, item.InEnd);
					if (!flag2 && !this.SegmentWithinLasso(crossingList[i].EndNode, item.HitEnd))
					{
						flag2 = true;
						lassoCrossing = crossingList[i];
						item.HitBegin = lassoCrossing.FIndices.BeginFIndex;
						item.InBegin = StrokeFIndices.AfterLast;
						item.InEnd = StrokeFIndices.BeforeFirst;
						flag3 = false;
					}
				}
				if (flag2)
				{
					if (i > 0 && flag && flag3)
					{
						StrokeIntersection value = strokeIntersections[strokeIntersections.Count - 1];
						if (value.InSegment.IsEmpty)
						{
							value.InBegin = item.InBegin;
						}
						value.InEnd = item.InEnd;
						value.HitEnd = item.HitEnd;
						strokeIntersections[strokeIntersections.Count - 1] = value;
					}
					else
					{
						strokeIntersections.Add(item);
					}
					if (DoubleUtil.AreClose(item.HitEnd, StrokeFIndices.AfterLast))
					{
						return;
					}
				}
				flag = flag2;
			}
		}

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x0600230B RID: 8971 RVA: 0x000F9161 File Offset: 0x000F7761
		// (set) Token: 0x0600230C RID: 8972 RVA: 0x000F9169 File Offset: 0x000F7769
		internal bool IsIncrementalLassoDirty
		{
			get
			{
				return this._incrementalLassoDirty;
			}
			set
			{
				this._incrementalLassoDirty = value;
			}
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x0600230D RID: 8973 RVA: 0x000F9172 File Offset: 0x000F7772
		protected List<Point> PointsList
		{
			get
			{
				return this._points;
			}
		}

		// Token: 0x0600230E RID: 8974 RVA: 0x000F917C File Offset: 0x000F777C
		protected virtual bool Filter(Point point)
		{
			if (this._points.Count == 0)
			{
				return false;
			}
			Point point2 = this._points[this._points.Count - 1];
			Vector vector = point - point2;
			return Math.Abs(vector.X) < Lasso.MinDistance && Math.Abs(vector.Y) < Lasso.MinDistance;
		}

		// Token: 0x0600230F RID: 8975 RVA: 0x000F91E1 File Offset: 0x000F77E1
		protected virtual void AddPointImpl(Point point)
		{
			this._points.Add(point);
			this._bounds.Union(point);
		}

		// Token: 0x04001673 RID: 5747
		private List<Point> _points;

		// Token: 0x04001674 RID: 5748
		private Rect _bounds = Rect.Empty;

		// Token: 0x04001675 RID: 5749
		private bool _incrementalLassoDirty;

		// Token: 0x04001676 RID: 5750
		private static readonly double MinDistance = 1.0;

		// Token: 0x0200033D RID: 829
		private struct LassoCrossing : IComparable
		{
			// Token: 0x06002311 RID: 8977 RVA: 0x000F920C File Offset: 0x000F780C
			public LassoCrossing(StrokeFIndices newFIndices, StrokeNode strokeNode)
			{
				this.FIndices = newFIndices;
				this.EndNode = strokeNode;
				this.StartNode = strokeNode;
			}

			// Token: 0x06002312 RID: 8978 RVA: 0x000F9230 File Offset: 0x000F7830
			public override string ToString()
			{
				return this.FIndices.ToString();
			}

			// Token: 0x170006F2 RID: 1778
			// (get) Token: 0x06002313 RID: 8979 RVA: 0x000F9244 File Offset: 0x000F7844
			public static Lasso.LassoCrossing EmptyCrossing
			{
				get
				{
					return new Lasso.LassoCrossing
					{
						FIndices = StrokeFIndices.Empty
					};
				}
			}

			// Token: 0x170006F3 RID: 1779
			// (get) Token: 0x06002314 RID: 8980 RVA: 0x000F9266 File Offset: 0x000F7866
			public bool IsEmpty
			{
				get
				{
					return this.FIndices.IsEmpty;
				}
			}

			// Token: 0x06002315 RID: 8981 RVA: 0x000F9274 File Offset: 0x000F7874
			public int CompareTo(object obj)
			{
				Lasso.LassoCrossing lassoCrossing = (Lasso.LassoCrossing)obj;
				if (lassoCrossing.IsEmpty && this.IsEmpty)
				{
					return 0;
				}
				if (lassoCrossing.IsEmpty)
				{
					return 1;
				}
				if (this.IsEmpty)
				{
					return -1;
				}
				return this.FIndices.CompareTo(lassoCrossing.FIndices);
			}

			// Token: 0x06002316 RID: 8982 RVA: 0x000F92C4 File Offset: 0x000F78C4
			public bool Merge(Lasso.LassoCrossing crossing)
			{
				if (crossing.IsEmpty)
				{
					return false;
				}
				if (this.FIndices.IsEmpty && !crossing.IsEmpty)
				{
					this.FIndices = crossing.FIndices;
					this.StartNode = crossing.StartNode;
					this.EndNode = crossing.EndNode;
					return true;
				}
				if (DoubleUtil.GreaterThanOrClose(crossing.FIndices.EndFIndex, this.FIndices.BeginFIndex) && DoubleUtil.GreaterThanOrClose(this.FIndices.EndFIndex, crossing.FIndices.BeginFIndex))
				{
					if (DoubleUtil.LessThan(crossing.FIndices.BeginFIndex, this.FIndices.BeginFIndex))
					{
						this.FIndices.BeginFIndex = crossing.FIndices.BeginFIndex;
						this.StartNode = crossing.StartNode;
					}
					if (DoubleUtil.GreaterThan(crossing.FIndices.EndFIndex, this.FIndices.EndFIndex))
					{
						this.FIndices.EndFIndex = crossing.FIndices.EndFIndex;
						this.EndNode = crossing.EndNode;
					}
					return true;
				}
				return false;
			}

			// Token: 0x04001677 RID: 5751
			internal StrokeFIndices FIndices;

			// Token: 0x04001678 RID: 5752
			internal StrokeNode StartNode;

			// Token: 0x04001679 RID: 5753
			internal StrokeNode EndNode;
		}
	}
}
