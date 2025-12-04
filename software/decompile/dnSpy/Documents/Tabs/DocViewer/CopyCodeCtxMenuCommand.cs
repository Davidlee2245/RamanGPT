using System;
using System.Windows.Input;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005FC RID: 1532
	[ExportMenuItem(Header = "res:CopyCommand", Icon = "img:dnSpy.Images,Copy", InputGestureText = "res:CopyKey", Group = "15000,FD52ABD1-6DB2-48C3-A5DB-809ECE5EBBB2", Order = 0.0)]
	internal sealed class CopyCodeCtxMenuCommand : MenuItemCommand
	{
		// Token: 0x06002F23 RID: 12067 RVA: 0x000BEBFF File Offset: 0x000BCDFF
		public CopyCodeCtxMenuCommand() : base(ApplicationCommands.Copy)
		{
		}

		// Token: 0x06002F24 RID: 12068 RVA: 0x000BEC0C File Offset: 0x000BCE0C
		public override bool IsVisible(IMenuItemContext context)
		{
			if (context.CreatorObject.Guid != new Guid(MenuConstants.GUIDOBJ_DOCUMENTVIEWERCONTROL_GUID))
			{
				return false;
			}
			IDocumentViewer uiContext = context.Find<IDocumentViewer>();
			return uiContext != null && !uiContext.Selection.IsEmpty;
		}
	}
}
