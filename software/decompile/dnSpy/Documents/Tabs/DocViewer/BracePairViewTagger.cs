using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005F1 RID: 1521
	internal sealed class BracePairViewTagger : ITagger<IBracePairTag>
	{
		// Token: 0x140000D3 RID: 211
		// (add) Token: 0x06002EF4 RID: 12020 RVA: 0x000BDFBC File Offset: 0x000BC1BC
		// (remove) Token: 0x06002EF5 RID: 12021 RVA: 0x000BDFF4 File Offset: 0x000BC1F4
		public event EventHandler<SnapshotSpanEventArgs> TagsChanged;

		// Token: 0x06002EF6 RID: 12022 RVA: 0x000BE029 File Offset: 0x000BC229
		public BracePairViewTagger(ITextView textView, IBracePairService bracePairService)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.bracePairService = bracePairService;
			bracePairService.SetBracePairViewTagger(this);
		}

		// Token: 0x06002EF7 RID: 12023 RVA: 0x000BE04D File Offset: 0x000BC24D
		public IEnumerable<ITagSpan<IBracePairTag>> GetTags(NormalizedSnapshotSpanCollection spans)
		{
			return this.bracePairService.GetTags(spans);
		}

		// Token: 0x06002EF8 RID: 12024 RVA: 0x000BE05B File Offset: 0x000BC25B
		public void RaiseTagsChanged(SnapshotSpan span)
		{
			EventHandler<SnapshotSpanEventArgs> tagsChanged = this.TagsChanged;
			if (tagsChanged == null)
			{
				return;
			}
			tagsChanged(this, new SnapshotSpanEventArgs(span));
		}

		// Token: 0x040011FA RID: 4602
		private readonly IBracePairService bracePairService;
	}
}
