using System;
using System.ComponentModel.Composition;
using System.Linq;
using dnlib.DotNet.Resources;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Documents.TreeView.Resources;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005A7 RID: 1447
	internal static class GoToResourceCommand
	{
		// Token: 0x06002D80 RID: 11648 RVA: 0x000B9968 File Offset: 0x000B7B68
		private static bool IsVisible(ResourceRef resRef)
		{
			return resRef != null;
		}

		// Token: 0x06002D81 RID: 11649 RVA: 0x000B9970 File Offset: 0x000B7B70
		private static void Execute(IDocumentTabService documentTabService, ResourceRef resRef)
		{
			if (resRef == null)
			{
				return;
			}
			ModuleDocumentNode modNode = documentTabService.DocumentTreeView.FindNode(resRef.Module);
			if (modNode == null)
			{
				return;
			}
			modNode.TreeNode.EnsureChildrenLoaded();
			TreeNodeData resDirNode = modNode.TreeNode.DataChildren.FirstOrDefault((TreeNodeData a) => a is ResourcesFolderNode);
			if (resDirNode == null)
			{
				return;
			}
			resDirNode.TreeNode.EnsureChildrenLoaded();
			TreeNodeData resSetNode = resDirNode.TreeNode.DataChildren.FirstOrDefault((TreeNodeData a) => a is ResourceElementSetNode && ((ResourceElementSetNode)a).Name == resRef.Filename);
			if (resSetNode == null)
			{
				return;
			}
			resSetNode.TreeNode.EnsureChildrenLoaded();
			TreeNodeData resNode = resSetNode.TreeNode.DataChildren.FirstOrDefault(delegate(TreeNodeData a)
			{
				ResourceElement resourceElement = ResourceElementNode.GetResourceElement((DocumentTreeNodeData)a);
				return resourceElement != null && resourceElement.Name == resRef.ResourceName;
			});
			if (resNode == null)
			{
				return;
			}
			documentTabService.FollowReference(resNode, false, true, null);
		}

		// Token: 0x02000B76 RID: 2934
		[ExportMenuItem(Header = "res:GoToResourceCommand", Group = "14000,47308D41-FCAD-4518-9859-AD67C2B912BB", Order = 20.0)]
		private sealed class TextEditorCommand : MenuItemBase
		{
			// Token: 0x06004851 RID: 18513 RVA: 0x00109E78 File Offset: 0x00108078
			[ImportingConstructor]
			private TextEditorCommand(IDocumentTabService documentTabService)
			{
				this.documentTabService = documentTabService;
			}

			// Token: 0x06004852 RID: 18514 RVA: 0x00109E87 File Offset: 0x00108087
			public override void Execute(IMenuItemContext context)
			{
				GoToResourceCommand.Execute(this.documentTabService, GoToResourceCommand.TextEditorCommand.TryCreate(context));
			}

			// Token: 0x06004853 RID: 18515 RVA: 0x00109E9A File Offset: 0x0010809A
			private static ResourceRef TryCreate(TextReference @ref)
			{
				if (@ref == null)
				{
					return null;
				}
				return ResourceRef.TryCreate(@ref.Reference);
			}

			// Token: 0x06004854 RID: 18516 RVA: 0x00109EAC File Offset: 0x001080AC
			private static ResourceRef TryCreate(IMenuItemContext context)
			{
				if (context.CreatorObject.Guid != new Guid(MenuConstants.GUIDOBJ_DOCUMENTVIEWERCONTROL_GUID))
				{
					return null;
				}
				return GoToResourceCommand.TextEditorCommand.TryCreate(context.Find<TextReference>());
			}

			// Token: 0x06004855 RID: 18517 RVA: 0x00109EE5 File Offset: 0x001080E5
			public override bool IsVisible(IMenuItemContext context)
			{
				return GoToResourceCommand.IsVisible(GoToResourceCommand.TextEditorCommand.TryCreate(context));
			}

			// Token: 0x04002112 RID: 8466
			private readonly IDocumentTabService documentTabService;
		}

		// Token: 0x02000B77 RID: 2935
		[ExportMenuItem(Header = "res:GoToResourceCommand", Group = "11000,15776535-8A1D-4255-8C3D-331163324C7C", Order = 20.0)]
		private sealed class DocumentTreeViewCommand : MenuItemBase
		{
			// Token: 0x06004856 RID: 18518 RVA: 0x00109EF2 File Offset: 0x001080F2
			[ImportingConstructor]
			private DocumentTreeViewCommand(IDocumentTabService documentTabService)
			{
				this.documentTabService = documentTabService;
			}

			// Token: 0x06004857 RID: 18519 RVA: 0x00109F01 File Offset: 0x00108101
			public override void Execute(IMenuItemContext context)
			{
				GoToResourceCommand.Execute(this.documentTabService, GoToResourceCommand.DocumentTreeViewCommand.TryCreate(context));
			}

			// Token: 0x06004858 RID: 18520 RVA: 0x00109F14 File Offset: 0x00108114
			private static ResourceRef TryCreate(TreeNodeData[] nodes)
			{
				if (nodes == null || nodes.Length != 1)
				{
					return null;
				}
				IMDTokenNode tokNode = nodes[0] as IMDTokenNode;
				if (tokNode != null)
				{
					return ResourceRef.TryCreate(tokNode.Reference);
				}
				return null;
			}

			// Token: 0x06004859 RID: 18521 RVA: 0x00109F48 File Offset: 0x00108148
			private static ResourceRef TryCreate(IMenuItemContext context)
			{
				if (context.CreatorObject.Guid != new Guid(MenuConstants.GUIDOBJ_DOCUMENTS_TREEVIEW_GUID))
				{
					return null;
				}
				return GoToResourceCommand.DocumentTreeViewCommand.TryCreate(context.Find<TreeNodeData[]>());
			}

			// Token: 0x0600485A RID: 18522 RVA: 0x00109F81 File Offset: 0x00108181
			public override bool IsVisible(IMenuItemContext context)
			{
				return GoToResourceCommand.IsVisible(GoToResourceCommand.DocumentTreeViewCommand.TryCreate(context));
			}

			// Token: 0x04002113 RID: 8467
			private readonly IDocumentTabService documentTabService;
		}
	}
}
