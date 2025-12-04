using System;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Settings;

namespace dnSpy.Bookmarks.Impl
{
	// Token: 0x02000727 RID: 1831
	internal abstract class BookmarkLocationSerializerService
	{
		// Token: 0x06003768 RID: 14184
		public abstract void Serialize(ISettingsSection section, BookmarkLocation location);

		// Token: 0x06003769 RID: 14185
		public abstract BookmarkLocation Deserialize(ISettingsSection section);
	}
}
