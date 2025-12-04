using System;
using dnlib.DotNet;
using dnlib.DotNet.Resources;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Documents.TreeView.Resources;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView.Resources
{
	// Token: 0x02000565 RID: 1381
	[ExportResourceNodeProvider(Order = 2000.0)]
	internal sealed class SerializedImageResourceElementNodeProvider : IResourceNodeProvider
	{
		// Token: 0x06002C25 RID: 11301 RVA: 0x000B427D File Offset: 0x000B247D
		public DocumentTreeNodeData Create(ModuleDef module, Resource resource, ITreeNodeGroup treeNodeGroup)
		{
			return null;
		}

		// Token: 0x06002C26 RID: 11302 RVA: 0x000B4280 File Offset: 0x000B2480
		public DocumentTreeNodeData Create(ModuleDef module, ResourceElement resourceElement, ITreeNodeGroup treeNodeGroup)
		{
			BinaryResourceData serializedData = resourceElement.ResourceData as BinaryResourceData;
			if (serializedData == null)
			{
				return null;
			}
			byte[] imageData;
			if (SerializedImageUtilities.GetImageData(module, serializedData.TypeName, serializedData.Data, out imageData))
			{
				return new SerializedImageResourceElementNodeImpl(treeNodeGroup, resourceElement, imageData);
			}
			return null;
		}
	}
}
