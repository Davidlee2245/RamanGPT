using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000169 RID: 361
	internal sealed class UriClassificationTagger : ITagger<IClassificationTag>, IDisposable
	{
		// Token: 0x14000039 RID: 57
		// (add) Token: 0x06000BF0 RID: 3056 RVA: 0x00037360 File Offset: 0x00035560
		// (remove) Token: 0x06000BF1 RID: 3057 RVA: 0x00037398 File Offset: 0x00035598
		public event EventHandler<SnapshotSpanEventArgs> TagsChanged;

		// Token: 0x06000BF2 RID: 3058 RVA: 0x000373D0 File Offset: 0x000355D0
		public UriClassificationTagger(IClassificationTag classificationTag, ITextBuffer textBuffer, ITagAggregator<IUrlTag> tagAggregator)
		{
			if (classificationTag == null)
			{
				throw new ArgumentNullException("classificationTag");
			}
			this.classificationTag = classificationTag;
			if (tagAggregator == null)
			{
				throw new ArgumentNullException("tagAggregator");
			}
			this.tagAggregator = tagAggregator;
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			this.textBuffer = textBuffer;
			tagAggregator.TagsChanged += this.TagAggregator_TagsChanged;
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x00037438 File Offset: 0x00035638
		private void TagAggregator_TagsChanged(object sender, TagsChangedEventArgs e)
		{
			foreach (SnapshotSpan span in e.Span.GetSpans(this.textBuffer))
			{
				EventHandler<SnapshotSpanEventArgs> tagsChanged = this.TagsChanged;
				if (tagsChanged != null)
				{
					tagsChanged(this, new SnapshotSpanEventArgs(span));
				}
			}
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x000374A4 File Offset: 0x000356A4
		public IEnumerable<ITagSpan<IClassificationTag>> GetTags(NormalizedSnapshotSpanCollection spans)
		{
			foreach (IMappingTagSpan<IUrlTag> tagSpan in this.tagAggregator.GetTags(spans))
			{
				foreach (SnapshotSpan span in tagSpan.Span.GetSpans(this.textBuffer))
				{
					yield return new TagSpan<IClassificationTag>(span, this.classificationTag);
				}
				IEnumerator<SnapshotSpan> enumerator2 = null;
			}
			IEnumerator<IMappingTagSpan<IUrlTag>> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x000374BB File Offset: 0x000356BB
		public void Dispose()
		{
			this.tagAggregator.TagsChanged -= this.TagAggregator_TagsChanged;
			this.tagAggregator.Dispose();
		}

		// Token: 0x04000423 RID: 1059
		private readonly IClassificationTag classificationTag;

		// Token: 0x04000424 RID: 1060
		private readonly ITagAggregator<IUrlTag> tagAggregator;

		// Token: 0x04000425 RID: 1061
		private readonly ITextBuffer textBuffer;
	}
}
