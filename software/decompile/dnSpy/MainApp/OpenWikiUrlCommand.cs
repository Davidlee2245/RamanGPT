using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Menus;

namespace dnSpy.MainApp
{
	// Token: 0x02000274 RID: 628
	internal sealed class OpenWikiUrlCommand : MenuItemBase
	{
		// Token: 0x0600168E RID: 5774 RVA: 0x0005A457 File Offset: 0x00058657
		[ImportingConstructor]
		private OpenWikiUrlCommand(IMessageBoxService messageBoxService)
		{
			this.messageBoxService = messageBoxService;
		}

		// Token: 0x0600168F RID: 5775 RVA: 0x0005A466 File Offset: 0x00058666
		public override void Execute(IMenuItemContext context)
		{
			AboutHelpers.OpenWebPage("https://github.com/dnSpy/dnSpy/wiki", this.messageBoxService);
		}

		// Token: 0x0400085D RID: 2141
		private readonly IMessageBoxService messageBoxService;
	}
}
