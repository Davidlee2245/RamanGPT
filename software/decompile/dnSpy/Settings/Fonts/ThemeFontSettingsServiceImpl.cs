using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Settings.Fonts;
using dnSpy.Contracts.Themes;

namespace dnSpy.Settings.Fonts
{
	// Token: 0x020001F3 RID: 499
	[Export(typeof(ThemeFontSettingsService))]
	internal sealed class ThemeFontSettingsServiceImpl : ThemeFontSettingsService
	{
		// Token: 0x060010F0 RID: 4336 RVA: 0x0004AED4 File Offset: 0x000490D4
		[ImportingConstructor]
		private ThemeFontSettingsServiceImpl(IThemeService themeService, ThemeFontSettingsSerializer themeFontSettingsSerializer, [ImportMany] Lazy<ThemeFontSettingsDefinition, IThemeFontSettingsDefinitionMetadata>[] themeFontSettingsDefinitions)
		{
			this.themeService = themeService;
			this.themeFontSettingsSerializer = themeFontSettingsSerializer;
			this.toMetadata = new Dictionary<string, IThemeFontSettingsDefinitionMetadata>(themeFontSettingsDefinitions.Length, StringComparer.Ordinal);
			this.toSettings = new Dictionary<string, ThemeFontSettingsImpl>(StringComparer.Ordinal);
			foreach (Lazy<ThemeFontSettingsDefinition, IThemeFontSettingsDefinitionMetadata> lz in themeFontSettingsDefinitions)
			{
				this.toMetadata[lz.Metadata.Name] = lz.Metadata;
			}
			themeService.ThemeChangedHighPriority += this.ThemeService_ThemeChangedHighPriority;
			foreach (ThemeFontSettingsData data in themeFontSettingsSerializer.Deserialize())
			{
				ThemeFontSettingsImpl themeSettings = this.TryGetSettings(data.Name);
				if (themeSettings == null)
				{
					themeFontSettingsSerializer.Remove(data.Name);
				}
				else
				{
					foreach (FontSettingsData fs in data.FontSettings)
					{
						FontSettings fontSettings = themeSettings.GetSettings(fs.ThemeGuid);
						if (fontSettings != null)
						{
							fontSettings.FontFamily = new FontFamily(fs.FontFamily);
							fontSettings.FontSize = fs.FontSize;
						}
					}
				}
			}
			this.canSerialize = true;
		}

		// Token: 0x060010F1 RID: 4337 RVA: 0x0004AFFC File Offset: 0x000491FC
		private void FontSetting_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			if (!this.canSerialize)
			{
				return;
			}
			FontSettings fontSettings = (FontSettings)sender;
			if (e.PropertyName == "FontFamily" || e.PropertyName == "FontSize")
			{
				this.themeFontSettingsSerializer.Serialize(fontSettings);
			}
		}

