using System;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.TreeView;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000588 RID: 1416
	internal sealed class DocumentTabContentFactoryContext : IDocumentTabContentFactoryContext
	{
		// Token: 0x17000C80 RID: 3200
		// (get) Token: 0x06002CC6 RID: 11462 RVA: 0x000B6920 File Offset: 0x000B4B20
		public DocumentTreeNodeData[] Nodes { get; }

		// Token: 0x06002CC7 RID: 11463 RVA: 0x000B6928 File Offset: 0x000B4B28
		public DocumentTabContentFactoryContext(DocumentTreeNodeData[] nodes)
		{
			if (nodes == null)
			{
				throw new InvalidOperationException();
			}
			this.Nodes = nodes;
		}
	}
}
