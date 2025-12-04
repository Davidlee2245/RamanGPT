using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Tabs;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005CD RID: 1485
	[ExportMenuItem(OwnerGuid = "5904BD1D-1EF3-424F-B531-FE6BCF2FC9D4", Header = "res:CloseTabCommand", InputGestureText = "res:ShortCutKeyCtrlF4", Group = "0,27A8834B-D6BF-4267-803D-15DECAFAEA05", Order = 10.0)]
	internal sealed class CloseTabCommand : MenuTabGroupCommand
	{
		// Token: 0x06002E25 RID: 11813 RVA: 0x000BB7F1 File Offset: 0x000B99F1
		[ImportingConstructor]
		private CloseTabCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002E26 RID: 11814 RVA: 0x000BB7FA File Offset: 0x000B99FA
		public override bool IsVisible(MenuTabGroupContext context)
		{
			return context.TabGroup != null && context.TabGroup.CloseActiveTabCanExecute;
		}

		// Token: 0x06002E27 RID: 11815 RVA: 0x000BB811 File Offset: 0x000B9A11
		public override void Execute(MenuTabGroupContext context)
		{
			ITabGroup tabGroup = context.TabGroup;
			if (tabGroup == null)
			{
				return;
			}
			tabGroup.CloseActiveTab();
		}
	}
}
