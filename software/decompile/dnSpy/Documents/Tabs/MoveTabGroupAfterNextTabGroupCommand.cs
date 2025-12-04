using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005D7 RID: 1495
	[ExportMenuItem(OwnerGuid = "5904BD1D-1EF3-424F-B531-FE6BCF2FC9D4", Header = "res:MoveTabGroupAfterNextTabGroupCommand", Group = "2000,11548593-C399-4EA8-B944-60603BE1FD4B", Order = 20.0)]
	internal sealed class MoveTabGroupAfterNextTabGroupCommand : MenuTabGroupCommand
	{
		// Token: 0x06002E44 RID: 11844 RVA: 0x000BB963 File Offset: 0x000B9B63
		[ImportingConstructor]
		private MoveTabGroupAfterNextTabGroupCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002E45 RID: 11845 RVA: 0x000BB96C File Offset: 0x000B9B6C
		public override bool IsVisible(MenuTabGroupContext context)
		{
			return context.TabGroupService.MoveTabGroupAfterNextTabGroupCanExecute;
		}

		// Token: 0x06002E46 RID: 11846 RVA: 0x000BB979 File Offset: 0x000B9B79
		public override void Execute(MenuTabGroupContext context)
		{
			context.TabGroupService.MoveTabGroupAfterNextTabGroup();
		}
	}
}
