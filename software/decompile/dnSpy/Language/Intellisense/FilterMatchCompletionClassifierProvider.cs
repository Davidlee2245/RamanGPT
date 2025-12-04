using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002E1 RID: 737
	[Export(typeof(ITextClassifierProvider))]
	[ContentType("CompletionDisplayText")]
	internal sealed class FilterMatchCompletionClassifierProvider : ITextClassifierProvider
	{
		// Token: 0x0600196B RID: 6507 RVA: 0x000646E5 File Offset: 0x000628E5
		[ImportingConstructor]
		private FilterMatchCompletionClassifierProvider(IThemeClassificationTypeService themeClassificationTypeService)
		{
			this.themeClassificationTypeService = themeClassificationTypeService;
		}

		// Token: 0x0600196C RID: 6508 RVA: 0x000646F4 File Offset: 0x000628F4
		public ITextClassifier Create(IContentType contentType)
		{
			return new FilterMatchCompletionClassifier(this.themeClassificationTypeService);
		}

		// Token: 0x04000998 RID: 2456
		private readonly IThemeClassificationTypeService themeClassificationTypeService;
	}
}
