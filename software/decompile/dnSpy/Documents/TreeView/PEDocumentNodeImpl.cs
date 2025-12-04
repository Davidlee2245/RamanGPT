using System;
using System.Collections.Generic;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;
using dnSpy.Decompiler;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x0200054A RID: 1354
	internal sealed class PEDocumentNodeImpl : PEDocumentNode
	{
		// Token: 0x06002B5E RID: 11102 RVA: 0x000B2617 File Offset: 0x000B0817
		public PEDocumentNodeImpl(IDsDocument document) : base(document)
		{
		}

		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x06002B5F RID: 11103 RVA: 0x000B2620 File Offset: 0x000B0820
		public override Guid Guid
		{
			get
			{
				return new Guid("CBE3DD51-3C13-4E2D-92BB-6AAB6A64028A");
			}
		}

		// Token: 0x06002B60 RID: 11104 RVA: 0x000B262C File Offset: 0x000B082C
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return dnImgMgr.GetImageReference(base.Document.PEImage);
		}

		// Token: 0x06002B61 RID: 11105 RVA: 0x000B263F File Offset: 0x000B083F
		public override void Initialize()
		{
			base.TreeNode.LazyLoading = true;
		}

		// Token: 0x06002B62 RID: 11106 RVA: 0x000B264D File Offset: 0x000B084D
		public override IEnumerable<TreeNodeData> CreateChildren()
		{
			foreach (IDsDocument document in base.Document.Children)
			{
				yield return base.Context.DocumentTreeView.CreateNode(this, document);
			}
			IEnumerator<IDsDocument> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06002B63 RID: 11107 RVA: 0x000B2660 File Offset: 0x000B0860
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			if ((options & DocumentNodeWriteOptions.ToolTip) == DocumentNodeWriteOptions.None)
			{
				default(NodeFormatter).Write(output, decompiler, base.Document);
				return;
			}
			output.Write(BoxedTextColor.Text, TargetFrameworkUtils.GetArchString(base.Document.PEImage.ImageNTHeaders.FileHeader.Machine));
			output.WriteLine<ITextColorWriter>();
			output.WriteFilename(base.Document.Filename);
		}

		// Token: 0x06002B64 RID: 11108 RVA: 0x000B26CC File Offset: 0x000B08CC
		public override FilterType GetFilterType(IDocumentTreeNodeFilter filter)
		{
			return filter.GetResult(base.Document).FilterType;
		}
	}
}
