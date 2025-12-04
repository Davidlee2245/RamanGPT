using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Settings.Dialog;

namespace dnSpy.Settings.Dialog
{
	// Token: 0x02000207 RID: 519
	[ExportMenuItem(OwnerGuid = "235BDFD8-A065-4E89-B041-C40A90526AF9", Header = "res:OptionsCommand", Icon = "img:dnSpy.Images,Settings", Group = "1000000,AAA7FF98-47CD-4ABF-8824-EE20A283EEB3", Order = 1000000.0)]
	internal sealed class ShowOptionsCommand : MenuItemBase
	{
		// Token: 0x06001175 RID: 4469 RVA: 0x0004CE75 File Offset: 0x0004B075
		[ImportingConstructor]
		private ShowOptionsCommand(Lazy<IAppSettingsService> appSettingsService)
		{
			this.appSettingsService = appSettingsService;
		}

		// Token: 0x06001176 RID: 4470 RVA: 0x0004CE84 File Offset: 0x0004B084
		public override void Execute(IMenuItemContext context)
		{
			this.appSettingsService.Value.Show(null);
		}

		// Token: 0x04000767 RID: 1895
		private readonly Lazy<IAppSettingsService> appSettingsService;
	}
}
