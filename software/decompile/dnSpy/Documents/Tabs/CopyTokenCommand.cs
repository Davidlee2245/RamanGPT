using System;
using System.Runtime.InteropServices;
using System.Windows;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x0200057A RID: 1402
	internal static class CopyTokenCommand
	{
		// Token: 0x06002C72 RID: 11378 RVA: 0x000B4EBC File Offset: 0x000B30BC
		private static void ExecuteInternal(uint? token)
		{
			if (token != null)
			{
				try
				{
					Clipboard.SetText(string.Format("0x{0:X8}", token.Value));
				}
				catch (ExternalException)
				{
				}
			}
		}

		// Token: 0x02000B3A RID: 2874
		[ExportMenuItem(Header = "res:CopyMDTokenCommand", Group = "7000,096957CB-B94D-4A47-AC6D-DBF4C63C6955", Order = 50.0)]
		private sealed class CodeCommand : MenuItemBase
		{
			// Token: 0x0600473A RID: 18234 RVA: 0x001071AC File Offset: 0x001053AC
			public override bool IsVisible(IMenuItemContext context)
			{
				return CopyTokenCommand.CodeCommand.GetReference(context) != null;
			}

			// Token: 0x0600473B RID: 18235 RVA: 0x001071C7 File Offset: 0x001053C7
			public override void Execute(IMenuItemContext context)
			{
				CopyTokenCommand.ExecuteInternal(CopyTokenCommand.CodeCommand.GetReference(context));
			}

			// Token: 0x0600473C RID: 18236 RVA: 0x001071D4 File Offset: 0x001053D4
			private static uint? GetReference(IMenuItemContext context)
			{
				return CopyTokenCommand.CodeCommand.GetReference(context, MenuConstants.GUIDOBJ_DOCUMENTVIEWERCONTROL_GUID);
			}

			// Token: 0x0600473D RID: 18237 RVA: 0x001071E4 File Offset: 0x001053E4
			internal static uint? GetReference(IMenuItemContext context, string guid)
			{
				if (context.CreatorObject.Guid != new Guid(guid))
				{
					return null;
				}
				TextReference textReference = context.Find<TextReference>();
				object realRef = (textReference != null) ? textReference.Reference : null;
				ISourceVariable sv = realRef as ISourceVariable;
				if (sv != null)
				{
					realRef = sv.Variable;
				}
				if (realRef is Parameter)
				{
					realRef = ((Parameter)realRef).ParamDef;
				}
				if (realRef is IMDTokenProvider)
				{
					return new uint?(((IMDTokenProvider)realRef).MDToken.Raw);
				}
				if (realRef is TokenReference)
				{
					return new uint?(((TokenReference)realRef).Token);
				}
				return null;
			}
		}

		// Token: 0x02000B3B RID: 2875
		[ExportMenuItem(Header = "res:CopyMDTokenCommand", Group = "1000,8B57D21D-8109-424A-A337-DB61BE361ED4", Order = 0.0)]
		private sealed class SearchCommand : MenuItemBase
		{
			// Token: 0x0600473F RID: 18239 RVA: 0x0010729C File Offset: 0x0010549C
			public override bool IsVisible(IMenuItemContext context)
			{
				return CopyTokenCommand.SearchCommand.GetReference(context) != null;
			}

			// Token: 0x06004740 RID: 18240 RVA: 0x001072B7 File Offset: 0x001054B7
			public override void Execute(IMenuItemContext context)
			{
				CopyTokenCommand.ExecuteInternal(CopyTokenCommand.SearchCommand.GetReference(context));
			}

			// Token: 0x06004741 RID: 18241 RVA: 0x001072C4 File Offset: 0x001054C4
			private static uint? GetReference(IMenuItemContext context)
			{
				return CopyTokenCommand.CodeCommand.GetReference(context, MenuConstants.GUIDOBJ_SEARCH_GUID);
			}
		}

		// Token: 0x02000B3C RID: 2876
		[ExportMenuItem(Header = "res:CopyMDTokenCommand", Group = "7000,C98101AD-1A59-42AE-B446-16545F39DC7A", Order = 40.0)]
		private sealed class DocumentsCommand : MenuItemBase
		{
			// Token: 0x06004743 RID: 18243 RVA: 0x001072DC File Offset: 0x001054DC
			public override bool IsVisible(IMenuItemContext context)
			{
				return CopyTokenCommand.DocumentsCommand.GetReference(context) != null;
			}

			// Token: 0x06004744 RID: 18244 RVA: 0x001072F7 File Offset: 0x001054F7
			public override void Execute(IMenuItemContext context)
			{
				CopyTokenCommand.ExecuteInternal(CopyTokenCommand.DocumentsCommand.GetReference(context));
			}

			// Token: 0x06004745 RID: 18245 RVA: 0x00107304 File Offset: 0x00105504
			private static uint? GetReference(IMenuItemContext context)
			{
				return CopyTokenCommand.DocumentsCommand.GetReference(context, MenuConstants.GUIDOBJ_DOCUMENTS_TREEVIEW_GUID);
			}

			// Token: 0x06004746 RID: 18246 RVA: 0x00107314 File Offset: 0x00105514
			internal static uint? GetReference(IMenuItemContext context, string guid)
			{
				if (context.CreatorObject.Guid != new Guid(guid))
				{
					return null;
				}
				TreeNodeData[] nodes = context.Find<TreeNodeData[]>();
				if (nodes == null || nodes.Length == 0)
				{
					return null;
				}
				IMDTokenNode imdtokenNode = nodes[0] as IMDTokenNode;
				if (imdtokenNode == null)
				{
					return null;
				}
				IMDTokenProvider reference = imdtokenNode.Reference;
				if (reference == null)
				{
					return null;
				}
				return new uint?(reference.MDToken.Raw);
			}
		}

		// Token: 0x02000B3D RID: 2877
		[ExportMenuItem(Header = "res:CopyMDTokenCommand", Group = "1000,E3FB23EB-EFA8-4C80-ACCD-DCB714BBAFC7", Order = 0.0)]
		private sealed class AnalyzerCommand : MenuItemBase
		{
			// Token: 0x06004748 RID: 18248 RVA: 0x001073A4 File Offset: 0x001055A4
			public override bool IsVisible(IMenuItemContext context)
			{
				return CopyTokenCommand.AnalyzerCommand.GetReference(context) != null;
			}

			// Token: 0x06004749 RID: 18249 RVA: 0x001073BF File Offset: 0x001055BF
			public override void Execute(IMenuItemContext context)
			{
				CopyTokenCommand.ExecuteInternal(CopyTokenCommand.AnalyzerCommand.GetReference(context));
			}

			// Token: 0x0600474A RID: 18250 RVA: 0x001073CC File Offset: 0x001055CC
			private static uint? GetReference(IMenuItemContext context)
			{
				return CopyTokenCommand.DocumentsCommand.GetReference(context, MenuConstants.GUIDOBJ_ANALYZER_TREEVIEW_GUID);
			}
		}
	}
}
