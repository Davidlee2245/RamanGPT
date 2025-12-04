using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Settings;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x0200058D RID: 1421
	[ExportDsLoader(Order = 1000.0)]
	internal sealed class DocumentTabServiceLoader : IDsLoader
	{
		// Token: 0x06002D0F RID: 11535 RVA: 0x000B7C85 File Offset: 0x000B5E85
		[ImportingConstructor]
		private DocumentTabServiceLoader(DocumentTabSerializer documentTabSerializer, DocumentTabService documentTabService, IDocumentListLoader documentListLoader)
		{
			this.documentTabSerializer = documentTabSerializer;
			this.documentTabService = documentTabService;
			this.documentListLoader = documentListLoader;
		}

		// Token: 0x06002D10 RID: 11536 RVA: 0x000B7CA2 File Offset: 0x000B5EA2
		public IEnumerable<object> Load(ISettingsService settingsService, IAppCommandLineArgs args)
		{
			ISettingsSection section = settingsService.GetOrCreateSection(DocumentTabServiceLoader.SETTINGS_GUID);
			foreach (object o in this.documentListLoader.Load(section.GetOrCreateSection("FileLists"), args.LoadFiles))
			{
				yield return o;
			}
			IEnumerator<object> enumerator = null;
			if (args.LoadFiles)
			{
				List<SerializedTabGroupWindow> tgws = new List<SerializedTabGroupWindow>();
				HashSet<string> tgwsHash = new HashSet<string>(StringComparer.Ordinal);
				foreach (ISettingsSection tgwSection in section.SectionsWithName("TabGroupWindow"))
				{
					SerializedTabGroupWindow tgw = SerializedTabGroupWindow.Load(tgwSection);
					yield return null;
					if (!tgwsHash.Contains(tgw.Name))
					{
						tgws.Add(tgw);
						tgw = null;
					}
				}
				ISettingsSection[] array = null;
				yield return LoaderConstants.Delay;
				foreach (object o2 in this.documentTabSerializer.Restore(tgws))
				{
					yield return o2;
				}
				enumerator = null;
				tgws = null;
				tgwsHash = null;
			}
			this.documentTabService.OnTabsLoaded();
			yield break;
			yield break;
		}

		// Token: 0x06002D11 RID: 11537 RVA: 0x000B7CC0 File Offset: 0x000B5EC0
		public void OnAppLoaded()
		{
		}

		// Token: 0x06002D12 RID: 11538 RVA: 0x000B7CC4 File Offset: 0x000B5EC4
		public void Save(ISettingsService settingsService)
		{
			ISettingsSection section = settingsService.RecreateSection(DocumentTabServiceLoader.SETTINGS_GUID);
			this.documentListLoader.Save(section.GetOrCreateSection("FileLists"));
			if (this.documentTabService.Settings.RestoreTabs)
			{
				foreach (SerializedTabGroupWindow serializedTabGroupWindow in this.documentTabSerializer.SaveTabs())
				{
					serializedTabGroupWindow.Save(section.CreateSection("TabGroupWindow"));
				}
			}
		}

		// Token: 0x0400114E RID: 4430
		private static readonly Guid SETTINGS_GUID = new Guid("53863C11-DF95-43F2-8F86-5E9DFCCE6893");

		// Token: 0x0400114F RID: 4431
		private const string DOCUMENT_LISTS_SECTION = "FileLists";

		// Token: 0x04001150 RID: 4432
		private const string TABGROUPWINDOW_SECTION = "TabGroupWindow";

		// Token: 0x04001151 RID: 4433
		private readonly DocumentTabSerializer documentTabSerializer;

		// Token: 0x04001152 RID: 4434
		private readonly DocumentTabService documentTabService;

		// Token: 0x04001153 RID: 4435
		private readonly IDocumentListLoader documentListLoader;
	}
}
