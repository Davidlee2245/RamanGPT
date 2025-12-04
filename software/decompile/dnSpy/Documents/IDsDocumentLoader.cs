using System;
using System.Collections.Generic;
using dnSpy.Contracts.Documents;

namespace dnSpy.Documents
{
	// Token: 0x0200050E RID: 1294
	internal interface IDsDocumentLoader
	{
		// Token: 0x060029C5 RID: 10693
		IDsDocument[] Load(IEnumerable<DocumentToLoad> documents);
	}
}
