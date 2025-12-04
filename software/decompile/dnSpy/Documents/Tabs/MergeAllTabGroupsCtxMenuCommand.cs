using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005C5 RID: 1477
	[ExportMenuItem(Header = "res:MergeAllTabGroupsCommand", Group = "2000,80871274-20F2-4A51-8697-C3439781CA40", Order = 40.0)]
	internal sealed class MergeAllTabGroupsCtxMenuCommand : CtxMenuTabGroupCommand
	{
		// Token: 0x06002E0C RID: 11788 RVA: 0x000BB5C3 File Offset: 0x000B97C3
		[ImportingConstructor]
		private MergeAllTabGroupsCtxMenuCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002E0D RID: 11789 RVA: 0x000BB5CC File Offset: 0x000B97CC
		public override bool IsVisible(TabGroupContext context)
		{
			return context.TabGroupService.MergeAllTabGroupsCanExecute;
		}

		// Token: 0x06002E0E RID: 11790 RVA: 0x000BB5D9 File Offset: 0x000B97D9
		public override void Execute(TabGroupContext context)
		{
			context.TabGroupService.MergeAllTabGroups();
		}
	}
}
