using System;
using System.Collections.Generic;
using dnlib.DotNet.MD;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000182 RID: 386
	public sealed class MDTable<TRow> : IMDTable where TRow : struct
	{
		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06001452 RID: 5202 RVA: 0x00037855 File Offset: 0x00035A55
		public Table Table
		{
			get
			{
				return this.table;
			}
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06001453 RID: 5203 RVA: 0x0003785D File Offset: 0x00035A5D
		public bool IsEmpty
		{
			get
			{
				return this.cached.Count == 0;
			}
		}

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06001454 RID: 5204 RVA: 0x0003786D File Offset: 0x00035A6D
		public int Rows
		{
			get
			{
				return this.cached.Count;
			}
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06001455 RID: 5205 RVA: 0x0003787A File Offset: 0x00035A7A
		// (set) Token: 0x06001456 RID: 5206 RVA: 0x00037882 File Offset: 0x00035A82
		public bool IsSorted
		{
			get
			{
				return this.isSorted;
			}
			set
			{
				this.isSorted = value;
			}
		}

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06001457 RID: 5207 RVA: 0x0003788B File Offset: 0x00035A8B
		public bool IsReadOnly
		{
			get
			{
				return this.isReadOnly;
			}
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06001458 RID: 5208 RVA: 0x00037893 File Offset: 0x00035A93
		// (set) Token: 0x06001459 RID: 5209 RVA: 0x0003789B File Offset: 0x00035A9B
		public TableInfo TableInfo
		{
			get
			{
				return this.tableInfo;
			}
			set
			{
				this.tableInfo = value;
			}
		}

		// Token: 0x170006A8 RID: 1704
		public TRow this[uint rid]
		{
			get
			{
				return this.cached[(int)(rid - 1U)];
			}
			set
			{
				this.cached[(int)(rid - 1U)] = value;
			}
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x000378C5 File Offset: 0x00035AC5
		public MDTable(Table table, IEqualityComparer<TRow> equalityComparer)
		{
			this.table = table;
			this.cachedDict = new Dictionary<TRow, uint>(equalityComparer);
			this.cached = new List<TRow>();
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x000378EB File Offset: 0x00035AEB
		public void SetReadOnly()
		{
			this.isReadOnly = true;
		}

		// Token: 0x0600145E RID: 5214 RVA: 0x000378F4 File Offset: 0x00035AF4
		public uint Add(TRow row)
		{
			if (this.isReadOnly)
			{
				throw new ModuleWriterException(string.Format("Trying to modify table {0} after it's been set to read-only", this.table));
			}
			uint result;
			if (this.cachedDict.TryGetValue(row, out result))
			{
				return result;
			}
			return this.Create(row);
		}

		// Token: 0x0600145F RID: 5215 RVA: 0x00037940 File Offset: 0x00035B40
		public uint Create(TRow row)
		{
			if (this.isReadOnly)
			{
				throw new ModuleWriterException(string.Format("Trying to modify table {0} after it's been set to read-only", this.table));
			}
			uint num = (uint)(this.cached.Count + 1);
			if (!this.cachedDict.ContainsKey(row))
			{
				this.cachedDict[row] = num;
			}
			this.cached.Add(row);
			return num;
		}

		// Token: 0x06001460 RID: 5216 RVA: 0x000379A8 File Offset: 0x00035BA8
		public void ReAddRows()
		{
			if (this.isReadOnly)
			{
				throw new ModuleWriterException(string.Format("Trying to modify table {0} after it's been set to read-only", this.table));
			}
			this.cachedDict.Clear();
			for (int i = 0; i < this.cached.Count; i++)
			{
				uint value = (uint)(i + 1);
				TRow key = this.cached[i];
				if (!this.cachedDict.ContainsKey(key))
				{
					this.cachedDict[key] = value;
				}
			}
		}

		// Token: 0x06001461 RID: 5217 RVA: 0x00037A25 File Offset: 0x00035C25
		public void Reset()
		{
			if (this.isReadOnly)
			{
				throw new ModuleWriterException(string.Format("Trying to modify table {0} after it's been set to read-only", this.table));
			}
			this.cachedDict.Clear();
			this.cached.Clear();
		}

		// Token: 0x04000658 RID: 1624
		private readonly Table table;

		// Token: 0x04000659 RID: 1625
		private readonly Dictionary<TRow, uint> cachedDict;

		// Token: 0x0400065A RID: 1626
		private readonly List<TRow> cached;

		// Token: 0x0400065B RID: 1627
		private TableInfo tableInfo;

		// Token: 0x0400065C RID: 1628
		private bool isSorted;

		// Token: 0x0400065D RID: 1629
		private bool isReadOnly;
	}
}
