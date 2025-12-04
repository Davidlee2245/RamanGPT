using System;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Text;

namespace dnSpy.Bookmarks.Impl
{
	// Token: 0x02000726 RID: 1830
	internal sealed class NullBookmarkLocationFormatter : BookmarkLocationFormatter
	{
		// Token: 0x06003763 RID: 14179 RVA: 0x000D9035 File Offset: 0x000D7235
		private NullBookmarkLocationFormatter()
		{
		}

		// Token: 0x06003764 RID: 14180 RVA: 0x000D903D File Offset: 0x000D723D
		public override void WriteLocation(ITextColorWriter output, BookmarkLocationFormatterOptions options)
		{
		}

		// Token: 0x06003765 RID: 14181 RVA: 0x000D903F File Offset: 0x000D723F
		public override void WriteModule(ITextColorWriter output)
		{
		}

		// Token: 0x06003766 RID: 14182 RVA: 0x000D9041 File Offset: 0x000D7241
		public override void Dispose()
		{
		}

		// Token: 0x04001542 RID: 5442
		public static readonly NullBookmarkLocationFormatter Instance = new NullBookmarkLocationFormatter();
	}
}
