using System;
using System.Collections.Generic;
using dnSpy.Contracts.Documents;

namespace dnSpy.Documents
{
	// Token: 0x020004FF RID: 1279
	internal sealed class DefaultDsDocumentLoader : IDsDocumentLoader
	{
		// Token: 0x0600295D RID: 10589 RVA: 0x000AB889 File Offset: 0x000A9A89
		public DefaultDsDocumentLoader(IDsDocumentService documentService)
		{
			this.documentService = documentService;
		}

		// Token: 0x0600295E RID: 10590 RVA: 0x000AB898 File Offset: 0x000A9A98
		public IDsDocument[] Load(IEnumerable<DocumentToLoad> documents)
		{
			List<IDsDocument> loadedDocuments = new List<IDsDocument>();
			HashSet<IDsDocument> hash = new HashSet<IDsDocument>();
			foreach (DocumentToLoad doc in documents)
			{
				if (!(doc.Info.Type == DocumentConstants.DOCUMENTTYPE_FILE) || !string.IsNullOrEmpty(doc.Info.Name))
				{
					IDsDocument document = this.documentService.TryGetOrCreate(doc.Info, doc.IsAutoLoaded);
					if (document != null && !hash.Contains(document))
					{
						hash.Add(document);
						loadedDocuments.Add(document);
					}
				}
			}
			return loadedDocuments.ToArray();
		}

		// Token: 0x04000FF7 RID: 4087
		private readonly IDsDocumentService documentService;
	}
}
