using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Bookmarks.DotNet;
using dnSpy.Contracts.Metadata;

namespace dnSpy.Bookmarks.DotNet
{
	// Token: 0x02000737 RID: 1847
	[Export(typeof(DotNetBookmarkLocationFactory))]
	internal sealed class DotNetBookmarkLocationFactoryImpl : DotNetBookmarkLocationFactory
	{
		// Token: 0x060037B4 RID: 14260 RVA: 0x000DA31E File Offset: 0x000D851E
		public override DotNetMethodBodyBookmarkLocation CreateMethodBodyLocation(ModuleId module, uint token, uint offset)
		{
			return new DotNetMethodBodyBookmarkLocationImpl(module, token, offset);
		}

		// Token: 0x060037B5 RID: 14261 RVA: 0x000DA328 File Offset: 0x000D8528
		public override DotNetTokenBookmarkLocation CreateTokenLocation(ModuleId module, uint token)
		{
			return new DotNetTokenBookmarkLocationImpl(module, token);
		}
	}
}
