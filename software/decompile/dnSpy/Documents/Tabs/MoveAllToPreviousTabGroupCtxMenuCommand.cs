using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005C0 RID: 1472
	[ExportMenuItem(Header = "res:MoveAllToPreviousTabGroupCommand", Group = "1000,1F89B1F4-8A1F-41FC-8B19-AF3F36AE806E", Order = 50.0)]
	internal sealed class MoveAllToPreviousTabGroupCtxMenuCommand : CtxMenuTabGroupCommand
	{
		// Token: 0x06002DFD RID: 11773 RVA: 0x000BB514 File Offset: 0x000B9714
		[ImportingConstructor]
		private MoveAllToPreviousTabGroupCtxMenuCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002DFE RID: 11774 RVA: 0x000BB51D File Offset: 0x000B971D
		public override bool IsVisible(TabGroupContext context)
		{
			return context.TabGroupService.MoveAllToPreviousTabGroupCanExecute;
		}

		// Token: 0x06002DFF RID: 11775 RVA: 0x000BB52A File Offset: 0x000B972A
		public override void Execute(TabGroupContext context)
		{
			context.TabGroupService.MoveAllToPreviousTabGroup();
		}
	}
}
