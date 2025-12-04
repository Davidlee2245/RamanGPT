using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Settings;

namespace dnSpy.Bookmarks.Impl
{
	// Token: 0x0200072D RID: 1837
	internal readonly struct BookmarksSerializer
	{
		// Token: 0x0600377C RID: 14204 RVA: 0x000D939E File Offset: 0x000D759E
		public BookmarksSerializer(ISettingsService settingsService, BookmarkLocationSerializerService bookmarkLocationSerializerService)
		{
			if (settingsService == null)
			{
				throw new ArgumentNullException("settingsService");
			}
			this.settingsService = settingsService;
			if (bookmarkLocationSerializerService == null)
			{
				throw new ArgumentNullException("bookmarkLocationSerializerService");
			}
			this.bookmarkLocationSerializerService = bookmarkLocationSerializerService;
		}

		// Token: 0x0600377D RID: 14205 RVA: 0x000D93CC File Offset: 0x000D75CC
		public BookmarkInfo[] Load()
		{
			ISettingsSectionProvider orCreateSection = this.settingsService.GetOrCreateSection(BookmarksSerializer.SETTINGS_GUID);
			List<BookmarkInfo> settings = new List<BookmarkInfo>();
			foreach (ISettingsSection bmSect in orCreateSection.SectionsWithName("Bookmark"))
			{
				bool? isEnabled = bmSect.Attribute<bool?>("IsEnabled");
				if (isEnabled != null)
				{
					BookmarkLocation location = this.bookmarkLocationSerializerService.Deserialize(bmSect.TryGetSection("BML"));
					if (location != null)
					{
						BookmarkSettings bmSettings = new BookmarkSettings
						{
							IsEnabled = isEnabled.Value,
							Name = (bmSect.Attribute<string>("Name") ?? string.Empty),
							Labels = new ReadOnlyCollection<string>(this.LoadLabels(bmSect))
						};
						settings.Add(new BookmarkInfo(location, bmSettings));
					}
				}
			}
			return settings.ToArray();
		}

		// Token: 0x0600377E RID: 14206 RVA: 0x000D94A4 File Offset: 0x000D76A4
		private string[] LoadLabels(ISettingsSection section)
		{
			return (from a in (section.Attribute<string>("Labels") ?? string.Empty).Split(new char[]
			{
				','
			}, StringSplitOptions.RemoveEmptyEntries)
			select a.Trim()).ToArray<string>();
		}

		// Token: 0x0600377F RID: 14207 RVA: 0x000D9500 File Offset: 0x000D7700
		public void Save(Bookmark[] bookmarks)
		{
			ISettingsSection section = this.settingsService.RecreateSection(BookmarksSerializer.SETTINGS_GUID);
			foreach (Bookmark bm in from a in bookmarks
			orderby a.Id
			select a)
			{
				ISettingsSection bmSect = section.CreateSection("Bookmark");
				BookmarkSettings bmSettings = bm.Settings;
				bmSect.Attribute<bool>("IsEnabled", bmSettings.IsEnabled);
				this.bookmarkLocationSerializerService.Serialize(bmSect.CreateSection("BML"), bm.Location);
				bmSect.Attribute<string>("Name", bm.Name ?? string.Empty);
				if (bmSettings.Labels != null && bmSettings.Labels.Count != 0)
				{
					this.SaveLabels(bmSect, bmSettings.Labels.ToArray<string>());
				}
			}
		}

		// Token: 0x06003780 RID: 14208 RVA: 0x000D9604 File Offset: 0x000D7804
		private void SaveLabels(ISettingsSection section, string[] labels)
		{
			if (labels == null || labels.Length == 0)
			{
				return;
			}
			section.Attribute<string>("Labels", string.Join(", ", labels));
		}

		// Token: 0x04001550 RID: 5456
		private static readonly Guid SETTINGS_GUID = new Guid("EAA1BE38-7A55-44AF-AD93-5B7EE2327EDD");

		// Token: 0x04001551 RID: 5457
		private readonly ISettingsService settingsService;

		// Token: 0x04001552 RID: 5458
		private readonly BookmarkLocationSerializerService bookmarkLocationSerializerService;
	}
}
