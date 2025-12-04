using System;
using System.ComponentModel.Composition;
using dnlib.DotNet;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000597 RID: 1431
	internal static class GoToGlobalTypeCctorCommand
	{
		// Token: 0x02000B6B RID: 2923
		[ExportMenuItem(Header = "res:GoToGlobalCctorCommand", Group = "7000,096957CB-B94D-4A47-AC6D-DBF4C63C6955", Order = 10.0)]
		private sealed class CodeCommand : MenuItemBase
		{
			// Token: 0x0600482D RID: 18477 RVA: 0x00109AD6 File Offset: 0x00107CD6
			[ImportingConstructor]
			private CodeCommand(IDocumentTabService documentTabService)
			{
				this.documentTabService = documentTabService;
			}

			// Token: 0x0600482E RID: 18478 RVA: 0x00109AE5 File Offset: 0x00107CE5
			public override bool IsVisible(IMenuItemContext context)
			{
				return GoToGlobalTypeCctorCommand.CodeCommand.GetModuleCctor(this.documentTabService, context) != null;
			}

			// Token: 0x0600482F RID: 18479 RVA: 0x00109AF8 File Offset: 0x00107CF8
			private static MethodDef GetModuleCctor(IDocumentTabService documentTabService, IMenuItemContext context)
			{
				if (context.CreatorObject.Guid != new Guid(MenuConstants.GUIDOBJ_DOCUMENTVIEWERCONTROL_GUID))
				{
					return null;
				}
				ModuleDef module = GoToEntryPointCommand.GetCurrentModule(documentTabService);
				if (module == null)
				{
					return null;
				}
				TypeDef globalType = module.GlobalType;
				if (globalType == null)
				{
					return null;
				}
				return globalType.FindStaticConstructor();
			}

			// Token: 0x06004830 RID: 18480 RVA: 0x00109B44 File Offset: 0x00107D44
			public override void Execute(IMenuItemContext context)
			{
				MethodDef ep = GoToGlobalTypeCctorCommand.CodeCommand.GetModuleCctor(this.documentTabService, context);
				if (ep != null)
				{
					this.documentTabService.FollowReference(ep, false, true, null);
				}
			}

			// Token: 0x04002102 RID: 8450
			private readonly IDocumentTabService documentTabService;
		}

		// Token: 0x02000B6C RID: 2924
		[ExportMenuItem(Header = "res:GoToGlobalCctorCommand", Group = "7000,C98101AD-1A59-42AE-B446-16545F39DC7A", Order = 10.0)]
		private sealed class DocumentsCommand : MenuItemBase
		{
			// Token: 0x06004831 RID: 18481 RVA: 0x00109B70 File Offset: 0x00107D70
			[ImportingConstructor]
			private DocumentsCommand(IDocumentTabService documentTabService)
			{
				this.documentTabService = documentTabService;
			}

			// Token: 0x06004832 RID: 18482 RVA: 0x00109B7F File Offset: 0x00107D7F
			public override bool IsVisible(IMenuItemContext context)
			{
				return GoToGlobalTypeCctorCommand.DocumentsCommand.GetModuleCctor(context) != null;
			}

			// Token: 0x06004833 RID: 18483 RVA: 0x00109B8C File Offset: 0x00107D8C
			private static MethodDef GetModuleCctor(IMenuItemContext context)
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
				TypeDef globalType = module.GlobalType;
				if (globalType == null)
				{
					return null;
				}
				return globalType.FindStaticConstructor();
			}

			// Token: 0x06004834 RID: 18484 RVA: 0x00109BEC File Offset: 0x00107DEC
			public override void Execute(IMenuItemContext context)
			{
				MethodDef ep = GoToGlobalTypeCctorCommand.DocumentsCommand.GetModuleCctor(context);
				if (ep != null)
				{
					this.documentTabService.FollowReference(ep, false, true, null);
				}
			}

			// Token: 0x04002103 RID: 8451
			private readonly IDocumentTabService documentTabService;
		}
	}
}
