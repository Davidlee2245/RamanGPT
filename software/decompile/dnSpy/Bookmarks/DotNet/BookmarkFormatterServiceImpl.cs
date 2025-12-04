using System;
using System.ComponentModel.Composition;
using dnlib.DotNet;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Debugger.DotNet.Metadata;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Metadata;
using dnSpy.UI;

namespace dnSpy.Bookmarks.DotNet
{
	// Token: 0x02000730 RID: 1840
	[Export(typeof(BookmarkFormatterService))]
	internal sealed class BookmarkFormatterServiceImpl : BookmarkFormatterService
	{
		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x06003798 RID: 14232 RVA: 0x000D9E14 File Offset: 0x000D8014
		internal IDecompiler MethodDecompiler
		{
			get
			{
				return this.decompilerService.Value.Decompiler;
			}
		}

		// Token: 0x06003799 RID: 14233 RVA: 0x000D9E28 File Offset: 0x000D8028
		[ImportingConstructor]
		private BookmarkFormatterServiceImpl(UIDispatcher uiDispatcher, Lazy<IDecompilerService> decompilerService, Lazy<BookmarksService> bookmarksService, Lazy<DbgMetadataService> dbgMetadataService)
		{
			BookmarkFormatterServiceImpl <>4__this = this;
			this.decompilerService = decompilerService;
			this.bookmarksService = bookmarksService;
			this.dbgMetadataService = dbgMetadataService;
			uiDispatcher.UI(delegate
			{
				decompilerService.Value.DecompilerChanged += <>4__this.DecompilerService_DecompilerChanged;
			});
		}

		// Token: 0x0600379A RID: 14234 RVA: 0x000D9E7C File Offset: 0x000D807C
		private void DecompilerService_DecompilerChanged(object sender, EventArgs e)
		{
			Bookmark[] bookmarks = this.bookmarksService.Value.Bookmarks;
			for (int i = 0; i < bookmarks.Length; i++)
			{
				IDotNetBookmarkLocation location = bookmarks[i].Location as IDotNetBookmarkLocation;
				if (location != null)
				{
					DotNetBookmarkLocationFormatter formatter = location.Formatter;
					if (formatter != null)
					{
						formatter.RefreshLocation();
					}
				}
			}
		}

		// Token: 0x0600379B RID: 14235 RVA: 0x000D9ECA File Offset: 0x000D80CA
		public override DotNetBookmarkLocationFormatter Create(DotNetMethodBodyBookmarkLocationImpl location)
		{
			return new DotNetMethodBodyBookmarkLocationFormatterImpl(this, location);
		}

		// Token: 0x0600379C RID: 14236 RVA: 0x000D9ED3 File Offset: 0x000D80D3
		public override DotNetBookmarkLocationFormatter Create(DotNetTokenBookmarkLocationImpl location)
		{
			return new DotNetTokenBookmarkLocationFormatterImpl(this, location);
		}

		// Token: 0x0600379D RID: 14237 RVA: 0x000D9EDC File Offset: 0x000D80DC
		internal TDef GetDefinition<TDef>(ModuleId module, uint token) where TDef : class
		{
			ModuleDef moduleDef = this.dbgMetadataService.Value.TryGetMetadata(module, DbgLoadModuleOptions.AutoLoaded);
			return ((moduleDef != null) ? moduleDef.ResolveToken(token) : null) as TDef;
		}

		// Token: 0x0400155A RID: 5466
		private readonly Lazy<IDecompilerService> decompilerService;

		// Token: 0x0400155B RID: 5467
		private readonly Lazy<BookmarksService> bookmarksService;

		// Token: 0x0400155C RID: 5468
		private readonly Lazy<DbgMetadataService> dbgMetadataService;
	}
}
