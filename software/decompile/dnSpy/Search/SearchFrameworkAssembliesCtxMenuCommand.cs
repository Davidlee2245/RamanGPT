using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Search
{
	// Token: 0x0200021D RID: 541
	[ExportMenuItem(Header = "res:SearchWindow_SearchFrameworkAssemblies", Group = "10000,2A261412-7DCD-4CD1-B936-783C67476E99", Order = 50.0)]
	internal sealed class SearchFrameworkAssembliesCtxMenuCommand : MenuItemBase
	{
		// Token: 0x060011C0 RID: 4544 RVA: 0x0004E3A2 File Offset: 0x0004C5A2
		[ImportingConstructor]
		private SearchFrameworkAssembliesCtxMenuCommand(SearchSettingsImpl searchSettings)
		{
			this.searchSettings = searchSettings;
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x0004E3B4 File Offset: 0x0004C5B4
		public override bool IsVisible(IMenuItemContext context)
		{
			return context.CreatorObject.Guid == new Guid(MenuConstants.GUIDOBJ_SEARCH_GUID);
		}

		// Token: 0x060011C2 RID: 4546 RVA: 0x0004E3DE File Offset: 0x0004C5DE
		public override bool IsChecked(IMenuItemContext context)
		{
			return this.searchSettings.SearchFrameworkAssemblies;
		}

		// Token: 0x060011C3 RID: 4547 RVA: 0x0004E3EB File Offset: 0x0004C5EB
		public override void Execute(IMenuItemContext context)
		{
			this.searchSettings.SearchFrameworkAssemblies = !this.searchSettings.SearchFrameworkAssemblies;
		}

		// Token: 0x0400077F RID: 1919
		private readonly SearchSettingsImpl searchSettings;
	}
}
