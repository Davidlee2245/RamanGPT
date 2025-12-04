using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace System.Linq
{
	// Token: 0x02000051 RID: 81
	internal sealed class SystemCore_EnumerableDebugView
	{
		// Token: 0x06000370 RID: 880 RVA: 0x00016557 File Offset: 0x00015557
		public SystemCore_EnumerableDebugView(IEnumerable enumerable)
		{
			if (enumerable == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.enumerable);
			}
			this._enumerable = enumerable;
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000371 RID: 881 RVA: 0x00016570 File Offset: 0x00015570
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public object[] Items
		{
			get
			{
				List<object> list = new List<object>();
				foreach (object item in this._enumerable)
				{
					list.Add(item);
				}
				if (list.Count == 0)
				{
					throw new SystemCore_EnumerableDebugViewEmptyException();
				}
				return list.ToArray();
			}
		}

		// Token: 0x04000168 RID: 360
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly IEnumerable _enumerable;
	}
}
