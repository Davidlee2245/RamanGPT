using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Menus;

namespace dnSpy.MainApp
{
	// Token: 0x02000271 RID: 625
	[ExportMenuItem(OwnerGuid = "52504C1B-7C35-464A-A35D-6D9F59E035D9", Header = "res:About_LatestRelease", Group = "0,35CCC7A7-D1C0-4F70-AAFC-7E7CD90B4735", Order = 0.0)]
	internal sealed class OpenReleasesUrlCommand : MenuItemBase
	{
		// Token: 0x06001688 RID: 5768 RVA: 0x0005A3F4 File Offset: 0x000585F4
		[ImportingConstructor]
		private OpenReleasesUrlCommand(IMessageBoxService messageBoxService)
		{
			this.messageBoxService = messageBoxService;
		}

		// Token: 0x06001689 RID: 5769 RVA: 0x0005A403 File Offset: 0x00058603
		public override void Execute(IMenuItemContext context)
		{
			AboutHelpers.OpenWebPage("https://github.com/dnSpy/dnSpy/releases", this.messageBoxService);
		}

		// Token: 0x0400085A RID: 2138
		private readonly IMessageBoxService messageBoxService;
	}
}
