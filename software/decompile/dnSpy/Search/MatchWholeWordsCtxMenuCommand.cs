using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Search
{
	// Token: 0x02000219 RID: 537
	[ExportMenuItem(Header = "res:SearchWindow_MatchWholeWords", Group = "10000,2A261412-7DCD-4CD1-B936-783C67476E99", Order = 10.0)]
	internal sealed class MatchWholeWordsCtxMenuCommand : MenuItemBase
	{
		// Token: 0x060011B0 RID: 4528 RVA: 0x0004E212 File Offset: 0x0004C412
		[ImportingConstructor]
		private MatchWholeWordsCtxMenuCommand(SearchSettingsImpl searchSettings)
		{
			this.searchSettings = searchSettings;
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x0004E224 File Offset: 0x0004C424
		public override bool IsVisible(IMenuItemContext context)
		{
			return context.CreatorObject.Guid == new Guid(MenuConstants.GUIDOBJ_SEARCH_GUID);
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x0004E24E File Offset: 0x0004C44E
		public override bool IsChecked(IMenuItemContext context)
		{
			return this.searchSettings.MatchWholeWords;
		}

		// Token: 0x060011B3 RID: 4531 RVA: 0x0004E25B File Offset: 0x0004C45B
		public override void Execute(IMenuItemContext context)
		{
			this.searchSettings.MatchWholeWords = !this.searchSettings.MatchWholeWords;
		}

		// Token: 0x0400077B RID: 1915
		private readonly SearchSettingsImpl searchSettings;
	}
}
