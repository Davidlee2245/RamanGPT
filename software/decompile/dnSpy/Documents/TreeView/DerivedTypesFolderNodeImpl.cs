using System;
using System.Collections.Generic;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;
using dnSpy.Properties;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x0200051C RID: 1308
	internal sealed class DerivedTypesFolderNodeImpl : DerivedTypesFolderNode
	{
		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x06002A16 RID: 10774 RVA: 0x000AE344 File Offset: 0x000AC544
		public override Guid Guid
		{
			get
			{
				return new Guid("E40470B7-A638-4BCC-9426-8F696EC260D9");
			}
		}

		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x06002A17 RID: 10775 RVA: 0x000AE350 File Offset: 0x000AC550
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, null);
			}
		}

		// Token: 0x06002A18 RID: 10776 RVA: 0x000AE35E File Offset: 0x000AC55E
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return DsImages.FolderClosed;
		}

		// Token: 0x06002A19 RID: 10777 RVA: 0x000AE365 File Offset: 0x000AC565
		protected override ImageReference? GetExpandedIcon(IDotNetImageService dnImgMgr)
		{
			return new ImageReference?(DsImages.FolderOpened);
		}

		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x06002A1A RID: 10778 RVA: 0x000AE371 File Offset: 0x000AC571
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x06002A1B RID: 10779 RVA: 0x000AE379 File Offset: 0x000AC579
		public DerivedTypesFolderNodeImpl(ITreeNodeGroup treeNodeGroup, TypeDef type)
		{
			this.TreeNodeGroup = treeNodeGroup;
			this.type = type;
		}

		// Token: 0x06002A1C RID: 10780 RVA: 0x000AE390 File Offset: 0x000AC590
		public override void Initialize()
		{
			base.TreeNode.LazyLoading = (this.createChildren = DerivedTypesFinder.QuickCheck(this.type));
		}

		// Token: 0x06002A1D RID: 10781 RVA: 0x000AE3BC File Offset: 0x000AC5BC
		public override IEnumerable<TreeNodeData> CreateChildren()
		{
			if (!this.createChildren)
			{
				yield break;
			}
			if (this.derivedTypesFinder != null)
			{
				this.derivedTypesFinder.Cancel();
			}
			this.derivedTypesFinder = new DerivedTypesFinder(this, this.type);
			yield break;
		}

		// Token: 0x06002A1E RID: 10782 RVA: 0x000AE3CC File Offset: 0x000AC5CC
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			output.Write(BoxedTextColor.Text, dnSpy_Resources.DerivedTypes);
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				output.WriteLine<ITextColorWriter>();
				base.WriteFilename(output);
			}
		}

		// Token: 0x06002A1F RID: 10783 RVA: 0x000AE3F1 File Offset: 0x000AC5F1
		public override FilterType GetFilterType(IDocumentTreeNodeFilter filter)
		{
			return filter.GetResult(this).FilterType;
		}

		// Token: 0x04001046 RID: 4166
		private readonly TypeDef type;

		// Token: 0x04001047 RID: 4167
		private bool createChildren;

		// Token: 0x04001048 RID: 4168
		private DerivedTypesFinder derivedTypesFinder;
	}
}
