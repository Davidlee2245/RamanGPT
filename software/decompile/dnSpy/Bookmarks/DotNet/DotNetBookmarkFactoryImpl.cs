using System;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Bookmarks.DotNet;

namespace dnSpy.Bookmarks.DotNet
{
	// Token: 0x02000735 RID: 1845
	[Export(typeof(DotNetBookmarkFactory))]
	internal sealed class DotNetBookmarkFactoryImpl : DotNetBookmarkFactory
	{
		// Token: 0x060037AC RID: 14252 RVA: 0x000DA259 File Offset: 0x000D8459
		[ImportingConstructor]
		private DotNetBookmarkFactoryImpl(Lazy<BookmarksService> bookmarksService, DotNetBookmarkLocationFactory dotNetBookmarkLocationFactory)
		{
			this.bookmarksService = bookmarksService;
			this.dotNetBookmarkLocationFactory = dotNetBookmarkLocationFactory;
		}

		// Token: 0x060037AD RID: 14253 RVA: 0x000DA26F File Offset: 0x000D846F
		public override Bookmark[] Create(DotNetMethodBodyBookmarkInfo[] bookmarks)
		{
			return this.bookmarksService.Value.Add((from a in bookmarks
			select new BookmarkInfo(this.dotNetBookmarkLocationFactory.CreateMethodBodyLocation(a.Module, a.Token, a.Offset), a.Settings)).ToArray<BookmarkInfo>());
		}

		// Token: 0x060037AE RID: 14254 RVA: 0x000DA298 File Offset: 0x000D8498
		public override Bookmark[] Create(DotNetTokenBookmarkInfo[] bookmarks)
		{
			return this.bookmarksService.Value.Add((from a in bookmarks
			select new BookmarkInfo(this.dotNetBookmarkLocationFactory.CreateTokenLocation(a.Module, a.Token), a.Settings)).ToArray<BookmarkInfo>());
		}

		// Token: 0x04001560 RID: 5472
		private readonly Lazy<BookmarksService> bookmarksService;

		// Token: 0x04001561 RID: 5473
		private readonly DotNetBookmarkLocationFactory dotNetBookmarkLocationFactory;
	}
}
