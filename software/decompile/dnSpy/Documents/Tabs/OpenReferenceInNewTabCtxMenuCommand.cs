using System;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Menus;
using dnSpy.Properties;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005C9 RID: 1481
	[ExportMenuItem(Header = "res:OpenInNewTabCommand", Group = "0,3576E74B-8D4D-47EE-9925-462B1007C879", Order = 0.0)]
	internal sealed class OpenReferenceInNewTabCtxMenuCommand : MenuItemBase
	{
		// Token: 0x06002E18 RID: 11800 RVA: 0x000BB698 File Offset: 0x000B9898
		public override void Execute(IMenuItemContext context)
		{
			IDocumentViewer documentViewer;
			object @ref = OpenReferenceInNewTabCtxMenuCommand.GetReference(context, out documentViewer);
			if (@ref != null)
			{
				IDocumentTab documentTab = documentViewer.DocumentTab;
				if (documentTab == null)
				{
					return;
				}
				documentTab.FollowReferenceNewTab(@ref, null);
			}
		}

		// Token: 0x06002E19 RID: 11801 RVA: 0x000BB6C4 File Offset: 0x000B98C4
		public override bool IsVisible(IMenuItemContext context)
		{
			IDocumentViewer documentViewer;
			return OpenReferenceInNewTabCtxMenuCommand.GetReference(context, out documentViewer) != null;
		}

		// Token: 0x06002E1A RID: 11802 RVA: 0x000BB6DC File Offset: 0x000B98DC
		private static object GetReference(IMenuItemContext context, out IDocumentViewer documentViewer)
		{
			documentViewer = null;
			if (context.CreatorObject.Guid != new Guid(MenuConstants.GUIDOBJ_DOCUMENTVIEWERCONTROL_GUID))
			{
				return null;
			}
			documentViewer = context.Find<IDocumentViewer>();
			if (documentViewer == null)
			{
				return null;
			}
			TextReference textRef = context.Find<TextReference>();
			if (textRef == null)
			{
				return null;
			}
			if (textRef.NoFollow)
			{
				return null;
			}
			return textRef;
		}

		// Token: 0x06002E1B RID: 11803 RVA: 0x000BB732 File Offset: 0x000B9932
		public override string GetInputGestureText(IMenuItemContext context)
		{
			if (!context.OpenedFromKeyboard)
			{
				return dnSpy_Resources.OpenInNewTabKey3;
			}
			return dnSpy_Resources.OpenInNewTabKey2;
		}
	}
}
