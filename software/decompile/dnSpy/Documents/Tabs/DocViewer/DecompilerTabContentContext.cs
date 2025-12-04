using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.TreeView;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000602 RID: 1538
	[Export(typeof(DecompilerTabContentContext))]
	internal sealed class DecompilerTabContentContext
	{
		// Token: 0x17000CD5 RID: 3285
		// (get) Token: 0x06002F30 RID: 12080 RVA: 0x000BED64 File Offset: 0x000BCF64
		public DecompilerTabContentTextElementProvider DecompilerTabContentTextElementProvider { get; }

		// Token: 0x17000CD6 RID: 3286
		// (get) Token: 0x06002F31 RID: 12081 RVA: 0x000BED6C File Offset: 0x000BCF6C
		public IDocumentTreeViewSettings DocumentTreeViewSettings { get; }

		// Token: 0x06002F32 RID: 12082 RVA: 0x000BED74 File Offset: 0x000BCF74
		[ImportingConstructor]
		private DecompilerTabContentContext(DecompilerTabContentTextElementProvider decompilerTabContentTextElementProvider, IDocumentTreeViewSettings documentTreeViewSettings)
		{
			this.DecompilerTabContentTextElementProvider = decompilerTabContentTextElementProvider;
			this.DocumentTreeViewSettings = documentTreeViewSettings;
		}
	}
}
