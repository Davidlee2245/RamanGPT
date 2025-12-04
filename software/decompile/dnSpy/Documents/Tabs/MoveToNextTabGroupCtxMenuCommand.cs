using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005BD RID: 1469
	[ExportMenuItem(Header = "res:MoveToNextTabGroupCommand", Group = "1000,1F89B1F4-8A1F-41FC-8B19-AF3F36AE806E", Order = 20.0)]
	internal sealed class MoveToNextTabGroupCtxMenuCommand : CtxMenuTabGroupCommand
	{
		// Token: 0x06002DF4 RID: 11764 RVA: 0x000BB4AB File Offset: 0x000B96AB
		[ImportingConstructor]
		private MoveToNextTabGroupCtxMenuCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002DF5 RID: 11765 RVA: 0x000BB4B4 File Offset: 0x000B96B4
		public override bool IsVisible(TabGroupContext context)
		{
			return context.TabGroupService.MoveToNextTabGroupCanExecute;
		}

		// Token: 0x06002DF6 RID: 11766 RVA: 0x000BB4C1 File Offset: 0x000B96C1
		public override void Execute(TabGroupContext context)
		{
			context.TabGroupService.MoveToNextTabGroup();
		}
	}
}
