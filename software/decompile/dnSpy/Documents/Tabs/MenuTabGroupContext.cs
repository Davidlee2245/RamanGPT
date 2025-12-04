using System;
using dnSpy.Contracts.Tabs;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005CA RID: 1482
	internal sealed class MenuTabGroupContext
	{
		// Token: 0x06002E1D RID: 11805 RVA: 0x000BB74F File Offset: 0x000B994F
		public MenuTabGroupContext(ITabGroupService tabGroupService)
		{
			this.TabGroup = tabGroupService.ActiveTabGroup;
			this.TabGroupService = tabGroupService;
		}

		// Token: 0x040011BD RID: 4541
		public readonly ITabGroupService TabGroupService;

		// Token: 0x040011BE RID: 4542
		public readonly ITabGroup TabGroup;
	}
}
