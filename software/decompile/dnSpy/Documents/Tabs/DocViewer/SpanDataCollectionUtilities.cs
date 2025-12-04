using System;
using dnSpy.Contracts.Text;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000635 RID: 1589
	internal static class SpanDataCollectionUtilities
	{
		// Token: 0x06003074 RID: 12404 RVA: 0x000C39DC File Offset: 0x000C1BDC
		public static SpanData<TData>? GetCurrentSpanReference<TData>(SpanDataCollection<TData> spanReferenceCollection, ITextView textView)
		{
			CaretPosition caretPos = textView.Caret.Position;
			if (caretPos.VirtualSpaces > 0)
			{
				return null;
			}
			SnapshotPoint pos = caretPos.BufferPosition;
			if (caretPos.Affinity != PositionAffinity.Predecessor || pos.Position == 0)
			{
				return spanReferenceCollection.Find(pos.Position, true);
			}
			pos -= 1;
			SpanData<TData>? prevSpanData = spanReferenceCollection.Find(pos.Position, true);
			if (prevSpanData == null || prevSpanData.Value.Span.End != pos.Position)
			{
				return prevSpanData;
			}
			return null;
		}
	}
}
