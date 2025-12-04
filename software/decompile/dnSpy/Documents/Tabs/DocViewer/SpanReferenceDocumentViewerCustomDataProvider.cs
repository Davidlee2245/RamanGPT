using System;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Text;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000637 RID: 1591
	[ExportDocumentViewerCustomDataProvider]
	internal sealed class SpanReferenceDocumentViewerCustomDataProvider : IDocumentViewerCustomDataProvider
	{
		// Token: 0x06003077 RID: 12407 RVA: 0x000C3BF8 File Offset: 0x000C1DF8
		public void OnCustomData(IDocumentViewerCustomDataContext context)
		{
			SpanReference[] data = context.GetData<SpanReference>("SpanReference");
			SpanDataCollection<ReferenceAndId> result;
			if (data.Length == 0)
			{
				result = SpanDataCollection<ReferenceAndId>.Empty;
			}
			else
			{
				SpanDataCollectionBuilder<ReferenceAndId> builder = SpanDataCollectionBuilder<ReferenceAndId>.CreateBuilder(data.Length);
				int prevEnd = 0;
				foreach (SpanReference d in data)
				{
					if (prevEnd <= d.Span.Start)
					{
						builder.Add(new Span(d.Span.Start, d.Span.Length), new ReferenceAndId(d.Reference, d.Id));
						prevEnd = d.Span.End;
					}
				}
				result = builder.Create();
			}
			context.AddCustomData("SpanReference-Content", result);
		}
	}
}
