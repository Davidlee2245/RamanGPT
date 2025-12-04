using System;
using System.ComponentModel.Composition;
using System.Linq;
using dnlib.DotNet;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.TreeView;
using dnSpy.Contracts.Utilities;
using dnSpy.Properties;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000599 RID: 1433
	internal static class GoToTokenCommand
	{
		// Token: 0x06002D35 RID: 11573 RVA: 0x000B848F File Offset: 0x000B668F
		private static ITokenResolver GetResolver(IDocumentTabService documentTabService, out IDocumentTab tab)
		{
			tab = documentTabService.ActiveTab;
			if (tab == null)
			{
				return null;
			}
			return tab.Content.Nodes.FirstOrDefault<DocumentTreeNodeData>().GetModule();
		}

		// Token: 0x06002D36 RID: 11574 RVA: 0x000B84B8 File Offset: 0x000B66B8
		internal static bool CanExecuteInternal(IDocumentTabService documentTabService)
		{
			IDocumentTab tab;
			return GoToTokenCommand.GetResolver(documentTabService, out tab) != null;
		}

		// Token: 0x06002D37 RID: 11575 RVA: 0x000B84D0 File Offset: 0x000B66D0
		private static object ResolveDef(object mr)
		{
			if (mr is ParamDef)
			{
				return mr;
			}
			if (mr is ITypeDefOrRef)
			{
				return ((ITypeDefOrRef)mr).ResolveTypeDef();
			}
			if (mr is IMethod && ((IMethod)mr).IsMethod)
			{
				return ((IMethod)mr).ResolveMethodDef();
			}
			if (mr is IField)
			{
				return ((IField)mr).ResolveFieldDef();
			}
			return mr as IDnlibDef;
		}

		// Token: 0x06002D38 RID: 11576 RVA: 0x000B8538 File Offset: 0x000B6738
		internal static void ExecuteInternal(IDocumentTabService documentTabService)
		{
			IDocumentTab tab;
			ITokenResolver resolver = GoToTokenCommand.GetResolver(documentTabService, out tab);
			if (resolver == null)
			{
				return;
			}
			object member = GoToTokenCommand.AskForDef(dnSpy_Resources.GoToToken_Title, resolver);
			if (member == null)
			{
				return;
			}
			tab.FollowReference(member, false, null);
		}

		// Token: 0x06002D39 RID: 11577 RVA: 0x000B856C File Offset: 0x000B676C
		private static object AskForDef(string title, ITokenResolver resolver)
		{
			return MsgBox.Instance.Ask<object>(dnSpy_Resources.GoToToken_Label, null, title, delegate(string s)
			{
				string error;
				uint token = SimpleTypeConverter.ParseUInt32(s, 0U, uint.MaxValue, out error);
				return GoToTokenCommand.ResolveDef(resolver.ResolveToken(token));
			}, delegate(string s)
			{
				string error;
				uint token = SimpleTypeConverter.ParseUInt32(s, 0U, uint.MaxValue, out error);
				if (!string.IsNullOrEmpty(error))
				{
					return error;
				}
				IMDTokenProvider imdtokenProvider = resolver.ResolveToken(token);
				object member = GoToTokenCommand.ResolveDef(imdtokenProvider);
				if (imdtokenProvider == null)
				{
					return string.Format(dnSpy_Resources.GoToToken_InvalidToken, token);
				}
				if (member == null)
				{
					return string.Format(dnSpy_Resources.GoToToken_CouldNotResolve, token);
				}
				return string.Empty;
			}, null);
		}

		// Token: 0x02000B6E RID: 2926
		[ExportMenuItem(Header = "res:GoToTokenCommand", InputGestureText = "res:GoToTokenKey", Group = "7000,096957CB-B94D-4A47-AC6D-DBF4C63C6955", Order = 20.0)]
		public sealed class CodeCommand : MenuItemBase
		{
			// Token: 0x0600483A RID: 18490 RVA: 0x00109C5A File Offset: 0x00107E5A
			[ImportingConstructor]
			private CodeCommand(IDocumentTabService documentTabService)
			{
				this.documentTabService = documentTabService;
			}

			// Token: 0x0600483B RID: 18491 RVA: 0x00109C6C File Offset: 0x00107E6C
			public override bool IsVisible(IMenuItemContext context)
			{
				return !(context.CreatorObject.Guid != new Guid(MenuConstants.GUIDOBJ_DOCUMENTVIEWERCONTROL_GUID)) && GoToTokenCommand.CanExecuteInternal(this.documentTabService);
			}

			// Token: 0x0600483C RID: 18492 RVA: 0x00109CAA File Offset: 0x00107EAA
			public override void Execute(IMenuItemContext context)
			{
				GoToTokenCommand.ExecuteInternal(this.documentTabService);
			}

			// Token: 0x04002105 RID: 8453
			private readonly IDocumentTabService documentTabService;
		}

		// Token: 0x02000B6F RID: 2927
		[ExportMenuItem(Header = "res:GoToTokenCommand", InputGestureText = "res:GoToTokenKey", Group = "7000,C98101AD-1A59-42AE-B446-16545F39DC7A", Order = 20.0)]
		public sealed class DocumentsCommand : MenuItemBase
		{
			// Token: 0x0600483D RID: 18493 RVA: 0x00109CB7 File Offset: 0x00107EB7
			[ImportingConstructor]
			private DocumentsCommand(IDocumentTabService documentTabService)
			{
				this.documentTabService = documentTabService;
			}

			// Token: 0x0600483E RID: 18494 RVA: 0x00109CC8 File Offset: 0x00107EC8
			public override bool IsVisible(IMenuItemContext context)
			{
				if (context.CreatorObject.Guid != new Guid(MenuConstants.GUIDOBJ_DOCUMENTS_TREEVIEW_GUID))
				{
					return false;
				}
				if (!GoToTokenCommand.CanExecuteInternal(this.documentTabService))
				{
					return false;
				}
				TreeNodeData[] nodes = context.Find<TreeNodeData[]>();
				return nodes != null && nodes.Length != 0 && nodes[0] is DocumentTreeNodeData;
			}

			// Token: 0x0600483F RID: 18495 RVA: 0x00109D20 File Offset: 0x00107F20
			public override void Execute(IMenuItemContext context)
			{
				GoToTokenCommand.ExecuteInternal(this.documentTabService);
			}

			// Token: 0x04002106 RID: 8454
			private readonly IDocumentTabService documentTabService;
		}
	}
}
