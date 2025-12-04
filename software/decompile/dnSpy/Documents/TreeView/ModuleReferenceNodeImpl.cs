using System;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000548 RID: 1352
	internal sealed class ModuleReferenceNodeImpl : ModuleReferenceNode
	{
		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x06002B4E RID: 11086 RVA: 0x000B2494 File Offset: 0x000B0694
		public override Guid Guid
		{
			get
			{
				return new Guid("E3883417-71E1-4E5A-AB16-A3FB874DA2D5");
			}
		}

		// Token: 0x06002B4F RID: 11087 RVA: 0x000B24A0 File Offset: 0x000B06A0
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return dnImgMgr.GetImageReferenceModuleRef();
		}

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x06002B50 RID: 11088 RVA: 0x000B24A8 File Offset: 0x000B06A8
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, base.ModuleRef.FullName);
			}
		}

		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x06002B51 RID: 11089 RVA: 0x000B24C0 File Offset: 0x000B06C0
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x06002B52 RID: 11090 RVA: 0x000B24C8 File Offset: 0x000B06C8
		public ModuleReferenceNodeImpl(ITreeNodeGroup treeNodeGroup, ModuleRef moduleRef) : base(moduleRef)
		{
			this.TreeNodeGroup = treeNodeGroup;
		}

		// Token: 0x06002B53 RID: 11091 RVA: 0x000B24D8 File Offset: 0x000B06D8
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			default(NodeFormatter).Write(output, decompiler, base.ModuleRef, base.GetShowToken(options));
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				output.WriteLine<ITextColorWriter>();
				base.WriteFilename(output);
			}
		}

		// Token: 0x06002B54 RID: 11092 RVA: 0x000B2515 File Offset: 0x000B0715
		public override FilterType GetFilterType(IDocumentTreeNodeFilter filter)
		{
			return filter.GetResult(base.ModuleRef).FilterType;
		}
	}
}
