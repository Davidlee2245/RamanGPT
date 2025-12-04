using System;

namespace System.Linq
{
	// Token: 0x02000050 RID: 80
	internal sealed class SystemCore_EnumerableDebugViewEmptyException : Exception
	{
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600036E RID: 878 RVA: 0x00016548 File Offset: 0x00015548
		public string Empty
		{
			get
			{
				return SR.EmptyEnumerable;
			}
		}
	}
}
