using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Hex.Files;

namespace dnSpy.Hex.Files.DnSpy
{
	// Token: 0x02000407 RID: 1031
	[Export(typeof(BufferToDocumentNodeService))]
	internal sealed class BufferToDocumentNodeServiceImpl : BufferToDocumentNodeService
	{
		// Token: 0x06002285 RID: 8837 RVA: 0x0008DC5C File Offset: 0x0008BE5C
		[ImportingConstructor]
		private BufferToDocumentNodeServiceImpl(IDocumentTabService documentTabService)
		{
			this.documentTabService = documentTabService;
		}

		// Token: 0x06002286 RID: 8838 RVA: 0x0008DC6C File Offset: 0x0008BE6C
		public override DsDocumentNode Find(HexBufferFile file)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			if (file.Filename == string.Empty)
			{
				return null;
			}
			IDsDocument doc = this.documentTabService.DocumentTreeView.DocumentService.Find(new FilenameKey(file.Filename));
			if (doc == null)
			{
				return null;
			}
			return this.documentTabService.DocumentTreeView.FindNode(doc);
		}

		// Token: 0x04000D66 RID: 3430
		private readonly IDocumentTabService documentTabService;
	}
}
