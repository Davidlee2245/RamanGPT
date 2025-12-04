using System;
using System.ComponentModel.Composition;
using System.Windows.Input;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Tabs;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005AB RID: 1451
	[ExportMenuItem(InputGestureText = "res:SaveKey", Icon = "img:dnSpy.Images,Save", Group = "0,FABC0864-6B57-4C49-A1AF-6015F7CFB5F4", Order = 0.0)]
	internal sealed class SaveTabCtxMenuCommand : MenuItemCommand
	{
		// Token: 0x06002D8C RID: 11660 RVA: 0x000B9F43 File Offset: 0x000B8143
		[ImportingConstructor]
		private SaveTabCtxMenuCommand(ISaveService saveService, IDocumentTabService documentTabService) : base(ApplicationCommands.Save)
		{
			this.saveService = saveService;
			this.documentTabService = documentTabService;
		}

		// Token: 0x06002D8D RID: 11661 RVA: 0x000B9F5E File Offset: 0x000B815E
		public override bool IsVisible(IMenuItemContext context)
		{
			return this.GetTabGroup(context) != null;
		}

		// Token: 0x06002D8E RID: 11662 RVA: 0x000B9F6A File Offset: 0x000B816A
		public override string GetHeader(IMenuItemContext context)
		{
			return this.saveService.GetMenuHeader(this.GetDocumentTab(context));
		}

		// Token: 0x06002D8F RID: 11663 RVA: 0x000B9F80 File Offset: 0x000B8180
		private ITabGroup GetTabGroup(IMenuItemContext context)
		{
			if (context.CreatorObject.Guid != new Guid(MenuConstants.GUIDOBJ_DOCUMENTS_TABCONTROL_GUID))
			{
				return null;
			}
			ITabGroup g = context.Find<ITabGroup>();
			if (g == null || !this.documentTabService.Owns(g))
			{
				return null;
			}
			return g;
		}

		// Token: 0x06002D90 RID: 11664 RVA: 0x000B9FCC File Offset: 0x000B81CC
		private IDocumentTab GetDocumentTab(IMenuItemContext context)
		{
			ITabGroup g = this.GetTabGroup(context);
			if (g != null)
			{
				return this.documentTabService.TryGetDocumentTab(g.ActiveTabContent);
			}
			return null;
		}

		// Token: 0x04001194 RID: 4500
		private readonly ISaveService saveService;

		// Token: 0x04001195 RID: 4501
		private readonly IDocumentTabService documentTabService;
	}
}
