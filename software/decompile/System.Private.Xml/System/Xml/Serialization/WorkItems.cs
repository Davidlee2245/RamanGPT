using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x02000624 RID: 1572
	internal class WorkItems
	{
		// Token: 0x17000FE7 RID: 4071
		internal ImportStructWorkItem this[int index]
		{
			get
			{
				return (ImportStructWorkItem)this._list[index];
			}
			set
			{
				this._list[index] = value;
			}
		}

		// Token: 0x17000FE8 RID: 4072
		// (get) Token: 0x06003FDA RID: 16346 RVA: 0x001AC077 File Offset: 0x001AAC77
		internal int Count
		{
			get
			{
				return this._list.Count;
			}
		}

		// Token: 0x06003FDB RID: 16347 RVA: 0x001AC084 File Offset: 0x001AAC84
		internal void Add(ImportStructWorkItem item)
		{
			this._list.Add(item);
		}

		// Token: 0x06003FDC RID: 16348 RVA: 0x001AC093 File Offset: 0x001AAC93
		internal bool Contains(StructMapping mapping)
		{
			return this.IndexOf(mapping) >= 0;
		}

		// Token: 0x06003FDD RID: 16349 RVA: 0x001AC0A4 File Offset: 0x001AACA4
		internal int IndexOf(StructMapping mapping)
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (this[i].Mapping == mapping)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06003FDE RID: 16350 RVA: 0x001AC0D4 File Offset: 0x001AACD4
		internal void RemoveAt(int index)
		{
			this._list.RemoveAt(index);
		}

		// Token: 0x0400229F RID: 8863
		private readonly ArrayList _list = new ArrayList();
	}
}
