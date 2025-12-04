using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005BA RID: 1466
	[ExportMenuItem(Header = "res:NewTabCommand", Group = "0,FABC0864-6B57-4C49-A1AF-6015F7CFB5F4", Order = 40.0)]
	internal sealed class NewTabCtxMenuCommand : CtxMenuTabGroupCommand
	{
		// Token: 0x06002DEB RID: 11755 RVA: 0x000BB43F File Offset: 0x000B963F
		[ImportingConstructor]
		private NewTabCtxMenuCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002DEC RID: 11756 RVA: 0x000BB448 File Offset: 0x000B9648
		public override bool IsVisible(TabGroupContext context)
		{
			return InstallTabCommands.CanOpenNewTabInternal(this.documentTabService);
		}

		// Token: 0x06002DED RID: 11757 RVA: 0x000BB455 File Offset: 0x000B9655
		public override void Execute(TabGroupContext context)
		{
			InstallTabCommands.OpenNewTabInternal(this.documentTabService, true);
		}
	}
}
