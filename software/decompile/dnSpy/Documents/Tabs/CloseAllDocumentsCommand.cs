using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000574 RID: 1396
	[ExportMenuItem(OwnerGuid = "DC3B8109-21BB-40E8-9999-FC6526C3DD15", Header = "res:CloseAllCommand", Icon = "img:dnSpy.Images,CloseAll", Group = "1000,636D9C45-00A9-461F-8947-E01755929A5B", Order = 50.0)]
	internal sealed class CloseAllDocumentsCommand : MenuItemBase
	{
		// Token: 0x06002C61 RID: 11361 RVA: 0x000B4CA1 File Offset: 0x000B2EA1
		[ImportingConstructor]
		private CloseAllDocumentsCommand(IDocumentListLoader documentListLoader)
		{
			this.documentListLoader = documentListLoader;
		}

		// Token: 0x06002C62 RID: 11362 RVA: 0x000B4CB0 File Offset: 0x000B2EB0
		public override bool IsEnabled(IMenuItemContext context)
		{
			return this.documentListLoader.CanCloseAll;
		}

		// Token: 0x06002C63 RID: 11363 RVA: 0x000B4CBD File Offset: 0x000B2EBD
		public override void Execute(IMenuItemContext context)
		{
			this.documentListLoader.CloseAll();
		}

		// Token: 0x04001115 RID: 4373
		private readonly IDocumentListLoader documentListLoader;
	}
}
