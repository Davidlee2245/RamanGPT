using System;
using System.Collections.Generic;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x0200055B RID: 1371
	internal sealed class UnknownDocumentNodeImpl : UnknownDocumentNode
	{
		// Token: 0x06002BE5 RID: 11237 RVA: 0x000B3729 File Offset: 0x000B1929
		public UnknownDocumentNodeImpl(IDsDocument document) : base(document)
		{
		}

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x06002BE6 RID: 11238 RVA: 0x000B3732 File Offset: 0x000B1932
		public override Guid Guid
		{
			get
			{
				return new Guid("3117F133-58FC-4BE3-ABA6-331D6C962701");
			}
		}

		// Token: 0x06002BE7 RID: 11239 RVA: 0x000B373E File Offset: 0x000B193E
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return DsImages.AssemblyError;
		}

		// Token: 0x06002BE8 RID: 11240 RVA: 0x000B3745 File Offset: 0x000B1945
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

		// Token: 0x06002BE9 RID: 11241 RVA: 0x000B3758 File Offset: 0x000B1958
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			default(NodeFormatter).Write(output, decompiler, base.Document);
		}
	}
}
