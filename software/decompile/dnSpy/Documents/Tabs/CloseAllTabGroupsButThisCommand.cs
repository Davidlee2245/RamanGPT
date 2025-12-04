using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005D6 RID: 1494
	[ExportMenuItem(OwnerGuid = "5904BD1D-1EF3-424F-B531-FE6BCF2FC9D4", Header = "res:CloseAllTabGroupsButThisCommand", Group = "2000,11548593-C399-4EA8-B944-60603BE1FD4B", Order = 10.0)]
	internal sealed class CloseAllTabGroupsButThisCommand : MenuTabGroupCommand
	{
		// Token: 0x06002E41 RID: 11841 RVA: 0x000BB940 File Offset: 0x000B9B40
		[ImportingConstructor]
		private CloseAllTabGroupsButThisCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002E42 RID: 11842 RVA: 0x000BB949 File Offset: 0x000B9B49
		public override bool IsVisible(MenuTabGroupContext context)
		{
			return context.TabGroupService.CloseAllTabGroupsButThisCanExecute;
		}

		// Token: 0x06002E43 RID: 11843 RVA: 0x000BB956 File Offset: 0x000B9B56
		public override void Execute(MenuTabGroupContext context)
		{
			context.TabGroupService.CloseAllTabGroupsButThis();
		}
	}
}
