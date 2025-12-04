using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace dnlib.DotNet.MD
{
	// Token: 0x020002A6 RID: 678
	[DebuggerDisplay("Count = {Count}")]
	public readonly struct RidList : IEnumerable<uint>, IEnumerable
	{
		// Token: 0x06001F28 RID: 7976 RVA: 0x0005FB5F File Offset: 0x0005DD5F
		public static RidList Create(uint startRid, uint length)
		{
			return new RidList(startRid, length);
		}

		// Token: 0x06001F29 RID: 7977 RVA: 0x0005FB68 File Offset: 0x0005DD68
		public static RidList Create(IList<uint> rids)
		{
			return new RidList(rids);
		}

		// Token: 0x06001F2A RID: 7978 RVA: 0x0005FB70 File Offset: 0x0005DD70
		private RidList(uint startRid, uint length)
		{
			this.startRid = startRid;
			this.length = length;
			this.rids = null;
		}

		// Token: 0x06001F2B RID: 7979 RVA: 0x0005FB87 File Offset: 0x0005DD87
		private RidList(IList<uint> rids)
		{
			if (rids == null)
			{
				throw new ArgumentNullException("rids");
			}
			this.rids = rids;
			this.startRid = 0U;
			this.length = (uint)rids.Count;
		}

		// Token: 0x17000930 RID: 2352
		public uint this[int index]
		{
			get
			{
				if (this.rids != null)
				{
					if (index >= this.rids.Count)
					{
						return 0U;
					}
					return this.rids[index];
				}
				else
				{
					if (index >= (int)this.length)
					{
						return 0U;
					}
					return this.startRid + (uint)index;
				}
			}
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x06001F2D RID: 7981 RVA: 0x0005FBEC File Offset: 0x0005DDEC
		public int Count
		{
			get
			{
				return (int)this.length;
			}
		}

		// Token: 0x06001F2E RID: 7982 RVA: 0x0005FBF4 File Offset: 0x0005DDF4
		public RidList.Enumerator GetEnumerator()
		{
			return new RidList.Enumerator(ref this);
		}

		// Token: 0x06001F2F RID: 7983 RVA: 0x0005FBFC File Offset: 0x0005DDFC
		IEnumerator<uint> IEnumerable<uint>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06001F30 RID: 7984 RVA: 0x0005FC09 File Offset: 0x0005DE09
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04000C8B RID: 3211
		private readonly uint startRid;

		// Token: 0x04000C8C RID: 3212
		private readonly uint length;

		// Token: 0x04000C8D RID: 3213
		private readonly IList<uint> rids;

		// Token: 0x04000C8E RID: 3214
		public static readonly RidList Empty = RidList.Create(0U, 0U);

		// Token: 0x0200034D RID: 845
		public struct Enumerator : IEnumerator<uint>, IEnumerator, IDisposable
		{
			// Token: 0x0600236E RID: 9070 RVA: 0x0006E35D File Offset: 0x0006C55D
			internal Enumerator(in RidList list)
			{
				this.startRid = list.startRid;
				this.length = list.length;
				this.rids = list.rids;
				this.index = 0U;
				this.current = 0U;
			}

			// Token: 0x170009FD RID: 2557
			// (get) Token: 0x0600236F RID: 9071 RVA: 0x0006E391 File Offset: 0x0006C591
			public uint Current
			{
				get
				{
					return this.current;
				}
			}

			// Token: 0x170009FE RID: 2558
			// (get) Token: 0x06002370 RID: 9072 RVA: 0x0006E399 File Offset: 0x0006C599
			object IEnumerator.Current
			{
				get
				{
					return this.current;
				}
			}

			// Token: 0x06002371 RID: 9073 RVA: 0x0006E3A6 File Offset: 0x0006C5A6
			public void Dispose()
			{
			}

			// Token: 0x06002372 RID: 9074 RVA: 0x0006E3A8 File Offset: 0x0006C5A8
			public bool MoveNext()
			{
				if (this.rids == null && this.index < this.length)
				{
					this.current = this.startRid + this.index;
					this.index += 1U;
					return true;
				}
				return this.MoveNextOther();
			}

			// Token: 0x06002373 RID: 9075 RVA: 0x0006E3F4 File Offset: 0x0006C5F4
			private bool MoveNextOther()
			{
				if (this.index >= this.length)
				{
					this.current = 0U;
					return false;
				}
				if (this.rids != null)
				{
					this.current = this.rids[(int)this.index];
				}
				else
				{
					this.current = this.startRid + this.index;
				}
				this.index += 1U;
				return true;
			}

			// Token: 0x06002374 RID: 9076 RVA: 0x0006E45B File Offset: 0x0006C65B
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			// Token: 0x040011E0 RID: 4576
			private readonly uint startRid;

			// Token: 0x040011E1 RID: 4577
			private readonly uint length;

			// Token: 0x040011E2 RID: 4578
			private readonly IList<uint> rids;

			// Token: 0x040011E3 RID: 4579
			private uint index;

			// Token: 0x040011E4 RID: 4580
			private uint current;
		}
	}
}
