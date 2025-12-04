using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002D7 RID: 727
	[Export(typeof(ITextClassifierProvider))]
	[ContentType("CompletionSuffix")]
	internal sealed class CompletionSuffixTextClassifierProvider : ITextClassifierProvider
	{
		// Token: 0x0600193D RID: 6461 RVA: 0x00063DFB File Offset: 0x00061FFB
		[ImportingConstructor]
		private CompletionSuffixTextClassifierProvider(IThemeClassificationTypeService themeClassificationTypeService)
		{
			this.themeClassificationTypeService = themeClassificationTypeService;
		}

		// Token: 0x0600193E RID: 6462 RVA: 0x00063E0A File Offset: 0x0006200A
		public ITextClassifier Create(IContentType contentType)
		{
			return new CompletionSuffixTextClassifier(this.themeClassificationTypeService);
		}

		// Token: 0x04000985 RID: 2437
		private readonly IThemeClassificationTypeService themeClassificationTypeService;
	}
}
