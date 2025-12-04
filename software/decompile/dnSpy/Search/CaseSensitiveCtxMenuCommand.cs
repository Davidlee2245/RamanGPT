using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Search
{
	// Token: 0x0200021A RID: 538
	[ExportMenuItem(Header = "res:SearchWindow_CaseSensitiveSearch", Group = "10000,2A261412-7DCD-4CD1-B936-783C67476E99", Order = 20.0)]
	internal sealed class CaseSensitiveCtxMenuCommand : MenuItemBase
	{
		// Token: 0x060011B4 RID: 4532 RVA: 0x0004E276 File Offset: 0x0004C476
		[ImportingConstructor]
		private CaseSensitiveCtxMenuCommand(SearchSettingsImpl searchSettings)
		{
			this.searchSettings = searchSettings;
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x0004E288 File Offset: 0x0004C488
		public override bool IsVisible(IMenuItemContext context)
		{
			return context.CreatorObject.Guid == new Guid(MenuConstants.GUIDOBJ_SEARCH_GUID);
		}

		// Token: 0x060011B6 RID: 4534 RVA: 0x0004E2B2 File Offset: 0x0004C4B2
		public override bool IsChecked(IMenuItemContext context)
		{
			return this.searchSettings.CaseSensitive;
		}

		// Token: 0x060011B7 RID: 4535 RVA: 0x0004E2BF File Offset: 0x0004C4BF
		public override void Execute(IMenuItemContext context)
		{
			this.searchSettings.CaseSensitive = !this.searchSettings.CaseSensitive;
		}

		// Token: 0x0400077C RID: 1916
		private readonly SearchSettingsImpl searchSettings;
	}
}
