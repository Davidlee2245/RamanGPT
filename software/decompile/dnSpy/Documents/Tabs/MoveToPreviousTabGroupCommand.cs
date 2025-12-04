using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005D2 RID: 1490
	[ExportMenuItem(OwnerGuid = "5904BD1D-1EF3-424F-B531-FE6BCF2FC9D4", Header = "res:MoveToPreviousTabGroupCommand", Group = "1000,3890B3CB-2DE5-4745-A8F8-61A379485345", Order = 40.0)]
	internal sealed class MoveToPreviousTabGroupCommand : MenuTabGroupCommand
	{
		// Token: 0x06002E34 RID: 11828 RVA: 0x000BB8B1 File Offset: 0x000B9AB1
		[ImportingConstructor]
		private MoveToPreviousTabGroupCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002E35 RID: 11829 RVA: 0x000BB8BA File Offset: 0x000B9ABA
		public override bool IsVisible(MenuTabGroupContext context)
		{
			return context.TabGroupService.MoveToPreviousTabGroupCanExecute;
		}

		// Token: 0x06002E36 RID: 11830 RVA: 0x000BB8C7 File Offset: 0x000B9AC7
		public override void Execute(MenuTabGroupContext context)
		{
			context.TabGroupService.MoveToPreviousTabGroup();
		}
	}
}
