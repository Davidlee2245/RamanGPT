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
	// Token: 0x0200054F RID: 1359
	internal sealed class TypeNodeImpl : TypeNode
	{
		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x06002B8A RID: 11146 RVA: 0x000B2A58 File Offset: 0x000B0C58
		public override Guid Guid
		{
			get
			{
				return new Guid("EB18E75B-3627-405F-B7A0-B2F38FCDC071");
			}
		}

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x06002B8B RID: 11147 RVA: 0x000B2A64 File Offset: 0x000B0C64
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, base.TypeDef.Namespace + "." + base.TypeDef.Name);
			}
		}

		// Token: 0x06002B8C RID: 11148 RVA: 0x000B2A9B File Offset: 0x000B0C9B
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return dnImgMgr.GetImageReference(base.TypeDef);
		}

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x06002B8D RID: 11149 RVA: 0x000B2AA9 File Offset: 0x000B0CA9
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x06002B8E RID: 11150 RVA: 0x000B2AB1 File Offset: 0x000B0CB1
		public TypeNodeImpl(ITreeNodeGroup treeNodeGroup, TypeDef type) : base(type)
		{
			this.TreeNodeGroup = treeNodeGroup;
		}

		// Token: 0x06002B8F RID: 11151 RVA: 0x000B2AC1 File Offset: 0x000B0CC1
		public override void Initialize()
		{
			base.TreeNode.LazyLoading = true;
		}

		// Token: 0x06002B90 RID: 11152 RVA: 0x000B2ACF File Offset: 0x000B0CCF
		public override IEnumerable<TreeNodeData> CreateChildren()
		{
			yield return new BaseTypeFolderNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.BaseTypeFolderTreeNodeGroupType), base.TypeDef);
			yield return new DerivedTypesFolderNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.DerivedTypesFolderTreeNodeGroupType), base.TypeDef);
			HashSet<MethodDef> hash = base.TypeDef.GetPropertyAndEventMethods();
			foreach (MethodDef i in base.TypeDef.Methods)
			{
				if (!hash.Contains(i))
				{
					yield return new MethodNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.MethodTreeNodeGroupType), i);
				}
			}
			IEnumerator<MethodDef> enumerator = null;
			foreach (PropertyDef p in base.TypeDef.Properties)
			{
				yield return new PropertyNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.PropertyTreeNodeGroupType), p);
			}
			IEnumerator<PropertyDef> enumerator2 = null;
			foreach (EventDef e in base.TypeDef.Events)
			{
				yield return new EventNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.EventTreeNodeGroupType), e);
			}
			IEnumerator<EventDef> enumerator3 = null;
			foreach (FieldDef f in base.TypeDef.Fields)
			{
				yield return new FieldNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.FieldTreeNodeGroupType), f);
			}
			IEnumerator<FieldDef> enumerator4 = null;
			foreach (TypeDef t in base.TypeDef.NestedTypes)
			{
				yield return new TypeNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.TypeTreeNodeGroupType), t);
			}
			IEnumerator<TypeDef> enumerator5 = null;
			yield break;
			yield break;
		}

		// Token: 0x06002B91 RID: 11153 RVA: 0x000B2AE0 File Offset: 0x000B0CE0
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				base.WriteMemberRef(output, decompiler, base.TypeDef);
				output.WriteLine<ITextColorWriter>();
				base.WriteFilename(output);
				return;
			}
			default(NodeFormatter).Write(output, decompiler, base.TypeDef, base.GetShowToken(options));
		}

		// Token: 0x06002B92 RID: 11154 RVA: 0x000B2B2C File Offset: 0x000B0D2C
		public override FilterType GetFilterType(IDocumentTreeNodeFilter filter)
		{
			DocumentTreeNodeFilterResult res = filter.GetResult(base.TypeDef);
			if (res.FilterType != FilterType.Default)
			{
				return res.FilterType;
			}
			if (base.Context.Decompiler.ShowMember(base.TypeDef))
			{
				return FilterType.Visible;
			}
			return FilterType.Hide;
		}
	}
}
