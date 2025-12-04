using System;
using dnSpy.Contracts.Settings.Fonts;
using dnSpy.Contracts.Settings.FontsAndColors;

namespace dnSpy.Settings.AppearanceCategory
{
	// Token: 0x0200020A RID: 522
	internal sealed class FontAndColorOptionsImpl : FontAndColorOptions
	{
		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x0600117A RID: 4474 RVA: 0x0004CEF3 File Offset: 0x0004B0F3
		public override string DisplayName
		{
			get
			{
				return this.textAppearanceCategory.DisplayName;
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x0600117B RID: 4475 RVA: 0x0004CF00 File Offset: 0x0004B100
		public override string Name
		{
			get
			{
				return this.textAppearanceCategory.Category;
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x0600117C RID: 4476 RVA: 0x0004CF0D File Offset: 0x0004B10D
		public override FontOption FontOption { get; }

		// Token: 0x0600117D RID: 4477 RVA: 0x0004CF18 File Offset: 0x0004B118
		public FontAndColorOptionsImpl(TextAppearanceCategory textAppearanceCategory)
		{
			this.textAppearanceCategory = textAppearanceCategory;
			this.fontSettings = textAppearanceCategory.ThemeFontSettings.Active;
			this.FontOption = new FontOption(this.fontSettings.FontType, this.fontSettings.FontFamily)
			{
				FontSize = this.fontSettings.FontSize
			};
		}

		// Token: 0x0600117E RID: 4478 RVA: 0x0004CF75 File Offset: 0x0004B175
		public override void OnApply()
		{
			this.fontSettings.FontFamily = this.FontOption.FontFamily;
			this.fontSettings.FontSize = this.FontOption.FontSize;
		}

		// Token: 0x0400076A RID: 1898
		private readonly TextAppearanceCategory textAppearanceCategory;

		// Token: 0x0400076B RID: 1899
		private readonly FontSettings fontSettings;
	}
}
