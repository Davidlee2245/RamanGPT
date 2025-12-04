using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005BF RID: 1471
	[ExportMenuItem(Header = "res:MoveToPreviousTabGroupCommand", Group = "1000,1F89B1F4-8A1F-41FC-8B19-AF3F36AE806E", Order = 40.0)]
	internal sealed class MoveToPreviousTabGroupCtxMenuCommand : CtxMenuTabGroupCommand
	{
		// Token: 0x06002DFA RID: 11770 RVA: 0x000BB4F1 File Offset: 0x000B96F1
		[ImportingConstructor]
		private MoveToPreviousTabGroupCtxMenuCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002DFB RID: 11771 RVA: 0x000BB4FA File Offset: 0x000B96FA
		public override bool IsVisible(TabGroupContext context)
		{
			return context.TabGroupService.MoveToPreviousTabGroupCanExecute;
		}

		// Token: 0x06002DFC RID: 11772 RVA: 0x000BB507 File Offset: 0x000B9707
		public override void Execute(TabGroupContext context)
		{
			context.TabGroupService.MoveToPreviousTabGroup();
		}
	}
}
