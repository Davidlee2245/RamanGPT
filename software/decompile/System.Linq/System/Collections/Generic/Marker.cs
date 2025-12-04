using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x0200000D RID: 13
	[DebuggerDisplay("{DebuggerDisplay,nq}")]
	internal readonly struct Marker
	{
		// Token: 0x06000031 RID: 49 RVA: 0x00009C5C File Offset: 0x00008C5C
		public Marker(int count, int index)
		{
			this.Count = count;
			this.Index = index;
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00009C6C File Offset: 0x00008C6C
		public int Count { get; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00009C74 File Offset: 0x00008C74
		public int Index { get; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00009C7C File Offset: 0x00008C7C
		private string DebuggerDisplay
		{
			get
			{
				return string.Format("{0}: {1}, {2}: {3}", new object[]
				{
					"Index",
					this.Index,
					"Count",
					this.Count
				});
			}
		}
	}
}
