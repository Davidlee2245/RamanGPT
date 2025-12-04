using System;
using dnlib.DotNet;
using dnlib.DotNet.Resources;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Documents.TreeView.Resources;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView.Resources
{
	// Token: 0x02000563 RID: 1379
	[ExportResourceNodeProvider(Order = 10000.0)]
	internal sealed class SerializedImageListStreamerResourceElementNodeProvider : IResourceNodeProvider
	{
		// Token: 0x06002C19 RID: 11289 RVA: 0x000B40E4 File Offset: 0x000B22E4
		public DocumentTreeNodeData Create(ModuleDef module, Resource resource, ITreeNodeGroup treeNodeGroup)
		{
			return null;
		}

		// Token: 0x06002C1A RID: 11290 RVA: 0x000B40E8 File Offset: 0x000B22E8
		public DocumentTreeNodeData Create(ModuleDef module, ResourceElement resourceElement, ITreeNodeGroup treeNodeGroup)
		{
			BinaryResourceData serializedData = resourceElement.ResourceData as BinaryResourceData;
			if (serializedData == null)
			{
				return null;
			}
			byte[] imageData;
			if (SerializedImageListStreamerUtilities.GetImageData(module, serializedData.TypeName, serializedData.Data, out imageData))
			{
				return new SerializedImageListStreamerResourceElementNodeImpl(treeNodeGroup, resourceElement, imageData);
			}
			return null;
		}
	}
}
