using System;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs.DocViewer;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005ED RID: 1517
	[ExportDocumentViewerCustomDataProvider]
	internal sealed class BracePairDocumentViewerCustomDataProvider : IDocumentViewerCustomDataProvider
	{
		// Token: 0x06002EED RID: 12013 RVA: 0x000BDEF4 File Offset: 0x000BC0F4
		public void OnCustomData(IDocumentViewerCustomDataContext context)
		{
			CodeBracesRange[] data = context.GetData<CodeBracesRange>("CodeBracesRange");
			BracePairCollection coll = (data.Length == 0) ? BracePairCollection.Empty : new BracePairCollection(data);
			context.AddCustomData("BracePair-Content", coll);
		}
	}
}
