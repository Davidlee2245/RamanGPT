using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005B7 RID: 1463
	[ExportMenuItem(Header = "res:CloseTabCommand", InputGestureText = "res:ShortCutKeyCtrlF4", Group = "0,FABC0864-6B57-4C49-A1AF-6015F7CFB5F4", Order = 10.0)]
	internal sealed class CloseTabCtxMenuCommand : CtxMenuTabGroupCommand
	{
		// Token: 0x06002DE1 RID: 11745 RVA: 0x000BB3C6 File Offset: 0x000B95C6
		[ImportingConstructor]
		private CloseTabCtxMenuCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002DE2 RID: 11746 RVA: 0x000BB3CF File Offset: 0x000B95CF
		public override bool IsVisible(TabGroupContext context)
		{
			return context.TabGroup.CloseActiveTabCanExecute;
		}

		// Token: 0x06002DE3 RID: 11747 RVA: 0x000BB3DC File Offset: 0x000B95DC
		public override void Execute(TabGroupContext context)
		{
			context.TabGroup.CloseActiveTab();
		}
	}
}
