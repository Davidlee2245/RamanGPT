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
	// Token: 0x02000541 RID: 1345
	internal sealed class EventNodeImpl : EventNode
	{
		// Token: 0x17000C1E RID: 3102
		// (get) Token: 0x06002B1E RID: 11038 RVA: 0x000B1C05 File Offset: 0x000AFE05
		public override Guid Guid
		{
			get
			{
				return new Guid("CA3F5F2B-560C-43BD-A3E5-CF504E2184A0");
			}
		}

		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x06002B1F RID: 11039 RVA: 0x000B1C11 File Offset: 0x000AFE11
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, base.EventDef.FullName);
			}
		}

		// Token: 0x06002B20 RID: 11040 RVA: 0x000B1C29 File Offset: 0x000AFE29
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return dnImgMgr.GetImageReference(base.EventDef);
		}

		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x06002B21 RID: 11041 RVA: 0x000B1C37 File Offset: 0x000AFE37
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x06002B22 RID: 11042 RVA: 0x000B1C3F File Offset: 0x000AFE3F
		public EventNodeImpl(ITreeNodeGroup treeNodeGroup, EventDef @event) : base(@event)
		{
			this.TreeNodeGroup = treeNodeGroup;
		}

		// Token: 0x06002B23 RID: 11043 RVA: 0x000B1C50 File Offset: 0x000AFE50
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				base.WriteMemberRef(output, decompiler, base.EventDef);
				output.WriteLine<ITextColorWriter>();
				base.WriteFilename(output);
				return;
			}
			default(NodeFormatter).Write(output, decompiler, base.EventDef, base.GetShowToken(options));
		}

		// Token: 0x06002B24 RID: 11044 RVA: 0x000B1C9C File Offset: 0x000AFE9C
		public override IEnumerable<TreeNodeData> CreateChildren()
		{
			if (base.EventDef.AddMethod != null)
			{
				yield return new MethodNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.MethodTreeNodeGroupEvent), base.EventDef.AddMethod);
			}
			if (base.EventDef.RemoveMethod != null)
			{
				yield return new MethodNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.MethodTreeNodeGroupEvent), base.EventDef.RemoveMethod);
			}
			if (base.EventDef.InvokeMethod != null)
			{
				yield return new MethodNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.MethodTreeNodeGroupEvent), base.EventDef.InvokeMethod);
			}
			foreach (MethodDef i in base.EventDef.OtherMethods)
			{
				yield return new MethodNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.MethodTreeNodeGroupEvent), i);
			}
			IEnumerator<MethodDef> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06002B25 RID: 11045 RVA: 0x000B1CAC File Offset: 0x000AFEAC
		public override FilterType GetFilterType(IDocumentTreeNodeFilter filter)
		{
			DocumentTreeNodeFilterResult res = filter.GetResult(base.EventDef);
			if (res.FilterType != FilterType.Default)
			{
				return res.FilterType;
			}
			if (base.Context.Decompiler.ShowMember(base.EventDef))
			{
				return FilterType.Visible;
			}
			return FilterType.Hide;
		}
	}
}
