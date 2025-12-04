using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Search
{
	// Token: 0x0200021C RID: 540
	[ExportMenuItem(Header = "res:SearchWindow_DecompileResources", Group = "10000,2A261412-7DCD-4CD1-B936-783C67476E99", Order = 40.0)]
	internal sealed class DecompileResourcesCtxMenuCommand : MenuItemBase
	{
		// Token: 0x060011BC RID: 4540 RVA: 0x0004E33E File Offset: 0x0004C53E
		[ImportingConstructor]
		private DecompileResourcesCtxMenuCommand(SearchSettingsImpl searchSettings)
		{
			this.searchSettings = searchSettings;
		}

		// Token: 0x060011BD RID: 4541 RVA: 0x0004E350 File Offset: 0x0004C550
		public override bool IsVisible(IMenuItemContext context)
		{
			return context.CreatorObject.Guid == new Guid(MenuConstants.GUIDOBJ_SEARCH_GUID);
		}

		// Token: 0x060011BE RID: 4542 RVA: 0x0004E37A File Offset: 0x0004C57A
		public override bool IsChecked(IMenuItemContext context)
		{
			return this.searchSettings.SearchDecompiledData;
		}

		// Token: 0x060011BF RID: 4543 RVA: 0x0004E387 File Offset: 0x0004C587
		public override void Execute(IMenuItemContext context)
		{
			this.searchSettings.SearchDecompiledData = !this.searchSettings.SearchDecompiledData;
		}

		// Token: 0x0400077E RID: 1918
		private readonly SearchSettingsImpl searchSettings;
	}
}
