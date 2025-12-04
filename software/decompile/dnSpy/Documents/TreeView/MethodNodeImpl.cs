using System;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000546 RID: 1350
	internal sealed class MethodNodeImpl : MethodNode
	{
		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x06002B3F RID: 11071 RVA: 0x000B2228 File Offset: 0x000B0428
		public override Guid Guid
		{
			get
			{
				return new Guid("8CBBC53F-74AB-46C9-B6CB-796225D5E58A");
			}
		}

		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x06002B40 RID: 11072 RVA: 0x000B2234 File Offset: 0x000B0434
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, base.MethodDef.FullName);
			}
		}

		// Token: 0x06002B41 RID: 11073 RVA: 0x000B224C File Offset: 0x000B044C
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return dnImgMgr.GetImageReference(base.MethodDef);
		}

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x06002B42 RID: 11074 RVA: 0x000B225A File Offset: 0x000B045A
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x06002B43 RID: 11075 RVA: 0x000B2262 File Offset: 0x000B0462
		public MethodNodeImpl(ITreeNodeGroup treeNodeGroup, MethodDef methodDef) : base(methodDef)
		{
			this.TreeNodeGroup = treeNodeGroup;
		}

		// Token: 0x06002B44 RID: 11076 RVA: 0x000B2274 File Offset: 0x000B0474
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				base.WriteMemberRef(output, decompiler, base.MethodDef);
				output.WriteLine<ITextColorWriter>();
				base.WriteFilename(output);
				return;
			}
			default(NodeFormatter).Write(output, decompiler, base.MethodDef, base.GetShowToken(options));
		}

		// Token: 0x06002B45 RID: 11077 RVA: 0x000B22C0 File Offset: 0x000B04C0
		public override FilterType GetFilterType(IDocumentTreeNodeFilter filter)
		{
			DocumentTreeNodeFilterResult res = filter.GetResult(base.MethodDef);
			if (res.FilterType != FilterType.Default)
			{
				return res.FilterType;
			}
			if (base.Context.Decompiler.ShowMember(base.MethodDef))
			{
				return FilterType.Visible;
			}
			return FilterType.Hide;
		}
	}
}
