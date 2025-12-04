using System;
using System.Collections.Generic;
using System.Windows.Threading;
using dnSpy.Contracts.Themes;
using dnSpy.Settings.AppearanceCategory;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001BA RID: 442
	internal abstract class EditorFormatMapService
	{
		// Token: 0x06000EB3 RID: 3763 RVA: 0x0004213D File Offset: 0x0004033D
		protected EditorFormatMapService(IThemeService themeService, ITextAppearanceCategoryService textAppearanceCategoryService, IEditorFormatDefinitionService editorFormatDefinitionService)
		{
			this.themeService = themeService;
			this.textAppearanceCategoryService = textAppearanceCategoryService;
			this.editorFormatDefinitionService = editorFormatDefinitionService;
			this.toCategoryMap = new Dictionary<ITextAppearanceCategory, IEditorFormatMap>();
			this.cachedUpdaters = new List<CategoryEditorFormatMapUpdater>();
			this.dispatcher = Dispatcher.CurrentDispatcher;
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x0004217C File Offset: 0x0004037C
		public IEditorFormatMap GetEditorFormatMap(string category)
		{
			if (category == null)
			{
				throw new ArgumentNullException("category");
			}
			ITextAppearanceCategory textAppearanceCategory = this.textAppearanceCategoryService.GetSettings(category);
			IEditorFormatMap map;
			if (this.toCategoryMap.TryGetValue(textAppearanceCategory, out map))
			{
				return map;
			}
			map = new CategoryEditorFormatMap(this.dispatcher, this.editorFormatDefinitionService);
			CategoryEditorFormatMapUpdater updater = new CategoryEditorFormatMapUpdater(this.themeService, textAppearanceCategory, this.editorFormatDefinitionService, map);
			this.cachedUpdaters.Add(updater);
			this.toCategoryMap.Add(textAppearanceCategory, map);
			return map;
		}

		// Token: 0x04000530 RID: 1328
		private readonly IThemeService themeService;

		// Token: 0x04000531 RID: 1329
		private readonly ITextAppearanceCategoryService textAppearanceCategoryService;

		// Token: 0x04000532 RID: 1330
		private readonly IEditorFormatDefinitionService editorFormatDefinitionService;

		// Token: 0x04000533 RID: 1331
		private readonly Dictionary<ITextAppearanceCategory, IEditorFormatMap> toCategoryMap;

		// Token: 0x04000534 RID: 1332
		private readonly List<CategoryEditorFormatMapUpdater> cachedUpdaters;

		// Token: 0x04000535 RID: 1333
		private readonly Dispatcher dispatcher;
	}
}
