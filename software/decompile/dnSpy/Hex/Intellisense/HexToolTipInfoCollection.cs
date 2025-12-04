using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex.Intellisense
{
	// Token: 0x02000375 RID: 885
	internal sealed class HexToolTipInfoCollection : IEnumerable<HexToolTipInfo>, IEnumerable
	{
		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06001E81 RID: 7809 RVA: 0x00077114 File Offset: 0x00075314
		public HexBufferSpan FullBufferSpan { get; }

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x06001E82 RID: 7810 RVA: 0x0007711C File Offset: 0x0007531C
		public HexBufferSpan BufferSpan { get; }

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06001E83 RID: 7811 RVA: 0x00077124 File Offset: 0x00075324
		public int Count
		{
			get
			{
				return this.infos.Length;
			}
		}

		// Token: 0x170008F2 RID: 2290
		public HexToolTipInfo this[int index]
		{
			get
			{
				return this.infos[index];
			}
		}

		// Token: 0x06001E85 RID: 7813 RVA: 0x00077138 File Offset: 0x00075338
		public HexToolTipInfoCollection(HexToolTipInfo[] infos)
		{
			if (infos == null)
			{
				throw new ArgumentNullException("infos");
			}
			if (infos.Length == 0)
			{
				throw new ArgumentOutOfRangeException("infos");
			}
			this.infos = infos;
			HexBufferPoint start = infos[0].BufferSpan.Start;
			HexBufferPoint end = infos[0].BufferSpan.End;
			for (int i = 1; i < infos.Length; i++)
			{
				HexBufferSpan span = infos[i].BufferSpan;
				if (span.Start < start)
				{
					start = span.Start;
				}
				if (span.End > end)
				{
					end = span.End;
				}
			}
			this.FullBufferSpan = HexBufferSpan.FromBounds(start, end);
			Array.Sort<HexToolTipInfo>(infos, delegate(HexToolTipInfo a, HexToolTipInfo b)
			{
				if (a.ToolTip != null != (b.ToolTip != null))
				{
					if (a.ToolTip == null)
					{
						return 1;
					}
					return -1;
				}
				else
				{
					if (a.BufferSpan.Length != b.BufferSpan.Length)
					{
						return a.BufferSpan.Length.CompareTo(b.BufferSpan.Length);
					}
					return Array.IndexOf<HexToolTipInfo>(infos, a) - Array.IndexOf<HexToolTipInfo>(infos, b);
				}
			});
			this.BufferSpan = infos[0].BufferSpan;
			int index = 0;
			foreach (HexToolTipInfo info in from a in infos
			orderby a.BufferSpan.Start
			select a)
			{
				if (info.ClassificationType == null)
				{
					info.ClassificationType = ((info.ToolTip != null) ? "HexToolTipServiceCurrentField" : (((index & 1) == 0) ? "HexToolTipServiceField0" : "HexToolTipServiceField1"));
					if (info.ToolTip == null)
					{
						index++;
					}
				}
			}
		}

		// Token: 0x06001E86 RID: 7814 RVA: 0x000772E8 File Offset: 0x000754E8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06001E87 RID: 7815 RVA: 0x000772F0 File Offset: 0x000754F0
		public IEnumerator<HexToolTipInfo> GetEnumerator()
		{
			foreach (HexToolTipInfo info in this.infos)
			{
				yield return info;
			}
			HexToolTipInfo[] array = null;
			yield break;
		}

		// Token: 0x04000B17 RID: 2839
		private readonly HexToolTipInfo[] infos;
	}
}
