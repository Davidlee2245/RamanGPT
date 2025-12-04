using System;
using System.Collections.Generic;
using MS.Internal.Ink;

namespace System.Windows.Ink
{
	// Token: 0x0200033B RID: 827
	internal struct StrokeIntersection
	{
		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x060022E8 RID: 8936 RVA: 0x000F862C File Offset: 0x000F6C2C
		internal static double BeforeFirst
		{
			get
			{
				return StrokeFIndices.BeforeFirst;
			}
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x060022E9 RID: 8937 RVA: 0x000F8633 File Offset: 0x000F6C33
		internal static double AfterLast
		{
			get
			{
				return StrokeFIndices.AfterLast;
			}
		}

		// Token: 0x060022EA RID: 8938 RVA: 0x000F863A File Offset: 0x000F6C3A
		internal StrokeIntersection(double hitBegin, double inBegin, double inEnd, double hitEnd)
		{
			this._hitSegment = new StrokeFIndices(hitBegin, hitEnd);
			this._inSegment = new StrokeFIndices(inBegin, inEnd);
		}

		// Token: 0x170006E4 RID: 1764
		// (set) Token: 0x060022EB RID: 8939 RVA: 0x000F8657 File Offset: 0x000F6C57
		internal double HitBegin
		{
			set
			{
				this._hitSegment.BeginFIndex = value;
			}
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x060022EC RID: 8940 RVA: 0x000F8665 File Offset: 0x000F6C65
		// (set) Token: 0x060022ED RID: 8941 RVA: 0x000F8672 File Offset: 0x000F6C72
		internal double HitEnd
		{
			get
			{
				return this._hitSegment.EndFIndex;
			}
			set
			{
				this._hitSegment.EndFIndex = value;
			}
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x060022EE RID: 8942 RVA: 0x000F8680 File Offset: 0x000F6C80
		// (set) Token: 0x060022EF RID: 8943 RVA: 0x000F868D File Offset: 0x000F6C8D
		internal double InBegin
		{
			get
			{
				return this._inSegment.BeginFIndex;
			}
			set
			{
				this._inSegment.BeginFIndex = value;
			}
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x060022F0 RID: 8944 RVA: 0x000F869B File Offset: 0x000F6C9B
		// (set) Token: 0x060022F1 RID: 8945 RVA: 0x000F86A8 File Offset: 0x000F6CA8
		internal double InEnd
		{
			get
			{
				return this._inSegment.EndFIndex;
			}
			set
			{
				this._inSegment.EndFIndex = value;
			}
		}

		// Token: 0x060022F2 RID: 8946 RVA: 0x000F86B8 File Offset: 0x000F6CB8
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"{",
				StrokeFIndices.GetStringRepresentation(this._hitSegment.BeginFIndex),
				",",
				StrokeFIndices.GetStringRepresentation(this._inSegment.BeginFIndex),
				",",
				StrokeFIndices.GetStringRepresentation(this._inSegment.EndFIndex),
				",",
				StrokeFIndices.GetStringRepresentation(this._hitSegment.EndFIndex),
				"}"
			});
		}

		// Token: 0x060022F3 RID: 8947 RVA: 0x000F8745 File Offset: 0x000F6D45
		public override bool Equals(object obj)
		{
			return obj != null && !(base.GetType() != obj.GetType()) && (StrokeIntersection)obj == this;
		}

		// Token: 0x060022F4 RID: 8948 RVA: 0x000F877A File Offset: 0x000F6D7A
		public override int GetHashCode()
		{
			return this._hitSegment.GetHashCode() ^ this._inSegment.GetHashCode();
		}

		// Token: 0x060022F5 RID: 8949 RVA: 0x000F879F File Offset: 0x000F6D9F
		public static bool operator ==(StrokeIntersection left, StrokeIntersection right)
		{
			return left._hitSegment == right._hitSegment && left._inSegment == right._inSegment;
		}

		// Token: 0x060022F6 RID: 8950 RVA: 0x000F87C7 File Offset: 0x000F6DC7
		public static bool operator !=(StrokeIntersection left, StrokeIntersection right)
		{
			return !(left == right);
		}

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x060022F7 RID: 8951 RVA: 0x000F87D3 File Offset: 0x000F6DD3
		internal static StrokeIntersection Full
		{
			get
			{
				return StrokeIntersection.s_full;
			}
		}

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x060022F8 RID: 8952 RVA: 0x000F87DA File Offset: 0x000F6DDA
		internal bool IsEmpty
		{
			get
			{
				return this._hitSegment.IsEmpty;
			}
		}

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x060022F9 RID: 8953 RVA: 0x000F87E7 File Offset: 0x000F6DE7
		internal StrokeFIndices HitSegment
		{
			get
			{
				return this._hitSegment;
			}
		}

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x060022FA RID: 8954 RVA: 0x000F87EF File Offset: 0x000F6DEF
		internal StrokeFIndices InSegment
		{
			get
			{
				return this._inSegment;
			}
		}

		// Token: 0x060022FB RID: 8955 RVA: 0x000F87F8 File Offset: 0x000F6DF8
		internal static StrokeFIndices[] GetInSegments(StrokeIntersection[] intersections)
		{
			List<StrokeFIndices> list = new List<StrokeFIndices>(intersections.Length);
			for (int i = 0; i < intersections.Length; i++)
			{
				if (!intersections[i].InSegment.IsEmpty)
				{
					if (list.Count > 0 && list[list.Count - 1].EndFIndex >= intersections[i].InSegment.BeginFIndex)
					{
						StrokeFIndices value = list[list.Count - 1];
						value.EndFIndex = intersections[i].InSegment.EndFIndex;
						list[list.Count - 1] = value;
					}
					else
					{
						list.Add(intersections[i].InSegment);
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x060022FC RID: 8956 RVA: 0x000F88C4 File Offset: 0x000F6EC4
		internal static StrokeFIndices[] GetHitSegments(StrokeIntersection[] intersections)
		{
			List<StrokeFIndices> list = new List<StrokeFIndices>(intersections.Length);
			for (int i = 0; i < intersections.Length; i++)
			{
				if (!intersections[i].HitSegment.IsEmpty)
				{
					if (list.Count > 0 && list[list.Count - 1].EndFIndex >= intersections[i].HitSegment.BeginFIndex)
					{
						StrokeFIndices value = list[list.Count - 1];
						value.EndFIndex = intersections[i].HitSegment.EndFIndex;
						list[list.Count - 1] = value;
					}
					else
					{
						list.Add(intersections[i].HitSegment);
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x0400166F RID: 5743
		private static StrokeIntersection s_empty = new StrokeIntersection(StrokeIntersection.AfterLast, StrokeIntersection.AfterLast, StrokeIntersection.BeforeFirst, StrokeIntersection.BeforeFirst);

		// Token: 0x04001670 RID: 5744
		private static StrokeIntersection s_full = new StrokeIntersection(StrokeIntersection.BeforeFirst, StrokeIntersection.BeforeFirst, StrokeIntersection.AfterLast, StrokeIntersection.AfterLast);

		// Token: 0x04001671 RID: 5745
		private StrokeFIndices _hitSegment;

		// Token: 0x04001672 RID: 5746
		private StrokeFIndices _inSegment;
	}
}
