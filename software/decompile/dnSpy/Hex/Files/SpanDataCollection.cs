using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex.Files
{
	// Token: 0x020003AB RID: 939
	internal sealed class SpanDataCollection<TData> where TData : class
	{
		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x06002000 RID: 8192 RVA: 0x0007DD02 File Offset: 0x0007BF02
		public int Count
		{
			get
			{
				return this.spanDataList.Count;
			}
		}

		// Token: 0x17000948 RID: 2376
		public SpanData<TData> this[int index]
		{
			get
			{
				return this.spanDataList[index];
			}
		}

		// Token: 0x06002002 RID: 8194 RVA: 0x0007DD1D File Offset: 0x0007BF1D
		public SpanDataCollection()
		{
			this.spanDataList = new List<SpanData<TData>>();
		}

		// Token: 0x06002003 RID: 8195 RVA: 0x0007DD30 File Offset: 0x0007BF30
		public TData FindData(HexPosition position)
		{
			int index = this.GetStartIndex(position);
			List<SpanData<TData>> list = this.spanDataList;
			if (index < 0 || !list[index].Span.Contains(position))
			{
				return default(TData);
			}
			return list[index].Data;
		}

		// Token: 0x06002004 RID: 8196 RVA: 0x0007DD84 File Offset: 0x0007BF84
		private int GetStartIndex(HexPosition position)
		{
			List<SpanData<TData>> list = this.spanDataList;
			int lo = 0;
			int hi = list.Count - 1;
			while (lo <= hi)
			{
				int index = (lo + hi) / 2;
				SpanData<TData> spanData = list[index];
				if (position < spanData.Span.Start)
				{
					hi = index - 1;
				}
				else
				{
					if (!(position >= spanData.Span.End))
					{
						return index;
					}
					lo = index + 1;
				}
			}
			if (lo >= list.Count)
			{
				return -1;
			}
			return lo;
		}

		// Token: 0x06002005 RID: 8197 RVA: 0x0007DE02 File Offset: 0x0007C002
		public void Add(SpanData<TData> data)
		{
			this.spanDataList.Add(data);
			this.SortList();
		}

		// Token: 0x06002006 RID: 8198 RVA: 0x0007DE16 File Offset: 0x0007C016
		public void Add(IEnumerable<SpanData<TData>> data)
		{
			this.spanDataList.AddRange(data);
			this.SortList();
		}

		// Token: 0x06002007 RID: 8199 RVA: 0x0007DE2C File Offset: 0x0007C02C
		public SpanData<TData>[] Remove(IEnumerable<HexSpan> spans)
		{
			List<SpanData<TData>> list = this.spanDataList;
			List<SpanData<TData>> removedFiles = new List<SpanData<TData>>();
			foreach (HexSpan span in spans)
			{
				if (list.Count == 0)
				{
					break;
				}
				if (span.Start < list[0].Span.End && list[list.Count - 1].Span.Start < span.End)
				{
					removedFiles.AddRange(list);
					list.Clear();
					break;
				}
				int index = this.GetStartIndex(span.Start);
				if (index >= 0)
				{
					int startIndex = index;
					while (index < list.Count)
					{
						SpanData<TData> info = list[index];
						if (!info.Span.OverlapsWith(span))
						{
							break;
						}
						removedFiles.Add(info);
						index++;
					}
					list.RemoveRange(startIndex, index - startIndex);
				}
			}
			return removedFiles.ToArray();
		}

		// Token: 0x06002008 RID: 8200 RVA: 0x0007DF54 File Offset: 0x0007C154
		private void SortList()
		{
			this.spanDataList.Sort(SpanDataCollection<TData>.SpanDataComparer.Instance);
		}

		// Token: 0x04000BD2 RID: 3026
		private readonly List<SpanData<TData>> spanDataList;

		// Token: 0x02000A55 RID: 2645
		private sealed class SpanDataComparer : IComparer<SpanData<TData>>
		{
			// Token: 0x060042F2 RID: 17138 RVA: 0x000FA2DC File Offset: 0x000F84DC
			public int Compare(SpanData<TData> x, SpanData<TData> y)
			{
				int c = x.Span.Start.CompareTo(y.Span.Start);
				if (c != 0)
				{
					return c;
				}
				return x.Span.Length.CompareTo(y.Span.Length);
			}

			// Token: 0x04001D18 RID: 7448
			public static readonly SpanDataCollection<TData>.SpanDataComparer Instance = new SpanDataCollection<TData>.SpanDataComparer();
		}
	}
}
