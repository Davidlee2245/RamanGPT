using System;
using dnSpy.Contracts.Tabs;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005B5 RID: 1461
	internal sealed class TabGroupContext
	{
		// Token: 0x06002DDB RID: 11739 RVA: 0x000BB332 File Offset: 0x000B9532
		public TabGroupContext(ITabGroup tabGroup)
		{
			this.TabGroup = tabGroup;
			this.TabGroupService = tabGroup.TabGroupService;
		}

		// Token: 0x040011B8 RID: 4536
		public readonly ITabGroupService TabGroupService;

		// Token: 0x040011B9 RID: 4537
		public readonly ITabGroup TabGroup;
	}
}
