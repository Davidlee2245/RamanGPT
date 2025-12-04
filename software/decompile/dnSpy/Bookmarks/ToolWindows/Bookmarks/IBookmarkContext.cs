using System;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Contracts.ToolWindows.Search;
using dnSpy.UI;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006DF RID: 1759
	internal interface IBookmarkContext
	{
		// Token: 0x17000E5B RID: 3675
		// (get) Token: 0x060034FC RID: 13564
		UIDispatcher UIDispatcher { get; }

		// Token: 0x17000E5C RID: 3676
		// (get) Token: 0x060034FD RID: 13565
		IClassificationFormatMap ClassificationFormatMap { get; }

		// Token: 0x17000E5D RID: 3677
		// (get) Token: 0x060034FE RID: 13566
		ITextElementProvider TextElementProvider { get; }

		// Token: 0x17000E5E RID: 3678
		// (get) Token: 0x060034FF RID: 13567
		TextClassifierTextColorWriter TextClassifierTextColorWriter { get; }

		// Token: 0x17000E5F RID: 3679
		// (get) Token: 0x06003500 RID: 13568
		BookmarkFormatter Formatter { get; }

		// Token: 0x17000E60 RID: 3680
		// (get) Token: 0x06003501 RID: 13569
		BookmarkLocationFormatterOptions FormatterOptions { get; }

		// Token: 0x17000E61 RID: 3681
		// (get) Token: 0x06003502 RID: 13570
		bool SyntaxHighlight { get; }

		// Token: 0x17000E62 RID: 3682
		// (get) Token: 0x06003503 RID: 13571
		SearchMatcher SearchMatcher { get; }
	}
}
