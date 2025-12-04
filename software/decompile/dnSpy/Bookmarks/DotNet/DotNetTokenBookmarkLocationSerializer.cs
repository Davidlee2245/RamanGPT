using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Debugger.DotNet.Metadata;
using dnSpy.Contracts.Metadata;
using dnSpy.Contracts.Settings;

namespace dnSpy.Bookmarks.DotNet
{
	// Token: 0x02000734 RID: 1844
	[ExportBookmarkLocationSerializer("DotNetToken")]
	internal sealed class DotNetTokenBookmarkLocationSerializer : DotNetBookmarkLocationSerializer
	{
		// Token: 0x060037A9 RID: 14249 RVA: 0x000DA239 File Offset: 0x000D8439
		[ImportingConstructor]
		private DotNetTokenBookmarkLocationSerializer(Lazy<DotNetBookmarkLocationFactory> dotNetBookmarkLocationFactory, Lazy<DbgMetadataService> dbgMetadataService) : base(dotNetBookmarkLocationFactory, dbgMetadataService)
		{
		}

		// Token: 0x060037AA RID: 14250 RVA: 0x000DA243 File Offset: 0x000D8443
		protected override void SerializeCore(ISettingsSection section, BookmarkLocation location)
		{
		}

		// Token: 0x060037AB RID: 14251 RVA: 0x000DA245 File Offset: 0x000D8445
		protected override BookmarkLocation DeserializeCore(ISettingsSection section, ModuleId module, uint token)
		{
			return this.dotNetBookmarkLocationFactory.Value.CreateTokenLocation(module, token);
		}
	}
}
