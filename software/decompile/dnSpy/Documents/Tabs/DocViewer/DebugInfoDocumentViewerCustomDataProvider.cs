using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs.DocViewer;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000601 RID: 1537
	[ExportDocumentViewerCustomDataProvider]
	internal sealed class DebugInfoDocumentViewerCustomDataProvider : IDocumentViewerCustomDataProvider
	{
		// Token: 0x06002F2D RID: 12077 RVA: 0x000BED14 File Offset: 0x000BCF14
		public void OnCustomData(IDocumentViewerCustomDataContext context)
		{
			MethodDebugInfo[] data = context.GetData<MethodDebugInfo>("DebugInfo");
			ReadOnlyCollection<MethodDebugInfo> coll = (data.Length == 0) ? DebugInfoDocumentViewerCustomDataProvider.emptyCollection : new ReadOnlyCollection<MethodDebugInfo>(data);
			context.AddCustomData("DebugInfo-Content", coll);
		}

		// Token: 0x04001209 RID: 4617
		private static readonly ReadOnlyCollection<MethodDebugInfo> emptyCollection = new ReadOnlyCollection<MethodDebugInfo>(Array.Empty<MethodDebugInfo>());
	}
}
