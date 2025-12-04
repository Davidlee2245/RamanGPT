using System;
using System.ComponentModel.Composition;
using System.Linq;
using dnlib.DotNet;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000596 RID: 1430
	internal static class GoToEntryPointCommand
	{
		// Token: 0x06002D32 RID: 11570 RVA: 0x000B83B0 File Offset: 0x000B65B0
		internal static ModuleDef GetCurrentModule(IDocumentTabService documentTabService)
		{
			IDocumentTab tab = documentTabService.ActiveTab;
			if (tab == null)
			{
				return null;
			}
			return tab.Content.Nodes.FirstOrDefault<DocumentTreeNodeData>().GetModule();
		}

		// Token: 0x02000B69 RID: 2921
		[ExportMenuItem(Header = "res:GoToEntryPointCommand", Icon = "img:dnSpy.Images,EntryPoint", Group = "7000,096957CB-B94D-4A47-AC6D-DBF4C63C6955", Order = 0.0)]
		private sealed class CodeCommand : MenuItemBase
		{
			// Token: 0x06004825 RID: 18469 RVA: 0x001099B3 File Offset: 0x00107BB3
			[ImportingConstructor]
			private CodeCommand(IDocumentTabService documentTabService)
			{
				this.documentTabService = documentTabService;
			}

			// Token: 0x06004826 RID: 18470 RVA: 0x001099C2 File Offset: 0x00107BC2
			public override bool IsVisible(IMenuItemContext context)
			{
				return GoToEntryPointCommand.CodeCommand.GetEntryPoint(this.documentTabService, context) != null;
			}

			// Token: 0x06004827 RID: 18471 RVA: 0x001099D4 File Offset: 0x00107BD4
			private static MethodDef GetEntryPoint(IDocumentTabService documentTabService, IMenuItemContext context)
			{
				if (context.CreatorObject.Guid != new Guid(MenuConstants.GUIDOBJ_DOCUMENTVIEWERCONTROL_GUID))
				{
					return null;
				}
				ModuleDef currentModule = GoToEntryPointCommand.GetCurrentModule(documentTabService);
				if (currentModule == null)
				{
					return null;
				}
				return currentModule.EntryPoint;
			}

			// Token: 0x06004828 RID: 18472 RVA: 0x00109A14 File Offset: 0x00107C14
			public override void Execute(IMenuItemContext context)
			{
				MethodDef ep = GoToEntryPointCommand.CodeCommand.GetEntryPoint(this.documentTabService, context);
				if (ep != null)
				{
					this.documentTabService.FollowReference(ep, false, true, null);
				}
			}

			// Token: 0x04002100 RID: 8448
			private readonly IDocumentTabService documentTabService;
		}

		// Token: 0x02000B6A RID: 2922
		[ExportMenuItem(Header = "res:GoToEntryPointCommand", Icon = "img:dnSpy.Images,EntryPoint", Group = "7000,C98101AD-1A59-42AE-B446-16545F39DC7A", Order = 0.0)]
		private sealed class DocumentsCommand : MenuItemBase
		{
			// Token: 0x06004829 RID: 18473 RVA: 0x00109A40 File Offset: 0x00107C40
			[ImportingConstructor]
			private DocumentsCommand(IDocumentTabService documentTabService)
			{
				this.documentTabService = documentTabService;
			}

			// Token: 0x0600482A RID: 18474 RVA: 0x00109A4F File Offset: 0x00107C4F
			public override bool IsVisible(IMenuItemContext context)
			{
				return GoToEntryPointCommand.DocumentsCommand.GetEntryPoint(context) != null;
			}

			// Token: 0x0600482B RID: 18475 RVA: 0x00109A5C File Offset: 0x00107C5C
			private static MethodDef GetEntryPoint(IMenuItemContext context)
			{
				if (context.CreatorObject.Guid != new Guid(MenuConstants.GUIDOBJ_DOCUMENTS_TREEVIEW_GUID))
				{
					return null;
				}
				TreeNodeData[] nodes = context.Find<TreeNodeData[]>();
				ModuleDef module = ((nodes == null || nodes.Length == 0) ? null : nodes[0]).GetModule();
				if (module == null)
				{
					return null;
				}
				return module.EntryPoint;
			}

			// Token: 0x0600482C RID: 18476 RVA: 0x00109AB0 File Offset: 0x00107CB0
			public override void Execute(IMenuItemContext context)
			{
				MethodDef ep = GoToEntryPointCommand.DocumentsCommand.GetEntryPoint(context);
				if (ep != null)
				{
					this.documentTabService.FollowReference(ep, false, true, null);
				}
			}

			// Token: 0x04002101 RID: 8449
			private readonly IDocumentTabService documentTabService;
		}
	}
}
