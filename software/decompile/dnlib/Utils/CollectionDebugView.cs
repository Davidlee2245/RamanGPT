using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace dnlib.Utils
{
	// Token: 0x0200000F RID: 15
	internal class CollectionDebugView<TValue>
	{
		// Token: 0x06000050 RID: 80 RVA: 0x00002B03 File Offset: 0x00000D03
		public CollectionDebugView(ICollection<TValue> list)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			this.list = list;
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00002B24 File Offset: 0x00000D24
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public TValue[] Items
		{
			get
			{
				TValue[] array = new TValue[this.list.Count];
				this.list.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x04000020 RID: 32
		private readonly ICollection<TValue> list;
	}
}
