using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.TreeView;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000582 RID: 1410
	[ExportDefaultDocumentTabContentProvider(Order = 1000000.0)]
	internal sealed class DefaultDocumentTabContentProvider : IDefaultDocumentTabContentProvider
	{
		// Token: 0x06002C96 RID: 11414 RVA: 0x000B5DC8 File Offset: 0x000B3FC8
		[ImportingConstructor]
		private DefaultDocumentTabContentProvider(IDocumentTabContentFactoryService documentTabContentFactoryService)
		{
			this.documentTabContentFactoryService = documentTabContentFactoryService;
		}

		// Token: 0x06002C97 RID: 11415 RVA: 0x000B5DD7 File Offset: 0x000B3FD7
		public DocumentTabContent Create(IDocumentTabService documentTabService)
		{
			return this.documentTabContentFactoryService.CreateTabContent(Array.Empty<DocumentTreeNodeData>());
		}

		// Token: 0x04001124 RID: 4388
		private readonly IDocumentTabContentFactoryService documentTabContentFactoryService;
	}
}
