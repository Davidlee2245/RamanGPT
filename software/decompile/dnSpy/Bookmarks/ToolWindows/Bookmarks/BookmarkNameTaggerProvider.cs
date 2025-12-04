using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Bookmarks;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x02000704 RID: 1796
	[Export(typeof(ITaggerProvider))]
	[TagType(typeof(IClassificationTag))]
	[ContentType("BookmarksWindowName")]
	internal sealed class BookmarkNameTaggerProvider : ITaggerProvider
	{
		// Token: 0x06003677 RID: 13943 RVA: 0x000D68D8 File Offset: 0x000D4AD8
		[ImportingConstructor]
		private BookmarkNameTaggerProvider(IClassificationTypeRegistryService classificationTypeRegistryService, BookmarksSettings bookmarksSettings)
		{
			this.nameClassificationTag = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-BookmarkName"));
			this.bookmarksSettings = bookmarksSettings;
		}

		// Token: 0x06003678 RID: 13944 RVA: 0x000D68FD File Offset: 0x000D4AFD
		public ITagger<T> CreateTagger<T>(ITextBuffer buffer) where T : ITag
		{
			return new BookmarkTagger(this.nameClassificationTag, this.bookmarksSettings) as ITagger<T>;
		}

		// Token: 0x040014ED RID: 5357
		private readonly IClassificationTag nameClassificationTag;

		// Token: 0x040014EE RID: 5358
		private readonly BookmarksSettings bookmarksSettings;
	}
}
