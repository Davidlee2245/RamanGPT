using System;
using System.Diagnostics;

namespace System.Linq
{
	// Token: 0x02000052 RID: 82
	internal sealed class SystemLinq_GroupingDebugView<TKey, TElement>
	{
		// Token: 0x06000372 RID: 882 RVA: 0x000165E0 File Offset: 0x000155E0
		public SystemLinq_GroupingDebugView(Grouping<TKey, TElement> grouping)
		{
			this._grouping = grouping;
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000373 RID: 883 RVA: 0x000165EF File Offset: 0x000155EF
		public TKey Key
		{
			get
			{
				return this._grouping.Key;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000374 RID: 884 RVA: 0x000165FC File Offset: 0x000155FC
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public TElement[] Values
		{
			get
			{
				TElement[] result;
				if ((result = this._cachedValues) == null)
				{
					result = (this._cachedValues = this._grouping.ToArray<TElement>());
				}
				return result;
			}
		}

		// Token: 0x04000169 RID: 361
		private readonly Grouping<TKey, TElement> _grouping;

		// Token: 0x0400016A RID: 362
		private TElement[] _cachedValues;
	}
}
