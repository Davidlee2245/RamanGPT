using System;
using dnlib.DotNet;
using dnlib.DotNet.Resources;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Documents.TreeView.Resources;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView.Resources
{
	// Token: 0x02000560 RID: 1376
	[ExportResourceNodeProvider(Order = 0.0)]
	internal sealed class ResourceElementSetNodeProvider : IResourceNodeProvider
	{
		// Token: 0x06002C07 RID: 11271 RVA: 0x000B3DC0 File Offset: 0x000B1FC0
		public DocumentTreeNodeData Create(ModuleDef module, Resource resource, ITreeNodeGroup treeNodeGroup)
		{
			EmbeddedResource er = resource as EmbeddedResource;
			if (er == null)
			{
				return null;
			}
			if (!ResourceReader.CouldBeResourcesFile(er.CreateReader()))
			{
				return null;
			}
			return new ResourceElementSetNodeImpl(treeNodeGroup, module, er);
		}

		// Token: 0x06002C08 RID: 11272 RVA: 0x000B3DF0 File Offset: 0x000B1FF0
		public DocumentTreeNodeData Create(ModuleDef module, ResourceElement resourceElement, ITreeNodeGroup treeNodeGroup)
		{
			return null;
		}
	}
}
