using System;
using dnSpy.Contracts.ToolWindows;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x02000290 RID: 656
	internal sealed class ToolWindowGroupContext
	{
		// Token: 0x06001759 RID: 5977 RVA: 0x0005D9D9 File Offset: 0x0005BBD9
		public ToolWindowGroupContext(IDsToolWindowService toolWindowService, IToolWindowGroup toolWindowGroup)
		{
			this.DsToolWindowService = toolWindowService;
			this.ToolWindowGroupService = toolWindowGroup.ToolWindowGroupService;
			this.ToolWindowGroup = toolWindowGroup;
		}

		// Token: 0x040008D2 RID: 2258
		public readonly IDsToolWindowService DsToolWindowService;

		// Token: 0x040008D3 RID: 2259
		public readonly IToolWindowGroupService ToolWindowGroupService;

		// Token: 0x040008D4 RID: 2260
		public readonly IToolWindowGroup ToolWindowGroup;
	}
}
