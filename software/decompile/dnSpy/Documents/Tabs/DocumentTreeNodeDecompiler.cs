using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Documents.TreeView;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000594 RID: 1428
	[Export(typeof(IDocumentTreeNodeDecompiler))]
	internal sealed class DocumentTreeNodeDecompiler : IDocumentTreeNodeDecompiler
	{
		// Token: 0x06002D2D RID: 11565 RVA: 0x000B8190 File Offset: 0x000B6390
		[ImportingConstructor]
		private DocumentTreeNodeDecompiler([ImportMany] IEnumerable<Lazy<IDecompileNode, IDecompileNodeMetadata>> mefDecompileNodes, [ImportMany] IEnumerable<Lazy<IDecompileNodeCollection, IDecompileNodeCollectionMetadata>> mefDecompileNodeCollections)
		{
			this.decompileNodes = (from a in mefDecompileNodes
			orderby a.Metadata.Order
			select a.Value).ToArray<IDecompileNode>();
			this.decompileNodeCollections = (from a in mefDecompileNodeCollections
			orderby a.Metadata.Order
			select a.Value).ToArray<IDecompileNodeCollection>();
		}

		// Token: 0x06002D2E RID: 11566 RVA: 0x000B824C File Offset: 0x000B644C
		public void Decompile(IDecompileNodeContext decompileNodeContext, DocumentTreeNodeData[] nodes)
		{
			IDecompileNodeCollection[] array = this.decompileNodeCollections;
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j].Decompile(decompileNodeContext, nodes))
				{
					return;
				}
			}
			if (nodes.Length == 1)
			{
				IDecompileSelf decompileSelf = nodes[0] as IDecompileSelf;
				if (decompileSelf != null && decompileSelf.Decompile(decompileNodeContext))
				{
					return;
				}
			}
			for (int i = 0; i < nodes.Length; i++)
			{
				decompileNodeContext.DecompilationContext.CancellationToken.ThrowIfCancellationRequested();
				if (i > 0)
				{
					decompileNodeContext.Output.WriteLine();
				}
				this.DecompileNode(decompileNodeContext, nodes[i]);
			}
		}

		// Token: 0x06002D2F RID: 11567 RVA: 0x000B82D4 File Offset: 0x000B64D4
		private void DecompileNode(IDecompileNodeContext context, DocumentTreeNodeData node)
		{
			IDecompileNode[] array = this.decompileNodes;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Decompile(context, node))
				{
					return;
				}
			}
		}

		// Token: 0x0400115C RID: 4444
		private readonly IDecompileNode[] decompileNodes;

		// Token: 0x0400115D RID: 4445
		private readonly IDecompileNodeCollection[] decompileNodeCollections;
	}
}
