using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Search
{
	// Token: 0x0200021B RID: 539
	[ExportMenuItem(Header = "res:SearchWindow_MatchAny", Group = "10000,2A261412-7DCD-4CD1-B936-783C67476E99", Order = 30.0)]
	internal sealed class MatchAnyCtxMenuCommand : MenuItemBase
	{
		// Token: 0x060011B8 RID: 4536 RVA: 0x0004E2DA File Offset: 0x0004C4DA
		[ImportingConstructor]
		private MatchAnyCtxMenuCommand(SearchSettingsImpl searchSettings)
		{
			this.searchSettings = searchSettings;
		}

		// Token: 0x060011B9 RID: 4537 RVA: 0x0004E2EC File Offset: 0x0004C4EC
		public override bool IsVisible(IMenuItemContext context)
		{
			return context.CreatorObject.Guid == new Guid(MenuConstants.GUIDOBJ_SEARCH_GUID);
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x0004E316 File Offset: 0x0004C516
		public override bool IsChecked(IMenuItemContext context)
		{
			return this.searchSettings.MatchAnySearchTerm;
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x0004E323 File Offset: 0x0004C523
		public override void Execute(IMenuItemContext context)
		{
			this.searchSettings.MatchAnySearchTerm = !this.searchSettings.MatchAnySearchTerm;
		}

		// Token: 0x0400077D RID: 1917
		private readonly SearchSettingsImpl searchSettings;
	}
}
