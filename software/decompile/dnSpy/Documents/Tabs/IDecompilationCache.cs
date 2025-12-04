using System;
using System.Collections.Generic;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Documents.TreeView;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x0200059A RID: 1434
	internal interface IDecompilationCache
	{
		// Token: 0x06002D3A RID: 11578
		DocumentViewerContent Lookup(IDecompiler decompiler, DocumentTreeNodeData[] nodes, out IContentType contentType);

		// Token: 0x06002D3B RID: 11579
		void Cache(IDecompiler decompiler, DocumentTreeNodeData[] nodes, DocumentViewerContent content, IContentType contentType);

		// Token: 0x06002D3C RID: 11580
		void ClearAll();

		// Token: 0x06002D3D RID: 11581
		void Clear(HashSet<IDsDocument> modules);
	}
}
