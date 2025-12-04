using System;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs.DocViewer;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005E7 RID: 1511
	[ExportDocumentViewerCustomDataProvider]
	internal sealed class BlockStructureDocumentViewerCustomDataProvider : IDocumentViewerCustomDataProvider
	{
		// Token: 0x06002ED5 RID: 11989 RVA: 0x000BD8FC File Offset: 0x000BBAFC
		public void OnCustomData(IDocumentViewerCustomDataContext context)
		{
			CodeBracesRange[] data = context.GetData<CodeBracesRange>("CodeBracesRange");
			LazyBlockStructureCollection coll = (data.Length == 0) ? LazyBlockStructureCollection.Empty : new LazyBlockStructureCollection(data);
			context.AddCustomData("BlockStructure-Content", coll);
		}
	}
}
