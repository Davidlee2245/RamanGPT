using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Editor.Search
{
	// Token: 0x02000194 RID: 404
	internal sealed class TextMarkerTagger : ITagger<ITextMarkerTag>, ITextMarkerListener
	{
		// Token: 0x06000DF4 RID: 3572 RVA: 0x0003F7E2 File Offset: 0x0003D9E2
		public TextMarkerTagger(ISearchServiceProvider searchServiceProvider, IWpfTextView wpfTextView)
		{
			if (searchServiceProvider == null)
			{
				throw new ArgumentNullException("searchServiceProvider");
			}
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			this.searchService = searchServiceProvider.Get(wpfTextView);
			this.searchService.RegisterTextMarkerListener(this);
		}

		// Token: 0x14000048 RID: 72
		// (add) Token: 0x06000DF5 RID: 3573 RVA: 0x0003F820 File Offset: 0x0003DA20
		// (remove) Token: 0x06000DF6 RID: 3574 RVA: 0x0003F858 File Offset: 0x0003DA58
		public event EventHandler<SnapshotSpanEventArgs> TagsChanged;

		// Token: 0x06000DF7 RID: 3575 RVA: 0x0003F88D File Offset: 0x0003DA8D
		void ITextMarkerListener.RaiseTagsChanged(SnapshotSpan span)
		{
			EventHandler<SnapshotSpanEventArgs> tagsChanged = this.TagsChanged;
			if (tagsChanged == null)
			{
				return;
			}
			tagsChanged(this, new SnapshotSpanEventArgs(span));
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x0003F8A6 File Offset: 0x0003DAA6
		public IEnumerable<ITagSpan<ITextMarkerTag>> GetTags(NormalizedSnapshotSpanCollection spans)
		{
			foreach (SnapshotSpan span in this.searchService.GetSpans(spans))
			{
				yield return new TagSpan<ITextMarkerTag>(span, TextMarkerTagger.searchTextMarkerTag);
			}
			IEnumerator<SnapshotSpan> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x040004D1 RID: 1233
		private readonly ISearchService searchService;

		// Token: 0x040004D3 RID: 1235
		private static readonly ITextMarkerTag searchTextMarkerTag = new TextMarkerTag("FindMatchHighlightMarker");
	}
}
