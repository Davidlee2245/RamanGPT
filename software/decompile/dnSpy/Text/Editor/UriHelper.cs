using System;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200016B RID: 363
	internal static class UriHelper
	{
		// Token: 0x06000BFB RID: 3067 RVA: 0x00037684 File Offset: 0x00035884
		public static IMappingTagSpan<IUrlTag> GetUri(IViewTagAggregatorFactoryService viewTagAggregatorFactoryService, ITextView textView, SnapshotPoint point)
		{
			if (viewTagAggregatorFactoryService == null)
			{
				throw new ArgumentNullException("viewTagAggregatorFactoryService");
			}
			if (point.Snapshot == null)
			{
				throw new ArgumentException();
			}
			using (ITagAggregator<IUrlTag> tagAggregator = viewTagAggregatorFactoryService.CreateTagAggregator<IUrlTag>(textView))
			{
				foreach (IMappingTagSpan<IUrlTag> tagSpan in tagAggregator.GetTags(new SnapshotSpan(point.Snapshot, point.Position, 0)))
				{
					foreach (SnapshotSpan span in tagSpan.Span.GetSpans(point.Snapshot))
					{
						if (span.Start <= point && point < span.End)
						{
							return tagSpan;
						}
					}
				}
			}
			return null;
		}
	}
}
