using System;
using dnlib.DotNet;
using dnlib.DotNet.Resources;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Documents.TreeView.Resources;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView.Resources
{
	// Token: 0x02000568 RID: 1384
	[ExportResourceNodeProvider(Order = 1.7976931348623157E+308)]
	internal sealed class UnknownSerializedResourceElementNodeProvider : IResourceNodeProvider
	{
		// Token: 0x06002C39 RID: 11321 RVA: 0x000B4519 File Offset: 0x000B2719
		public DocumentTreeNodeData Create(ModuleDef module, Resource resource, ITreeNodeGroup treeNodeGroup)
		{
			return null;
		}

		// Token: 0x06002C3A RID: 11322 RVA: 0x000B451C File Offset: 0x000B271C
		public DocumentTreeNodeData Create(ModuleDef module, ResourceElement resourceElement, ITreeNodeGroup treeNodeGroup)
		{
			if (resourceElement.ResourceData is BinaryResourceData)
			{
				return new UnknownSerializedResourceElementNode(treeNodeGroup, resourceElement);
			}
			return null;
		}
	}
}
