using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000573 RID: 1395
	[ExportMenuItem(OwnerGuid = "DC3B8109-21BB-40E8-9999-FC6526C3DD15", Header = "res:ReloadAsmsCommand", Group = "1000,636D9C45-00A9-461F-8947-E01755929A5B", Order = 40.0)]
	internal sealed class ReloadCommand : MenuItemBase
	{
		// Token: 0x06002C5E RID: 11358 RVA: 0x000B4C76 File Offset: 0x000B2E76
		[ImportingConstructor]
		private ReloadCommand(IDocumentListLoader documentListLoader)
		{
			this.documentListLoader = documentListLoader;
		}

		// Token: 0x06002C5F RID: 11359 RVA: 0x000B4C85 File Offset: 0x000B2E85
		public override bool IsEnabled(IMenuItemContext context)
		{
			return this.documentListLoader.CanReload;
		}

		// Token: 0x06002C60 RID: 11360 RVA: 0x000B4C92 File Offset: 0x000B2E92
		public override void Execute(IMenuItemContext context)
		{
			this.documentListLoader.Reload(null);
		}

		// Token: 0x04001114 RID: 4372
		private readonly IDocumentListLoader documentListLoader;
	}
}
