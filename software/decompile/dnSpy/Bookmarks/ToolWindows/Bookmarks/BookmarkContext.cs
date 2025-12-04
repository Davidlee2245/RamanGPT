using System;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Contracts.ToolWindows.Search;
using dnSpy.UI;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006E0 RID: 1760
	internal sealed class BookmarkContext : IBookmarkContext
	{
		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x06003504 RID: 13572 RVA: 0x000D3DE3 File Offset: 0x000D1FE3
		public UIDispatcher UIDispatcher { get; }

		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x06003505 RID: 13573 RVA: 0x000D3DEB File Offset: 0x000D1FEB
		public IClassificationFormatMap ClassificationFormatMap { get; }

		// Token: 0x17000E65 RID: 3685
		// (get) Token: 0x06003506 RID: 13574 RVA: 0x000D3DF3 File Offset: 0x000D1FF3
		public ITextElementProvider TextElementProvider { get; }

		// Token: 0x17000E66 RID: 3686
		// (get) Token: 0x06003507 RID: 13575 RVA: 0x000D3DFB File Offset: 0x000D1FFB
		public TextClassifierTextColorWriter TextClassifierTextColorWriter { get; }

		// Token: 0x17000E67 RID: 3687
		// (get) Token: 0x06003508 RID: 13576 RVA: 0x000D3E03 File Offset: 0x000D2003
		// (set) Token: 0x06003509 RID: 13577 RVA: 0x000D3E0B File Offset: 0x000D200B
		public BookmarkFormatter Formatter { get; set; }

		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x0600350A RID: 13578 RVA: 0x000D3E14 File Offset: 0x000D2014
		// (set) Token: 0x0600350B RID: 13579 RVA: 0x000D3E1C File Offset: 0x000D201C
		public BookmarkLocationFormatterOptions FormatterOptions { get; set; }

		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x0600350C RID: 13580 RVA: 0x000D3E25 File Offset: 0x000D2025
		// (set) Token: 0x0600350D RID: 13581 RVA: 0x000D3E2D File Offset: 0x000D202D
		public bool SyntaxHighlight { get; set; }

		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x0600350E RID: 13582 RVA: 0x000D3E36 File Offset: 0x000D2036
		public SearchMatcher SearchMatcher { get; }

		// Token: 0x0600350F RID: 13583 RVA: 0x000D3E3E File Offset: 0x000D203E
		public BookmarkContext(UIDispatcher uiDispatcher, IClassificationFormatMap classificationFormatMap, ITextElementProvider textElementProvider, SearchMatcher searchMatcher, BookmarkFormatter formatter)
		{
			this.UIDispatcher = uiDispatcher;
			this.ClassificationFormatMap = classificationFormatMap;
			this.TextElementProvider = textElementProvider;
			this.TextClassifierTextColorWriter = new TextClassifierTextColorWriter();
			this.SearchMatcher = searchMatcher;
			this.Formatter = formatter;
		}
	}
}
