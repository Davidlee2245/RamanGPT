using System;
using System.Collections.Generic;
using dnSpy.Contracts.Themes;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001AC RID: 428
	internal abstract class ClassificationFormatMapService
	{
		// Token: 0x06000E7E RID: 3710 RVA: 0x000413EC File Offset: 0x0003F5EC
		protected ClassificationFormatMapService(IThemeService themeService, IEditorFormatMapService editorFormatMapService, IEditorFormatDefinitionService editorFormatDefinitionService, IClassificationTypeRegistryService classificationTypeRegistryService)
		{
			this.themeService = themeService;
			this.editorFormatMapService = editorFormatMapService;
			this.editorFormatDefinitionService = editorFormatDefinitionService;
			this.classificationTypeRegistryService = classificationTypeRegistryService;
			this.toCategoryMap = new Dictionary<IEditorFormatMap, IClassificationFormatMap>();
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x0004141C File Offset: 0x0003F61C
		public IClassificationFormatMap GetClassificationFormatMap(string category)
		{
			if (category == null)
			{
				throw new ArgumentNullException("category");
			}
			IEditorFormatMap editorFormatMap = this.editorFormatMapService.GetEditorFormatMap(category);
			IClassificationFormatMap map;
			if (this.toCategoryMap.TryGetValue(editorFormatMap, out map))
			{
				return map;
			}
			map = new CategoryClassificationFormatMap(this.themeService, editorFormatMap, this.editorFormatDefinitionService, this.classificationTypeRegistryService);
			this.toCategoryMap.Add(editorFormatMap, map);
			return map;
		}

		// Token: 0x04000513 RID: 1299
		private readonly IThemeService themeService;

		// Token: 0x04000514 RID: 1300
		private readonly IEditorFormatMapService editorFormatMapService;

		// Token: 0x04000515 RID: 1301
		private readonly IEditorFormatDefinitionService editorFormatDefinitionService;

		// Token: 0x04000516 RID: 1302
		private readonly IClassificationTypeRegistryService classificationTypeRegistryService;

		// Token: 0x04000517 RID: 1303
		private readonly Dictionary<IEditorFormatMap, IClassificationFormatMap> toCategoryMap;
	}
}
