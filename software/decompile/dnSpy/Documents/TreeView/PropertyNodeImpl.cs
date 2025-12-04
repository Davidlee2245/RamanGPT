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
	// Token: 0x0200054B RID: 1355
	internal sealed class PropertyNodeImpl : PropertyNode
	{
		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x06002B65 RID: 11109 RVA: 0x000B26DF File Offset: 0x000B08DF
		public override Guid Guid
		{
			get
			{
				return new Guid("38247C2D-AD67-4664-8118-01D21644031E");
			}
		}

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x06002B66 RID: 11110 RVA: 0x000B26EB File Offset: 0x000B08EB
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, base.PropertyDef.FullName);
			}
		}

		// Token: 0x06002B67 RID: 11111 RVA: 0x000B2703 File Offset: 0x000B0903
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return dnImgMgr.GetImageReference(base.PropertyDef);
		}

		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x06002B68 RID: 11112 RVA: 0x000B2711 File Offset: 0x000B0911
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x06002B69 RID: 11113 RVA: 0x000B2719 File Offset: 0x000B0919
		public PropertyNodeImpl(ITreeNodeGroup treeNodeGroup, PropertyDef property) : base(property)
		{
			this.TreeNodeGroup = treeNodeGroup;
		}

		// Token: 0x06002B6A RID: 11114 RVA: 0x000B272C File Offset: 0x000B092C
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				base.WriteMemberRef(output, decompiler, base.PropertyDef);
				output.WriteLine<ITextColorWriter>();
				base.WriteFilename(output);
				return;
			}
			default(NodeFormatter).Write(output, decompiler, base.PropertyDef, base.GetShowToken(options), null);
		}

		// Token: 0x06002B6B RID: 11115 RVA: 0x000B2781 File Offset: 0x000B0981
		public override IEnumerable<TreeNodeData> CreateChildren()
		{
			foreach (MethodDef i in base.PropertyDef.GetMethods)
			{
				yield return new MethodNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.MethodTreeNodeGroupProperty), i);
			}
			IEnumerator<MethodDef> enumerator = null;
			foreach (MethodDef j in base.PropertyDef.SetMethods)
			{
				yield return new MethodNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.MethodTreeNodeGroupProperty), j);
			}
			enumerator = null;
			foreach (MethodDef k in base.PropertyDef.OtherMethods)
			{
				yield return new MethodNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.MethodTreeNodeGroupProperty), k);
			}
			enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06002B6C RID: 11116 RVA: 0x000B2794 File Offset: 0x000B0994
		public override FilterType GetFilterType(IDocumentTreeNodeFilter filter)
		{
			DocumentTreeNodeFilterResult res = filter.GetResult(base.PropertyDef);
			if (res.FilterType != FilterType.Default)
			{
				return res.FilterType;
			}
			if (base.Context.Decompiler.ShowMember(base.PropertyDef))
			{
				return FilterType.Visible;
			}
			return FilterType.Hide;
		}
	}
}
