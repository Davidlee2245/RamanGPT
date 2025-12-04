using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.ToolWindows;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x02000286 RID: 646
	[Export(typeof(IToolWindowContentProvider))]
	internal sealed class DocumentTreeViewWindowContentProvider : IToolWindowContentProvider
	{
		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x0600172F RID: 5935 RVA: 0x0005D414 File Offset: 0x0005B614
		private DocumentTreeViewWindowContent DocumentTreeViewWindowContent
		{
			get
			{
				DocumentTreeViewWindowContent result;
				if ((result = this.documentTreeViewWindowContent) == null)
				{
					result = (this.documentTreeViewWindowContent = new DocumentTreeViewWindowContent(this.documentTreeView.TreeView));
				}
				return result;
			}
		}

		// Token: 0x06001730 RID: 5936 RVA: 0x0005D444 File Offset: 0x0005B644
		[ImportingConstructor]
		private DocumentTreeViewWindowContentProvider(IDocumentTreeView documentTreeView)
		{
			this.documentTreeView = documentTreeView;
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06001731 RID: 5937 RVA: 0x0005D453 File Offset: 0x0005B653
		public IEnumerable<ToolWindowContentInfo> ContentInfos
		{
			get
			{
				yield return new ToolWindowContentInfo(DocumentTreeViewWindowContent.THE_GUID, AppToolWindowLocation.DefaultVertical, AppToolWindowConstants.DEFAULT_CONTENT_ORDER_LEFT_FILES, true);
				yield break;
			}
		}

		// Token: 0x06001732 RID: 5938 RVA: 0x0005D45C File Offset: 0x0005B65C
		public ToolWindowContent GetOrCreate(Guid guid)
		{
			if (guid == DocumentTreeViewWindowContent.THE_GUID)
			{
				return this.DocumentTreeViewWindowContent;
			}
			return null;
		}

		// Token: 0x040008BA RID: 2234
		private readonly IDocumentTreeView documentTreeView;

		// Token: 0x040008BB RID: 2235
		private DocumentTreeViewWindowContent documentTreeViewWindowContent;
	}
}
