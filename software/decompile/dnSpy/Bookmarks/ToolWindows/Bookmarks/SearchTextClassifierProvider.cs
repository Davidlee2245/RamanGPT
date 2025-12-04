using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Contracts.ToolWindows.Search;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x02000703 RID: 1795
	[Export(typeof(ITextClassifierProvider))]
	[ContentType("BookmarksWindow")]
	internal sealed class SearchTextClassifierProvider : SearchTextClassifierProviderBase
	{
		// Token: 0x06003676 RID: 13942 RVA: 0x000D68CF File Offset: 0x000D4ACF
		[ImportingConstructor]
		private SearchTextClassifierProvider(IThemeClassificationTypeService themeClassificationTypeService) : base(themeClassificationTypeService)
		{
		}
	}
}
