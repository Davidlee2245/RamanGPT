using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Documents.TreeView.Resources;
using dnSpy.Contracts.Extension;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005A5 RID: 1445
	[ExportAutoLoaded]
	internal sealed class RefreshResourcesCommand : IAutoLoaded
	{
		// Token: 0x06002D74 RID: 11636 RVA: 0x000B92B4 File Offset: 0x000B74B4
		[ImportingConstructor]
		private RefreshResourcesCommand(IDocumentTabService documentTabService, IDocumentTreeViewSettings documentTreeViewSettings, IDecompilationCache decompilationCache)
		{
			this.documentTabService = documentTabService;
			this.decompilationCache = decompilationCache;
			documentTreeViewSettings.PropertyChanged += this.DocumentTreeViewSettings_PropertyChanged;
		}

		// Token: 0x06002D75 RID: 11637 RVA: 0x000B92DC File Offset: 0x000B74DC
		private void DocumentTreeViewSettings_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == "DeserializeResources" && ((IDocumentTreeViewSettings)sender).DeserializeResources)
			{
				this.DeserializeResources();
			}
		}

		// Token: 0x06002D76 RID: 11638 RVA: 0x000B9304 File Offset: 0x000B7504
		private void DeserializeResources()
		{
			HashSet<TreeNodeData> modifiedResourceNodes = new HashSet<TreeNodeData>();
			foreach (TreeNodeData node in this.documentTabService.DocumentTreeView.TreeView.Root.Data.Descendants())
			{
				SerializedResourceElementNode elemNode = node as SerializedResourceElementNode;
				if (elemNode != null)
				{
					if (elemNode.CanDeserialize)
					{
						elemNode.Deserialize();
						modifiedResourceNodes.Add(elemNode);
					}
				}
				else if (node is ResourcesFolderNode)
				{
					modifiedResourceNodes.Add(node);
				}
			}
			this.RefreshResources(modifiedResourceNodes);
		}

		// Token: 0x06002D77 RID: 11639 RVA: 0x000B93A4 File Offset: 0x000B75A4
		private void RefreshResources(HashSet<TreeNodeData> modifiedResourceNodes)
		{
			if (modifiedResourceNodes.Count == 0)
			{
				return;
			}
			HashSet<ResourcesFolderNode> ownerNodes = new HashSet<ResourcesFolderNode>();
			foreach (TreeNodeData self in modifiedResourceNodes)
			{
				ResourcesFolderNode owner = self.GetAncestorOrSelf<ResourcesFolderNode>();
				if (owner != null)
				{
					ownerNodes.Add(owner);
				}
			}
			if (ownerNodes.Count == 0)
			{
				return;
			}
			this.decompilationCache.Clear(new HashSet<IDsDocument>(from a in ownerNodes.Select(delegate(ResourcesFolderNode a)
			{
				ModuleDocumentNode moduleNode = a.GetModuleNode();
				if (moduleNode == null)
				{
					return null;
				}
				return moduleNode.Document;
			})
			where a != null
			select a));
			List<IDocumentTab> tabs = new List<IDocumentTab>();
			Func<DocumentTreeNodeData, bool> <>9__2;
			foreach (IDocumentTab tab in this.documentTabService.VisibleFirstTabs)
			{
				IEnumerable<DocumentTreeNodeData> nodes = tab.Content.Nodes;
				Func<DocumentTreeNodeData, bool> predicate;
				if ((predicate = <>9__2) == null)
				{
					predicate = (<>9__2 = ((DocumentTreeNodeData a) => ownerNodes.Contains(a.GetAncestorOrSelf<ResourcesFolderNode>())));
				}
				if (nodes.Any(predicate))
				{
					tabs.Add(tab);
				}
			}
			this.documentTabService.Refresh(tabs);
		}

		// Token: 0x04001186 RID: 4486
		private readonly IDocumentTabService documentTabService;

		// Token: 0x04001187 RID: 4487
		private readonly IDecompilationCache decompilationCache;
	}
}
