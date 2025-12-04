using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Settings.AppearanceCategory;
using dnSpy.Contracts.Settings.Fonts;
using dnSpy.Contracts.Themes;

namespace dnSpy.Settings.AppearanceCategory
{
	// Token: 0x0200020F RID: 527
	[Export(typeof(ITextAppearanceCategoryService))]
	[Export(typeof(TextAppearanceCategoryService))]
	internal sealed class TextAppearanceCategoryService : ITextAppearanceCategoryService
	{
		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06001192 RID: 4498 RVA: 0x0004D237 File Offset: 0x0004B437
		internal TextAppearanceCategory[] TextAppearanceCategories
		{
			get
			{
				return this.categoryToTextAppearanceCategoryDefinition.Values.ToArray<TextAppearanceCategory>();
			}
		}

		// Token: 0x06001193 RID: 4499 RVA: 0x0004D24C File Offset: 0x0004B44C
		[ImportingConstructor]
		private TextAppearanceCategoryService(IThemeService themeService, ThemeFontSettingsService themeFontSettingsService, [ImportMany] TextAppearanceCategoryDefinition[] textAppearanceCategoryDefinitions)
		{
			themeService.ThemeChangedHighPriority += this.ThemeService_ThemeChangedHighPriority;
			this.categoryToTextAppearanceCategoryDefinition = new Dictionary<string, TextAppearanceCategory>(textAppearanceCategoryDefinitions.Length, StringComparer.Ordinal);
			foreach (TextAppearanceCategoryDefinition def in textAppearanceCategoryDefinitions)
			{
				this.categoryToTextAppearanceCategoryDefinition[def.Category] = new TextAppearanceCategory(def, themeFontSettingsService.GetSettings(def.Category));
			}
		}

		// Token: 0x06001194 RID: 4500 RVA: 0x0004D2BC File Offset: 0x0004B4BC
		private void ThemeService_ThemeChangedHighPriority(object sender, ThemeChangedEventArgs e)
		{
			foreach (TextAppearanceCategory textAppearanceCategory in this.categoryToTextAppearanceCategoryDefinition.Values)
			{
				textAppearanceCategory.ClearCache();
			}
			foreach (TextAppearanceCategory textAppearanceCategory2 in this.categoryToTextAppearanceCategoryDefinition.Values)
			{
				textAppearanceCategory2.OnThemeChanged();
			}
		}

		// Token: 0x06001195 RID: 4501 RVA: 0x0004D358 File Offset: 0x0004B558
		public ITextAppearanceCategory GetSettings(string category)
		{
			if (category == null)
			{
				throw new ArgumentNullException("category");
			}
			TextAppearanceCategory settings;
			if (!this.categoryToTextAppearanceCategoryDefinition.TryGetValue(category, out settings))
			{
				throw new ArgumentOutOfRangeException("category");
			}
			return settings;
		}

		// Token: 0x04000771 RID: 1905
		private readonly Dictionary<string, TextAppearanceCategory> categoryToTextAppearanceCategoryDefinition;
	}
}
