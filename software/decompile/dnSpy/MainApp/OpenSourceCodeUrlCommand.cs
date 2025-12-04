using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Menus;

namespace dnSpy.MainApp
{
	// Token: 0x02000275 RID: 629
	internal sealed class OpenSourceCodeUrlCommand : MenuItemBase
	{
		// Token: 0x06001690 RID: 5776 RVA: 0x0005A478 File Offset: 0x00058678
		[ImportingConstructor]
		private OpenSourceCodeUrlCommand(IMessageBoxService messageBoxService)
		{
			this.messageBoxService = messageBoxService;
		}

		// Token: 0x06001691 RID: 5777 RVA: 0x0005A487 File Offset: 0x00058687
		public override void Execute(IMenuItemContext context)
		{
			AboutHelpers.OpenWebPage("https://github.com/dnSpy/dnSpy/", this.messageBoxService);
		}

		// Token: 0x0400085E RID: 2142
		private readonly IMessageBoxService messageBoxService;
	}
}
