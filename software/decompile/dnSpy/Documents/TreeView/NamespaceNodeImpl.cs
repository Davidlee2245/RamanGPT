using System;
using System.Collections.Generic;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000549 RID: 1353
	internal sealed class NamespaceNodeImpl : NamespaceNode
	{
		// Token: 0x17000C2F RID: 3119
		// (get) Token: 0x06002B55 RID: 11093 RVA: 0x000B2528 File Offset: 0x000B0728
		public override Guid Guid
		{
			get
			{
				return new Guid("21FE74FA-4413-4F4F-964C-63DC966D66CC");
			}
		}

		// Token: 0x06002B56 RID: 11094 RVA: 0x000B2534 File Offset: 0x000B0734
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return dnImgMgr.GetNamespaceImageReference();
		}

		// Token: 0x17000C30 RID: 3120
		// (get) Token: 0x06002B57 RID: 11095 RVA: 0x000B253C File Offset: 0x000B073C
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, base.Name);
			}
		}

		// Token: 0x17000C31 RID: 3121
		// (get) Token: 0x06002B58 RID: 11096 RVA: 0x000B254F File Offset: 0x000B074F
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x06002B59 RID: 11097 RVA: 0x000B2557 File Offset: 0x000B0757
		public NamespaceNodeImpl(ITreeNodeGroup treeNodeGroup, string name, List<TypeDef> types) : base(name)
		{
			this.TreeNodeGroup = treeNodeGroup;
			this.typesToCreate = types;
		}

		// Token: 0x06002B5A RID: 11098 RVA: 0x000B256E File Offset: 0x000B076E
		public override void Initialize()
		{
			base.TreeNode.LazyLoading = true;
		}

		// Token: 0x06002B5B RID: 11099 RVA: 0x000B257C File Offset: 0x000B077C
		public override IEnumerable<TreeNodeData> CreateChildren()
		{
			foreach (TypeDef type in this.typesToCreate)
			{
				yield return new TypeNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.TypeTreeNodeGroupNamespace), type);
			}
			List<TypeDef>.Enumerator enumerator = default(List<TypeDef>.Enumerator);
			this.typesToCreate = null;
			yield break;
			yield break;
		}

		// Token: 0x06002B5C RID: 11100 RVA: 0x000B258C File Offset: 0x000B078C
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			default(NodeFormatter).WriteNamespace(output, decompiler, base.Name);
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				output.WriteLine<ITextColorWriter>();
				base.WriteFilename(output);
			}
		}

		// Token: 0x06002B5D RID: 11101 RVA: 0x000B25C4 File Offset: 0x000B07C4
		public override FilterType GetFilterType(IDocumentTreeNodeFilter filter)
		{
			ITreeNode p = base.TreeNode.Parent;
			ModuleDocumentNode parent = (p == null) ? null : (p.Data as ModuleDocumentNode);
			if (parent == null)
			{
				return FilterType.Default;
			}
			DocumentTreeNodeFilterResult res = filter.GetResult(base.Name, parent.Document);
			if (res.FilterType != FilterType.Default)
			{
				return res.FilterType;
			}
			return FilterType.CheckChildren;
		}

		// Token: 0x040010CC RID: 4300
		private List<TypeDef> typesToCreate;
	}
}
