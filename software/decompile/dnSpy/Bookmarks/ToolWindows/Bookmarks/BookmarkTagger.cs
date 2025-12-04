using System;
using System.Collections.Generic;
using dnSpy.Contracts.Bookmarks;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x02000705 RID: 1797
	internal sealed class BookmarkTagger : ITagger<IClassificationTag>
	{
		// Token: 0x140000E8 RID: 232
		// (add) Token: 0x06003679 RID: 13945 RVA: 0x000D6915 File Offset: 0x000D4B15
		// (remove) Token: 0x0600367A RID: 13946 RVA: 0x000D6917 File Offset: 0x000D4B17
		public event EventHandler<SnapshotSpanEventArgs> TagsChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x0600367B RID: 13947 RVA: 0x000D6919 File Offset: 0x000D4B19
		public BookmarkTagger(IClassificationTag nameClassificationTag, BookmarksSettings bookmarksSettings)
		{
			this.nameClassificationTag = nameClassificationTag;
			this.bookmarksSettings = bookmarksSettings;
		}

		// Token: 0x0600367C RID: 13948 RVA: 0x000D692F File Offset: 0x000D4B2F
		public IEnumerable<ITagSpan<IClassificationTag>> GetTags(NormalizedSnapshotSpanCollection spans)
		{
			if (!this.bookmarksSettings.SyntaxHighlight)
			{
				yield break;
			}
			foreach (SnapshotSpan span in spans)
			{
				yield return new TagSpan<IClassificationTag>(span, this.nameClassificationTag);
			}
			IEnumerator<SnapshotSpan> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x040014EF RID: 5359
		private readonly IClassificationTag nameClassificationTag;

		// Token: 0x040014F0 RID: 5360
		private readonly BookmarksSettings bookmarksSettings;
	}
}
