using System;
using System.Collections.Generic;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001B6 RID: 438
	internal sealed class DefaultTextClassifier : ITextClassifier
	{
		// Token: 0x06000EA8 RID: 3752 RVA: 0x00041F79 File Offset: 0x00040179
		public DefaultTextClassifier(IThemeClassificationTypeService themeClassificationTypeService, IClassificationTypeRegistryService classificationTypeRegistryService)
		{
			if (themeClassificationTypeService == null)
			{
				throw new ArgumentNullException("themeClassificationTypeService");
			}
			this.themeClassificationTypeService = themeClassificationTypeService;
			if (classificationTypeRegistryService == null)
			{
				throw new ArgumentNullException("classificationTypeRegistryService");
			}
			this.classificationTypeRegistryService = classificationTypeRegistryService;
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x00041FAD File Offset: 0x000401AD
		public IEnumerable<TextClassificationTag> GetTags(TextClassifierContext context)
		{
			if (!context.Colorize)
			{
				yield break;
			}
			foreach (SpanData<object> spanData in context.Colors)
			{
				IClassificationType ct = ColorUtils.GetClassificationType(this.classificationTypeRegistryService, this.themeClassificationTypeService, spanData.Data);
				yield return new TextClassificationTag(spanData.Span, ct);
			}
			IEnumerator<SpanData<object>> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x0400052B RID: 1323
		private readonly IThemeClassificationTypeService themeClassificationTypeService;

		// Token: 0x0400052C RID: 1324
		private readonly IClassificationTypeRegistryService classificationTypeRegistryService;
	}
}
