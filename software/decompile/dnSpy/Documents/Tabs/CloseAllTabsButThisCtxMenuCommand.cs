using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005B9 RID: 1465
	[ExportMenuItem(Header = "res:CloseAllTabsButThisCommand", Group = "0,FABC0864-6B57-4C49-A1AF-6015F7CFB5F4", Order = 30.0)]
	internal sealed class CloseAllTabsButThisCtxMenuCommand : CtxMenuTabGroupCommand
	{
		// Token: 0x06002DE7 RID: 11751 RVA: 0x000BB40C File Offset: 0x000B960C
		[ImportingConstructor]
		private CloseAllTabsButThisCtxMenuCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002DE8 RID: 11752 RVA: 0x000BB415 File Offset: 0x000B9615
		public override bool IsVisible(TabGroupContext context)
		{
			return context.TabGroup.ActiveTabContent != null;
		}

		// Token: 0x06002DE9 RID: 11753 RVA: 0x000BB425 File Offset: 0x000B9625
		public override bool IsEnabled(TabGroupContext context)
		{
			return context.TabGroup.CloseAllButActiveTabCanExecute;
		}

		// Token: 0x06002DEA RID: 11754 RVA: 0x000BB432 File Offset: 0x000B9632
		public override void Execute(TabGroupContext context)
		{
			context.TabGroup.CloseAllButActiveTab();
		}
	}
}
