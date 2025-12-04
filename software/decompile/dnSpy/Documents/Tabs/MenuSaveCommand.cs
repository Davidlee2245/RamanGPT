using System;
using System.ComponentModel.Composition;
using System.Windows.Input;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005AA RID: 1450
	[ExportMenuItem(OwnerGuid = "DC3B8109-21BB-40E8-9999-FC6526C3DD15", InputGestureText = "res:SaveKey", Icon = "img:dnSpy.Images,Save", Group = "0,557C4B2D-5966-41AF-BFCA-D0A36DB5D6D8", Order = 10.0)]
	internal sealed class MenuSaveCommand : MenuItemCommand
	{
		// Token: 0x06002D8A RID: 11658 RVA: 0x000B9F10 File Offset: 0x000B8110
		[ImportingConstructor]
		private MenuSaveCommand(ISaveService saveService, IDocumentTabService documentTabService) : base(ApplicationCommands.Save)
		{
			this.saveService = saveService;
			this.documentTabService = documentTabService;
		}

		// Token: 0x06002D8B RID: 11659 RVA: 0x000B9F2B File Offset: 0x000B812B
		public override string GetHeader(IMenuItemContext context)
		{
			return this.saveService.GetMenuHeader(this.documentTabService.ActiveTab);
		}

		// Token: 0x04001192 RID: 4498
		private readonly ISaveService saveService;

		// Token: 0x04001193 RID: 4499
		private readonly IDocumentTabService documentTabService;
	}
}
