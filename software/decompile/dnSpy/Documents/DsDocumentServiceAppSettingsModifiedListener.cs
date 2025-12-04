using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Settings.Dialog;

namespace dnSpy.Documents
{
	// Token: 0x02000504 RID: 1284
	[ExportAppSettingsModifiedListener(Order = -1.7976931348623157E+308)]
	internal sealed class DsDocumentServiceAppSettingsModifiedListener : IAppSettingsModifiedListener
	{
		// Token: 0x060029A6 RID: 10662 RVA: 0x000ACF3B File Offset: 0x000AB13B
		[ImportingConstructor]
		private DsDocumentServiceAppSettingsModifiedListener(IDsDocumentService documentService)
		{
			this.documentService = documentService;
		}

		// Token: 0x060029A7 RID: 10663 RVA: 0x000ACF4A File Offset: 0x000AB14A
		public void OnSettingsModified(IAppRefreshSettings appRefreshSettings)
		{
			if (appRefreshSettings.Has(AppSettingsConstants.DISABLE_MEMORY_MAPPED_IO))
			{
				this.DisableMemoryMappedIO();
			}
		}

		// Token: 0x060029A8 RID: 10664 RVA: 0x000ACF60 File Offset: 0x000AB160
		private void DisableMemoryMappedIO()
		{
			IDsDocument[] documents = this.documentService.GetDocuments();
			for (int i = 0; i < documents.Length; i++)
			{
				foreach (IDsDocument document in documents[i].GetAllChildrenAndSelf())
				{
					MemoryMappedIOHelper.DisableMemoryMappedIO(document);
				}
			}
		}

		// Token: 0x0400100C RID: 4108
		private readonly IDsDocumentService documentService;
	}
}
