using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings.FontsAndColors;

namespace dnSpy.Settings.AppearanceCategory
{
	// Token: 0x02000209 RID: 521
	[Export(typeof(FontAndColorOptionsProvider))]
	internal sealed class FontAndColorOptionsProviderImpl : FontAndColorOptionsProvider
	{
		// Token: 0x06001178 RID: 4472 RVA: 0x0004CED4 File Offset: 0x0004B0D4
		[ImportingConstructor]
		private FontAndColorOptionsProviderImpl(TextAppearanceCategoryService textAppearanceCategoryService)
		{
			this.textAppearanceCategoryService = textAppearanceCategoryService;
		}

		// Token: 0x06001179 RID: 4473 RVA: 0x0004CEE3 File Offset: 0x0004B0E3
		public override IEnumerable<FontAndColorOptions> GetFontAndColors()
		{
			foreach (TextAppearanceCategory category in this.textAppearanceCategoryService.TextAppearanceCategories)
			{
				if (category.IsUserVisible)
				{
					yield return new FontAndColorOptionsImpl(category);
				}
			}
			TextAppearanceCategory[] array = null;
			yield break;
		}

		// Token: 0x04000768 RID: 1896
		private readonly TextAppearanceCategoryService textAppearanceCategoryService;
	}
}
