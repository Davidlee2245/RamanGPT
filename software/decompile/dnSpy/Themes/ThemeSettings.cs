using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings;

namespace dnSpy.Themes
{
	// Token: 0x0200002A RID: 42
	[Export]
	internal sealed class ThemeSettings : INotifyPropertyChanged
	{
		// Token: 0x1400000A RID: 10
		// (add) Token: 0x0600016D RID: 365 RVA: 0x0000CC74 File Offset: 0x0000AE74
		// (remove) Token: 0x0600016E RID: 366 RVA: 0x0000CCAC File Offset: 0x0000AEAC
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x0600016F RID: 367 RVA: 0x0000CCE1 File Offset: 0x0000AEE1
		private void OnPropertyChanged(string propName)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged == null)
			{
				return;
			}
			propertyChanged(this, new PropertyChangedEventArgs(propName));
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000170 RID: 368 RVA: 0x0000CCFA File Offset: 0x0000AEFA
		// (set) Token: 0x06000171 RID: 369 RVA: 0x0000CD04 File Offset: 0x0000AF04
		public Guid? ThemeGuid
		{
			get
			{
				return this.themeGuid;
			}
			set
			{
				if (this.themeGuid != value)
				{
					this.themeGuid = value;
					this.OnPropertyChanged("ThemeGuid");
				}
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000172 RID: 370 RVA: 0x0000CD60 File Offset: 0x0000AF60
		// (set) Token: 0x06000173 RID: 371 RVA: 0x0000CD68 File Offset: 0x0000AF68
		public bool ShowAllThemes
		{
			get
			{
				return this.showAllThemes;
			}
			set
			{
				if (this.showAllThemes != value)
				{
					this.showAllThemes = value;
					this.OnPropertyChanged("ShowAllThemes");
				}
			}
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000CD88 File Offset: 0x0000AF88
		[ImportingConstructor]
		private ThemeSettings(ISettingsService settingsService)
		{
			this.settingsService = settingsService;
			ISettingsSection sect = settingsService.GetOrCreateSection(ThemeSettings.SETTINGS_GUID);
			this.ThemeGuid = sect.Attribute<Guid?>("ThemeGuid");
			this.ShowAllThemes = (sect.Attribute<bool?>("ShowAllThemes") ?? this.ShowAllThemes);
			this.PropertyChanged += this.ThemeSettings_PropertyChanged;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000CDFB File Offset: 0x0000AFFB
		private void ThemeSettings_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			ISettingsSection settingsSection = this.settingsService.RecreateSection(ThemeSettings.SETTINGS_GUID);
			settingsSection.Attribute<Guid?>("ThemeGuid", this.ThemeGuid);
			settingsSection.Attribute<bool>("ShowAllThemes", this.ShowAllThemes);
		}

		// Token: 0x04000070 RID: 112
		private static readonly Guid SETTINGS_GUID = new Guid("34CF0AF5-D265-4393-BC68-9B8C9B8EA622");

		// Token: 0x04000072 RID: 114
		private readonly ISettingsService settingsService;

		// Token: 0x04000073 RID: 115
		private Guid? themeGuid;

		// Token: 0x04000074 RID: 116
		private bool showAllThemes;
	}
}
