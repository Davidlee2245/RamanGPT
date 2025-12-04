using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Documents.Tabs;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000592 RID: 1426
	[Export(typeof(IDocumentTabUIContextLocatorProvider))]
	internal sealed class DocumentTabUIContextLocatorProvider : IDocumentTabUIContextLocatorProvider
	{
		// Token: 0x06002D2A RID: 11562 RVA: 0x000B8148 File Offset: 0x000B6348
		[ImportingConstructor]
		private DocumentTabUIContextLocatorProvider([ImportMany] IEnumerable<Lazy<IDocumentTabUIContextProvider, IDocumentTabUIContextProviderMetadata>> documentTabUIContextProviders)
		{
			this.documentTabUIContextProviders = (from a in documentTabUIContextProviders
			orderby a.Metadata.Order
			select a).ToArray<Lazy<IDocumentTabUIContextProvider, IDocumentTabUIContextProviderMetadata>>();
		}

		// Token: 0x06002D2B RID: 11563 RVA: 0x000B8180 File Offset: 0x000B6380
		public IDocumentTabUIContextLocator Create()
		{
			return new DocumentTabUIContextLocator(this.documentTabUIContextProviders);
		}

		// Token: 0x0400115B RID: 4443
		private readonly Lazy<IDocumentTabUIContextProvider, IDocumentTabUIContextProviderMetadata>[] documentTabUIContextProviders;
	}
}
