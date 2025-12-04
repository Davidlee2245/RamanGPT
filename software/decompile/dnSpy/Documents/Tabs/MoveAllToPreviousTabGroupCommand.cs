using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005D3 RID: 1491
	[ExportMenuItem(OwnerGuid = "5904BD1D-1EF3-424F-B531-FE6BCF2FC9D4", Header = "res:MoveAllToPreviousTabGroupCommand", Group = "1000,3890B3CB-2DE5-4745-A8F8-61A379485345", Order = 50.0)]
	internal sealed class MoveAllToPreviousTabGroupCommand : MenuTabGroupCommand
	{
		// Token: 0x06002E37 RID: 11831 RVA: 0x000BB8D4 File Offset: 0x000B9AD4
		[ImportingConstructor]
		private MoveAllToPreviousTabGroupCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002E38 RID: 11832 RVA: 0x000BB8DD File Offset: 0x000B9ADD
		public override bool IsVisible(MenuTabGroupContext context)
		{
			return context.TabGroupService.MoveAllToPreviousTabGroupCanExecute;
		}

		// Token: 0x06002E39 RID: 11833 RVA: 0x000BB8EA File Offset: 0x000B9AEA
		public override void Execute(MenuTabGroupContext context)
		{
			context.TabGroupService.MoveAllToPreviousTabGroup();
		}
	}
}
