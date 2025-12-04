using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Menus;

namespace dnSpy.MainApp
{
	// Token: 0x02000272 RID: 626
	internal sealed class OpenLatestBuildUrlCommand : MenuItemBase
	{
		// Token: 0x0600168A RID: 5770 RVA: 0x0005A415 File Offset: 0x00058615
		[ImportingConstructor]
		private OpenLatestBuildUrlCommand(IMessageBoxService messageBoxService)
		{
			this.messageBoxService = messageBoxService;
		}

		// Token: 0x0600168B RID: 5771 RVA: 0x0005A424 File Offset: 0x00058624
		public override void Execute(IMenuItemContext context)
		{
			AboutHelpers.OpenWebPage("https://github.com/dnSpy/dnSpy/actions", this.messageBoxService);
		}

		// Token: 0x0400085B RID: 2139
		private readonly IMessageBoxService messageBoxService;
	}
}
