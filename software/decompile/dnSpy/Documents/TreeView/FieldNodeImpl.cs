using System;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000542 RID: 1346
	internal sealed class FieldNodeImpl : FieldNode
	{
		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x06002B26 RID: 11046 RVA: 0x000B1CF0 File Offset: 0x000AFEF0
		public override Guid Guid
		{
			get
			{
				return new Guid("B4CB8C07-A684-4AF5-8FA2-561DC3E63110");
			}
		}

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x06002B27 RID: 11047 RVA: 0x000B1CFC File Offset: 0x000AFEFC
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, base.FieldDef.FullName);
			}
		}

		// Token: 0x06002B28 RID: 11048 RVA: 0x000B1D14 File Offset: 0x000AFF14
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return dnImgMgr.GetImageReference(base.FieldDef);
		}

		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x06002B29 RID: 11049 RVA: 0x000B1D22 File Offset: 0x000AFF22
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x06002B2A RID: 11050 RVA: 0x000B1D2A File Offset: 0x000AFF2A
		public FieldNodeImpl(ITreeNodeGroup treeNodeGroup, FieldDef field) : base(field)
		{
			this.TreeNodeGroup = treeNodeGroup;
		}

		// Token: 0x06002B2B RID: 11051 RVA: 0x000B1D3C File Offset: 0x000AFF3C
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				base.WriteMemberRef(output, decompiler, base.FieldDef);
				output.WriteLine<ITextColorWriter>();
				base.WriteFilename(output);
				return;
			}
			default(NodeFormatter).Write(output, decompiler, base.FieldDef, base.GetShowToken(options));
		}

		// Token: 0x06002B2C RID: 11052 RVA: 0x000B1D88 File Offset: 0x000AFF88
		public override FilterType GetFilterType(IDocumentTreeNodeFilter filter)
		{
			DocumentTreeNodeFilterResult res = filter.GetResult(base.FieldDef);
			if (res.FilterType != FilterType.Default)
			{
				return res.FilterType;
			}
			if (base.Context.Decompiler.ShowMember(base.FieldDef))
			{
				return FilterType.Visible;
			}
			return FilterType.Hide;
		}
	}
}
