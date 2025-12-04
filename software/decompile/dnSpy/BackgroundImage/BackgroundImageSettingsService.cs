using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.BackgroundImage;
using dnSpy.Contracts.Settings;

namespace dnSpy.BackgroundImage
{
	// Token: 0x0200074F RID: 1871
	[Export(typeof(IBackgroundImageSettingsService))]
	internal sealed class BackgroundImageSettingsService : IBackgroundImageSettingsService
	{
		// Token: 0x17000F5E RID: 3934
		// (get) Token: 0x0600386F RID: 14447 RVA: 0x000DB98D File Offset: 0x000D9B8D
		// (set) Token: 0x06003870 RID: 14448 RVA: 0x000DB995 File Offset: 0x000D9B95
		public string LastSelectedId { get; set; }

		// Token: 0x06003871 RID: 14449 RVA: 0x000DB9A0 File Offset: 0x000D9BA0
		[ImportingConstructor]
		private BackgroundImageSettingsService(ISettingsService settingsService, IBackgroundImageOptionDefinitionService backgroundImageOptionDefinitionService)
		{
			this.settingsService = settingsService;
			this.settingsInfos = new Dictionary<string, BackgroundImageSettingsService.SettingsInfo>(backgroundImageOptionDefinitionService.AllSettings.Length, StringComparer.Ordinal);
			foreach (Lazy<IBackgroundImageOptionDefinition, IBackgroundImageOptionDefinitionMetadata> lazy in backgroundImageOptionDefinitionService.AllSettings)
			{
				if (!this.settingsInfos.ContainsKey(lazy.Value.Id))
				{
					this.settingsInfos[lazy.Value.Id] = new BackgroundImageSettingsService.SettingsInfo(lazy);
				}
			}
			HashSet<string> allSettingsIds = new HashSet<string>(from a in backgroundImageOptionDefinitionService.AllSettings
			select a.Value.Id, StringComparer.Ordinal);
			foreach (ISettingsSection section in settingsService.GetOrCreateSection(BackgroundImageSettingsService.SETTINGS_GUID).SectionsWithName("Settings"))
			{
				RawSettings rawSettings = new RawSettings(section);
				BackgroundImageSettingsService.SettingsInfo info;
				if (rawSettings.IsValid && this.settingsInfos.TryGetValue(rawSettings.Id, out info) && allSettingsIds.Contains(rawSettings.Id))
				{
					allSettingsIds.Remove(rawSettings.Id);
					if (info.Lazy.Value.UserVisible)
					{
						info.SettingsSection = section;
						info.RawSettings.CopyFrom(rawSettings);
					}
				}
			}
		}

		// Token: 0x06003872 RID: 14450 RVA: 0x000DBAEF File Offset: 0x000D9CEF
		public IBackgroundImageSettings GetSettings(Lazy<IBackgroundImageOptionDefinition, IBackgroundImageOptionDefinitionMetadata> lazySettings)
		{
			return this.settingsInfos[lazySettings.Value.Id].BackgroundImageSettings;
		}

		// Token: 0x06003873 RID: 14451 RVA: 0x000DBB0C File Offset: 0x000D9D0C
		public ImageSettingsInfo[] GetRawSettings()
		{
			List<ImageSettingsInfo> list = new List<ImageSettingsInfo>(this.settingsInfos.Count);
			foreach (BackgroundImageSettingsService.SettingsInfo info in this.settingsInfos.Values)
			{
				if (info.Lazy.Value.UserVisible)
				{
					list.Add(new ImageSettingsInfo(info.Lazy, info.RawSettings.Clone()));
				}
			}
			return list.ToArray();
		}

		// Token: 0x06003874 RID: 14452 RVA: 0x000DBBA4 File Offset: 0x000D9DA4
		public void SetRawSettings(RawSettings[] settings)
		{
			if (settings == null)
			{
				throw new ArgumentNullException("settings");
			}
			foreach (RawSettings rs in settings)
			{
				BackgroundImageSettingsService.SettingsInfo info;
				if (rs.Id != null && this.settingsInfos.TryGetValue(rs.Id, out info) && !info.RawSettings.Equals(rs))
				{
					info.RawSettings.CopyFrom(rs);
					info.BackgroundImageSettings.RaiseSettingsChanged();
					if (info.Lazy.Value.UserVisible)
					{
						ISettingsSection rootSection = this.settingsService.GetOrCreateSection(BackgroundImageSettingsService.SETTINGS_GUID);
						if (info.SettingsSection != null)
						{
							rootSection.RemoveSection(info.SettingsSection);
						}
						info.SettingsSection = rootSection.CreateSection("Settings");
						info.RawSettings.SaveSettings(info.SettingsSection);
					}
				}
			}
		}

		// Token: 0x04001583 RID: 5507
		private static readonly Guid SETTINGS_GUID = new Guid("7CAEF193-7F6A-4710-8E47-547A71D6FDBC");

		// Token: 0x04001584 RID: 5508
		private const string SettingsName = "Settings";

		// Token: 0x04001586 RID: 5510
		private readonly ISettingsService settingsService;

		// Token: 0x04001587 RID: 5511
		private readonly Dictionary<string, BackgroundImageSettingsService.SettingsInfo> settingsInfos;

		// Token: 0x02000C59 RID: 3161
		private sealed class SettingsInfo
		{
			// Token: 0x17001337 RID: 4919
			// (get) Token: 0x06004C55 RID: 19541 RVA: 0x001137C7 File Offset: 0x001119C7
			public Lazy<IBackgroundImageOptionDefinition, IBackgroundImageOptionDefinitionMetadata> Lazy { get; }

			// Token: 0x17001338 RID: 4920
			// (get) Token: 0x06004C56 RID: 19542 RVA: 0x001137CF File Offset: 0x001119CF
			// (set) Token: 0x06004C57 RID: 19543 RVA: 0x001137D7 File Offset: 0x001119D7
			public ISettingsSection SettingsSection { get; set; }

			// Token: 0x17001339 RID: 4921
			// (get) Token: 0x06004C58 RID: 19544 RVA: 0x001137E0 File Offset: 0x001119E0
			public BackgroundImageSettings BackgroundImageSettings { get; }

			// Token: 0x1700133A RID: 4922
			// (get) Token: 0x06004C59 RID: 19545 RVA: 0x001137E8 File Offset: 0x001119E8
			public RawSettings RawSettings { get; }

			// Token: 0x06004C5A RID: 19546 RVA: 0x001137F0 File Offset: 0x001119F0
			public SettingsInfo(Lazy<IBackgroundImageOptionDefinition, IBackgroundImageOptionDefinitionMetadata> lazy)
			{
				this.Lazy = lazy;
				DefaultImageSettings defaultSettings = lazy.Value.GetDefaultImageSettings();
				this.RawSettings = ((defaultSettings == null) ? new RawSettings(lazy.Value.Id) : new RawSettings(lazy.Value.Id, defaultSettings));
				this.BackgroundImageSettings = new BackgroundImageSettings(this.RawSettings);
			}
		}
	}
}
