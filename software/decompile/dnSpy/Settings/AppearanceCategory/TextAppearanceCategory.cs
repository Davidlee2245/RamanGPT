using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Media;
using dnSpy.Contracts.Settings.AppearanceCategory;
using dnSpy.Contracts.Settings.Fonts;
using dnSpy.Contracts.Themes;
using dnSpy.Text.Classification;

namespace dnSpy.Settings.AppearanceCategory
{
	// Token: 0x0200020D RID: 525
	internal sealed class TextAppearanceCategory : ITextAppearanceCategory
	{
		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06001183 RID: 4483 RVA: 0x0004CFA3 File Offset: 0x0004B1A3
		public string DisplayName
		{
			get
			{
				return this.def.DisplayName;
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06001184 RID: 4484 RVA: 0x0004CFB0 File Offset: 0x0004B1B0
		public string Category
		{
			get
			{
				return this.def.Category;
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x0004CFBD File Offset: 0x0004B1BD
		public bool IsUserVisible
		{
			get
			{
				return this.def.IsUserVisible;
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06001186 RID: 4486 RVA: 0x0004CFCA File Offset: 0x0004B1CA
		public ThemeFontSettings ThemeFontSettings { get; }

		// Token: 0x06001187 RID: 4487 RVA: 0x0004CFD4 File Offset: 0x0004B1D4
		public TextAppearanceCategory(TextAppearanceCategoryDefinition def, ThemeFontSettings themeFontSettings)
		{
			if (def == null)
			{
				throw new ArgumentNullException("def");
			}
			this.def = def;
			if (themeFontSettings == null)
			{
				throw new ArgumentNullException("themeFontSettings");
			}
			this.ThemeFontSettings = themeFontSettings;
			themeFontSettings.PropertyChanged += this.ThemeFontSettings_PropertyChanged;
			this.UpdateActive();
		}

		// Token: 0x06001188 RID: 4488 RVA: 0x0004D02B File Offset: 0x0004B22B
		private void ThemeFontSettings_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == "Active")
			{
				this.UpdateActive();
			}
		}

		// Token: 0x06001189 RID: 4489 RVA: 0x0004D048 File Offset: 0x0004B248
		private void UpdateActive()
		{
			FontSettings newActive = this.ThemeFontSettings.Active;
			if (this.activeFontSettings == newActive)
			{
				return;
			}
			if (this.activeFontSettings != null)
			{
				this.activeFontSettings.PropertyChanged -= this.ActiveFontSettings_PropertyChanged;
			}
			this.activeFontSettings = newActive;
			this.activeFontSettings.PropertyChanged += this.ActiveFontSettings_PropertyChanged;
		}

		// Token: 0x0600118A RID: 4490 RVA: 0x0004D0A8 File Offset: 0x0004B2A8
		private void ActiveFontSettings_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == "FontFamily" || e.PropertyName == "FontSize")
			{
				this.RaiseSettingsChanged();
			}
		}

		// Token: 0x0600118B RID: 4491 RVA: 0x0004D0D4 File Offset: 0x0004B2D4
		public void ClearCache()
		{
			this.resourceDictionary = null;
		}

		// Token: 0x0600118C RID: 4492 RVA: 0x0004D0DD File Offset: 0x0004B2DD
		public void OnThemeChanged()
		{
			this.RaiseSettingsChanged();
		}

		// Token: 0x14000057 RID: 87
		// (add) Token: 0x0600118D RID: 4493 RVA: 0x0004D0E8 File Offset: 0x0004B2E8
		// (remove) Token: 0x0600118E RID: 4494 RVA: 0x0004D120 File Offset: 0x0004B320
		public event EventHandler SettingsChanged;

		// Token: 0x0600118F RID: 4495 RVA: 0x0004D155 File Offset: 0x0004B355
		private void RaiseSettingsChanged()
		{
			this.ClearCache();
			EventHandler settingsChanged = this.SettingsChanged;
			if (settingsChanged == null)
			{
				return;
			}
			settingsChanged(this, EventArgs.Empty);
		}

		// Token: 0x06001190 RID: 4496 RVA: 0x0004D173 File Offset: 0x0004B373
		public ResourceDictionary CreateResourceDictionary(ITheme theme)
		{
			if (this.resourceDictionary == null)
			{
				this.resourceDictionary = this.CreateResourceDictionaryCore(theme);
			}
			return this.resourceDictionary;
		}

		// Token: 0x06001191 RID: 4497 RVA: 0x0004D190 File Offset: 0x0004B390
		private ResourceDictionary CreateResourceDictionaryCore(ITheme theme)
		{
			ResourceDictionary resourceDictionary = new ResourceDictionary();
			IThemeColor color = theme.GetColor(this.def.ColorType);
			Brush foreground = color.Foreground;
			Brush background = color.Background;
			Typeface typeface = new Typeface(this.activeFontSettings.FontFamily, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal, ClassificationFontUtils.DefaultFallbackFontFamily);
			double renderingSize = Math.Round(this.activeFontSettings.FontSize);
			resourceDictionary["Typeface"] = typeface;
			resourceDictionary["Foreground"] = foreground;
			resourceDictionary["Background"] = background;
			resourceDictionary["FontRenderingSize"] = renderingSize;
			resourceDictionary["TextView Background"] = background;
			return resourceDictionary;
		}

		// Token: 0x0400076D RID: 1901
		private readonly TextAppearanceCategoryDefinition def;

		// Token: 0x0400076E RID: 1902
		private ResourceDictionary resourceDictionary;

		// Token: 0x0400076F RID: 1903
		private FontSettings activeFontSettings;
	}
}
