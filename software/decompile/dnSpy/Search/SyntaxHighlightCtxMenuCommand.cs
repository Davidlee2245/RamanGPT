using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Search
{
	// Token: 0x02000218 RID: 536
	[ExportMenuItem(Header = "res:SyntaxHighlightCommand", Group = "10000,2A261412-7DCD-4CD1-B936-783C67476E99", Order = 0.0)]
	internal sealed class SyntaxHighlightCtxMenuCommand : MenuItemBase
	{
		// Token: 0x060011AC RID: 4524 RVA: 0x0004E1B0 File Offset: 0x0004C3B0
		[ImportingConstructor]
		private SyntaxHighlightCtxMenuCommand(SearchSettingsImpl searchSettings)
		{
			this.searchSettings = searchSettings;
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x0004E1C0 File Offset: 0x0004C3C0
		public override bool IsVisible(IMenuItemContext context)
		{
			return context.CreatorObject.Guid == new Guid(MenuConstants.GUIDOBJ_SEARCH_GUID);
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x0004E1EA File Offset: 0x0004C3EA
		public override bool IsChecked(IMenuItemContext context)
		{
			return this.searchSettings.SyntaxHighlight;
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x0004E1F7 File Offset: 0x0004C3F7
		public override void Execute(IMenuItemContext context)
		{
			this.searchSettings.SyntaxHighlight = !this.searchSettings.SyntaxHighlight;
		}

		// Token: 0x0400077A RID: 1914
		private readonly SearchSettingsImpl searchSettings;
	}
}
