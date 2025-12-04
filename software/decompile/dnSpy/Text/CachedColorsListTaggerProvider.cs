using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text
{
	// Token: 0x0200002F RID: 47
	[Export(typeof(ITaggerProvider))]
	[TagType(typeof(IClassificationTag))]
	[ContentType("any")]
	internal sealed class CachedColorsListTaggerProvider : ITaggerProvider
	{
		// Token: 0x06000183 RID: 387 RVA: 0x0000CFF6 File Offset: 0x0000B1F6
		[ImportingConstructor]
		private CachedColorsListTaggerProvider(IThemeClassificationTypeService themeClassificationTypeService, IClassificationTypeRegistryService classificationTypeRegistryService)
		{
			this.themeClassificationTypeService = themeClassificationTypeService;
			this.classificationTypeRegistryService = classificationTypeRegistryService;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000D00C File Offset: 0x0000B20C
		public ITagger<T> CreateTagger<T>(ITextBuffer buffer) where T : ITag
		{
			CachedColorsListTagger colorizer;
			if (buffer.Properties.TryGetProperty<CachedColorsListTagger>(typeof(CachedColorsListTagger), out colorizer))
			{
				colorizer.ThemeClassificationTypeService = this.themeClassificationTypeService;
				colorizer.ClassificationTypeRegistryService = this.classificationTypeRegistryService;
				return colorizer as ITagger<T>;
			}
			return null;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000D054 File Offset: 0x0000B254
		public static void AddColorizer(ITextBuffer textBuffer, CachedColorsList cachedColorsList)
		{
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			if (cachedColorsList == null)
			{
				throw new ArgumentNullException("cachedColorsList");
			}
			textBuffer.Properties.GetOrCreateSingletonProperty<CachedColorsListTagger>(typeof(CachedColorsListTagger), () => CachedColorsListTagger.Create(cachedColorsList));
		}

		// Token: 0x04000079 RID: 121
		private readonly IThemeClassificationTypeService themeClassificationTypeService;

		// Token: 0x0400007A RID: 122
		private readonly IClassificationTypeRegistryService classificationTypeRegistryService;
	}
}
