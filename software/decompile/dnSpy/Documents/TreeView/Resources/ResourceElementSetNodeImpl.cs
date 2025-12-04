using System;
using System.Collections.Generic;
using System.IO;
using dnlib.DotNet;
using dnlib.DotNet.Resources;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Documents.TreeView.Resources;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.TreeView;
using dnSpy.Properties;

namespace dnSpy.Documents.TreeView.Resources
{
	// Token: 0x02000561 RID: 1377
	internal sealed class ResourceElementSetNodeImpl : ResourceElementSetNode
	{
		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x06002C0A RID: 11274 RVA: 0x000B3DFB File Offset: 0x000B1FFB
		public override Guid Guid
		{
			get
			{
				return new Guid("1809FF98-C72F-49B7-9677-7208927E9981");
			}
		}

		// Token: 0x06002C0B RID: 11275 RVA: 0x000B3E07 File Offset: 0x000B2007
		protected override ImageReference GetIcon()
		{
			return DsImages.SourceFileGroup;
		}

		// Token: 0x06002C0C RID: 11276 RVA: 0x000B3E0E File Offset: 0x000B200E
		public ResourceElementSetNodeImpl(ITreeNodeGroup treeNodeGroup, ModuleDef module, EmbeddedResource resource) : base(treeNodeGroup, resource)
		{
			this.module = module;
			this.resourceElementSet = ResourceReader.Read(module, resource.CreateReader());
		}

		// Token: 0x06002C0D RID: 11277 RVA: 0x000B3E31 File Offset: 0x000B2031
		public override void Initialize()
		{
			base.TreeNode.LazyLoading = true;
		}

		// Token: 0x06002C0E RID: 11278 RVA: 0x000B3E3F File Offset: 0x000B203F
		public override IEnumerable<TreeNodeData> CreateChildren()
		{
			ITreeNodeGroup treeNodeGroup = base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.ResourceElementTreeNodeGroup);
			foreach (ResourceElement elem in this.resourceElementSet.ResourceElements)
			{
				yield return base.Context.ResourceNodeFactory.Create(this.module, elem, treeNodeGroup);
			}
			IEnumerator<ResourceElement> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06002C0F RID: 11279 RVA: 0x000B3E4F File Offset: 0x000B204F
		protected override IEnumerable<ResourceData> GetDeserializedData()
		{
			base.TreeNode.EnsureChildrenLoaded();
			foreach (TreeNodeData treeNodeData in base.TreeNode.DataChildren)
			{
				IResourceDataProvider provider = ResourceDataProviderUtils.GetResourceDataProvider((DocumentTreeNodeData)treeNodeData);
				if (provider != null)
				{
					foreach (ResourceData data in provider.GetResourceData(ResourceDataType.Deserialized))
					{
						yield return data;
					}
					IEnumerator<ResourceData> enumerator2 = null;
				}
			}
			IEnumerator<TreeNodeData> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06002C10 RID: 11280 RVA: 0x000B3E60 File Offset: 0x000B2060
		public override void WriteShort(IDecompilerOutput output, IDecompiler decompiler, bool showOffset)
		{
			base.WriteShort(output, decompiler, showOffset);
			IDocumentViewerOutput documentViewerOutput = output as IDocumentViewerOutput;
			if (documentViewerOutput != null)
			{
				documentViewerOutput.AddButton(dnSpy_Resources.SaveResourceButton, delegate
				{
					base.Save();
				});
				documentViewerOutput.WriteLine();
				documentViewerOutput.WriteLine();
			}
		}

		// Token: 0x06002C11 RID: 11281 RVA: 0x000B3EA4 File Offset: 0x000B20A4
		public override void RegenerateEmbeddedResource()
		{
			ModuleDef module = this.GetModule();
			if (module == null)
			{
				throw new InvalidOperationException();
			}
			this.RegenerateEmbeddedResource(module);
		}

		// Token: 0x06002C12 RID: 11282 RVA: 0x000B3EC8 File Offset: 0x000B20C8
		private void RegenerateEmbeddedResource(ModuleDef module)
		{
			base.TreeNode.EnsureChildrenLoaded();
			MemoryStream outStream = new MemoryStream();
			ResourceElementSet resources = new ResourceElementSet();
			foreach (TreeNodeData treeNodeData in base.TreeNode.DataChildren)
			{
				ResourceElement resourceElement = ResourceElementNode.GetResourceElement((DocumentTreeNodeData)treeNodeData);
				if (resourceElement == null)
				{
					throw new InvalidOperationException();
				}
				resources.Add(resourceElement);
			}
			ResourceWriter.Write(module, outStream, resources);
			base.Resource = new EmbeddedResource(base.Resource.Name, outStream.ToArray(), base.Resource.Attributes);
		}

		// Token: 0x040010F7 RID: 4343
		private readonly ResourceElementSet resourceElementSet;

		// Token: 0x040010F8 RID: 4344
		private readonly ModuleDef module;
	}
}
