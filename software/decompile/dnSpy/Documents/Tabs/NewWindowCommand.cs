using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005CC RID: 1484
	[ExportMenuItem(OwnerGuid = "5904BD1D-1EF3-424F-B531-FE6BCF2FC9D4", Header = "res:NewWindowCommand", Icon = "img:dnSpy.Images,NewWindow", Group = "0,27A8834B-D6BF-4267-803D-15DECAFAEA05", Order = 0.0)]
	internal sealed class NewWindowCommand : MenuTabGroupCommand
	{
		// Token: 0x06002E22 RID: 11810 RVA: 0x000BB7CD File Offset: 0x000B99CD
		[ImportingConstructor]
		private NewWindowCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002E23 RID: 11811 RVA: 0x000BB7D6 File Offset: 0x000B99D6
		public override bool IsEnabled(MenuTabGroupContext context)
		{
			return InstallTabCommands.CanOpenNewTabInternal(this.documentTabService);
		}

		// Token: 0x06002E24 RID: 11812 RVA: 0x000BB7E3 File Offset: 0x000B99E3
		public override void Execute(MenuTabGroupContext context)
		{
			InstallTabCommands.OpenNewTabInternal(this.documentTabService, true);
		}
	}
}
