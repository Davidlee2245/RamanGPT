using System;
using dnSpy.Contracts.ToolBars;

namespace dnSpy.ToolBars
{
	// Token: 0x02000017 RID: 23
	internal sealed class ToolBarItemContext : IToolBarItemContext
	{
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000FA RID: 250 RVA: 0x00004484 File Offset: 0x00002684
		public Guid ToolBarGuid { get; }

		// Token: 0x060000FB RID: 251 RVA: 0x0000448C File Offset: 0x0000268C
		public ToolBarItemContext(Guid toolBarGuid)
		{
			this.ToolBarGuid = toolBarGuid;
		}
	}
}
