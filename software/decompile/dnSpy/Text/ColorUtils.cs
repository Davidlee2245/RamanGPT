using System;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Text
{
	// Token: 0x02000031 RID: 49
	internal static class ColorUtils
	{
		// Token: 0x0600018F RID: 399 RVA: 0x0000D108 File Offset: 0x0000B308
		public static IClassificationType GetClassificationType(IClassificationTypeRegistryService classificationTypeRegistryService, IThemeClassificationTypeService themeClassificationTypeService, object color)
		{
			if (color is TextColor)
			{
				return themeClassificationTypeService.GetClassificationType((TextColor)color);
			}
			IClassificationType ct = color as IClassificationType;
			if (ct != null)
			{
				return ct;
			}
			string classificationTypeName = color as string;
			if (classificationTypeName != null)
			{
				return classificationTypeRegistryService.GetClassificationType(classificationTypeName) ?? themeClassificationTypeService.GetClassificationType(TextColor.Text);
			}
			return themeClassificationTypeService.GetClassificationType(TextColor.Text);
		}
	}
}
