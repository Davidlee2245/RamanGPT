using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using dnlib.DotNet;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005AD RID: 1453
	internal static class SearchMsdnCtxMenuCommand
	{
		// Token: 0x06002D96 RID: 11670 RVA: 0x000BA100 File Offset: 0x000B8300
		private static IMemberDef ResolveDef(IMemberRef mr)
		{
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
			return mr as IMemberDef;
		}

		// Token: 0x06002D97 RID: 11671 RVA: 0x000BA15C File Offset: 0x000B835C
		private static IMemberDef Resolve(IMemberRef memberRef)
		{
			IMemberDef member = SearchMsdnCtxMenuCommand.ResolveDef(memberRef);
			MethodDef md = member as MethodDef;
			if (md == null)
			{
				return member;
			}
			if (md.SemanticsAttributes == MethodSemanticsAttributes.None)
			{
				return member;
			}
			foreach (PropertyDef prop in md.DeclaringType.Properties)
			{
				using (IEnumerator<MethodDef> enumerator2 = prop.GetMethods.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current == md)
						{
							return prop;
						}
					}
				}
				using (IEnumerator<MethodDef> enumerator2 = prop.SetMethods.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current == md)
						{
							return prop;
						}
					}
				}
				using (IEnumerator<MethodDef> enumerator2 = prop.OtherMethods.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current == md)
						{
							return prop;
						}
					}
				}
			}
			foreach (EventDef evt in md.DeclaringType.Events)
			{
				if (evt.AddMethod == md)
				{
					return evt;
				}
				if (evt.InvokeMethod == md)
				{
					return evt;
				}
				if (evt.RemoveMethod == md)
				{
					return evt;
				}
				using (IEnumerator<MethodDef> enumerator2 = evt.OtherMethods.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current == md)
						{
							return evt;
						}
					}
				}
			}
			return member;
		}

		// Token: 0x06002D98 RID: 11672 RVA: 0x000BA350 File Offset: 0x000B8550
		private static bool IsPublic(IMemberRef memberRef)
		{
			IMemberDef def = SearchMsdnCtxMenuCommand.Resolve(memberRef);
			if (def is TypeDef)
			{
				return SearchMsdnCtxMenuCommand.IsAccessible((TypeDef)def);
			}
			IMemberDef md = def;
			if (md == null)
			{
				return false;
			}
			if (!SearchMsdnCtxMenuCommand.IsAccessible(md.DeclaringType))
			{
				return false;
			}
			MethodDef method = def as MethodDef;
			if (method != null)
			{
				return SearchMsdnCtxMenuCommand.IsAccessible(method);
			}
			FieldDef field = def as FieldDef;
			if (field != null)
			{
				return SearchMsdnCtxMenuCommand.IsAccessible(field);
			}
			PropertyDef prop = def as PropertyDef;
			if (prop != null)
			{
				return SearchMsdnCtxMenuCommand.IsAccessible(prop);
			}
			EventDef evt = def as EventDef;
			return evt != null && SearchMsdnCtxMenuCommand.IsAccessible(evt);
		}

		// Token: 0x06002D99 RID: 11673 RVA: 0x000BA3DC File Offset: 0x000B85DC
		private static bool IsAccessible(TypeDef type)
		{
			if (type == null)
			{
				return false;
			}
			while (type.DeclaringType != null)
			{
				switch (type.Visibility)
				{
				case TypeAttributes.NotPublic:
				case TypeAttributes.NestedPrivate:
				case TypeAttributes.NestedAssembly:
				case TypeAttributes.NestedFamANDAssem:
					return false;
				}
				type = type.DeclaringType;
			}
			return type.IsPublic;
		}

		// Token: 0x06002D9A RID: 11674 RVA: 0x000BA437 File Offset: 0x000B8637
		private static bool IsAccessible(MethodDef method)
		{
			return method != null && (method.IsPublic || method.IsFamily || method.IsFamilyOrAssembly);
		}

		// Token: 0x06002D9B RID: 11675 RVA: 0x000BA456 File Offset: 0x000B8656
		private static bool IsAccessible(FieldDef field)
		{
			return field != null && (field.IsPublic || field.IsFamily || field.IsFamilyOrAssembly);
		}

		// Token: 0x06002D9C RID: 11676 RVA: 0x000BA478 File Offset: 0x000B8678
		private static bool IsAccessible(PropertyDef prop)
		{
			if (!prop.GetMethods.Any((MethodDef m) => SearchMsdnCtxMenuCommand.IsAccessible(m)))
			{
				if (!prop.SetMethods.Any((MethodDef m) => SearchMsdnCtxMenuCommand.IsAccessible(m)))
				{
					return prop.OtherMethods.Any((MethodDef m) => SearchMsdnCtxMenuCommand.IsAccessible(m));
				}
			}
			return true;
		}

		// Token: 0x06002D9D RID: 11677 RVA: 0x000BA50C File Offset: 0x000B870C
		private static bool IsAccessible(EventDef evt)
		{
			if (!SearchMsdnCtxMenuCommand.IsAccessible(evt.AddMethod) && !SearchMsdnCtxMenuCommand.IsAccessible(evt.InvokeMethod) && !SearchMsdnCtxMenuCommand.IsAccessible(evt.RemoveMethod))
			{
				return evt.OtherMethods.Any((MethodDef m) => SearchMsdnCtxMenuCommand.IsAccessible(m));
			}
			return true;
		}

		// Token: 0x06002D9E RID: 11678 RVA: 0x000BA56C File Offset: 0x000B876C
		private static string GetAddress(IMemberRef memberRef)
		{
			IMemberDef member = SearchMsdnCtxMenuCommand.Resolve(memberRef);
			if (member == null)
			{
				return string.Empty;
			}
			if (member.DeclaringType != null && member.DeclaringType.IsEnum && member is FieldDef && ((FieldDef)member).IsLiteral)
			{
				member = member.DeclaringType;
			}
			string memberName;
			if (member.DeclaringType == null)
			{
				memberName = member.FullName;
			}
			else
			{
				memberName = string.Format("{0}.{1}", member.DeclaringType.FullName, member.Name.Replace('.', '-'));
			}
			return string.Format("https://docs.microsoft.com/dotnet/api/{0}", memberName.Replace('/', '.').Replace('`', '-'));
		}

		// Token: 0x06002D9F RID: 11679 RVA: 0x000BA610 File Offset: 0x000B8810
		private static void ExecuteInternal(IEnumerable<TreeNodeData> nodes)
		{
			foreach (TreeNodeData node in nodes)
			{
				NamespaceNode nsNode = node as NamespaceNode;
				if (nsNode != null)
				{
					SearchMsdnCtxMenuCommand.SearchMsdn(string.Format("https://docs.microsoft.com/dotnet/api/{0}", nsNode.Name));
				}
				else
				{
					IMDTokenNode mrNode = node as IMDTokenNode;
					if (mrNode != null)
					{
						SearchMsdnCtxMenuCommand.SearchMsdn(mrNode.Reference as IMemberRef);
					}
				}
			}
		}

		// Token: 0x06002DA0 RID: 11680 RVA: 0x000BA68C File Offset: 0x000B888C
		public static void SearchMsdn(IMemberRef memberRef)
		{
			if (memberRef != null)
			{
				SearchMsdnCtxMenuCommand.SearchMsdn(SearchMsdnCtxMenuCommand.GetAddress(memberRef));
			}
		}

		// Token: 0x06002DA1 RID: 11681 RVA: 0x000BA69C File Offset: 0x000B889C
		private static void SearchMsdn(string address)
		{
			if (!string.IsNullOrEmpty(address))
			{
				try
				{
					Process.Start(new ProcessStartInfo(address)
					{
						UseShellExecute = true
					});
				}
				catch
				{
				}
			}
		}

		// Token: 0x04001197 RID: 4503
		private const string searchUrl = "https://docs.microsoft.com/dotnet/api/{0}";

		// Token: 0x02000B7F RID: 2943
		[ExportMenuItem(Header = "res:SearchMsdnCommand", Icon = "img:dnSpy.Images,Search", Group = "14000,47308D41-FCAD-4518-9859-AD67C2B912BB", Order = 10.0)]
		private sealed class CodeCommand : MenuItemBase
		{
			// Token: 0x0600487A RID: 18554 RVA: 0x0010A4D3 File Offset: 0x001086D3
			public override bool IsVisible(IMenuItemContext context)
			{
				return SearchMsdnCtxMenuCommand.CodeCommand.GetMemberRef(context) != null;
			}

			// Token: 0x0600487B RID: 18555 RVA: 0x0010A4DE File Offset: 0x001086DE
			private static IMemberRef GetMemberRef(IMenuItemContext context)
			{
				return SearchMsdnCtxMenuCommand.CodeCommand.GetMemberRef(context, MenuConstants.GUIDOBJ_DOCUMENTVIEWERCONTROL_GUID);
			}

			// Token: 0x0600487C RID: 18556 RVA: 0x0010A4EB File Offset: 0x001086EB
			public override void Execute(IMenuItemContext context)
			{
				SearchMsdnCtxMenuCommand.SearchMsdn(SearchMsdnCtxMenuCommand.CodeCommand.GetMemberRef(context));
			}

			// Token: 0x0600487D RID: 18557 RVA: 0x0010A4F8 File Offset: 0x001086F8
			internal static IMemberRef GetMemberRef(IMenuItemContext context, string guid)
			{
				if (context.CreatorObject.Guid != new Guid(guid))
				{
					return null;
				}
				TextReference textReference = context.Find<TextReference>();
				return ((textReference != null) ? textReference.Reference : null) as IMemberRef;
			}
		}

		// Token: 0x02000B80 RID: 2944
		[ExportMenuItem(Header = "res:SearchMsdnCommand", Icon = "img:dnSpy.Images,Search", Group = "5000,255AE50D-3638-4128-808D-FC8910BA9279", Order = 10.0)]
		private sealed class SearchCommand : MenuItemBase
		{
			// Token: 0x0600487F RID: 18559 RVA: 0x0010A541 File Offset: 0x00108741
			public override bool IsVisible(IMenuItemContext context)
			{
				return SearchMsdnCtxMenuCommand.SearchCommand.GetMemberRef(context) != null;
			}

			// Token: 0x06004880 RID: 18560 RVA: 0x0010A54C File Offset: 0x0010874C
			private static IMemberRef GetMemberRef(IMenuItemContext context)
			{
				return SearchMsdnCtxMenuCommand.CodeCommand.GetMemberRef(context, MenuConstants.GUIDOBJ_SEARCH_GUID);
			}

			// Token: 0x06004881 RID: 18561 RVA: 0x0010A559 File Offset: 0x00108759
			public override void Execute(IMenuItemContext context)
			{
				SearchMsdnCtxMenuCommand.SearchMsdn(SearchMsdnCtxMenuCommand.SearchCommand.GetMemberRef(context));
			}
		}

		// Token: 0x02000B81 RID: 2945
		[ExportMenuItem(Header = "res:SearchMsdnCommand", Icon = "img:dnSpy.Images,Search", Group = "11000,15776535-8A1D-4255-8C3D-331163324C7C", Order = 10.0)]
		private sealed class DocumentsCommand : MenuItemBase
		{
			// Token: 0x06004883 RID: 18563 RVA: 0x0010A56E File Offset: 0x0010876E
			private static IEnumerable<TreeNodeData> GetNodes(IMenuItemContext context)
			{
				return SearchMsdnCtxMenuCommand.DocumentsCommand.GetNodes(context, MenuConstants.GUIDOBJ_DOCUMENTS_TREEVIEW_GUID);
			}

			// Token: 0x06004884 RID: 18564 RVA: 0x0010A57B File Offset: 0x0010877B
			public override bool IsVisible(IMenuItemContext context)
			{
				return SearchMsdnCtxMenuCommand.DocumentsCommand.GetNodes(context).Any<TreeNodeData>();
			}

			// Token: 0x06004885 RID: 18565 RVA: 0x0010A588 File Offset: 0x00108788
			public override void Execute(IMenuItemContext context)
			{
				SearchMsdnCtxMenuCommand.ExecuteInternal(SearchMsdnCtxMenuCommand.DocumentsCommand.GetNodes(context));
			}

			// Token: 0x06004886 RID: 18566 RVA: 0x0010A595 File Offset: 0x00108795
			internal static IEnumerable<TreeNodeData> GetNodes(IMenuItemContext context, string guid)
			{
				if (context.CreatorObject.Guid != new Guid(guid))
				{
					yield break;
				}
				TreeNodeData[] nodes = context.Find<TreeNodeData[]>();
				if (nodes == null)
				{
					yield break;
				}
				foreach (TreeNodeData node in nodes)
				{
					IMDTokenNode tokNode = node as IMDTokenNode;
					if (tokNode != null)
					{
						if (SearchMsdnCtxMenuCommand.IsPublic(tokNode.Reference as IMemberRef))
						{
							yield return node;
						}
					}
					else
					{
						NamespaceNode nsNode = node as NamespaceNode;
						if (nsNode != null && !string.IsNullOrEmpty(nsNode.Name))
						{
							yield return node;
						}
					}
				}
				TreeNodeData[] array = null;
				yield break;
			}
		}

		// Token: 0x02000B82 RID: 2946
		[ExportMenuItem(Header = "res:SearchMsdnCommand", Icon = "img:dnSpy.Images,Search", Group = "5000,A766D535-4069-4AF7-801E-F4B87A2D0F84", Order = 10.0)]
		private sealed class AnalyzerCommand : MenuItemBase
		{
			// Token: 0x06004888 RID: 18568 RVA: 0x0010A5B4 File Offset: 0x001087B4
			private static IEnumerable<TreeNodeData> GetNodes(IMenuItemContext context)
			{
				return SearchMsdnCtxMenuCommand.DocumentsCommand.GetNodes(context, MenuConstants.GUIDOBJ_ANALYZER_TREEVIEW_GUID);
			}

			// Token: 0x06004889 RID: 18569 RVA: 0x0010A5C1 File Offset: 0x001087C1
			public override bool IsVisible(IMenuItemContext context)
			{
				return SearchMsdnCtxMenuCommand.AnalyzerCommand.GetNodes(context).Any<TreeNodeData>();
			}

			// Token: 0x0600488A RID: 18570 RVA: 0x0010A5CE File Offset: 0x001087CE
			public override void Execute(IMenuItemContext context)
			{
				SearchMsdnCtxMenuCommand.ExecuteInternal(SearchMsdnCtxMenuCommand.AnalyzerCommand.GetNodes(context));
			}
		}
	}
}
