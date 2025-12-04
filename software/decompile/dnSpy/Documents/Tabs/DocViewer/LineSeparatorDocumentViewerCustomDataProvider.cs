using System;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs.DocViewer;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000630 RID: 1584
	[ExportDocumentViewerCustomDataProvider]
	internal sealed class LineSeparatorDocumentViewerCustomDataProvider : IDocumentViewerCustomDataProvider
	{
		// Token: 0x06003061 RID: 12385 RVA: 0x000C36E0 File Offset: 0x000C18E0
		public void OnCustomData(IDocumentViewerCustomDataContext context)
		{
			LineSeparator[] data = context.GetData<LineSeparator>("LineSeparator");
			LineSeparatorCollection coll = (data.Length == 0) ? LineSeparatorCollection.Empty : new LineSeparatorCollection(data);
			context.AddCustomData("LineSeparator-Content", coll);
		}
	}
}
