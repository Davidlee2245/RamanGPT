using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Culture
{
	// Token: 0x020006B0 RID: 1712
	[ExportMenuItem(OwnerGuid = "235BDFD8-A065-4E89-B041-C40A90526AF9", Guid = "0BA3C4A0-F861-4FAE-89FF-FE2C6808C1CB", Header = "res:LanguageCommand", Group = "0,FCBA133F-F62B-4DB2-BEC9-5AE11C95873B", Order = 10000.0)]
	internal sealed class LanguagesCommand : MenuItemBase
	{
		// Token: 0x060033F9 RID: 13305 RVA: 0x000D0534 File Offset: 0x000CE734
		[ImportingConstructor]
		private LanguagesCommand(ICultureService cultureService)
		{
			this.cultureService = cultureService;
		}

		// Token: 0x060033FA RID: 13306 RVA: 0x000D0543 File Offset: 0x000CE743
		public override bool IsVisible(IMenuItemContext context)
		{
			return this.cultureService.HasExtraLanguages;
		}

		// Token: 0x060033FB RID: 13307 RVA: 0x000D0550 File Offset: 0x000CE750
		public override void Execute(IMenuItemContext context)
		{
		}

		// Token: 0x04001434 RID: 5172
		private readonly ICultureService cultureService;
	}
}
