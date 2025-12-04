using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Settings;

namespace dnSpy.MainApp
{
	// Token: 0x0200028E RID: 654
	[Export(typeof(IDsLoaderService))]
	internal sealed class DsLoaderService : IDsLoaderService
	{
		// Token: 0x14000061 RID: 97
		// (add) Token: 0x0600174C RID: 5964 RVA: 0x0005D70C File Offset: 0x0005B90C
		// (remove) Token: 0x0600174D RID: 5965 RVA: 0x0005D744 File Offset: 0x0005B944
		public event EventHandler OnAppLoaded;

		// Token: 0x0600174E RID: 5966 RVA: 0x0005D77C File Offset: 0x0005B97C
		[ImportingConstructor]
		private DsLoaderService(ISettingsService settingsService, [ImportMany] IEnumerable<Lazy<IDsLoader, IDsLoaderMetadata>> mefLoaders)
		{
			this.settingsService = settingsService;
			this.loaders = (from a in mefLoaders
			orderby a.Metadata.Order
			select a).ToArray<Lazy<IDsLoader, IDsLoaderMetadata>>();
			this.windowLoader = new WindowLoader(this, settingsService, this.loaders);
		}

		// Token: 0x0600174F RID: 5967 RVA: 0x0005D7D9 File Offset: 0x0005B9D9
		public void Initialize(IDsLoaderContentProvider content, Window window, IAppCommandLineArgs args)
		{
			this.windowLoader.Initialize(content, window, args);
		}

		// Token: 0x06001750 RID: 5968 RVA: 0x0005D7E9 File Offset: 0x0005B9E9
		internal void LoadAllCodeFinished()
		{
			this.windowLoader = null;
			EventHandler onAppLoaded = this.OnAppLoaded;
			if (onAppLoaded == null)
			{
				return;
			}
			onAppLoaded(this, EventArgs.Empty);
		}

		// Token: 0x06001751 RID: 5969 RVA: 0x0005D808 File Offset: 0x0005BA08
		public void Save()
		{
			Lazy<IDsLoader, IDsLoaderMetadata>[] array = this.loaders;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Value.Save(this.settingsService);
			}
		}

		// Token: 0x040008C5 RID: 2245
		private readonly ISettingsService settingsService;

		// Token: 0x040008C6 RID: 2246
		private readonly Lazy<IDsLoader, IDsLoaderMetadata>[] loaders;

		// Token: 0x040008C7 RID: 2247
		private WindowLoader windowLoader;
	}
}
