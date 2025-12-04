using System;
using dnSpy.Contracts.Documents;

namespace dnSpy.Documents
{
	// Token: 0x0200050D RID: 1293
	internal readonly struct DocumentToLoad
	{
		// Token: 0x060029C4 RID: 10692 RVA: 0x000AD561 File Offset: 0x000AB761
		public DocumentToLoad(DsDocumentInfo info, bool isAutoLoaded = false)
		{
			this.Info = info;
			this.IsAutoLoaded = isAutoLoaded;
		}

		// Token: 0x04001021 RID: 4129
		public readonly DsDocumentInfo Info;

		// Token: 0x04001022 RID: 4130
		public readonly bool IsAutoLoaded;
	}
}
