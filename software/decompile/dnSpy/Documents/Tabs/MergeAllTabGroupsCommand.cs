using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005D9 RID: 1497
	[ExportMenuItem(OwnerGuid = "5904BD1D-1EF3-424F-B531-FE6BCF2FC9D4", Header = "res:MergeAllTabGroupsCommand", Group = "2000,11548593-C399-4EA8-B944-60603BE1FD4B", Order = 40.0)]
	internal sealed class MergeAllTabGroupsCommand : MenuTabGroupCommand
	{
		// Token: 0x06002E4A RID: 11850 RVA: 0x000BB9A9 File Offset: 0x000B9BA9
		[ImportingConstructor]
		private MergeAllTabGroupsCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002E4B RID: 11851 RVA: 0x000BB9B2 File Offset: 0x000B9BB2
		public override bool IsVisible(MenuTabGroupContext context)
		{
			return context.TabGroupService.MergeAllTabGroupsCanExecute;
		}

		// Token: 0x06002E4C RID: 11852 RVA: 0x000BB9BF File Offset: 0x000B9BBF
		public override void Execute(MenuTabGroupContext context)
		{
			context.TabGroupService.MergeAllTabGroups();
		}
	}
}
