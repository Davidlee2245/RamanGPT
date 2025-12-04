using System;

namespace dnSpy.Bookmarks.DotNet
{
	// Token: 0x0200072F RID: 1839
	internal abstract class BookmarkFormatterService
	{
		// Token: 0x06003795 RID: 14229
		public abstract DotNetBookmarkLocationFormatter Create(DotNetMethodBodyBookmarkLocationImpl location);

		// Token: 0x06003796 RID: 14230
		public abstract DotNetBookmarkLocationFormatter Create(DotNetTokenBookmarkLocationImpl location);
	}
}
