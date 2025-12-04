using System;
using System.Collections.Generic;
using System.Linq;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;
using dnSpy.Decompiler;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000547 RID: 1351
	internal sealed class ModuleDocumentNodeImpl : ModuleDocumentNode
	{
		// Token: 0x06002B46 RID: 11078 RVA: 0x000B2304 File Offset: 0x000B0504
		public ModuleDocumentNodeImpl(IDsDotNetDocument document) : base(document)
		{
		}

		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x06002B47 RID: 11079 RVA: 0x000B230D File Offset: 0x000B050D
		public override Guid Guid
		{
			get
			{
				return new Guid("597B3358-A6F5-47EA-B0D2-57EDD1208333");
			}
		}

		// Token: 0x06002B48 RID: 11080 RVA: 0x000B2319 File Offset: 0x000B0519
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return dnImgMgr.GetImageReference(base.Document.ModuleDef);
		}

		// Token: 0x06002B49 RID: 11081 RVA: 0x000B232C File Offset: 0x000B052C
		public override void Initialize()
		{
			base.TreeNode.LazyLoading = true;
		}

		// Token: 0x06002B4A RID: 11082 RVA: 0x000B233A File Offset: 0x000B053A
		public override IEnumerable<TreeNodeData> CreateChildren()
		{
			foreach (IDsDocument document in base.Document.Children)
			{
				yield return base.Context.DocumentTreeView.CreateNode(this, document);
			}
			IEnumerator<IDsDocument> enumerator = null;
			yield return new ResourcesFolderNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.ResourcesFolderTreeNodeGroupModule), base.Document.ModuleDef);
			yield return new ReferencesFolderNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.ReferencesFolderTreeNodeGroupModule), this);
			yield return new TypeReferencesFolderNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.ReferencesFolderTreeNodeGroupModule), this);
			Dictionary<string, List<TypeDef>> nsDict = new Dictionary<string, List<TypeDef>>(StringComparer.Ordinal);
			foreach (TypeDef td in base.Document.ModuleDef.Types)
			{
				string ns = UTF8String.ToSystemStringOrEmpty(td.Namespace);
				List<TypeDef> list;
				if (!nsDict.TryGetValue(ns, out list))
				{
					nsDict.Add(ns, list = new List<TypeDef>());
				}
				list.Add(td);
			}
			foreach (KeyValuePair<string, List<TypeDef>> kv in nsDict)
			{
				yield return new NamespaceNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.NamespaceTreeNodeGroupModule), kv.Key, kv.Value);
			}
			Dictionary<string, List<TypeDef>>.Enumerator enumerator3 = default(Dictionary<string, List<TypeDef>>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x06002B4B RID: 11083 RVA: 0x000B234C File Offset: 0x000B054C
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			if ((options & DocumentNodeWriteOptions.ToolTip) == DocumentNodeWriteOptions.None)
			{
				default(NodeFormatter).Write(output, decompiler, base.Document.ModuleDef, false);
				return;
			}
			output.WriteModule(base.Document.ModuleDef.Name);
			output.WriteLine<ITextColorWriter>();
			output.Write(BoxedTextColor.Text, TargetFrameworkInfo.Create(base.Document.ModuleDef).ToString());
			output.WriteLine<ITextColorWriter>();
			output.Write(BoxedTextColor.Text, TargetFrameworkUtils.GetArchString(base.Document.ModuleDef));
			output.WriteLine<ITextColorWriter>();
			output.WriteFilename(base.Document.Filename);
		}

		// Token: 0x06002B4C RID: 11084 RVA: 0x000B2404 File Offset: 0x000B0604
		public override NamespaceNode FindNode(string ns)
		{
			if (ns == null)
			{
				return null;
			}
			base.TreeNode.EnsureChildrenLoaded();
			foreach (NamespaceNode i in base.TreeNode.DataChildren.OfType<NamespaceNode>())
			{
				if (i.Name == ns)
				{
					return i;
				}
			}
			return null;
		}

		// Token: 0x06002B4D RID: 11085 RVA: 0x000B247C File Offset: 0x000B067C
		public override FilterType GetFilterType(IDocumentTreeNodeFilter filter)
		{
			return filter.GetResult(base.Document.ModuleDef).FilterType;
		}
	}
}
