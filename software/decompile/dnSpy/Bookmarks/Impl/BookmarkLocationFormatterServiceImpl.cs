using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Bookmarks;

namespace dnSpy.Bookmarks.Impl
{
	// Token: 0x02000725 RID: 1829
	[Export(typeof(BookmarkLocationFormatterService))]
	internal sealed class BookmarkLocationFormatterServiceImpl : BookmarkLocationFormatterService
	{
		// Token: 0x06003761 RID: 14177 RVA: 0x000D8FB8 File Offset: 0x000D71B8
		[ImportingConstructor]
		private BookmarkLocationFormatterServiceImpl([ImportMany] IEnumerable<Lazy<BookmarkLocationFormatterProvider, IBookmarkLocationFormatterProviderMetadata>> bookmarkLocationFormatterProviders)
		{
			this.bookmarkLocationFormatterProviders = bookmarkLocationFormatterProviders.ToArray<Lazy<BookmarkLocationFormatterProvider, IBookmarkLocationFormatterProviderMetadata>>();
		}

		// Token: 0x06003762 RID: 14178 RVA: 0x000D8FCC File Offset: 0x000D71CC
		public override BookmarkLocationFormatter GetFormatter(BookmarkLocation location)
		{
			if (location == null)
			{
				throw new ArgumentNullException("location");
			}
			string type = location.Type;
			foreach (Lazy<BookmarkLocationFormatterProvider, IBookmarkLocationFormatterProviderMetadata> lz in this.bookmarkLocationFormatterProviders)
			{
				if (Array.IndexOf<string>(lz.Metadata.Types, type) >= 0)
				{
					BookmarkLocationFormatter formatter = lz.Value.Create(location);
					if (formatter != null)
					{
						return formatter;
					}
				}
			}
			return NullBookmarkLocationFormatter.Instance;
		}

		// Token: 0x04001541 RID: 5441
		private readonly Lazy<BookmarkLocationFormatterProvider, IBookmarkLocationFormatterProviderMetadata>[] bookmarkLocationFormatterProviders;
	}
}
