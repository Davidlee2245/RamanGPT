using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings.Dialog;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x0200053D RID: 1341
	[ExportAppSettingsModifiedListener(Order = 2000.0)]
	internal sealed class DocumentTreeViewAppSettingsModifiedListener : IAppSettingsModifiedListener
	{
		// Token: 0x06002AFA RID: 11002 RVA: 0x000B14DA File Offset: 0x000AF6DA
		[ImportingConstructor]
		private DocumentTreeViewAppSettingsModifiedListener(DocumentTreeView documentTreeView)
		{
			this.documentTreeView = documentTreeView;
		}

		// Token: 0x06002AFB RID: 11003 RVA: 0x000B14EC File Offset: 0x000AF6EC
		public void OnSettingsModified(IAppRefreshSettings appRefreshSettings)
		{
			bool showMember = appRefreshSettings.Has(AppSettingsConstants.REFRESH_LANGUAGE_SHOWMEMBER);
			bool memberOrder = appRefreshSettings.Has(DocumentTreeViewAppSettingsConstants.REFRESH_ASSEMBLY_EXPLORER_MEMBER_ORDER);
			if (showMember || memberOrder)
			{
				this.documentTreeView.RefreshNodes(showMember, memberOrder);
			}
		}

		// Token: 0x040010A6 RID: 4262
		private readonly DocumentTreeView documentTreeView;
	}
}