		// Token: 0x060010F2 RID: 4338 RVA: 0x0004B04C File Offset: 0x0004924C
		private void ThemeService_ThemeChangedHighPriority(object sender, ThemeChangedEventArgs e)
		{
			ThemeFontSettingsImpl[] array = this.toSettings.Values.ToArray<ThemeFontSettingsImpl>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(this.themeService.Theme.Guid);
			}
		}

		// Token: 0x060010F3 RID: 4339 RVA: 0x0004B090 File Offset: 0x00049290
		public override ThemeFontSettings GetSettings(string name)
		{
			ThemeFontSettingsImpl themeFontSettingsImpl = this.TryGetSettings(name);
			if (themeFontSettingsImpl == null)
			{
				throw new ArgumentOutOfRangeException("name");
			}
			return themeFontSettingsImpl;
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x0004B0A8 File Offset: 0x000492A8
		private ThemeFontSettingsImpl TryGetSettings(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			ThemeFontSettingsImpl settings;
			if (this.toSettings.TryGetValue(name, out settings))
			{
				return settings;
			}
			IThemeFontSettingsDefinitionMetadata md;
			if (!this.toMetadata.TryGetValue(name, out md))
			{
				return null;
			}
			settings = new ThemeFontSettingsImpl(name, md.FontType, this.GetDefaultFontInfo(md.FontType));
			this.toSettings.Add(name, settings);
			settings.FontSettingsCreated += this.Settings_FontSettingsCreated;
			settings.Initialize(this.themeService.Theme.Guid);
			return settings;
		}

		// Token: 0x060010F5 RID: 4341 RVA: 0x0004B136 File Offset: 0x00049336
		private void Settings_FontSettingsCreated(object sender, FontSettingsCreatedEventArgs e)
		{
			e.FontSettings.PropertyChanged += this.FontSetting_PropertyChanged;
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x060010F6 RID: 4342 RVA: 0x0004B14F File Offset: 0x0004934F
		private DefaultFontInfo TextEditorDefaultFontInfo
		{
			get
			{
				if (this.textEditorDefaultFontInfo.FontFamily == null)
				{
					this.textEditorDefaultFontInfo = new DefaultFontInfo(new FontFamily(FontUtilities.GetDefaultTextEditorFont()), FontUtilities.DEFAULT_FONT_SIZE);
				}
				return this.textEditorDefaultFontInfo;
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x060010F7 RID: 4343 RVA: 0x0004B17E File Offset: 0x0004937E
		private DefaultFontInfo HexEditorDefaultFontInfo
		{
			get
			{
				if (this.hexEditorDefaultFontInfo.FontFamily == null)
				{
					this.hexEditorDefaultFontInfo = new DefaultFontInfo(new FontFamily(FontUtilities.GetDefaultMonospacedFont()), FontUtilities.DEFAULT_FONT_SIZE);
				}
				return this.hexEditorDefaultFontInfo;
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x060010F8 RID: 4344 RVA: 0x0004B1AD File Offset: 0x000493AD
		private DefaultFontInfo MonospacedDefaultFontInfo
		{
			get
			{
				if (this.uiDefaultFontInfo.FontFamily == null)
				{
					this.monospacedDefaultFontInfo = new DefaultFontInfo(new FontFamily(FontUtilities.GetDefaultMonospacedFont()), FontUtilities.DEFAULT_FONT_SIZE);
				}
				return this.monospacedDefaultFontInfo;
			}
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x060010F9 RID: 4345 RVA: 0x0004B1DC File Offset: 0x000493DC
		private DefaultFontInfo UIDefaultFontInfo
		{
			get
			{
				if (this.uiDefaultFontInfo.FontFamily == null)
				{
					this.uiDefaultFontInfo = new DefaultFontInfo(SystemFonts.MessageFontFamily, SystemFonts.MessageFontSize);
				}
				return this.uiDefaultFontInfo;
			}
		}

		// Token: 0x060010FA RID: 4346 RVA: 0x0004B206 File Offset: 0x00049406
		private DefaultFontInfo GetDefaultFontInfo(FontType fontType)
		{
			switch (fontType)
			{
			case FontType.TextEditor:
				return this.TextEditorDefaultFontInfo;
			case FontType.HexEditor:
				return this.HexEditorDefaultFontInfo;
			case FontType.Monospaced:
				return this.MonospacedDefaultFontInfo;
			case FontType.UI:
				return this.UIDefaultFontInfo;
			default:
				throw new ArgumentOutOfRangeException("fontType");
			}
		}

		// Token: 0x0400071D RID: 1821
		private readonly IThemeService themeService;

		// Token: 0x0400071E RID: 1822
		private readonly ThemeFontSettingsSerializer themeFontSettingsSerializer;

		// Token: 0x0400071F RID: 1823
		private readonly Dictionary<string, IThemeFontSettingsDefinitionMetadata> toMetadata;

		// Token: 0x04000720 RID: 1824
		private readonly Dictionary<string, ThemeFontSettingsImpl> toSettings;

		// Token: 0x04000721 RID: 1825
		private readonly bool canSerialize;

		// Token: 0x04000722 RID: 1826
		private DefaultFontInfo textEditorDefaultFontInfo;

		// Token: 0x04000723 RID: 1827
		private DefaultFontInfo hexEditorDefaultFontInfo;

		// Token: 0x04000724 RID: 1828
		private DefaultFontInfo monospacedDefaultFontInfo;

		// Token: 0x04000725 RID: 1829
		private DefaultFontInfo uiDefaultFontInfo;
	}
}
