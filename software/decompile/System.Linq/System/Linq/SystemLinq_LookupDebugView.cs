using System;
using System.Diagnostics;

namespace System.Linq
{
	// Token: 0x02000053 RID: 83
	internal sealed class SystemLinq_LookupDebugView<TKey, TElement>
	{
		// Token: 0x06000375 RID: 885 RVA: 0x00016627 File Offset: 0x00015627
		public SystemLinq_LookupDebugView(Lookup<TKey, TElement> lookup)
		{
			this._lookup = lookup;
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00016638 File Offset: 0x00015638
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public IGrouping<TKey, TElement>[] Groupings
		{
			get
			{
				IGrouping<TKey, TElement>[] result;
				if ((result = this._cachedGroupings) == null)
				{
					result = (this._cachedGroupings = this._lookup.ToArray<IGrouping<TKey, TElement>>());
				}
				return result;
			}
		}

		// Token: 0x0400016B RID: 363
		private readonly Lookup<TKey, TElement> _lookup;

		// Token: 0x0400016C RID: 364
		private IGrouping<TKey, TElement>[] _cachedGroupings;
	}
}
