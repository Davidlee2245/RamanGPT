using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005FE RID: 1534
	internal abstract class DocumentViewerCommandTargetMenuItemBase : CommandTargetMenuItemBase
	{
		// Token: 0x06002F29 RID: 12073 RVA: 0x000BECB3 File Offset: 0x000BCEB3
		protected DocumentViewerCommandTargetMenuItemBase(StandardIds cmdId) : base(cmdId)
		{
		}

		// Token: 0x06002F2A RID: 12074 RVA: 0x000BECBC File Offset: 0x000BCEBC
		protected override ICommandTarget GetCommandTarget(IMenuItemContext context)
		{
			if (context.CreatorObject.Guid != new Guid(MenuConstants.GUIDOBJ_DOCUMENTVIEWERCONTROL_GUID))
			{
				return null;
			}
			IDocumentViewer documentViewer = context.Find<IDocumentViewer>();
			if (documentViewer == null)
			{
				return null;
			}
			return documentViewer.TextView.CommandTarget;
		}
	}
}
