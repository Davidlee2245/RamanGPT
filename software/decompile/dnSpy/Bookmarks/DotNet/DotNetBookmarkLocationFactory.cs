using System;
using dnSpy.Contracts.Bookmarks.DotNet;
using dnSpy.Contracts.Metadata;

namespace dnSpy.Bookmarks.DotNet
{
	// Token: 0x02000736 RID: 1846
	internal abstract class DotNetBookmarkLocationFactory
	{
		// Token: 0x060037B1 RID: 14257
		public abstract DotNetMethodBodyBookmarkLocation CreateMethodBodyLocation(ModuleId module, uint token, uint offset);

		// Token: 0x060037B2 RID: 14258
		public abstract DotNetTokenBookmarkLocation CreateTokenLocation(ModuleId module, uint token);
	}
}
