using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Bookmarks.DotNet;
using dnSpy.Contracts.Debugger.DotNet.Metadata;
using dnSpy.Contracts.Metadata;
using dnSpy.Contracts.Settings;

namespace dnSpy.Bookmarks.DotNet
{
	// Token: 0x02000733 RID: 1843
	[ExportBookmarkLocationSerializer("DotNetBody")]
	internal sealed class DotNetMethodBodyBookmarkLocationSerializer : DotNetBookmarkLocationSerializer
	{
		// Token: 0x060037A6 RID: 14246 RVA: 0x000DA1CA File Offset: 0x000D83CA
		[ImportingConstructor]
		private DotNetMethodBodyBookmarkLocationSerializer(Lazy<DotNetBookmarkLocationFactory> dotNetBookmarkLocationFactory, Lazy<DbgMetadataService> dbgMetadataService) : base(dotNetBookmarkLocationFactory, dbgMetadataService)
		{
		}

		// Token: 0x060037A7 RID: 14247 RVA: 0x000DA1D4 File Offset: 0x000D83D4
		protected override void SerializeCore(ISettingsSection section, BookmarkLocation location)
		{
			DotNetMethodBodyBookmarkLocation loc = (DotNetMethodBodyBookmarkLocation)location;
			section.Attribute<uint>("Offset", loc.Offset);
		}

		// Token: 0x060037A8 RID: 14248 RVA: 0x000DA1FC File Offset: 0x000D83FC
		protected override BookmarkLocation DeserializeCore(ISettingsSection section, ModuleId module, uint token)
		{
			uint? offset = section.Attribute<uint?>("Offset");
			if (offset == null)
			{
				return null;
			}
			return this.dotNetBookmarkLocationFactory.Value.CreateMethodBodyLocation(module, token, offset.Value);
		}
	}
}
