using System;
using System.Collections.Generic;

namespace System.Xml.Xsl.IlGen
{
	// Token: 0x0200055E RID: 1374
	internal class UniqueList<T>
	{
		// Token: 0x060037F2 RID: 14322 RVA: 0x0017F560 File Offset: 0x0017E160
		public int Add(T value)
		{
			int num;
			if (!this._lookup.ContainsKey(value))
			{
				num = this._list.Count;
				this._lookup.Add(value, num);
				this._list.Add(value);
			}
			else
			{
				num = this._lookup[value];
			}
			return num;
		}

		// Token: 0x060037F3 RID: 14323 RVA: 0x0017F5B0 File Offset: 0x0017E1B0
		public T[] ToArray()
		{
			return this._list.ToArray();
		}

		// Token: 0x04001F4E RID: 8014
		private readonly Dictionary<T, int> _lookup = new Dictionary<T, int>();

		// Token: 0x04001F4F RID: 8015
		private readonly List<T> _list = new List<T>();
	}
}
