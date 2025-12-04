using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005D5 RID: 1493
	[ExportMenuItem(OwnerGuid = "5904BD1D-1EF3-424F-B531-FE6BCF2FC9D4", Header = "res:CloseTabGroupCommand", Group = "2000,11548593-C399-4EA8-B944-60603BE1FD4B", Order = 0.0)]
	internal sealed class CloseTabGroupCommand : MenuTabGroupCommand
	{
		// Token: 0x06002E3E RID: 11838 RVA: 0x000BB91D File Offset: 0x000B9B1D
		[ImportingConstructor]
		private CloseTabGroupCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002E3F RID: 11839 RVA: 0x000BB926 File Offset: 0x000B9B26
		public override bool IsVisible(MenuTabGroupContext context)
		{
			return context.TabGroupService.CloseTabGroupCanExecute;
		}

		// Token: 0x06002E40 RID: 11840 RVA: 0x000BB933 File Offset: 0x000B9B33
		public override void Execute(MenuTabGroupContext context)
		{
			context.TabGroupService.CloseTabGroup();
		}
	}
}
