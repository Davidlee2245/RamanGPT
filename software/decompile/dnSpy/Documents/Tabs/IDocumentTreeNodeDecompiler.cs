using System;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Documents.TreeView;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000593 RID: 1427
	internal interface IDocumentTreeNodeDecompiler
	{
		// Token: 0x06002D2C RID: 11564
		void Decompile(IDecompileNodeContext decompileNodeContext, DocumentTreeNodeData[] nodes);
	}
}
