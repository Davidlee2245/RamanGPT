using System;
using dnSpy.Contracts.ToolBars;

namespace dnSpy.ToolBars
{
	// Token: 0x02000018 RID: 24
	internal abstract class ToolBarItemMD
	{
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000FC RID: 252
		public abstract IToolBarItem ToolBarItem { get; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000FD RID: 253
		public abstract IToolBarItemMetadata Metadata { get; }
	}
}
