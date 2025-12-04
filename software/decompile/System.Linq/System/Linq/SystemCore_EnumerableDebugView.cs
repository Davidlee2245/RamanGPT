using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace System.Linq
{
	// Token: 0x0200004F RID: 79
	internal sealed class SystemCore_EnumerableDebugView<T>
	{
		// Token: 0x0600036C RID: 876 RVA: 0x00016509 File Offset: 0x00015509
		public SystemCore_EnumerableDebugView(IEnumerable<T> enumerable)
		{
			if (enumerable == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.enumerable);
			}
			this._enumerable = enumerable;
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600036D RID: 877 RVA: 0x00016524 File Offset: 0x00015524
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Items
		{
			get
			{
				T[] array = this._enumerable.ToArray<T>();
				if (array.Length == 0)
				{
					throw new SystemCore_EnumerableDebugViewEmptyException();
				}
				return array;
			}
		}

		// Token: 0x04000167 RID: 359
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly IEnumerable<T> _enumerable;
	}
}
