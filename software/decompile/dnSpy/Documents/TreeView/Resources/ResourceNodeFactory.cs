using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnlib.DotNet;
using dnlib.DotNet.Resources;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Documents.TreeView.Resources;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView.Resources
{
	// Token: 0x02000562 RID: 1378
	[Export(typeof(IResourceNodeFactory))]
	internal sealed class ResourceNodeFactory : IResourceNodeFactory
	{
		// Token: 0x06002C14 RID: 11284 RVA: 0x000B3F7C File Offset: 0x000B217C
		[ImportingConstructor]
		public ResourceNodeFactory([ImportMany] IEnumerable<Lazy<IResourceNodeProvider, IResourceNodeProviderMetadata>> resourceNodeProviders)
		{
			this.resourceNodeProviders = (from a in resourceNodeProviders
			orderby a.Metadata.Order
			select a).ToArray<Lazy<IResourceNodeProvider, IResourceNodeProviderMetadata>>();
		}

		// Token: 0x06002C15 RID: 11285 RVA: 0x000B3FB4 File Offset: 0x000B21B4
		public DocumentTreeNodeData Create(ModuleDef module, Resource resource, ITreeNodeGroup treeNodeGroup)
		{
			if (module == null)
			{
				throw new ArgumentNullException("module");
			}
			if (resource == null)
			{
				throw new ArgumentNullException("resource");
			}
			if (treeNodeGroup == null)
			{
				throw new ArgumentNullException("treeNodeGroup");
			}
			DocumentTreeNodeData documentTreeNodeData = this.CreateNode(module, resource, treeNodeGroup);
			ResourceNode.AddResource(documentTreeNodeData, resource);
			return documentTreeNodeData;
		}

		// Token: 0x06002C16 RID: 11286 RVA: 0x000B3FF0 File Offset: 0x000B21F0
		private DocumentTreeNodeData CreateNode(ModuleDef module, Resource resource, ITreeNodeGroup treeNodeGroup)
		{
			foreach (Lazy<IResourceNodeProvider, IResourceNodeProviderMetadata> provider in this.resourceNodeProviders)
			{
				try
				{
					DocumentTreeNodeData node = provider.Value.Create(module, resource, treeNodeGroup);
					if (node != null)
					{
						return node;
					}
				}
				catch
				{
				}
			}
			return new UnknownResourceNodeImpl(treeNodeGroup, resource);
		}

		// Token: 0x06002C17 RID: 11287 RVA: 0x000B404C File Offset: 0x000B224C
		public DocumentTreeNodeData Create(ModuleDef module, ResourceElement resourceElement, ITreeNodeGroup treeNodeGroup)
		{
			if (module == null)
			{
				throw new ArgumentNullException("module");
			}
			if (resourceElement == null)
			{
				throw new ArgumentNullException("resourceElement");
			}
			if (treeNodeGroup == null)
			{
				throw new ArgumentNullException("treeNodeGroup");
			}
			DocumentTreeNodeData documentTreeNodeData = this.CreateNode(module, resourceElement, treeNodeGroup);
			ResourceElementNode.AddResourceElement(documentTreeNodeData, resourceElement);
			return documentTreeNodeData;
		}

		// Token: 0x06002C18 RID: 11288 RVA: 0x000B4088 File Offset: 0x000B2288
		private DocumentTreeNodeData CreateNode(ModuleDef module, ResourceElement resourceElement, ITreeNodeGroup treeNodeGroup)
		{
			foreach (Lazy<IResourceNodeProvider, IResourceNodeProviderMetadata> provider in this.resourceNodeProviders)
			{
				try
				{
					DocumentTreeNodeData node = provider.Value.Create(module, resourceElement, treeNodeGroup);
					if (node != null)
					{
						return node;
					}
				}
				catch
				{
				}
			}
			return new BuiltInResourceElementNodeImpl(treeNodeGroup, resourceElement);
		}

		// Token: 0x040010F9 RID: 4345
		private readonly Lazy<IResourceNodeProvider, IResourceNodeProviderMetadata>[] resourceNodeProviders;
	}
}
