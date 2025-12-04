using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005D8 RID: 1496
	[ExportMenuItem(OwnerGuid = "5904BD1D-1EF3-424F-B531-FE6BCF2FC9D4", Header = "res:MoveTabGroupBeforePreviousTabGroupCommand", Group = "2000,11548593-C399-4EA8-B944-60603BE1FD4B", Order = 30.0)]
	internal sealed class MoveTabGroupBeforePreviousTabGroupCommand : MenuTabGroupCommand
	{
		// Token: 0x06002E47 RID: 11847 RVA: 0x000BB986 File Offset: 0x000B9B86
		[ImportingConstructor]
		private MoveTabGroupBeforePreviousTabGroupCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002E48 RID: 11848 RVA: 0x000BB98F File Offset: 0x000B9B8F
		public override bool IsVisible(MenuTabGroupContext context)
		{
			return context.TabGroupService.MoveTabGroupBeforePreviousTabGroupCanExecute;
		}

		// Token: 0x06002E49 RID: 11849 RVA: 0x000BB99C File Offset: 0x000B9B9C
		public override void Execute(MenuTabGroupContext context)
		{
			context.TabGroupService.MoveTabGroupBeforePreviousTabGroup();
		}
	}
}
