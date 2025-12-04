using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Menus;

namespace dnSpy.MainApp
{
	// Token: 0x02000273 RID: 627
	internal sealed class OpenIssuesUrlCommand : MenuItemBase
	{
		// Token: 0x0600168C RID: 5772 RVA: 0x0005A436 File Offset: 0x00058636
		[ImportingConstructor]
		private OpenIssuesUrlCommand(IMessageBoxService messageBoxService)
		{
			this.messageBoxService = messageBoxService;
		}

		// Token: 0x0600168D RID: 5773 RVA: 0x0005A445 File Offset: 0x00058645
		public override void Execute(IMenuItemContext context)
		{
			AboutHelpers.OpenWebPage("https://github.com/dnSpy/dnSpy/issues", this.messageBoxService);
		}

		// Token: 0x0400085C RID: 2140
		private readonly IMessageBoxService messageBoxService;
	}
}
